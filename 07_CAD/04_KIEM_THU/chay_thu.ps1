# Kiem thu plugin khong can mo AutoCAD: build ra thu muc tam, chay kich ban trong accoreconsole, kiem so dem.
# Chay: powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\chay_thu.ps1   (file chi dung chu ASCII cho PowerShell 5.1)
# -Chi chen,day_bc: dung moi truong roi chi chay cac ca ca_<ten>.ps1 canh file nay (~1 phut, tu giu khoa may Global\TKPCCC_ACAD). Khong co -Chi: chay ca bo, gom ca moi ca_*.ps1.
param([string]$Chi = '')
$ErrorActionPreference = 'Stop'
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$GOC = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
# Ban ve that (file_cad_test, 12_KET_QUA khong commit) lay tu goc repo nay hoac TKPCCC_DU_LIEU (worktree git dung chung du lieu cay chinh).
$GOC_DL = if ($env:TKPCCC_DU_LIEU) { $env:TKPCCC_DU_LIEU } else { $GOC }  # ten rieng: bien PowerShell khong phan biet hoa thuong, $dl o dong ~711 tung ghi de $DL lam 5 ca ban ve that bi BO
# Moi thu muc so 07_CAD\NN_TEN la mot hang muc tinh nang (26/11): cad\*.cs -> TKPCCC.Cad.dll, ui\*.cs -> TKPCCC.UI.dll (nhu build.bat). Nhom linh vuc (09_PCCC\NN_*) gom ca cap con. 20_Tinh_PCCC KHONG gom (nguoi dung 18/12, nhu build.bat).
$CS_CAD = @(Get-ChildItem "$GOC\07_CAD\??_*\cad\*.cs", "$GOC\07_CAD\??_*\??_*\cad\*.cs" | Where-Object { $_.FullName -notlike "*\20_Tinh_PCCC\*" } | ForEach-Object FullName); $CS_UI = @(Get-ChildItem "$GOC\07_CAD\??_*\ui\*.cs", "$GOC\07_CAD\??_*\??_*\ui\*.cs" | Where-Object { $_.FullName -notlike "*\20_Tinh_PCCC\*" } | ForEach-Object FullName)
# Thu muc tin cay cho accoreconsole NETLOAD (chay_thu, thu_mcp, thu_gui, cong_vung.cjs): bien moi truong TKPCCC_THU, khong dat thi C:\TKPCCC_THU.
$T = Join-Path $(if ($env:TKPCCC_THU) { $env:TKPCCC_THU } else { 'C:\TKPCCC_THU' }) ('tkpccc_thu_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $T | Out-Null
# 23/12: kich ban ket o cho hoi diem lam sap may trong vai phut (canh_may.ps1); canh tat accoreconsole cua luot nay truoc khi do, tu thoat khi script nay thoat.
$canh = Start-Process powershell -WindowStyle Hidden -PassThru -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSScriptRoot\canh_may.ps1`" -Cha $PID -ThuMuc `"$T`""
# Cai dat nguoi dung (kieu dim, layer day...) doc tu file tam, khong dung %APPDATA% cua may: test lap lai duoc.
$env:TKPCCC_CAI_DAT = "$T\cai_dat.json"
# 23/12 (moc B): ca bo chay voi MAC DINH that (cach_vung khong co = tu chon khoi cung / cach cu). Ca nho chi thu rieng mot duong cua mot cach thi ep bang DatCach
# ngay trong kich ban (plugin doc lai tep moi lan can; '' = ve mac dinh) hoac "cach" trong spec, kem ly do.
function DatCach($c) { '(progn (setq fCd (open "{0}/cai_dat.json" "w")) (princ "{1}" fCd) (close fCd) (princ))' -f ($T -replace '\\', '/'), $(if ($c) { '{\"cach_vung\":\"' + $c + '\"}' } else { '{}' }) }
'{}' | Set-Content -Encoding ascii "$T\cai_dat.json"
# Nguoi dung 30/11: PCCC_RAI HAI BUOC (lan 1 chi ve vung). Cac kich ban cu kiem cach rai nen rai mot luot (bien chi cho test); hai buoc kiem o E65-E68 (kbd.scr, khong dat bien).
$env:TKPCCC_RAI_MOT_BUOC = '1'
# (-W ignore: PyMuPDF moi in FutureWarning ra stderr, PS 5.1 coi la loi nen may co Python van bi bo qua.)
# Ca PDF can python + PyMuPDF; may khong co (python chi la loi tat Microsoft Store) thi bo qua dung cac ca do, khong tinh DAT / LOI.
$coPy = $false; try { & python -I -W ignore -c "import fitz" 2>$null | Out-Null; $coPy = ($LASTEXITCODE -eq 0) } catch {}
$boQua = 0; function BoQua($ten) { "BO QUA (khong co Python) $ten"; $script:boQua++ }

& "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\TKPCCC.Cad.dll" `
  /r:"$ACAD\acdbmgd.dll" /r:"$ACAD\accoremgd.dll" /r:"$FW\System.Web.Extensions.dll" /r:System.Core.dll /r:System.IO.Compression.dll /r:System.Management.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll `
  $CS_CAD "$GOC\07_CAD\05_NEN_TANG\chung\HangDoi.cs"
if ($LASTEXITCODE) { throw 'Bien dich loi' }
# DLL giao dien (bang PCCC_BLOCK): accoreconsole khong nap duoc nen o day chi kiem bien dich; chay that phai thu trong AutoCAD.
& "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\TKPCCC.UI.dll" `
  /r:"$ACAD\acdbmgd.dll" /r:"$ACAD\accoremgd.dll" /r:"$ACAD\acmgd.dll" /r:"$ACAD\AdWindows.dll" `
  /r:"$FW\WPF\PresentationCore.dll" /r:"$FW\WPF\WindowsBase.dll" /r:"$FW\System.Xaml.dll" `
  /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:"$T\TKPCCC.Cad.dll" $CS_UI
if ($LASTEXITCODE) { throw 'Bien dich TKPCCC.UI.dll loi' }
# DLL chi cho test: chen block dong tu ban ve mau Autodesk (cai cung AutoCAD) va dat trang thai Visibility (accoreconsole khong co setpropertyvalue).
& "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\ThuBlockDong.dll" `
  /r:"$ACAD\acdbmgd.dll" /r:"$ACAD\accoremgd.dll" /r:System.Core.dll /r:"$T\TKPCCC.Cad.dll" "$PSScriptRoot\ThuBlockDong.cs"
if ($LASTEXITCODE) { throw 'Bien dich ThuBlockDong.dll loi' }
# Block dong (16/11, hoc tu duy LHBBlockScheduler): "Pilot Light" tham so Color (khong ten Visibility -> nhanh Lookup), "Hex Socket Bolt" co ca
# Size (Lookup, dung truoc) va Visibility (phai lay Visibility). Gan ma: ca block = DEN_EXIT / BINH_BOT, rieng trang thai Amber = DEN_SUCO.
$mauDong = "$ACAD\Sample\en-us\Dynamic Blocks"
# VoAcad.cs: kich ban ket o cho hoi diem thi nam cho toi qua gio, khong doc EOF roi keu bip vo tan (da lam sap may 23/12, 24/12).
& "$FW\csc.exe" /nologo /platform:x64 /out:"$T\accoreconsole.exe" "$PSScriptRoot\VoAcad.cs"
if ($LASTEXITCODE) { throw 'Bien dich VoAcad loi' }
$env:ACAD_GOC = $ACAD; $ACAD = $T
@("$mauDong\Electrical - Metric.dwg|Pilot Light - Metric|Color|Red|300000|0", "$mauDong\Electrical - Metric.dwg|Pilot Light - Metric|Color|Red|305000|0",
  "$mauDong\Electrical - Metric.dwg|Pilot Light - Metric|Color|Green|310000|0", "$mauDong\Electrical - Metric.dwg|Pilot Light - Metric|Color|Amber|315000|0",
  "$mauDong\Mechanical - Metric.dwg|Hex Socket Bolt (Side) - Metric|Visibility|M8|320000|0",
  "$mauDong\Mechanical - Metric.dwg|Hex Socket Bolt (Side) - Metric|Visibility|M10|325000|0",
  "$mauDong\Mechanical - Metric.dwg|Hex Socket Bolt (Side) - Metric|Visibility|M10|330000|0") | Set-Content -Encoding ascii "$T\thu_dong.txt"
$env:TKPCCC_THU_DONG = "$T\thu_dong.txt"
'{"Pilot Light - Metric":"DEN_EXIT","Pilot Light - Metric|Amber":"DEN_SUCO","Hex Socket Bolt (Side) - Metric":"BINH_BOT"}' | Set-Content -Encoding ascii "$T\block_alias.json"
Copy-Item "$GOC\03_DU_LIEU\vat_tu.json" $T
Copy-Item "$GOC\03_DU_LIEU\khoi_luong.json" $T  # layer mau, nhan dang, quy tac cua boc khoi luong
New-Item -ItemType Directory "$T\rieng" | Out-Null; $env:TKPCCC_MAU_RIENG = "$T\rieng"  # bang gan, block rieng cua nguoi dung: khong doc, khong ghi ban that
Copy-Item "$GOC\03_DU_LIEU\khoang_cach_rai.json" $T  # tri so rai theo tieu chuan (rai / PCCC_RAI khong co s)
Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T  # tri so chua chay nuoc cua so_do spr, bang dau_phun
$env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"; $env:TKPCCC_MAU_SD = "$T\mau_sd"  # so_do spr ve bang mau ky hieu cua so do bom: khong doc, khong ghi mau cua nguoi dung
Copy-Item "$GOC\03_DU_LIEU\ong_nhanh_dn.json" $T  # bang DN theo so dau phun (PCCC_TUYEN TuDong)
Copy-Item "$GOC\07_CAD\01_TRI_THUC_VE\ve\mau-thuyet-minh-pccc.md" $T  # van thuyet minh mau (PCCC_THUYETMINH)
Copy-Item "$GOC\07_CAD\15_THU_VIEN_BLOCK\01_PCCC\hinh_bc.json" $T  # hinh block mac dinh (lay tu PDF trang 11): PCCC_LIB tao thu vien moi theo hinh nay
# File danh muc "goc" cua repo: tro toi ban chep tam (nhu build.bat ghi nguon_vat_tu.txt) de PCCC_THEMBLOCK ghi ca hai file ma khong dung repo.
New-Item -ItemType Directory "$T\goc" | Out-Null
Copy-Item "$GOC\03_DU_LIEU\vat_tu.json" "$T\goc"
"$T\goc\vat_tu.json" | Set-Content -Encoding ascii "$T\nguon_vat_tu.txt"

# Chu in ra cua mot lan chay accoreconsole. Tep co the con bi giu de ghi mot chut sau khi tien trinh cho da thoat (vo VoAcad bi tat truoc accoreconsole that),
# ReadAllBytes khi do bao loi va ngat ca bo (30/12, kbnkh): doc chung.
function DocRa($ten) {
  if (-not (Test-Path "$T\$ten.out.txt")) { return '' }
  $d = [IO.File]::Open("$T\$ten.out.txt", 'Open', 'Read', 'ReadWrite'); $b = New-Object IO.MemoryStream
  try { $d.CopyTo($b) } finally { $d.Close() }
  [Text.Encoding]::Unicode.GetString($b.ToArray()) -replace "`0", ''
}

# Be rong anh va so gia tri byte khac nhau cua anh: anh trang tron chi co 1 gia tri.
Add-Type -AssemblyName System.Drawing
function DocAnh($f) {
  $bmp = New-Object Drawing.Bitmap $f
  $du = $bmp.LockBits((New-Object Drawing.Rectangle 0, 0, $bmp.Width, $bmp.Height), 'ReadOnly', 'Format32bppArgb')
  $byte = New-Object byte[] ($du.Stride * $du.Height)
  [Runtime.InteropServices.Marshal]::Copy($du.Scan0, $byte, 0, $byte.Length)
  $kq = @{ rong = $bmp.Width; mau = (New-Object 'Collections.Generic.HashSet[byte]' (, $byte)).Count }
  $bmp.UnlockBits($du); $bmp.Dispose()
  $kq
}

$loi = 0
function Kiem($dk, $ten) { if ($dk) { "DAT   $ten" } else { "LOI   $ten"; $script:loi++ } }
# Cho ca_*.ps1: chay mot kich ban tren ban ve mm moi ($T\<ten>.dwg), tra ve chu in ra; DocKq doc <ten>.kq.json cua goi spec. Trong ca_*.ps1 khong dat bien ten $t (de len $T).
function ChayKb($ten, $dong) {
  (@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\$ten.dwg`"") + $dong + '_.QSAVE') -join "`r`n" | Set-Content -Encoding ascii "$T\$ten.scr"
  $pk = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\$ten.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\$ten.out.txt"
  if (-not $pk.WaitForExit(180000)) { Stop-Process -Id $pk.Id -Force; throw "accoreconsole qua 3 phut ($ten, kich ban sai dau nhac?): $T\$ten.out.txt" }
  DocRa $ten
}
function DocKq($ten) { if (Test-Path "$T\$ten.kq.json") { Get-Content -Raw -Encoding UTF8 "$T\$ten.kq.json" | ConvertFrom-Json } }
if ($Chi) {
  $khoa = New-Object Threading.Mutex($false, 'Global\TKPCCC_ACAD'); try { [void]$khoa.WaitOne() } catch [Threading.AbandonedMutexException] { }
  try { foreach ($c in $Chi -split ',') { . "$PSScriptRoot\ca_$c.ps1" } } finally { $khoa.ReleaseMutex(); Stop-Process -Id $canh.Id -Force -ErrorAction SilentlyContinue }
  "Thu muc thu: $T"
  if (Test-Path "$T\canh_may.txt") { Get-Content "$T\canh_may.txt" | ForEach-Object { "LOI   canh_may tat ca bi ket: $_"; $loi++ } }
  if ($loi) { exit 1 } else { 'TAT CA DAT'; exit 0 }
}

# Ban ve mm: 3 dau bao khoi (1 cai copy de), 1 dau nhiet + MINSERT 2x3, ong DN50 15 m, khu "TANG 1" bao 2 dau khoi.
# Luu ban ve vao thu muc tam truoc khi boc: runner tat thi file _KL.json nam o day, khong ra Documents.
$kb = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\thu.dwg`"",
  'PCCC_LIB', 'Nap',
  'PCCC_DAT', 'BC_KHOI', '1000,1000', '2000,1000', '1000,1000', '',
  'PCCC_DAT', 'dau bao nhiet', '3000,1000', '',
  'MINSERT', 'BC_NHIET', '5000,5000', '1', '', '0', '2', '3', '1000', '1000',
  '-LAYER', 'M', 'PCCC_ONG_DN50', '', 'PLINE', '0,0', '10000,0', '10000,5000', '', '-LAYER', 'S', '0', '',
  'TEXT', '500,500', '300', '0', 'TANG 1', 'RECTANG', '0,0', '2500,2500',
  'PCCC_BOC', 'Co', 'L', '', '', 'ThuPlugin',
  'PCCC_VUNGBV', 'BC_KHOI', '3', 'PCCC_VUNGBV', 'BC_KHOI', '3',
  'PCCC_BANG', '0,-3000', '250',
  'RECTANG', '50000,0', '66000,12000', 'PCCC_RAI', 'SPR_DAU_DOWN', '4', '12', '', '', 'L', '', '', '',
  'RECTANG', '100000,0', '114000,10000', 'PCCC_RAI', 'SPR_DAU_DOWN', '4', '', '1.5', '', 'L', '', '', '',
  'PLINE', '200000,0', '212000,0', '212000,8000', '203000,8000', '203000,5000', '200000,5000', 'C', 'PCCC_RAI', 'SPR_DAU_DOWN', '4', '', '', 'Co', 'L', '', '', '',
  'PLINE', '49000,-1000', '67000,-1000', '', '_.ZOOM', '_E', 'OSMODE', '0', 'PCCC_TUYEN', 'ONG_DN25', 'W', '50000,0', '66000,12000', '', 'L', '65000,2000',
  'PLINE', '49000,-1000', '67000,-1000', '', 'PCCC_TUYEN', 'TuDong', '', 'W', '50000,0', '66000,12000', '', 'L', '65000,2000',
  'CIRCLE', '80000,0', '150', '-BLOCK', 'VAN_KHACH', '80000,0', 'L', '', '-INSERT', 'VAN_KHACH', '80000,0', '1', '', '0',
  'PCCC_THEMBLOCK', 'L', 'van_khach', 'Van khach them', 'SPR', '', 'PCCC_DAT', 'VAN_KHACH', '81000,0', '',
  'PCCC_KYHIEU', '', '0,-20000', '', 'PCCC_QUYDINH', '0,-40000', '',
  'RECTANG', '0,-60000', '10000,-58000', 'PCCC_THOATNAN', 'L', '', 'PCCC_DAT', 'HVT_TU', '20000,-60000', '', 'PCCC_VUNGBV', 'HVT_TU', '26',
  'PCCC_THUYETMINH', '0,-80000', '',
  'NETLOAD', "`"$T\ThuBlockDong.dll`"", 'THU_BLOCKDONG',
  'PCCC_BOC', 'Khong', '', 'ThuPlugin', 'PCCC_BANG', '300000,-20000', '250', '_.QSAVE')
$kb -join "`r`n" | Set-Content -Encoding ascii "$T\kb.scr"
$p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb.out.txt"
if (-not $p.WaitForExit(180000)) { Stop-Process -Id $p.Id -Force; throw "accoreconsole qua 3 phut (kich ban sai dau nhac?): $T\kb.out.txt" }
$out = DocRa 'kb'

$can = @(
  @('BC_KHOI\s+2 ', 'dem 2 dau khoi, bo 1 ban copy de'),
  @('BC_NHIET\s+7 ', 'dem 1 dau nhiet + MINSERT 2x3'),
  @('ONG_DN50\s+15 ', 'ong 15 m'),
  @('\[TANG 1\] BC_KHOI=2', 'tach theo khu'),
  @('R = 3 m .*thay 2 ', 'chay lai VUNGBV thay vong cu, khong ve trung'),
  # dt doi luoi: S = 4 m khong co dt ra 4 x 3 (16 m2 moi dau); co dt 12 phai ra 4 x 4
  @('PCCC_RAI SPR_DAU_DOWN n=16 luoi=4x4 buoc=4000x3000 m2=12\b', 'PCCC_RAI: phong 16000x12000, S = 4 m, dt 12 m2 ra 4 x 4 (khong phai 4 x 3)'),
  # diem bam ngoai cac cot (x = 65000; OSMODE 0 de diem go khong bi bat vao dau phun x 64000): 11500 + 4 x 13000 = 63,5 m; bo qua diem bam (Enter, cot 56000) chi ra 59,5 m
  # le 1,5 m: phong 14000x10000, S 4 m: x n=4, (14-3)/3 = 3,667 lam tron 3,65 (cach tuong 1,525); y n=3, (10-3)/2 = 3,5. Khong le: 3500x3300
  @('PCCC_RAI SPR_DAU_DOWN n=12 luoi=4x3 buoc=3650x3500 ', 'PCCC_RAI go tay co le 1,5 m: phong 14000x10000 ra 4 x 3, buoc 3650x3500'),
  # theo_hang go tay (tra loi Co): phong chu L 12000x8000 khoet 3000x3000 goc tren trai: luoi 6 dau con HO 1,1 % (viec 1, 13/11: phu kin them 1 dau) ra 7 dau, khong HO
  @('PCCC_RAI SPR_DAU_DOWN n=7 luoi=3x2 buoc=4000x4000 m2=16( kt=\d+)?(\r|\n)', 'PCCC_RAI go tay tra loi Co (theo_hang): phong chu L phu kin 7 dau, khong HO'),
  @('PCCC_TUYEN ONG_DN25 doan=5 m=63\.5\b', 'PCCC_TUYEN: ong gop qua diem bam x = 65000 (ngoai cac cot) + 4 nhanh, dai 63,5 m'),
  # TuDong (bang 03_DU_LIEU/ong_nhanh_dn.json, muc Den05): 4 hang x 4 dau; ong gop 16, 12 dau DN65 (DN70 cua bang), 8 DN50, 4 DN40; moi nhanh 4 DN40, 3 DN32, 2 + 1 DN25 (DN20 '-')
  @('PCCC_TUYEN TuDong Den05 doan=20 m=63\.5 DN25=8 DN32=4 DN40=5 DN50=1 DN65=2(\r|\n)', 'PCCC_TUYEN TuDong: cat tung dau phun, DN theo so dau phia sau (den 0,5 MPa), cung 63,5 m'),
  @('PCCC_THEMBLOCK VAN_KHACH', 'PCCC_THEMBLOCK: block ten VAN_KHACH them duoi ma van_khach (ma trung ten block khong bi bao trung)'),
  @('VAN_KHACH\s+2 ', 'block moi them: PCCC_DAT dat duoc, PCCC_BOC dem 2 cai (ban chen tay + ban PCCC_DAT)'),
  @('PCCC_KYHIEU dong=\d+ [^\r\n]*BC_KHOI[^\r\n]*BC_NHIET', 'PCCC_KYHIEU: bang ky hieu liet ke thiet bi co trong ban ve (dau khoi, dau nhiet)'),
  @('PCCC_QUYDINH dong=3\b', 'PCCC_QUYDINH: bang quy dinh lap dat 3 loai dau bao tu khoang_cach_rai.json'),
  @('PCCC_THOATNAN vung=1 m2=20\b', 'PCCC_THOATNAN: hatch ANSI31 duong thoat nan trong polyline 10 x 2 m'),
  @('PCCC_THUYETMINH he=BC,SPR,HVT muc=7\b', 'PCCC_THUYETMINH: ban ve co bao chay, sprinkler, vach tuong ra 3 cot, 7 muc van mau'),
  @('R = 26 m tr.n layer PCCC_VUNGBV_HVT_TU \(n.t ..t, in [^)]+\)', 'PCCC_VUNGBV tu vach tuong: vong net dut, layer in duoc'))
$loi = 0
foreach ($c in $can) { if ($out -match $c[0]) { "DAT   $($c[1])" } else { "LOI   $($c[1])"; $loi++ } }
# Lan boc thu 2 (sau khi chen bang + vung bao ve) van phai ra 2 / 7: bang thong ke va vong tron khong bi dem.
$lan2 = $out.Substring($out.LastIndexOf('Command: PCCC_BOC')) # 'Command: ': thong bao loi runner cung co chu PCCC_BOC
if ($lan2 -match 'BC_KHOI\s+2 ' -and $lan2 -match 'BC_NHIET\s+7 ') { 'DAT   boc lai sau PCCC_BANG khong dem ky hieu trong bang' } else { 'LOI   boc lai sau PCCC_BANG'; $loi++ }
# Block dong tach theo chung loai (Visibility, Lookup): tong theo ma giu nguyen, dong '+ chung loai' duoi ma, gan rieng trang thai Amber sang ma khac.
if ($out -match 'THU_BLOCKDONG chen=7 sai=0') { 'DAT   chen 7 block dong mau Autodesk, dat duoc trang thai' } else { "LOI   THU_BLOCKDONG (thieu $mauDong ?)"; $loi++ }
$cl = '[^"\r\n]*"'
if ($lan2 -match "DEN_EXIT\s+3 [^\r\n]*[\r\n]+\s+\+ $cl`Green`": 1[\r\n]+\s+\+ $cl`Red`": 2[\r\n]") { 'DAT   block dong tach chung loai: DEN_EXIT 3 = Green 1 + Red 2 (tham so Color, nhanh Lookup)' } else { 'LOI   DEN_EXIT tach chung loai Green 1 / Red 2'; $loi++ }
if ($lan2 -match "DEN_SUCO\s+1 [^\r\n]*[\r\n]+\s+\+ $cl`Amber`": 1[\r\n]") { 'DAT   gan rieng trang thai (block_alias "ten|Amber") ra ma khac DEN_SUCO' } else { 'LOI   alias rieng trang thai Amber -> DEN_SUCO'; $loi++ }
if ($lan2 -match "BINH_BOT\s+3 [^\r\n]*[\r\n]+\s+\+ $cl`M10`": 2[\r\n]+\s+\+ $cl`M8`": 1[\r\n]") { 'DAT   block co ca Lookup Size va Visibility: tach theo Visibility (M10 2, M8 1)' } else { 'LOI   BINH_BOT tach theo Visibility M10 2 / M8 1'; $loi++ }
if ($lan2 -match 'PCCC_BANG dong=\d+ chung_loai=BINH_BOT:M10;BINH_BOT:M8;DEN_SUCO:Amber;DEN_EXIT:Green;DEN_EXIT:Red(\r|\n)') { 'DAT   PCCC_BANG co cot Chung loai, moi trang thai mot dong' } else { 'LOI   PCCC_BANG cot Chung loai'; $loi++ }
if ($out -match '\[TKPCCC\] L') { 'LOI   co lenh bao loi:'; ($out -split "`n" | Select-String '\[TKPCCC\] L'); $loi++ }
# PCCC_THEMBLOCK ghi them 1 dong vao vat_tu.json canh DLL va vao file goc (nguon_vat_tu.txt tro toi ban chep tam $T\goc, repo khong bi dung toi).
$dmThu = Get-Content -Raw -Encoding UTF8 "$T\vat_tu.json" | ConvertFrom-Json
$dmGoc = Get-Content -Raw -Encoding UTF8 "$GOC\03_DU_LIEU\vat_tu.json" | ConvertFrom-Json
$dmGocThu = Get-Content -Raw -Encoding UTF8 "$T\goc\vat_tu.json" | ConvertFrom-Json
$moi = @($dmThu.vat_tu | Where-Object { $_.ma -eq 'VAN_KHACH' })
if ($moi.Count -eq 1 -and $moi[0].ten -eq 'Van khach them' -and $moi[0].he -eq 'SPR' -and $moi[0].loai -eq 'block' -and $moi[0].dvt -eq ('c' + [char]0xE1 + 'i') -and
  @($dmThu.vat_tu).Count -eq @($dmGoc.vat_tu).Count + 1 -and @($dmGocThu.vat_tu | Where-Object { $_.ma -eq 'VAN_KHACH' }).Count -eq 1 -and
  @($dmGocThu.vat_tu).Count -eq @($dmGoc.vat_tu).Count + 1) { 'DAT   vat_tu.json canh DLL va file goc (nguon_vat_tu.txt) them dung 1 dong cho ma moi' } else { 'LOI   vat_tu.json sau PCCC_THEMBLOCK'; $loi++ }
# Anh xem truoc cho bang PCCC_BLOCK: PCCC_LIB ve cho block mac dinh, PCCC_THEMBLOCK ve cho block moi; anh phai co net.
$anhLoi = @('BC_KHOI', 'VAN_KHACH' | Where-Object { -not (Test-Path "$T\anh_block\$_.png") -or (DocAnh "$T\anh_block\$_.png").mau -le 1 })
if ($anhLoi.Count -eq 0) { 'DAT   anh xem truoc block: BC_KHOI, VAN_KHACH co anh co net' } else { "LOI   anh xem truoc block thieu hoac trang: $($anhLoi -join ', ')"; $loi++ }
# Review 15/11 (R3b viec 5): accoreconsole phai chay DLL vua build, khong phai ban bundle tu nap (Initialize in duong dan DLL)
$nap = @([regex]::Matches($out, 'plugin PCCC \(([^)]+)\)') | ForEach-Object { $_.Groups[1].Value })
Kiem ($nap.Count -ge 1 -and @($nap | Where-Object { $_ -ine "$T\TKPCCC.Cad.dll" }).Count -eq 0) "DLL dang chay la ban vua build ($($nap -join ', ')); khac thi accoreconsole dang nap bundle tu nap: chay 07_CAD\cai_dat.bat /go roi thu lai"
# Mau anh = mau layer PCCC_<he> ma block duoc chen vao (net layer 0 ByLayer), khong phai mau layer 0 cua thu vien (trang); mien to (Solid) phai to dac.
function DemMau($f, $r0, $g0, $b0) {
  $bmp = New-Object Drawing.Bitmap $f; $n = 0; $trang = 0
  for ($y = 0; $y -lt $bmp.Height; $y++) { for ($x = 0; $x -lt $bmp.Width; $x++) {
    $c = $bmp.GetPixel($x, $y); if ($c.A -lt 128) { continue }
    if ([Math]::Abs($c.R - $r0) + [Math]::Abs($c.G - $g0) + [Math]::Abs($c.B - $b0) -lt 120) { $n++ }
    if ($c.R -gt 200 -and $c.G -gt 200 -and $c.B -gt 200) { $trang++ } } }
  $bmp.Dispose(); @{ n = $n; trang = $trang; rong = 0 + (New-Object Drawing.Bitmap $f).Width }
}
$mDo = if (Test-Path "$T\anh_block\BC_KHOI.png") { DemMau "$T\anh_block\BC_KHOI.png" 255 0 0 } else { @{ n = 0; trang = 0; rong = 0 } }
$mXanh = if (Test-Path "$T\anh_block\VAN_KHACH.png") { DemMau "$T\anh_block\VAN_KHACH.png" 0 0 255 } else { @{ n = 0; trang = 0 } }
$mTo = if (Test-Path "$T\anh_block\BC_DTCD.png") { DemMau "$T\anh_block\BC_DTCD.png" 255 0 0 } else { @{ n = 0 } }
Kiem ($mDo.n -gt 50 -and $mDo.trang -lt $mDo.n -and $mDo.rong -ge 128) "anh BC_KHOI do (layer PCCC_BC), 128 px: do=$($mDo.n) trang=$($mDo.trang) rong=$($mDo.rong)"
Kiem ($mXanh.n -gt 50 -and $mXanh.trang -lt $mXanh.n) "anh VAN_KHACH (he SPR, block nguoi dung tren layer 0) xanh: xanh=$($mXanh.n) trang=$($mXanh.trang)"
Kiem ($mTo.n -gt 1500) "anh BC_DTCD to dac mien Solid: diem do=$($mTo.n)"

# --- PCCC_SPEC: chay goi spec mau (07_CAD\01_TRI_THUC_VE\vi_du\thu.json) trong ban ve moi, kiem ket qua JSON ---
# Goi mau co 1 thao tac sai co y (khong_co) de kiem duong bao loi: ok = false, loi dung vi tri, cac thao tac khac van chay.
Copy-Item "$GOC\07_CAD\01_TRI_THUC_VE\vi_du\thu.json" "$T\spec.json"
Copy-Item "$GOC\07_CAD\01_TRI_THUC_VE\vi_du\rai.json" "$T\rai.json"
'{"ban_ve":"khac.dwg","ops":[{"op":"tron","l":"KHOA","c":[0,0],"r":100}]}' | Set-Content -Encoding ascii "$T\khoa_sai.json"
'{"ban_ve":"SPEC.DWG","ops":[{"op":"tron","l":"KHOA","c":[0,0],"r":100}]}' | Set-Content -Encoding ascii "$T\khoa_dung.json"
# "anh" dung truoc "tron" trong goi nhung phai chay sau khi ve xong; rong 700 thi lay kho 800 px. Anh ghi vao hang doi tam, khong ra %LOCALAPPDATA%.
# Vung chup nam xa moi hinh khac (x = 900000) nen anh chi co net neu "tron" da commit truoc khi in.
'{"ops":[{"op":"anh","hop":[900000,0,908000,6000],"rong":700},{"op":"tron","l":"ANH","c":[904000,3000],"r":2000}]}' | Set-Content -Encoding ascii "$T\anh.json"
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"
# pdf: pdf_ti_le.py tinh ti le cua PDF mau (07_CAD\04_KIEM_THU\tao_pdf_mau.py ve 1:200) tu chuoi kich thuoc; thao tac "pdf" nhap voi ti le do,
# "doc" doc lai chu da nhap de do khoang cach truc 1-7. Can python co PyMuPDF.
$pdfMau = "$GOC\07_CAD\04_KIEM_THU\mau_kt.pdf"
$tlTrang = if ($coPy) { (& python -I "$GOC\07_CAD\.claude\skills\tkpccc-ve-cad\scripts\pdf_ti_le.py" $pdfMau 1 | ConvertFrom-Json)[0] }
@{ ops = @(@{ op = 'pdf'; file = $pdfMau; trang = 1; tl = $tlTrang.tl; p = @(200000, 0) }, @{ op = 'doc'; gi = 'chu'; l = 'PDF_Text' }) } |
  ConvertTo-Json -Depth 5 -Compress | Set-Content -Encoding utf8 "$T\pdf.json"  # utf8: $pdfMau co the co dau (ascii ghi '?'); plugin doc UTF8, bo BOM
# Ban ky_hieu.json da doi ten layer truc: chung to plugin doc mac dinh tu file du lieu (07_CAD\03_DU_LIEU_VE\ky_hieu), khong dung so cung trong ma.
(Get-Content -Raw -Encoding UTF8 "$GOC\07_CAD\03_DU_LIEU_VE\ky_hieu\ky_hieu.json") -replace '"layer_truc":\s*"TRUC"', '"layer_truc": "TRUC_T"' |
  Set-Content -Encoding UTF8 "$T\ky_hieu.json"
# pdf sai so trang (review 2026-11-11: trang 99 cua PDF 1 trang lam -PDFIMPORT hoi lai mai, nuot cac lenh sau) + loi xep theo i:
# tron sai o i = 0, hai pdf sai o i = 1, 2 (pdf chay truoc moi thao tac khac nen truoc khi xep, loi cua tron dung cuoi).
@{ ops = @(@{ op = 'tron'; l = 'X'; c = @(0, 0); r = 0 }, @{ op = 'pdf'; file = $pdfMau; trang = 99; tl = 200 }, @{ op = 'pdf'; file = $pdfMau; trang = 0; tl = 200 }) } |
  ConvertTo-Json -Depth 5 -Compress | Set-Content -Encoding utf8 "$T\pdf_sai.json"
# Nhap lan hai: AutoCAD dat nen moi o layer PDF2_*; xoa dung ten layer tra ve o pdf[].l, o goi RIENG, thi nen lan dau con nguyen.
@{ ops = @(@{ op = 'pdf'; file = $pdfMau; trang = 1; tl = $tlTrang.tl; p = @(200000, 100000) }) } | ConvertTo-Json -Depth 5 -Compress | Set-Content -Encoding utf8 "$T\pdf2.json"
'{"ops":[{"op":"xoa","l":"PDF2_Geometry"},{"op":"xoa","l":"PDF2_Text"},{"op":"xoa","l":"PDF2_Solid Fills"},{"op":"doc","gi":"layer","l":"PDF*"}]}' | Set-Content -Encoding ascii "$T\xoa2.json"
# rai: vung sau loi (9000 x 6000, buoc 4000 x 3000 cho 15 m2 > dt 12) thi khong chen thiet bi cua vung truoc (8000 x 6000, dat).
'{"goc":[300000,0],"ops":[{"op":"net","l":"VUNG_P","p":[[0,0],[8000,0],[8000,6000],[0,6000]],"kin":true},{"op":"net","l":"VUNG_P","p":[[10000,0],[19000,0],[19000,6000],[10000,6000]],"kin":true},{"op":"rai","ma":"SPR_DAU_DOWN","l":"VUNG_P","buoc":[4000,3000],"dt":12}]}' |
  Set-Content -Encoding ascii "$T\rai_loi.json"
# tuyen xuong_ca: (0, 1) hai cot deu ngoai doan ong chinh, ve "truc" hai chieu: cung chon cot gan doan (x 5000) va noi them doan doc truc 2000 -> 12 m;
# (5) "qua" theo tung vung: moi diem dung cho vung chua no (vung 1 ong gop x 7000, vung 2 x 11000) -> 31 m.
'{"goc":[400000,0],"ops":[{"op":"tuyen","ma":"ONG_DN25","kieu":"xuong_ca","p":[[5000,2000],[8000,2000],[5000,4000],[8000,4000]],"truc":[[0,0],[3000,0]]},{"op":"tuyen","ma":"ONG_DN25","kieu":"xuong_ca","p":[[5000,2000],[8000,2000],[5000,4000],[8000,4000]],"truc":[[3000,0],[0,0]]},{"op":"net","l":"VUNG_Q","p":[[0,10000],[8000,10000],[8000,16000],[0,16000]],"kin":true},{"op":"net","l":"VUNG_Q","p":[[10000,10000],[18000,10000],[18000,16000],[10000,16000]],"kin":true},{"op":"rai","ma":"SPR_DAU_DOWN","l":"VUNG_Q","buoc":[4000,3000]},{"op":"tuyen","ma":"ONG_DN25","kieu":"xuong_ca","truc":[[-1000,9000],[20000,9000]],"qua":[[7000,13000],[11000,13000]]}]}' |
  Set-Content -Encoding ascii "$T\tuyen_thu.json"
# nhan: cho chu DN25 cua ong gop da co san chu DN25 thi khong ghi chong (3 doan, 2 chu nhanh) -> ve 1 + 3 + 2 = 6.
'{"goc":[500000,0],"ops":[{"op":"chu","l":"PCCC_NHAN","p":[-225,22500],"t":"DN25","cao":250,"can":"giua"},{"op":"tuyen","ma":"ONG_DN25","kieu":"xuong_ca","p":[[0,22000],[3000,22000],[0,25000],[3000,25000]],"truc":[[-1000,20000],[5000,20000]],"nhan":true}]}' |
  Set-Content -Encoding ascii "$T\nhan.json"
# Buoc 5 c, d, e (so tinh tay):
# (d) rai s 4000 + le [650, 1100], phong 6300 x 4500: x n 2, buoc min(4000, 6300 - 1300) = 4000, cach tuong 1150; y buoc 4500 - 2200 = 2300, cach 1100; m2 9,2 <= dt 12.
# (d) theo_hang, phong chu L (WC 1100 x 2000 goc tren trai): hang duoi rong 6300 -> x 1150 / 5150; hang tren rong 5200 -> buoc 3900, x 1750 / 5650.
#     noi_tiep qua 4 diem: 3900 + can(500^2 + 2300^2) + 4000 = 10,25 m (luoi chung cot thi 10,3 m).
# (c) tuyen cot: 3 cot x 0 / 3000 / 6000; ong chinh y 20000 tu x 1000 xuyen qua cot 3000 (diem y 18000 phia duoi):
#     4000 + 1000 (noi doc truc) + 6000 + 2500 = 13,5 m, 4 doan.
# (e) rai tim [0..1500..11500..(11500, 9000)], s 4000: diem bat buoc 1500, 11500; giua 10000 / 3 buoc; tuong dau 1500 (khong them);
#     doan cuoi 9000: them 2 diem, buoc 9000 / 2,5 = 3600, cach tuong 1800 -> 6 diem; nhanh xuong y -1000: 4 x 1000 + 4600 + 8200 = 16,8 m.
#     Cung tim + le 600: buoc cuoi min(4000, 8400 / 2) = 4000, cach tuong 1000. Tim kin 8000 x 6000: 4 goc + 4 giua canh = 8.
'{"goc":[600000,0],"ops":[{"op":"rai","ma":"SPR_DAU_DOWN","hop":[0,0,6300,4500],"s":4000,"dt":12,"le":[650,1100]},{"op":"rai","ma":"SPR_DAU_DOWN","vung":[[0,10000],[6300,10000],[6300,14500],[1100,14500],[1100,12500],[0,12500]],"s":4000,"dt":12,"le":[650,1100],"theo_hang":true},{"op":"tuyen","ma":"ONG_DN25","kieu":"noi_tiep"},{"op":"tuyen","ma":"ONG_DN25","kieu":"cot","p":[[0,21000],[0,24000],[3000,21000],[3000,24000],[3000,18000],[6000,22500]],"truc":[[1000,20000],[8000,20000]]},{"op":"rai","ma":"SPR_DAU_DOWN","tim":[[0,30000],[1500,30000],[11500,30000],[11500,39000]],"s":4000},{"op":"tuyen","ma":"ONG_DN25","kieu":"nhanh","truc":[[-1000,29000],[20000,29000]]},{"op":"rai","ma":"SPR_DAU_DOWN","tim":[[0,50000],[1500,50000],[11500,50000],[11500,59000]],"s":4000,"le":600},{"op":"rai","ma":"SPR_DAU_DOWN","tim":[[0,70000],[8000,70000],[8000,76000],[0,76000],[0,70000]],"s":4000}]}' |
  Set-Content -Encoding ascii "$T\rai_moi.json"
# Nguoi dung 21/11: dau phun dung ke cach dim bao chay. rai kt:true theo trang Cai dat (mac dinh chuoi, khong cheo) nhu PCCC_RAI; kt:"cheo" them 4 dim cheo goc.
'{"goc":[9700000,0],"ops":[{"op":"rai","ma":"SPR_DAU_DOWN","hop":[0,0,6500,4500],"buoc":[4000,3000],"kt":true}]}' | Set-Content -Encoding ascii "$T\rai_kt.json"
'{"goc":[9800000,0],"ops":[{"op":"rai","ma":"SPR_DAU_DOWN","hop":[0,0,6500,4500],"buoc":[4000,3000],"kt":"cheo"}]}' | Set-Content -Encoding ascii "$T\rai_kt_cheo.json"
# Review 2026-11-12 (dau vao dung nhu review):
# CHAN: PDF bo doc underlay khong mo duoc (chi khoa sua, co mat khau mo, file hong) thi khong goi -PDFIMPORT (truoc day treo, nuot ca goi sau va QSAVE).
if ($coPy) { & python -I "$GOC\07_CAD\04_KIEM_THU\tao_pdf_mau.py" $T
if ($LASTEXITCODE) { throw 'tao_pdf_mau.py khong tao duoc PDF bao mat' } }
@{ ops = @(@{ op = 'pdf'; file = "$T\khoa_sua.pdf"; trang = 1; tl = 200 }, @{ op = 'pdf'; file = "$T\mat_khau.pdf"; trang = 1; tl = 200 },
  @{ op = 'pdf'; file = "$T\hong.pdf"; trang = 1; tl = 200 }, @{ op = 'tron'; l = 'X'; c = @(0, -900000); r = 100 }) } |
  ConvertTo-Json -Depth 5 -Compress | Set-Content -Encoding ascii "$T\pdf_mk.json"
if (-not $coPy) { foreach ($f in 'pdf', 'pdf2', 'pdf_mk') { '{"ops":[{"op":"dem"}]}' | Set-Content -Encoding ascii "$T\$f.json" } }  # khong co ti le / PDF mau: goi vo hai, kb2.scr giu nguyen thu tu
# (1) cot: 2 cot cung phia ngoai doan -> 1 doan noi tu chan xa nhat: 3 x 1 + 3 = 6 m, 4 doan (truoc 7 m, 5 doan).
# (2) truc co dinh thang hang: xuong_ca qua x 3500 chan nam tren doan ke tiep -> khong noi them: 3 + 1,5 + 1,5 = 6 m (truoc 6,5);
#     cot -> 2 doan 3 m (truoc 3 doan 5 m).
# (5) pha hoa: 2 cot doi xung x 1000 / 5000, khong qua, truc ve hai chieu -> ca hai lan ong gop o cot trai (X nho).
'{"goc":[700000,0],"ops":[{"op":"tuyen","ma":"ONG_DN25","kieu":"cot","p":[[-1000,1000],[-3000,1000],[2000,1000]],"truc":[[0,0],[5000,0]]},{"op":"tuyen","ma":"ONG_DN25","kieu":"cot","p":[[-1000,1000],[-3000,1000],[2000,1000]],"truc":[[5000,0],[0,0]]},{"op":"tuyen","ma":"ONG_DN25","kieu":"xuong_ca","p":[[2000,1000],[3500,1000],[2000,3000],[3500,3000]],"truc":[[0,0],[3000,0],[6000,0]],"qua":[3500,2000]},{"op":"tuyen","ma":"ONG_DN25","kieu":"cot","p":[[1000,30000],[1000,31000],[5000,30000]],"truc":[[0,29000],[3000,29000],[6000,29000]]}]}' |
  Set-Content -Encoding ascii "$T\rv_tuyen.json"
'{"goc":[800000,0],"ops":[{"op":"tuyen","ma":"ONG_DN25","kieu":"xuong_ca","p":[[1000,2000],[5000,2000],[1000,4000],[5000,4000]],"truc":[[-1000,0],[7000,0]]},{"op":"tuyen","ma":"ONG_DN25","kieu":"xuong_ca","p":[[1000,12000],[5000,12000],[1000,14000],[5000,14000]],"truc":[[7000,10000],[-1000,10000]]}]}' |
  Set-Content -Encoding ascii "$T\hoa.json"
'{"goc":[800000,0],"ops":[{"op":"doc","gi":"layer","l":"PCCC_ONG_DN25","hop":[900,-100,1100,4100]},{"op":"doc","gi":"layer","l":"PCCC_ONG_DN25","hop":[900,9900,1100,14100]}]}' |
  Set-Content -Encoding ascii "$T\hoa_doc.json"
# (3) theo_hang theo s, phong chu nhat 10000 x 6000: phai ra nhu luoi chung (6, khong phai 8).
# (4) theo_hang theo buoc: hang tren 9900 rong, 2 thiet bi cach tuong 2950 -> o 5,9 x 3 = 17,7 m2 > dt 12 phai bao loi; khong dt thi m2 17,7.
'{"goc":[900000,0],"ops":[{"op":"rai","ma":"SPR_DAU_DOWN","hop":[0,0,10000,6000],"s":4000,"dt":12,"theo_hang":true},{"op":"rai","ma":"SPR_DAU_DOWN","hop":[0,0,10000,6000],"s":4000,"theo_hang":true},{"op":"rai","ma":"SPR_DAU_DOWN","hop":[0,0,10000,6000],"s":4000,"dt":12},{"op":"rai","ma":"SPR_DAU_DOWN","vung":[[0,10000],[10000,10000],[10000,16000],[100,16000],[100,13000],[0,13000]],"buoc":[4000,3000],"dt":12,"theo_hang":true},{"op":"rai","ma":"SPR_DAU_DOWN","vung":[[0,10000],[10000,10000],[10000,16000],[100,16000],[100,13000],[0,13000]],"buoc":[4000,3000],"theo_hang":true}]}' |
  Set-Content -Encoding ascii "$T\rv_hang.json"
# Review 2026-11-12b: (1) theo_hang + dt phong chu L 10 x 6 m khoet WC 3 x 3 m: 5 dau nhu khi khong dt (truoc 6).
# (2) cot + truc bac chu Z: chan x 9000 va 10000 cung noi ve dinh (8000,-3000) ngoai duong truc -> moi chan mot doan: 6 doan 12,77 m (truoc 5 doan 9,61 m);
#     truc chu L thuong van 5 doan 11 m.
# Review 2026-11-12c: (3) cot + truc bac 0,5 mm (ve tay lech): coi la tren truc, gop doan noi -> 5 doan 8 m (truoc 6 doan 9 m, ve chong).
#     (4) theo_hang hang rong bang vung (dong "w >= W" trong LuoiVung): phong 6 x 6 m, le 650, dt 12 ra dung luoi chung, x 1500 / 4500, m2 9 (bo dong do: x 1000 / 5000, m2 12).
'{"goc":[1000000,0],"ops":[{"op":"rai","ma":"SPR_DAU_DOWN","vung":[[0,0],[10000,0],[10000,6000],[3000,6000],[3000,3000],[0,3000]],"s":4000,"dt":12,"theo_hang":true},{"op":"tuyen","ma":"ONG_DN25","kieu":"cot","p":[[1000,11000],[3000,11000],[9000,11000],[10000,11000],[1000,12000],[3000,12000]],"truc":[[0,10000],[5000,10000],[5000,7000],[8000,7000]]},{"op":"tuyen","ma":"ONG_DN25","kieu":"cot","p":[[1000,21000],[3000,21000],[9000,21000],[10000,21000],[1000,22000],[3000,22000]],"truc":[[0,20000],[5000,20000],[5000,17000]]},{"op":"tuyen","ma":"ONG_DN25","kieu":"cot","p":[[1000,31000],[3000,31000],[9000,31000],[10000,31000],[1000,32000],[3000,32000]],"truc":[[0,30000],[5000,30000],[5000,29999.5],[8000,29999.5]]},{"op":"rai","ma":"SPR_DAU_DOWN","hop":[0,40000,6000,46000],"s":4000,"dt":12,"le":650,"theo_hang":true}]}' |
  Set-Content -Encoding ascii "$T\rv2.json"
# so_do spr (07_CAD\01_TRI_THUC_VE\vi_du\so_do.json): ban day du o ca_so_do_cc.ps1, o day chi kiem vi du chay duoc va so do khong vao khoi luong.
# Chay SAU van.json (mat bang 2 OS&Y + 1 XK): dem OS&Y, XK sau so_do khong doi, khong co FS. Goi thu hai: truc ONG_DN25 khong co van OS&Y -> bao loi, khong ve gi; doc chu cao do.
Copy-Item "$GOC\07_CAD\01_TRI_THUC_VE\vi_du\so_do.json" "$T\so_do.json"
'{"goc":[1200000,0],"ops":[{"op":"so_do","truc":["ONG_DN25"],"tang":[{"ten":"T1","cot":0,"dem":{"SPR_DAU_DOWN":4}}]},{"op":"doc","gi":"chu","l":"PCCC_TT_SD_NHAN"}]}' |
  Set-Content -Encoding ascii "$T\so_do_loi.json"
# so_do he bc (vi du so_do_bc.json = trang 11 ho so that: 12 zone + du phong, bang tinh nguon): them doc layer day + doc chu vung bang tinh.
# goi loi: zone 26 dau bao > toi_da 25, va thieu toi_da -> 2 loi, khong ve.
[IO.File]::WriteAllText("$T\so_do_bc.json", ([IO.File]::ReadAllText("$GOC\07_CAD\01_TRI_THUC_VE\vi_du\so_do_bc.json") -replace '\{"op":"dem"\}\]\}\s*$',
  '{"op":"dem"},{"op":"doc","gi":"layer","l":"PCCC_SODO_DAY*"},{"op":"doc","gi":"chu","l":"PCCC_SODO_BC","hop":[-16600,8300,-700,15800]},{"op":"doc","gi":"chu","l":"PCCC_SODO_BC"},{"op":"doc","gi":"chu","l":"PCCC_SODO_BC","hop":[-17500,15800,-8700,24500]}]}'))
# Review 13/11 NEN SUA 2, 3: moi op so_do vi du doi 1 gia tri (hs -1.25, hs 0, tq -24, sl -59, zone_tu 5 < 12 zone) -> 5 loi, khong ve.
$opBc = ([IO.File]::ReadAllText("$GOC\07_CAD\01_TRI_THUC_VE\vi_du\so_do_bc.json")); $opBc = $opBc.Substring($opBc.IndexOf('{"op":"so_do"')); $opBc = $opBc.Substring(0, $opBc.LastIndexOf(','))
[IO.File]::WriteAllText("$T\so_do_bc_ng.json", '{"goc":[1800000,0],"ops":[' + ((@(@('"hs":1.25', '"hs":-1.25'), @('"hs":1.25', '"hs":0'), @('"tq":24,', '"tq":-24,'),
  @('"sl":59', '"sl":-59'), @('"zone_tu":15', '"zone_tu":5')) | ForEach-Object { $opBc.Replace($_[0], $_[1]) }) -join ',') + ']}')
# ta 1 h: C20 doi, IC khong doi (30 min cua cong thuc C.2 co dinh, khoa rieng ta_nap).
[IO.File]::WriteAllText("$T\so_do_bc_ta.json", '{"goc":[1900000,0],"ops":[' + $opBc.Replace('"ta":0.5', '"ta":1') + ']}')
'{"goc":[1400000,0],"ops":[{"op":"so_do","he":"bc","toi_da":25,"tang":[{"cot":0,"zone":[{"dem":{"BC_KHOI":20,"BC_NHIET":6,"BC_NUTAN":1}}]}]},{"op":"so_do","he":"bc","tang":[{"cot":0,"dem":{"BC_KHOI":2}}]}]}' |
  Set-Content -Encoding ascii "$T\so_do_bc_loi.json"
# Review 12/11d NEN SUA 2: spr nhan dem chep tu ket qua dem (ca BC, ong, day) chi ghi ma SPR; ma la, so <= 0 bao loi.
$demDu = '"dem":{"BC_KHOI":10,"BC_NHIET":4,"DAY_BC":28.91,"ONG_DN25":183.32,"ONG_DN50":20,"SPR_DAU_DOWN":64,"SPR_VAN_OSY_DN100":2,"SPR_VAN_XK":1}'
('{"goc":[1500000,0],"ops":[{"op":"so_do","p":[0,0],"h":3000,"tang":[{"ten":"L1","cot":0,' + $demDu + '},{"ten":"L2","cot":4200,' + $demDu + '}]},' +
  '{"op":"so_do","p":[0,20000],"tang":[{"cot":0,"dem":{"SPR_DAU_DWN":4}}]},{"op":"so_do","p":[0,40000],"tang":[{"cot":0,"dem":{"SPR_DAU_DOWN":-3}}]},' +
  '{"op":"doc","gi":"chu","l":"PCCC_TT_SD_GHI_CHU"}]}') | Set-Content -Encoding ascii "$T\so_do_loc.json"
# NEN SUA 3: bc dem co DAY_BC khong bao loi. Bo cuc ho so that (12/11): zone truc tiep, khong vach tang/cao do, so luong DUOI ky hieu,
# dien tich bao ve cuoi hang, dong du phong, mui ten lien dong duoi tu.
# Nhan cuoi zone 3 dong (13/11): khu vuc (ten tang + kv) / DIEN TICH BAO VE: xx m2 / ZONE n; thieu dt bo dong dien tich; kv da co ten tang khong ghep lai.
('{"goc":[1700000,0],"ops":[{"op":"so_do","he":"bc","toi_da":25,"tang":[{"ten":"T1","cot":0,"zone":[{"kv":"KARAOKE","dt":88.11,"dem":{"BC_KHOI":10,"BC_NHIET":4,"DAY_BC":28.91,"BC_NUTAN":1}},' +
  '{"kv":"T1 KHO","dem":{"BC_KHOI":2}}]}]},' +
  '{"op":"so_do","he":"bc","toi_da":25,"p":[0,40000],"du_phong":"ZONE 4 DU PHONG","lien_dong":["LD THU"],"zone":[{"dt":120,"dem":{"BC_KHOI":21}},' +
  '{"kv":"KHU B","dem":{"BC_KHOI":22,"BC_NUTAN":1}},{"dem":{"SPR_VAN_OSY_DN100":2,"SPR_CTDC":2}}]},' +
  '{"op":"doc","gi":"chu","hop":[8500,4500,12000,9500]},{"op":"doc","gi":"chu","hop":[5500,45500,14000,50500]},' +
  '{"op":"doc","gi":"chu","hop":[-3000,45500,5200,50500]},{"op":"doc","gi":"chu","hop":[3500,43500,9000,44800]}]}') | Set-Content -Encoding ascii "$T\so_do_bc2.json"
# NEN SUA 1: ban ve don vi m (INSUNITS 6): co chu mac dinh nhan k, hop cua so do vai chuc m (truoc: 7 724 x 1 227 m).
'{"goc":[1600,0],"ops":[{"op":"so_do","he":"spr","p":[0,0],"tang":[{"ten":"T1","cot":0,"dem":{"SPR_DAU_DOWN":64}},{"ten":"T2","cot":4200,"dem":{"SPR_DAU_DOWN":64}}]}]}' |
  Set-Content -Encoding ascii "$T\so_do_m.json"
# Viec 1 (nguoi dung test 13/11, anh 1_rai_6771.png): da giac loi lom canh xien, s 10500, cach tuong toi da 5250; truoc day co dau bao cach canh xien
# duoi 6771 theo phuong dung. (1) moi diem cua vung phai co dau bao lech <= 5250 theo X va theo Y (kiem doc lap o duoi, toa do lay bang LISP);
# (2) BC_KHOI khong s: tri so TCVN 7568-14 tu 03_DU_LIEU/khoang_cach_rai.json, phong 30600 x 20400 ra 3 x 2, buoc 10200, cach tuong 5100, cheo goc 7212,5;
# (3) tran 16 m vuot h_max 15 cua dau bao khoi diem thi bao loi.
$XIEN = @(@(1100, 36000), @(13900, 40300), @(52500, 25100), @(16000, 0), @(0, 20600))
('{"goc":[2500000,0],"ops":[{"op":"rai","ma":"BC_KHOI","vung":' + (ConvertTo-Json -Compress $XIEN) + ',"s":10500,"kt":true},' +
  '{"op":"rai","ma":"BC_KHOI","hop":[0,60000,30600,80400],"kt":true},{"op":"rai","ma":"BC_KHOI","hop":[0,90000,10000,100000],"h":16}]}') |
  Set-Content -Encoding ascii "$T\rai_xien.json"
# Nguoi dung 19/11 (2 anh): dau bao lech ra ngoai / nam tren net vung. (1) dai hep canh phai xien, hep dan len tren (anh V5 XUONG): cot luoi theo
# hop bao nam sat canh xien (truoc sua: (1250, 19150) cach canh 1 mm); (2) hanh lang chu L nhanh doc rong 1500 (anh V3e HL): dau bao them de phu kin nam
# tren net trai; (3) nhu (2) co theo_hang. Moi dau bao phai trong vung, cach moi canh >= 500 (tuong_min BC_KHOI) va van phu kin (lech <= 5100 theo X, Y).
$HEP = @(@(@(0, 0), @(2500, 0), @(1000, 23000), @(0, 23000)),
  @(@(0, 30000), @(9000, 30000), @(9000, 34000), @(1500, 34000), @(1500, 42000), @(0, 42000)),
  @(@(0, 50000), @(9000, 50000), @(9000, 54000), @(1500, 54000), @(1500, 62000), @(0, 62000)))
('{"goc":[6000000,0],"ops":[{"op":"rai","ma":"BC_KHOI","vung":' + (ConvertTo-Json -Compress $HEP[0]) + '},' +
  '{"op":"rai","ma":"BC_KHOI","vung":' + (ConvertTo-Json -Compress $HEP[1]) + '},' +
  '{"op":"rai","ma":"BC_KHOI","vung":' + (ConvertTo-Json -Compress $HEP[2]) + ',"theo_hang":true},' +
  '{"op":"doc","gi":"dt","hop":[-3000,-3000,5000,26000]},{"op":"doc","gi":"dt","hop":[-3000,27000,12000,45000]},{"op":"doc","gi":"dt","hop":[-3000,47000,12000,65000]}]}') |
  Set-Content -Encoding ascii "$T\rai_hep.json"
'{"ops":[{"op":"doc","gi":"layer","l":"0"},{"op":"dem"}]}' | Set-Content -Encoding ascii "$T\dem_lon.json"
('{"goc":[9500000,200000],"ops":[{"op":"rai","ma":"SPR_DAU_DOWN","vung":' + (ConvertTo-Json -Compress @($XIEN | ForEach-Object { , @(($_[0] * 3), ($_[1] * 3)) })) + ',"s":3000}]}') |
  Set-Content -Encoding ascii "$T\rai_lon.json"
# Review 15/11: INSUNITS 1 (inch): buoc 10,2 m = 401,57 in (truoc coi la mm: 1 dau bao); INSUNITS 0 (Unitless) ban ve lon: doan mm, bao don_vi
'{"goc":[5000000,0],"ops":[{"op":"rai","ma":"BC_KHOI","hop":[0,0,1204.72,803.14]}]}' | Set-Content -Encoding ascii "$T\rai_inch.json"
'{"goc":[5100000,0],"ops":[{"op":"rai","ma":"BC_KHOI","hop":[0,0,30600,20400]}]}' | Set-Content -Encoding ascii "$T\rai_unitless.json"
# vung_tu_dong (viec 2 test 13/11): mat bang 2 phong tuong 2 net 200 (layer trung tinh KT_A), cua 1000 co ma tuong giua 2 phong, cot goc phong 2 la polyline,
# cot goc phong 1 CHI CO HATCH (ve bang -HATCH trong kb2), cot giua phong 1 (dao), chu + kich thuoc trong phong; truc TRUC_T (luoi_truc) va mot truc CENTER
# tren layer trung tinh NEN_A cat ngang ca hai phong (chi nhan ra truc nho kieu net). Phong 1 = 5,8 x 4,8 - goc 0,2 x 0,2 = 27,8 m2; phong 2 cung 27,8 m2.
# ho 500 < cua 1000: hai phong + o cua thong nhau = 55,8 m2 (layer VUNG_THU, xoa ngay). Diem ngoai cong trinh: bao loi. PCCC_RAI bam diem phong 2 o kb2.
'{"goc":[2600000,0],"ops":[{"op":"luoi_truc","x":[3000,6000],"y":[2500]},{"op":"net","l":"NEN_A","p":[[-1000,4000],[13000,4000]]},' +
 '{"op":"net","l":"KT_A","p":[[-100,-100],[12100,-100],[12100,5100],[-100,5100]],"kin":true},{"op":"net","l":"KT_A","p":[[5900,2000],[5900,100],[100,100],[100,4700]]},' +
 '{"op":"net","l":"KT_A","p":[[300,4900],[5900,4900],[5900,3000]]},{"op":"net","l":"KT_A","p":[[5900,2000],[6100,2000]]},{"op":"net","l":"KT_A","p":[[5900,3000],[6100,3000]]},' +
 '{"op":"net","l":"KT_A","p":[[6100,3000],[6100,4900],[11700,4900],[11700,4700],[11900,4700],[11900,100],[6100,100],[6100,2000]]},' +
 '{"op":"net","l":"KT_A","p":[[11700,4700],[12300,4700],[12300,5300],[11700,5300]],"kin":true},{"op":"net","l":"KT_A","p":[[3200,1500],[3600,1500],[3600,1900],[3200,1900]],"kin":true},' +
 '{"op":"chu","l":"KT_A","p":[1500,3000],"t":"PHONG 1","cao":300},{"op":"kt","l":"KT_A","p1":[6500,1000],"p2":[11000,1000],"cach":300}]}' | Set-Content -Encoding ascii "$T\vung_ve.json"
# PCCC_RAI quet chon (14/11): ban sao mat bang 2 phong o goc 2700000 (chua co PCCC_VUNG), khung chon C quanh no roi bam diem phong 2.
(Get-Content "$T\vung_ve.json") -replace '2600000', '2700000' | Set-Content -Encoding ascii "$T\vung_ve2.json"
# Nguoi dung 14/11 (anh 2_ca_ban_ve_mot_block): ca to la MOT block, vung ke bang net xanh la, do. Block KHOI_MB o goc 2900000: khung giay trang,
# vung A, B xanh (VUNG_XANH mau 3, chung canh x 25000), vung C do (VUNG_DO mau 1), o khung ten do tren layer KHAC (KHUNG_TEN mau 1). Bam mau xanh + do => dung 3 vung.
('{"goc":[2900000,0],"ops":[{"op":"net","l":"KT_A","p":[[0,0],[60000,0],[60000,40000],[0,40000]],"kin":true},' +
 '{"op":"net","l":"VUNG_XANH","mau":3,"p":[[5000,5000],[25000,5000],[25000,20000],[5000,20000]],"kin":true},' +
 '{"op":"net","l":"VUNG_XANH","mau":3,"p":[[25000,5000],[45000,5000],[45000,20000],[25000,20000]],"kin":true},' +
 '{"op":"net","l":"VUNG_DO","mau":1,"p":[[5000,25000],[20000,25000],[20000,35000],[5000,35000]],"kin":true},' +
 '{"op":"net","l":"KHUNG_TEN","mau":1,"p":[[50000,0],[60000,0],[60000,10000],[50000,10000]],"kin":true},{"op":"net","l":"KHUNG_TEN","mau":1,"p":[[50000,5000],[60000,5000]]}]}') |
  Set-Content -Encoding ascii "$T\vung_mau.json"
# Enter = moi phong, tu nhan tu tuong: khung giay chua 2 phong (10 x 8 m) bi bo, chi rai 2 phong.
('{"goc":[3100000,0],"ops":[{"op":"net","l":"KT_A","p":[[0,0],[60000,0],[60000,40000],[0,40000]],"kin":true},' +
 '{"op":"net","l":"KT_A","p":[[5000,5000],[15000,5000],[15000,13000],[5000,13000]],"kin":true},' +
 '{"op":"net","l":"KT_A","p":[[20000,5000],[30000,5000],[30000,13000],[20000,13000]],"kin":true}]}') | Set-Content -Encoding ascii "$T\vung_khung.json"
# Nguoi dung 27/11 ("may chu MCP phai chay duoc plugin"): spec rai_phong = PCCC_RAI Enter moi phong khong hoi. Ban sao vung_khung o goc 4700000:
# chi_vung dung 2 vung, chua rai; lan 2 rai theo vung da co (khong ve vung moi), 2 phong.
(Get-Content "$T\vung_khung.json") -replace '3100000', '4700000' | Set-Content -Encoding ascii "$T\phong_ve.json"
('{"goc":[4700000,0],"ops":[{"op":"rai_phong","ma":"BC_KHOI","hop":[-1000,-1000,61000,41000],"chi_vung":true},' +
 '{"op":"rai_phong","ma":"BC_KHOI","hop":[-1000,-1000,61000,41000],"h":3.5},{"op":"rai_phong","ma":"BC_KHOI"}]}') | Set-Content -Encoding ascii "$T\rai_phong.json"
'{"goc":[2600000,0],"ops":[{"op":"vung_tu_dong","cach":"cu","p":[[1500,1200]],"ho":500,"l":"VUNG_THU"},{"op":"xoa","l":"VUNG_THU"},' +
 '{"op":"vung_tu_dong","cach":"cu","p":[[1500,1200],[10500,3500]]},{"op":"rai","ma":"SPR_DAU_DOWN","l":"PCCC_VUNG","hop":[-500,-500,12500,5500],"s":4000},' +
 '{"op":"vung_tu_dong","p":[[30000,30000]]}]}' | Set-Content -Encoding ascii "$T\vung_do.json"
# Ma van sprinkler moi trong vat_tu.json (Buoc 5): dat 2 OS&Y + 1 XK, dem theo MA_VT ("mat bang" cho phep kiem chong dem trung cua so_do).
'{"goc":[1100000,0],"ops":[{"op":"dat","ma":"SPR_VAN_OSY_DN100","p":[[0,0],[0,1000]],"goc":90},{"op":"dat","ma":"SPR_VAN_XK","p":[[1000,0]]},{"op":"dem"}]}' |
  Set-Content -Encoding ascii "$T\van.json"
# Bot chat sua vung quet chon (18/11): sua theo l / hop (doi + l_moi + mau, doi chu), doc gi dt, h sai thi sua bao loi, xoa h sai khong xoa gi.
('{"goc":[5300000,0],"ops":[{"op":"net","l":"SUA_THU","p":[[0,0],[1000,0]]},{"op":"chu","l":"SUA_THU","p":[0,500],"t":"CU","cao":100},' +
 '{"op":"sua","l":"SUA_THU","doi":[500,200],"l_moi":"SUA_MOI","mau":1},{"op":"sua","l":"SUA_MOI","hop":[-1000,-1000,3000,3000],"t":"MOI"},' +
 '{"op":"doc","gi":"dt","l":"SUA_MOI"},{"op":"sua","h":["ZZZ0"],"doi":[1,1]},{"op":"xoa","h":["ZZZ0"]}]}') | Set-Content -Encoding ascii "$T\sua.json"
# Bang tren mat bang (hoc ban ve mau 14/11): quy dinh lap dat + ky hieu cac van trong vung van.json
'{"ops":[{"op":"bang","loai":"quy_dinh","p":[5200000,0]},{"op":"bang","loai":"ky_hieu","p":[5200000,-8000],"hop":[1099000,-1000,1102000,2000]}]}' |
  Set-Content -Encoding ascii "$T\bang_mb.json"
# PCCC_THEMBLOCK khong ghi gi khi danh muc khong ghi duoc: file goc da co VAN_TRUNG (them tay) va la file chi doc.
# van_trung: trung ma trong file goc; van_ro: file goc chi doc. Ca hai phai dung TRUOC khi luu PCCC_Blocks.dwg.
$fGoc = "$T\goc\vat_tu.json"
[IO.File]::WriteAllText($fGoc, ([IO.File]::ReadAllText($fGoc) -replace '"vat_tu":\s*\[', ("`"vat_tu`": [`r`n    { `"ma`": `"VAN_TRUNG`", `"ten`": `"Van trung`", `"dvt`": `"cai`", `"he`": `"SPR`", `"loai`": `"block`" },")))
Set-ItemProperty $fGoc IsReadOnly $true
$bamTv = (Get-FileHash "$T\PCCC_Blocks.dwg").Hash
@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\spec.dwg`"",
  'CIRCLE', '-500000,0', '150', '-BLOCK', 'VAN_TRUNG', '-500000,0', 'L', '', '-INSERT', 'VAN_TRUNG', '-500000,0', '1', '', '0',
  'PCCC_THEMBLOCK', 'L', 'van_trung', 'Van trung', 'SPR', '', 'PCCC_THEMBLOCK', 'L', 'van_ro', 'Van ro', 'SPR', '',
  'CIRCLE', '-600000,0', '77', '-BLOCK', 'BC_COI_DEN', '-600000,0', 'L', '',
  '-LAYER', 'M', 'PCCC_SODO_DAY_NGUON', 'C', '3', '', 'L', 'CONTINUOUS', '', 'S', '0', '',
  'PCCC_SPEC', "$T\spec.json", 'PCCC_SPEC', "$T\rai.json",
  'PCCC_SPEC', "$T\khoa_sai.json", 'PCCC_SPEC', "$T\khoa_dung.json", 'PCCC_SPEC', "$T\anh.json", 'PCCC_SPEC', "$T\pdf_sai.json", 'PCCC_SPEC', "$T\pdf.json",
  'PCCC_SPEC', "$T\pdf2.json", 'PCCC_SPEC', "$T\xoa2.json", 'PCCC_SPEC', "$T\rai_loi.json", 'PCCC_SPEC', "$T\tuyen_thu.json", 'PCCC_SPEC', "$T\nhan.json",
  'PCCC_SPEC', "$T\rai_moi.json", 'PCCC_SPEC', "$T\rai_kt.json", 'PCCC_SPEC', "$T\rai_kt_cheo.json", 'PCCC_SPEC', "$T\pdf_mk.json", 'PCCC_SPEC', "$T\rv_tuyen.json", 'PCCC_SPEC', "$T\hoa.json", 'PCCC_SPEC', "$T\hoa_doc.json",
  'PCCC_SPEC', "$T\rv_hang.json", 'PCCC_SPEC', "$T\rv2.json", 'PCCC_SPEC', "$T\van.json", 'PCCC_SPEC', "$T\sua.json", 'PCCC_SPEC', "$T\bang_mb.json", 'PCCC_SPEC', "$T\so_do.json", 'PCCC_SPEC', "$T\so_do_loi.json", 'PCCC_SPEC', "$T\so_do_bc.json", 'PCCC_SPEC', "$T\so_do_bc_loi.json", 'PCCC_SPEC', "$T\so_do_bc_ng.json", 'PCCC_SPEC', "$T\so_do_bc_ta.json",
  'PCCC_SPEC', "$T\so_do_loc.json", 'PCCC_SPEC', "$T\so_do_bc2.json", 'INSUNITS', '6', 'PCCC_SPEC', "$T\so_do_m.json", 'INSUNITS', '1', 'PCCC_SPEC', "$T\rai_inch.json", 'INSUNITS', '0', 'PCCC_SPEC', "$T\rai_unitless.json", 'INSUNITS', '4', 'PCCC_SPEC', "$T\rai_xien.json", 'PCCC_SPEC', "$T\rai_hep.json",
  'RECTANG', '3000000,0', '3030600,20400', 'PCCC_RAI', 'BC_KHOI', '', '', 'L', '', '', '',
  'RECTANG', '3200000,0', '3230600,20400', 'PCCC_RAI', 'BC_KHOI', 'HeSo', '50', '', '', 'L', '', '', '',
  'RECTANG', '3300000,0', '3330000,20000', 'PCCC_RAI', 'BC_BEAM', '', '', 'L', '', '', '',
  'RECTANG', '3400000,0', '3430600,20400', 'PCCC_RAI', 'BC_KHOI', 'XemTruoc', '', '', 'L', '', '', '',
  'RECTANG', '3500000,0', '3514400,7200', 'PCCC_RAI', 'BC_NHIET', 'Dam', '', '', 'L', '', '', '',
  '_.ZOOM', 'W', '3199000,-1000', '3231000,21000', 'PCCC_DAY', 'DAY_BC', 'C', '3199000,-1000', '3231000,21000', '', '3200000,-500', 'Vong', 'ZONE 1',
  # Hoc ban ve mau 14/11: day ho (khong vong) cua dau bao co dien tro cuoi day o mut; khong ghi zone
  'PCCC_DAY', 'DAY_BC', 'C', '3199000,-1000', '3231000,21000', '', '', '', '',
  # Tien ich (14/11 toi): 4 dau khoi, 2 cai trung diem, 1 cai doi sang layer 0; roi kiem trung, sua layer, danh so, xoay, ty le, doi block, can dim, doi DN
  '_.ZOOM', 'W', '3599000,-1000', '3604000,10000', 'PCCC_DAT', 'BC_KHOI', '3600000,0', '3600000,0', '3603000,0', '3603000,3000', '',
  '_.CHPROP', 'C', '3602900,2900', '3603100,3100', '', '_LA', '0', '',
  'PCCC_TRUNG', 'C', '3599000,-1000', '3604000,4000', '', 'PCCC_LOPCHUAN', 'C', '3599000,-1000', '3604000,4000', '', 'Co',
  'PCCC_DANHSO', 'C', '3599000,-1000', '3604000,4000', '', 'S', '1', '',
  'PCCC_XOAY', 'C', '3599000,-1000', '3604000,4000', '', '90', 'PCCC_TYLE', 'C', '3599000,-1000', '3604000,4000', '', '2',
  'PCCC_DOIBLOCK', 'C', '3599000,-1000', '3604000,4000', '', 'BC_NHIET',
  '_.DIMLINEAR', '3600000,5000', '3601000,5000', '3600500,5500', '_.DIMLINEAR', '3601000,5000', '3602000,5000', '3601500,6000',
  'PCCC_CANDIM', 'C', '3599000,4900', '3603000,6100', '', '3600000,7000',
  '_.PLINE', '3600000,9000', '3603000,9000', '', 'PCCC_DOIDN', 'L', '', 'ONG_DN65',
  # Dot 3: lo thang PCCC_LOAITRU trum dau bao giua hang duoi (x 15300, y 5100) -> bo 1; PCCC_KT phong da rai k = 50 % (phu kin) va phong 20 x 20 m 1 dau bao (mu 59,5 %)
  '_.ZOOM', 'W', '3899000,-1000', '3931000,21000', '-LAYER', 'M', 'PCCC_LOAITRU', '', '_.RECTANG', '3913300,3100', '3917300,7100', '-LAYER', 'S', '0', '',
  '_.RECTANG', '3900000,0', '3930600,20400', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3899000,-1000', '3931000,21000', '', '', '',
  '_.ZOOM', 'W', '3199000,-1000', '3231000,21000', 'PCCC_KT', 'C', '3199000,-1000', '3231000,21000', '',
  '_.ZOOM', 'W', '3799000,-1000', '3821000,21000', '-LAYER', 'M', 'PCCC_VUNG', '', '_.RECTANG', '3800000,0', '3820000,20000', '-LAYER', 'S', '0', '',
  'PCCC_DAT', 'BC_KHOI', '3810000,10000', '', 'PCCC_KT', 'C', '3799000,-1000', '3821000,21000', '',
  # Review 15/11: WC 2 x 2 m PCCC_VUNG khong dau bao, sat phong 10 x 10 m co dau bao cach WC 2-4 m: WC phai mu 100 % (truoc tinh phu xuyen tuong)
  '_.ZOOM', 'W', '3829000,-1000', '3843000,11000', '-LAYER', 'M', 'PCCC_VUNG', '', '_.RECTANG', '3830000,0', '3840000,10000', '_.RECTANG', '3840000,4000', '3842000,6000', '-LAYER', 'S', '0', '',
  'PCCC_DAT', 'BC_KHOI', '3838000,5000', '', 'PCCC_KT', 'C', '3829000,-1000', '3843000,11000', '',
  # Vung tron PCCC_VUNG (Bo tri nhanh "Tron"), tach vung TZ, dat ten MZ
  '_.ZOOM', 'W', '3989000,-11000', '4121000,11000', '-LAYER', 'M', 'PCCC_VUNG', '', '_.CIRCLE', '4000000,0', '10000',
  '_.RECTANG', '4100000,0', '4120000,10000', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3989000,-11000', '4011000,11000', '', '', 'PCCC_KT', 'C', '3989000,-11000', '4011000,11000', '',
  'PCCC_TACHVUNG', 'C', '4119000,4000', '4121000,6000', '4108000,-1000', '4108000,11000',
  'PCCC_KHUVUC', '4102000,5000', 'Kho A', '4115000,5000', 'Van phong 1', '',
  # Ong gio 2 x 2 m trum dau bao (4215300, 5100) cua luoi 3 x 2: dau do dich ra ngoai bien ong (1 m + 0,1 m), van 6 dau
  '_.ZOOM', 'W', '4199000,-1000', '4231000,21000', '-LAYER', 'M', 'ONG_GIO', '', '_.RECTANG', '4214300,4100', '4216300,6100', '-LAYER', 'S', '0', '',
  '_.RECTANG', '4200000,0', '4230600,20400', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '4199000,-1000', '4231000,21000', '', '', '',
  # Luat 14/11 (ban ve xuong bao bi): A | o X | B; C tuong 2 net ho 5 m; D ho 4 m co cung cua; E ho 4 m khong cua (ho);
  # F hatch ANSI31 (hien huu); G cua o khe chu T 2,5 m; H goc hut 5 mm. Phong cach nhau 15 m (> 12 m) de khe thang hang khong noi cheo.
  '_.ZOOM', 'W', '4299000,-3000', '4478000,11000',
  '_.RECTANG', '4300000,0', '4310000,10000', '_.RECTANG', '4310000,0', '4312000,10000', '_.RECTANG', '4312000,0', '4322000,10000',
  '_.LINE', '4310000,0', '4312000,10000', '', '_.LINE', '4310000,10000', '4312000,0', '',
  '_.PLINE', '4342000,0', '4337000,0', '4337000,10000', '4352000,10000', '4352000,0', '4347000,0', '',
  '_.PLINE', '4342000,200', '4337200,200', '4337200,9800', '4351800,9800', '4351800,200', '4347000,200', '',
  '_.PLINE', '4369000,0', '4367000,0', '4367000,10000', '4377000,10000', '4377000,0', '4373000,0', '',
  '_.PLINE', '4394000,0', '4392000,0', '4392000,10000', '4402000,10000', '4402000,0', '4398000,0', '',
  '_.RECTANG', '4417000,0', '4427000,10000', '-HATCH', 'P', 'ANSI31', '100', '0', 'S', 'L', '', '',
  '_.LINE', '4442000,-2000', '4442000,10000', '', '_.PLINE', '4442000,10000', '4452000,10000', '4452000,0', '4444500,0', '',
  '_.PLINE', '4467000,0', '4467000,10000', '4477000,10000', '4477000,0', '', '_.LINE', '4467000,0', '4476995,0', '',
  '-LAYER', 'M', 'CUA', '', '_.ARC', 'C', '4369000,0', '4370000,0', '4369000,1000', '_.ARC', 'C', '4444500,0', '4444500,1000', '4443500,0', '-LAYER', 'S', '0', '',
  # tu chon: khoi cung chi thay 1 phong, cach cu thay ca day phong mot net
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '4299000,-3000', '4478000,11000', '', '', '',
  # Khoang dam (5.9.1.1.6, tran 8 m; nguoi dung bo sung 15/11: xet do sau dam d tu ky hieu b x h). Dam layer DAM, bam 1 net dam mau.
  # A 20 x 10 m, 3 dam B1 (300x600) sau -> 4 khoang 50 m2; B 12 x 6 m luoi dam B2 (200x300) d = 0,3 -> bo, 1 phong phang; C 12 x 6 m luoi dam ghi nguoc h x b "DS 700X300" (so lon = h, d = 0,7) -> 18 khoang 4 m2 gom chung 2 dau
  '_.ZOOM', 'W', '4499000,-1000', '4575000,11000', '_.RECTANG', '4500000,0', '4520000,10000', '_.RECTANG', '4535000,0', '4547000,6000', '_.RECTANG', '4562000,0', '4574000,6000',
  '-LAYER', 'M', 'DAM', '', '_.LINE', '4505000,0', '4505000,10000', '', '_.LINE', '4510000,0', '4510000,10000', '', '_.LINE', '4515000,0', '4515000,10000', '',
  '_.LINE', '4537000,0', '4537000,6000', '', '_.LINE', '4539000,0', '4539000,6000', '', '_.LINE', '4541000,0', '4541000,6000', '', '_.LINE', '4543000,0', '4543000,6000', '', '_.LINE', '4545000,0', '4545000,6000', '', '_.LINE', '4535000,2000', '4547000,2000', '', '_.LINE', '4535000,4000', '4547000,4000', '',
  '_.LINE', '4564000,0', '4564000,6000', '', '_.LINE', '4566000,0', '4566000,6000', '', '_.LINE', '4568000,0', '4568000,6000', '', '_.LINE', '4570000,0', '4570000,6000', '', '_.LINE', '4572000,0', '4572000,6000', '', '_.LINE', '4562000,2000', '4574000,2000', '', '_.LINE', '4562000,4000', '4574000,4000', '',
  '_.TEXT', '4505300,8000', '250', '0', 'B1 (300x600)', '_.TEXT', '4537300,5000', '250', '0', 'B2 (200x300)', '_.TEXT', '4564300,5000', '250', '0', 'DS 700X300', '-LAYER', 'S', '0', '',
  # cach cu: khoang dam dung mat cua cach cu (net dam la bien)
  (DatCach 'cu'), 'PCCC_RAI', 'BC_KHOI', 'Dam', '8', '', 'C', '4499000,-1000', '4575000,11000', '', '', '4505000,2000', '', '', (DatCach ''),
  # D 10 x 10 m, 1 dam layer DAMD khong ky hieu: hoi co chung, tra loi 250x300 (d = 0,3) -> bo dam, 1 phong phang
  '_.ZOOM', 'W', '4589000,-1000', '4601000,11000', '_.RECTANG', '4590000,0', '4600000,10000', '-LAYER', 'M', 'DAMD', '', '_.LINE', '4595000,0', '4595000,10000', '', '-LAYER', 'S', '0', '',
  # cach cu: nhu tren
  (DatCach 'cu'), 'PCCC_RAI', 'BC_KHOI', 'Dam', '8', '', 'C', '4589000,-1000', '4601000,11000', '', '', '4595000,2000', '', '250x300', '', (DatCach ''),
  # E 10 x 10 m, khong net dam mau: TungDam chon line doc x = 5 m nhap 400x600 (sau, chia 2 khoang), line ngang nua trai 200x250 (nong, bo)
  '_.ZOOM', 'W', '4609000,-1000', '4621000,11000', '_.RECTANG', '4610000,0', '4620000,10000', '_.LINE', '4615000,0', '4615000,10000', '', '_.LINE', '4610000,5000', '4615000,5000', '',
  # cach cu: nhu tren (TungDam)
  (DatCach 'cu'), 'PCCC_RAI', 'BC_KHOI', 'Dam', '8', '', 'C', '4609000,-1000', '4621000,11000', '', '', '', 'TungDam', '4615000,2000', '', '400x600', '4612000,5000', '', '200x250', '', '', (DatCach ''),
  # Review 15/11: F, G 2,5 x 2,5 m (< 9 m2, tran 8 m) cach nhau 30 m: khoang nho gom THEO PHONG, moi phong 1 dau (truoc: 1 hop bao chung)
  '_.ZOOM', 'W', '4629000,-1000', '4664000,4000', '_.RECTANG', '4630000,0', '4632500,2500', '_.RECTANG', '4660000,0', '4662500,2500',
  'PCCC_RAI', 'BC_KHOI', 'Dam', '8', '', 'C', '4629000,-1000', '4664000,4000', '', '', '', '', '',
  # H 3 x 2 m, Dam, Enter khong nhap tran: nguong 4 m2 (an toan) -> khoang 6 m2 la khoang lon, rai rieng (truoc: nguong 9)
  '_.ZOOM', 'W', '4679000,-1000', '4684000,3000', '_.RECTANG', '4680000,0', '4683000,2000',
  'PCCC_RAI', 'BC_KHOI', 'Dam', '', '', 'C', '4679000,-1000', '4684000,3000', '', '', '', '', '',
  '-LAYER', 'M', 'NEN_A', 'L', 'CENTER', '', 'M', 'KT_A', '', 'PCCC_SPEC', "$T\vung_ve.json",
  '-HATCH', 'P', 'SOLID', 'W', 'N', '2599800,4700', '2600300,4700', '2600300,5200', '2599800,5200', 'C', '', '', '-LAYER', 'S', '0', '',
  'PCCC_SPEC', "$T\vung_do.json", 'PCCC_SPEC', "$T\vung_ve2.json", 'OSMODE', '0', '_.ZOOM', 'W', '2699000,-1000', '2714000,6000', 'PCCC_RAI', 'SPR_DAU_DOWN', '4', '', '', '', 'C', '2699000,-1000', '2714000,6000', '', '', '2710500,1200', '',
  'PCCC_SPEC', "$T\vung_mau.json", '_.ZOOM', 'W', '2899000,-1000', '2961000,41000', '-BLOCK', 'KHOI_MB', '2900000,0', 'C', '2899000,-1000', '2961000,41000', '',
  '-INSERT', 'KHOI_MB', '2900000,0', '1', '', '0', 'PCCC_RAI', 'BC_KHOI', '', '', 'L', '', '2905000,12000', '2905000,30000', '', '',
  'PCCC_SPEC', "$T\vung_khung.json", '_.ZOOM', 'W', '3099000,-1000', '3161000,41000', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3099000,-1000', '3161000,41000', '', '', '',
  'PCCC_SPEC', "$T\phong_ve.json", 'PCCC_SPEC', "$T\rai_phong.json", '_.QSAVE',
  ('(progn (setq f (open "' + ($T -replace '\\', '/') + '/blk.txt" "w")) (setq e (cdr (assoc -2 (tblsearch "BLOCK" "BC_COI_DEN")))) ' +
   '(while e (write-line (cdr (assoc 0 (entget e))) f) (setq e (entnext e))) (setq l (tblsearch "LAYER" "PCCC_SODO_DAY_NGUON")) ' +
   '(write-line (strcat "LAYER " (itoa (cdr (assoc 62 l))) " " (cdr (assoc 6 l))) f) ' +
   '(setq ss (ssget "_X" (list (cons 0 "MTEXT,TEXT") (cons 8 "PCCC_SODO*"))) i 0 sai 0) ' +
   '(repeat (sslength ss) (if (/= (strcase (cdr (assoc 7 (entget (ssname ss i))))) "PCCC_ARIAL") (setq sai (1+ sai))) (setq i (1+ i))) ' +
   '(write-line (strcat "KIEU " (itoa (sslength ss)) " " (itoa sai)) f) (close f))'),
  # toa do moi dau bao khoi cua rai_xien (goc x 2500000, vung da giac y < 50000)
  ('(progn (setq f (open "' + ($T -replace '\\', '/') + '/xien.txt" "w") ss (ssget "_X" (list (cons 0 "INSERT") (cons 2 "BC_KHOI"))) i 0) ' +
   '(repeat (sslength ss) (setq p (cdr (assoc 10 (entget (ssname ss i))))) (if (and (> (car p) 2490000) (< (car p) 2600000) (< (cadr p) 50000)) ' +
   '(write-line (strcat (rtos (car p) 2 3) "," (rtos (cadr p) 2 3)) f)) (setq i (1+ i))) (close f))'),
  # 14/11 toi: XemTruoc khong chen block; BC_BEAM 2 tia = 2 block + 2 net tia + 2 vach dau thu tren PCCC_BC_TIA
  ('(progn (defun dk (ten x0 x1 / ss i n p) (setq ss (ssget "_X" (list (cons 0 "INSERT") (cons 2 ten))) i 0 n 0) ' +
   '(if ss (repeat (sslength ss) (setq p (cdr (assoc 10 (entget (ssname ss i))))) (if (and (> (car p) x0) (< (car p) x1)) (setq n (1+ n))) (setq i (1+ i)))) n) ' +
   '(setq f (open "' + ($T -replace '\\', '/') + '/moi.txt" "w")) (write-line (strcat "XEM " (itoa (dk "BC_KHOI" 3399000 3431000))) f) ' +
   '(write-line (strcat "BEAM " (itoa (dk "BC_BEAM" 3299000 3331000))) f) (setq ss (ssget "_X" (list (cons 8 "PCCC_BC_TIA")))) ' +
   '(write-line (strcat "TIA " (itoa (if ss (sslength ss) 0))) f) (close f))'),
  # Do thoi gian (review 15/11, ve muot): block NOI_THAT 50 net x 10 000 ban chen (noi that cua ban ve kien truc), roi dem ca ban ve va rai vung lon
  ('(progn (entmake (list (cons 0 "BLOCK") (cons 2 "NOI_THAT") (cons 70 0) (list 10 0.0 0.0 0.0))) (setq i 0) ' +
   '(repeat 50 (entmake (list (cons 0 "LINE") (list 10 (* i 10.0) 0.0 0.0) (list 11 (* i 10.0) 500.0 0.0))) (setq i (1+ i))) (entmake (list (cons 0 "ENDBLK"))) ' +
   '(setq i 0) (repeat 10000 (entmake (list (cons 0 "INSERT") (cons 2 "NOI_THAT") (list 10 (+ 9000000.0 (* (rem i 100) 1000.0)) (* (/ i 100) 1000.0) 0.0))) (setq i (1+ i))) (princ))'),
  'PCCC_SPEC', "$T\dem_lon.json", 'PCCC_SPEC', "$T\rai_lon.json") -join "`r`n" |
  Set-Content -Encoding ascii "$T\kb2.scr"
$p2 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb2.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb2.out.txt"
if (-not $p2.WaitForExit(180000)) { Stop-Process -Id $p2.Id -Force; throw "accoreconsole qua 3 phut (PCCC_SPEC): $T\kb2.out.txt" }
if (Test-Path "$T\spec.kq.json") {
  $kq = Get-Content -Raw -Encoding UTF8 "$T\spec.kq.json" | ConvertFrom-Json
  $ks = @(
    @(($kq.ve -eq 50), "spec ve 50 doi tuong (thay $($kq.ve))"),
    @(($kq.xoa -eq 1), 'spec xoa 1 doi tuong theo layer'),
    @(($kq.dem.BC_KHOI -eq 3), 'spec dat 3 dau khoi'),
    @(($kq.dem.ONG_DN50 -eq 15), 'spec ong 15 m'),
    @(($kq.ok -eq $false -and @($kq.loi).Count -eq 1 -and $kq.loi[0].i -eq 8), 'spec bao dung 1 thao tac sai, khong lam hong goi'),
    @((@($kq.doc[0].ds | Where-Object { $_.l -eq 'TRUC_T' -and $_.n -eq 7 }).Count -eq 1), 'spec doc layer + ky_hieu.json doi ten layer truc: TRUC_T co 7 truc'))
  foreach ($c in $ks) { if ($c[0]) { "DAT   $($c[1])" } else { "LOI   $($c[1])"; $loi++ } }
} else { "LOI   PCCC_SPEC khong ghi ket qua: $T\kb2.out.txt"; $loi++ }
# --- rai + tuyen (07_CAD\01_TRI_THUC_VE\vi_du\rai.json): so dem, buoc, cach tuong, chieu dai tuyen ---
if (Test-Path "$T\rai.kq.json") {
  $kr = Get-Content -Raw -Encoding UTF8 "$T\rai.kq.json" | ConvertFrom-Json
  $ks2 = @(
    @(($kr.ve -eq 57), "rai + tuyen ve 57 doi tuong, ke ca 4 kich thuoc cheo goc cua rai kt (thay $($kr.ve))"),
    @(($kr.rai[0].n -eq 4 -and $kr.rai[0].bx -eq 3250 -and $kr.rai[0].by -eq 2250 -and $kr.rai[0].tuong[0] -eq 1625 -and $kr.rai[0].ho -eq 0), 'rai s = 4000: 4 thiet bi, buoc <= 4000, cach tuong <= 2000, khong ho'),
    @(($kr.tuyen[0].doan -eq 1 -and [math]::Abs($kr.tuyen[0].m - 11.05) -lt 0.011), "tuyen noi_tiep: 1 duong ran bo tu diem tu, dai 11,05 m (thay $($kr.tuyen[0].m))"),
    @(($kr.rai[1].n -eq 4 -and $kr.rai[1].tuong[0] -eq 1250 -and $kr.rai[1].tuong[1] -eq 750), 'rai buoc dung 4000 x 3000: cach tuong 1250 / 750 nhu ban mau'),
    @(($kr.tuyen[1].doan -eq 3 -and $kr.tuyen[1].m -eq 12.75), "tuyen xuong_ca: 1 ong gop + 2 nhanh, dai 12,75 m (thay $($kr.tuyen[1].m))"),
    @(($kr.rai[2].n -eq 2 -and $kr.rai[2].ny -eq 1 -and $kr.tuyen[2].doan -eq 2 -and $kr.tuyen[2].m -eq 1), 'hanh lang 1 hang + tuyen nhanh: 2 doan vuong goc 0,5 m'),
    @(($kr.rai[3].n -eq 3 -and $kr.rai[3].ho -eq 0), 'rai vung chu L tren layer: bo diem ngoai da giac, khong ho'),
    @(($kr.rai[4].n -eq 16 -and $kr.rai[4].bx -eq 4000 -and $kr.rai[4].by -eq 3000 -and $kr.rai[4].m2 -eq 12), "rai s = 4000 + dt = 12: phong 16 x 12 m ra 4 x 4, buoc 4000 x 3000 (thay $($kr.rai[4].bx) x $($kr.rai[4].by), $($kr.rai[4].m2) m2)"),
    @(($kr.tuyen[3].kieu -eq 'tia' -and $kr.tuyen[3].doan -eq 4 -and [math]::Abs($kr.tuyen[3].m - 17.87) -lt 0.011), "tuyen tia: 4 dau bao, 4 net ra den bao phong, dai 17,87 m (thay $($kr.tuyen[3].m))"),
    @(($kr.ok -eq $false -and @($kr.loi).Count -eq 2 -and $kr.loi[0].i -eq 11 -and $kr.loi[0].ly_do -match 'dt' -and $kr.loi[1].i -eq 12),
      'rai buoc 4000 x 4000 vuot dt = 12 thi bao loi; thieu s va buoc thi bao loi, khong tu dat tri so'))
  foreach ($c in $ks2) { if ($c[0]) { "DAT   $($c[1])" } else { "LOI   $($c[1])"; $loi++ } }
} else { "LOI   rai.json khong ghi ket qua: $T\kb2.out.txt"; $loi++ }
# --- Khoa ban_ve: spec ghi ten ban ve khac thi tu choi ca goi; dung ten (khong phan biet hoa thuong) thi ve ---
$ksai = if (Test-Path "$T\khoa_sai.kq.json") { Get-Content -Raw -Encoding UTF8 "$T\khoa_sai.kq.json" | ConvertFrom-Json }
$kdung = if (Test-Path "$T\khoa_dung.kq.json") { Get-Content -Raw -Encoding UTF8 "$T\khoa_dung.kq.json" | ConvertFrom-Json }
if ($ksai -and $ksai.ok -eq $false -and $ksai.ve -eq 0 -and $ksai.loi[0].i -eq -1) { 'DAT   ban_ve sai ten: tu choi ca goi, khong ve' } else { 'LOI   ban_ve sai ten van ve'; $loi++ }
if ($kdung -and $kdung.ok -eq $true -and $kdung.ve -eq 1) { 'DAT   ban_ve dung ten: ve binh thuong' } else { 'LOI   ban_ve dung ten ma khong ve'; $loi++ }
$kbm = if (Test-Path "$T\bang_mb.kq.json") { Get-Content -Raw -Encoding UTF8 "$T\bang_mb.kq.json" | ConvertFrom-Json }
if ($kbm -and $kbm.ok -eq $true -and $kbm.ve -eq 3 -and -not $kbm.loi) { 'DAT   spec bang: quy_dinh + ky_hieu (van trong hop) ve 2 bang, 1 dong ten tren bang ky hieu' } else { 'LOI   spec bang: ' + ($kbm | ConvertTo-Json -Compress); $loi++ }
# --- anh: PNG rong 800 px, co net ve (anh trang tron chi co 1 gia tri byte: vung trong, hoac in truoc khi ve xong) ---
$ka = if (Test-Path "$T\anh.kq.json") { Get-Content -Raw -Encoding UTF8 "$T\anh.kq.json" | ConvertFrom-Json }
$fa = if ($ka) { [string]@($ka.anh)[0] }
if ($fa -and (Test-Path $fa)) {
  $da = DocAnh $fa
  if ($ka.ok -eq $true -and $da.rong -eq 800 -and $da.mau -gt 1) { 'DAT   anh: PNG 800 px co net ve, in sau khi ve xong' } else { "LOI   anh: rong $($da.rong), so gia tri byte $($da.mau)"; $loi++ }
} else { "LOI   anh khong ra PNG: $T\kb2.out.txt"; $loi++ }
# --- pdf: ti le tinh tu chuoi kich thuoc; nhap vao phai ra kich thuoc that (truc 1-7 = 41000, khung 1090 pt = 76906 mm o 1:200) ---
# PDF mau co 3 cap so "ban" (nhip ghi sai, so khong ke nhau cung hang) + chu "1 000 000": phai qua hai vong loc moi ra 200 +- 0,1 %.
if (-not $coPy) { BoQua 'pdf_ti_le.py ti le PDF mau 1:200' } elseif ([math]::Abs($tlTrang.tl - 200) -le 0.2 -and $tlTrang.cap -ge 9) { "DAT   pdf_ti_le.py: PDF mau ve 1:200 co cap so ban ra tl = $($tlTrang.tl) ($($tlTrang.cap) cap so, tin_cay $($tlTrang.tin_cay))" }
else { "LOI   pdf_ti_le.py: tl = $($tlTrang.tl), cap = $($tlTrang.cap), tin_cay = $($tlTrang.tin_cay)"; $loi++ }
if (-not $coPy) { BoQua 'pdf_ti_le.py trang 0' } else { & python -I "$GOC\07_CAD\.claude\skills\tkpccc-ve-cad\scripts\pdf_ti_le.py" $pdfMau 0 | Out-Null
if ($LASTEXITCODE -eq 2) { 'DAT   pdf_ti_le.py: trang 0 bao loi, khong lang le tra trang cuoi' } else { "LOI   pdf_ti_le.py trang 0: ma thoat $LASTEXITCODE"; $loi++ } }
$kp = if (Test-Path "$T\pdf.kq.json") { Get-Content -Raw -Encoding UTF8 "$T\pdf.kq.json" | ConvertFrom-Json }
$chuPdf = if ($kp -and $kp.doc) { @($kp.doc[0].ds) } else { @() }
$t1 = @($chuPdf | Where-Object { $_.t -eq '1' })[0]; $t7 = @($chuPdf | Where-Object { $_.t -eq '7' })[0]
$truc17 = if ($t1 -and $t7) { [math]::Abs($t7.p[0] - $t1.p[0]) } else { 0 }
$rongKhung = if ($kp -and $kp.hop) { $kp.hop[2] - $kp.hop[0] } else { 0 }
if (-not $coPy) { BoQua 'pdf nhap truc 1-7 = 41000' } elseif ($kp -and $kp.ok -eq $true -and $kp.pdf[0].n -ge 20 -and [math]::Abs($truc17 - 41000) -le 410 -and [math]::Abs($rongKhung - 76906) -le 769) {
  "DAT   pdf: nhap $($kp.pdf[0].n) doi tuong, truc 1-7 do duoc $truc17 (can 41000 +- 1 %), khung rong $rongKhung"
} else { "LOI   pdf: n = $($kp.pdf.n), truc 1-7 = $truc17, khung = $rongKhung, loi = $($kp.loi | ConvertTo-Json -Compress -Depth 4): $T\kb2.out.txt"; $loi++ }

function DocKq($ten) { if (Test-Path "$T\$ten.kq.json") { Get-Content -Raw -Encoding UTF8 "$T\$ten.kq.json" | ConvertFrom-Json } }
function Kiem($dk, $ten) { if ($dk) { "DAT   $ten" } else { "LOI   $ten"; $script:loi++ } }
$ks = DocKq 'pdf_sai'
Kiem ($ks -and $ks.ok -eq $false -and $ks.ve -eq 0 -and @($ks.loi).Count -eq 3 -and $ks.loi[0].i -eq 0 -and $ks.loi[1].i -eq 1 -and $ks.loi[2].i -eq 2 -and
  $ks.loi[1].ly_do -match 'trang' -and $ks.loi[2].ly_do -match 'trang') 'pdf trang 99 va trang 0: bao loi, khong goi -PDFIMPORT; loi xep theo i'
$kp2 = DocKq 'pdf2'; $kx2 = DocKq 'xoa2'
if (-not $coPy) { BoQua 'pdf nhap lan hai PDF2_*' } else { Kiem ($kp -and $kp2 -and $kx2 -and @($kp2.pdf[0].l | Where-Object { $_ -notmatch '^PDF2_' }).Count -eq 0 -and $kx2.xoa -eq $kp2.pdf[0].n -and
  @($kx2.doc[0].ds | Where-Object { $_.l -match '^PDF2_' }).Count -eq 0 -and ($kx2.doc[0].ds | Measure-Object n -Sum).Sum -eq $kp.pdf[0].n) `
  "pdf nhap lan hai vao layer PDF2_* ($($kp2.pdf[0].l -join ', ')); xoa dung ten do o goi rieng: xoa $($kx2.xoa), nen lan dau con nguyen" }
$krl = DocKq 'rai_loi'
Kiem ($krl -and $krl.ok -eq $false -and @($krl.loi).Count -eq 1 -and $krl.loi[0].i -eq 2 -and $krl.ve -eq 2 -and -not $krl.rai) 'rai: vung thu hai vuot dt thi khong chen thiet bi nao (ve chi gom 2 polyline)'
$ktt = DocKq 'tuyen_thu'
Kiem ($ktt -and $ktt.ok -eq $true -and $ktt.tuyen[0].doan -eq 4 -and $ktt.tuyen[0].m -eq 12 -and $ktt.tuyen[1].doan -eq 4 -and $ktt.tuyen[1].m -eq 12) `
  "tuyen xuong_ca: chan ong gop ngoai doan ong chinh thi noi them doc truc; dao chieu truc van cung cot ($($ktt.tuyen[0].m) / $($ktt.tuyen[1].m) m, can 12)"
Kiem ($ktt -and $ktt.tuyen[2].doan -eq 6 -and $ktt.tuyen[2].m -eq 31) "tuyen xuong_ca: qua theo tung vung, 2 vung 31 m (thay $($ktt.tuyen[2].m))"
$knh = DocKq 'nhan'
Kiem ($knh -and $knh.ok -eq $true -and $knh.ve -eq 6) "tuyen nhan: khong ghi chong chu DN25 len chu DN25 da co (ve $($knh.ve), can 6)"
$kkt = DocKq 'rai_kt'; $kkc = DocKq 'rai_kt_cheo'
Kiem ($kkt -and $kkc -and $kkt.ok -and $kkc.ok -and ($kkc.ve - $kkt.ve) -eq 4) "rai kt:true dim nhu PCCC_RAI theo Cai dat (khong cheo), kt:cheo them 4 dim cheo goc (ve $($kkt.ve) / $($kkc.ve))"
$krm = DocKq 'rai_moi'
$r0 = if ($krm) { $krm.rai[0] }
Kiem ($krm -and $krm.ok -eq $true -and $r0.n -eq 4 -and $r0.bx -eq 4000 -and $r0.by -eq 2300 -and $r0.tuong[0] -eq 1150 -and $r0.tuong[1] -eq 1100 -and $r0.m2 -eq 9.2) `
  "rai s + le [650,1100]: buoc 4000 x 2300, cach tuong 1150 / 1100, m2 9,2 ($($r0 | ConvertTo-Json -Compress))"
Kiem ($krm -and $krm.rai[1].n -eq 4 -and $krm.tuyen[0].m -eq 10.25) "rai theo_hang phong chu L: hang tren buoc 3900 theo be rong trong, noi_tiep 10,25 m (thay $($krm.tuyen[0].m))"
Kiem ($krm -and $krm.tuyen[1].kieu -eq 'cot' -and $krm.tuyen[1].doan -eq 4 -and $krm.tuyen[1].m -eq 13.5) "tuyen cot: moi cot 1 nhanh vuong goc, ong chinh xuyen phong, 13,5 m (thay $($krm.tuyen[1].m))"
Kiem ($krm -and $krm.rai[2].n -eq 6 -and $krm.rai[2].bx -eq 3600 -and $krm.rai[2].tuong[0] -eq 1500 -and $krm.rai[2].tuong[1] -eq 1800 -and $krm.tuyen[2].doan -eq 6 -and $krm.tuyen[2].m -eq 16.8) `
  "rai tim: 2 diem bat buoc + 2 giua + 2 ra tuong, buoc lon nhat 3600, nhanh 16,8 m (thay $($krm.rai[2] | ConvertTo-Json -Compress), $($krm.tuyen[2].m) m)"
Kiem ($krm -and $krm.rai[3].n -eq 6 -and $krm.rai[3].bx -eq 4000 -and $krm.rai[3].tuong[1] -eq 1000 -and $krm.rai[4].n -eq 8 -and $krm.rai[4].bx -eq 4000) `
  "rai tim + le 600: doan ra tuong buoc 4000, cach tuong 1000; tim kin 8000 x 6000 ra 8 dau ($($krm.rai[3].tuong -join '/'), $($krm.rai[4].n))"
# Review 2026-11-12
$kmk = DocKq 'pdf_mk'
if (-not $coPy) { BoQua 'pdf chi khoa sua / co mat khau / hong' } else { Kiem ($kmk -and $kmk.ok -eq $false -and $kmk.ve -eq 1 -and @($kmk.loi).Count -eq 3 -and @($kmk.loi | Where-Object { $_.ly_do -match 'PDF' }).Count -eq 3 -and (DocKq 'rv_hang')) `
  "pdf chi khoa sua / co mat khau / hong: bao loi, khong goi -PDFIMPORT, goi sau van chay ($($kmk.loi.ly_do -join ' | '))" }
$krt = DocKq 'rv_tuyen'
$tt = if ($krt) { @($krt.tuyen) } else { @() }
Kiem ($krt -and $krt.ok -eq $true -and $tt[0].doan -eq 4 -and $tt[0].m -eq 6 -and $tt[1].doan -eq 4 -and $tt[1].m -eq 6) "tuyen cot: 2 cot cung phia ngoai doan chi 1 doan noi, 6 m ca hai chieu truc ($($tt[0].m) / $($tt[1].m), $($tt[0].doan) doan)"
Kiem ($krt -and $tt[2].doan -eq 3 -and $tt[2].m -eq 6) "tuyen xuong_ca: truc dinh thang hang, chan tren doan ke khong noi de ong chinh (6 m, thay $($tt[2].m), $($tt[2].doan) doan)"
Kiem ($krt -and $tt[3].doan -eq 2 -and $tt[3].m -eq 3) "tuyen cot: truc dinh thang hang, 2 doan 3 m (thay $($tt[3].doan) doan $($tt[3].m) m)"
$khd = DocKq 'hoa_doc'
Kiem ((DocKq 'hoa') -and $khd -and @($khd.doc).Count -eq 2 -and $khd.doc[0].ds[0].n -eq 1 -and $khd.doc[1].ds[0].n -eq 1) `
  "tuyen xuong_ca pha hoa: 2 cot doi xung, truc ve hai chieu deu chon cot trai ($($khd.doc | ConvertTo-Json -Compress -Depth 4))"
$krh = DocKq 'rv_hang'
$rh = if ($krh) { @($krh.rai) } else { @() }
Kiem ($krh -and $rh[0].n -eq 6 -and $rh[1].n -eq 6 -and $rh[2].n -eq 6) "rai theo_hang theo s phong chu nhat: nhu luoi chung 6 thiet bi ($($rh[0].n) / $($rh[1].n) / $($rh[2].n))"
Kiem ($krh -and $krh.ok -eq $false -and @($krh.loi).Count -eq 1 -and $krh.loi[0].i -eq 3 -and $krh.loi[0].ly_do -match 'dt' -and $rh.Count -eq 4 -and $rh[3].m2 -eq 17.7) `
  "rai theo_hang theo buoc: o hang 17,7 m2 vuot dt 12 thi bao loi, khong dt thi m2 17,7 (thay $($rh[3].m2), loi $($krh.loi | ConvertTo-Json -Compress -Depth 3))"
$kr2 = DocKq 'rv2'
$r2t = if ($kr2) { @($kr2.tuyen) } else { @() }
Kiem ($kr2 -and $kr2.ok -eq $true -and $kr2.rai[0].n -eq 5) "rai theo_hang + dt 12 phong chu L: 5 dau nhu khong dt (thay $($kr2.rai[0].n))"
Kiem ($kr2 -and $r2t[0].doan -eq 6 -and $r2t[0].m -eq 12.77 -and $r2t[1].doan -eq 5 -and $r2t[1].m -eq 11) `
  "tuyen cot truc bac chu Z: moi chan mot doan noi 6 doan 12,77 m; truc chu L 5 doan 11 m (thay $($r2t[0].doan)/$($r2t[0].m), $($r2t[1].doan)/$($r2t[1].m))"
Kiem ($kr2 -and $r2t[2].doan -eq 5 -and $r2t[2].m -eq 8) "tuyen cot truc bac 0,5 mm: gop doan noi 5 doan 8 m, khong ve chong (thay $($r2t[2].doan)/$($r2t[2].m))"
Kiem ($kr2 -and $kr2.rai[1].n -eq 4 -and $kr2.rai[1].m2 -eq 9) "rai theo_hang hang rong bang vung: dung luoi chung 4 dau, m2 9 (thay $($kr2.rai[1].n) / $($kr2.rai[1].m2))"
# Viec 1: phu kin da giac canh xien. Kiem doc lap voi plugin: diem mau cach 250 mm trong vung + 100 mm doc canh (ca dinh).
function TrongDg($dg, $x, $y) {
  $tr = $false; $n = $dg.Count
  for ($i = 0; $i -lt $n; $i++) { $a = $dg[$i]; $b = $dg[($i + $n - 1) % $n]
    if ((($a[1] -gt $y) -ne ($b[1] -gt $y)) -and ($x -lt ($b[0] - $a[0]) * ($y - $a[1]) / ($b[1] - $a[1]) + $a[0])) { $tr = -not $tr } }
  $tr
}
# Khoang cach tu (x, y) toi duong bao da giac.
function CachCanh($dg, $x, $y) {
  $kq = [double]::MaxValue; $n = $dg.Count
  for ($i = 0; $i -lt $n; $i++) { $a = $dg[$i]; $b = $dg[($i + 1) % $n]; $dx = $b[0] - $a[0]; $dy = $b[1] - $a[1]
    $t = [math]::Max(0.0, [math]::Min(1.0, (($x - $a[0]) * $dx + ($y - $a[1]) * $dy) / ($dx * $dx + $dy * $dy)))
    $kq = [math]::Min($kq, [math]::Sqrt([math]::Pow($x - $a[0] - $t * $dx, 2) + [math]::Pow($y - $a[1] - $t * $dy, 2))) }
  $kq
}
$kxi = DocKq 'rai_xien'
$db = if (Test-Path "$T\xien.txt") { @(Get-Content "$T\xien.txt" | ForEach-Object { $v = $_ -split ','; , @(([double]$v[0] - 2500000), [double]$v[1]) }) } else { @() }
function TrongXien($x, $y) {
  $tr = $false; $n = $XIEN.Count
  for ($i = 0; $i -lt $n; $i++) { $a = $XIEN[$i]; $b = $XIEN[($i + $n - 1) % $n]
    if ((($a[1] -gt $y) -ne ($b[1] -gt $y)) -and ($x -lt ($b[0] - $a[0]) * ($y - $a[1]) / ($b[1] - $a[1]) + $a[0])) { $tr = -not $tr } }
  $tr
}
$mauX = New-Object Collections.Generic.List[object]
for ($y = 125; $y -lt 40300; $y += 250) { for ($x = 125; $x -lt 52500; $x += 250) { if (TrongXien $x $y) { $mauX.Add(@($x, $y)) } } }
for ($i = 0; $i -lt $XIEN.Count; $i++) { $a = $XIEN[$i]; $b = $XIEN[($i + 1) % $XIEN.Count]
  $k = [math]::Ceiling([math]::Sqrt([math]::Pow($b[0] - $a[0], 2) + [math]::Pow($b[1] - $a[1], 2)) / 100)
  for ($j = 0; $j -lt $k; $j++) { $mauX.Add(@(($a[0] + ($b[0] - $a[0]) * $j / $k), ($a[1] + ($b[1] - $a[1]) * $j / $k))) } }
$hoX = @($mauX | Where-Object { $m = $_; -not ($db | Where-Object { [math]::Abs($_[0] - $m[0]) -le 5251 -and [math]::Abs($_[1] - $m[1]) -le 5251 } | Select-Object -First 1) })
$ngoaiX = @($db | Where-Object { -not (TrongXien $_[0] $_[1]) })
$satX = @($db | Where-Object { (CachCanh $XIEN $_[0] $_[1]) -lt 499.9 })
Kiem ($kxi -and $db.Count -ge 13 -and $db.Count -eq $kxi.rai[0].n -and $hoX.Count -eq 0 -and $ngoaiX.Count -eq 0 -and $satX.Count -eq 0 -and $kxi.rai[0].ho -eq 0) `
  "rai da giac canh xien (anh 1_rai_6771): $($db.Count) dau bao, moi diem vung lech <= 5250 theo X va Y ($($mauX.Count) diem mau, hoX $($hoX.Count), ngoai vung $($ngoaiX.Count), cach canh < 500 $($satX.Count), vd hoX $($hoX | Select-Object -First 3 | ForEach-Object { $_ -join '/' }))"
# Viec 19/11: rai_hep. Kiem doc lap: trong vung, khoang cach toi moi canh, phu kin (diem mau 250 mm trong vung + 100 mm doc canh).
$khp = DocKq 'rai_hep'
$hepMoTa = @(); $hepDat = [bool]$khp -and $khp.ok -eq $true
for ($v = 0; $v -lt 3; $v++) {
  $dg = $HEP[$v]
  $ds = if ($khp) { @($khp.doc[$v].ds | Where-Object { $_.ten -eq 'BC_KHOI' } | ForEach-Object { , @(([double]$_.p[0] - 6000000), [double]$_.p[1]) }) } else { @() }
  $xx = $dg | ForEach-Object { $_[0] } | Measure-Object -Minimum -Maximum; $yy = $dg | ForEach-Object { $_[1] } | Measure-Object -Minimum -Maximum
  $mau = New-Object Collections.Generic.List[object]
  for ($y = $yy.Minimum + 125; $y -lt $yy.Maximum; $y += 250) { for ($x = $xx.Minimum + 125; $x -lt $xx.Maximum; $x += 250) { if (TrongDg $dg $x $y) { $mau.Add(@($x, $y)) } } }
  for ($i = 0; $i -lt $dg.Count; $i++) { $a = $dg[$i]; $b = $dg[($i + 1) % $dg.Count]
    $k = [math]::Ceiling([math]::Sqrt([math]::Pow($b[0] - $a[0], 2) + [math]::Pow($b[1] - $a[1], 2)) / 100)
    for ($j = 0; $j -lt $k; $j++) { $mau.Add(@(($a[0] + ($b[0] - $a[0]) * $j / $k), ($a[1] + ($b[1] - $a[1]) * $j / $k))) } }
  $ho = @($mau | Where-Object { $m = $_; -not ($ds | Where-Object { [math]::Abs($_[0] - $m[0]) -le 5101 -and [math]::Abs($_[1] - $m[1]) -le 5101 } | Select-Object -First 1) })
  $ngoai = @($ds | Where-Object { -not (TrongDg $dg $_[0] $_[1]) })
  $cach = if ($ds.Count) { ($ds | ForEach-Object { CachCanh $dg $_[0] $_[1] } | Measure-Object -Minimum).Minimum } else { 0 }
  $n = if ($khp) { $khp.rai[$v].n } else { -1 }
  if (-not ($ds.Count -gt 0 -and $ds.Count -eq $n -and $ngoai.Count -eq 0 -and $cach -ge 499.9 -and $ho.Count -eq 0 -and $khp.rai[$v].ho -eq 0)) { $hepDat = $false }
  $hepMoTa += "vung $($v + 1): $($ds.Count)/$n dau, ngoai $($ngoai.Count), cach canh min $([math]::Round($cach, 1)), ho $($ho.Count)/$($mau.Count) [$(($ds | ForEach-Object { $_ -join '/' }) -join ' ')]"
}
Kiem $hepDat "rai vung hep (nguoi dung 19/11): dai canh xien + hanh lang chu L (+ theo_hang): moi dau bao trong vung, cach canh >= 500, phu kin ($($hepMoTa -join '; '))"
$rx1 = if ($kxi) { $kxi.rai[1] }
Kiem ($kxi -and $rx1.n -eq 6 -and $rx1.bx -eq 10200 -and $rx1.by -eq 10200 -and $rx1.tuong[0] -eq 5100 -and $rx1.tuong[1] -eq 5100 -and $rx1.cheo -eq 7212.5) `
  "rai BC_KHOI khong s: TCVN 7568-14 tu khoang_cach_rai.json, 3 x 2 buoc 10200 cach tuong 5100, cheo goc 7212,5 ($($rx1 | ConvertTo-Json -Compress))"
Kiem ($kxi -and $kxi.ok -eq $false -and @($kxi.loi).Count -eq 1 -and $kxi.loi[0].i -eq 2 -and $kxi.loi[0].ly_do -match 'cao 16') `
  "rai BC_KHOI tran 16 m vuot h_max 15 thi bao loi ($($kxi.loi | ConvertTo-Json -Compress -Depth 3))"
$ksd = DocKq 'so_do'; $kv0 = DocKq 'van'
Kiem ($ksd -and $kv0 -and $ksd.ok -eq $true -and $ksd.ve -gt 300 -and $ksd.dem.SPR_VAN_OSY_DN100 -eq 2 -and $kv0.dem.SPR_VAN_OSY_DN100 -eq 2 -and -not $ksd.dem.SPR_CTDC -and
  $ksd.dem.SPR_VAN_XK -eq $kv0.dem.SPR_VAN_XK -and $ksd.dem.ONG_DN50 -eq $kv0.dem.ONG_DN50 -and $ksd.dem.ONG_DN50 -gt 0) `
  "so_do: mat bang 2 OS&Y + so do 2 tang x 2 truc: dem OS&Y van 2, khong FS, XK khong doi, ong so do khong cong (ve $($ksd.ve), dem $($ksd.dem | ConvertTo-Json -Compress))"
$ksl = DocKq 'so_do_loi'
$chuSd = if ($ksl -and $ksl.doc) { @($ksl.doc[0].ds | ForEach-Object { $_.t }) } else { @() }
Kiem ($ksl -and $ksl.ve -eq 0 -and @($ksl.loi).Count -eq 1 -and $ksl.loi[0].ly_do -match 'OS&Y' -and
  ($chuSd -contains ([string][char]0xB1 + '0.000')) -and ($chuSd -contains '+4.200') -and ($chuSd -contains '+8.400') -and @($chuSd | Where-Object { $_ -match '^(T.NG 1|T.NG 2|M.I)$' }).Count -eq 3) `
  "so_do: chu cao do +-0.000 / +4.200 / +8.400 + 3 ten tang; truc DN25 khong co van OS&Y thi bao loi, khong ve ($($chuSd -join ' | '))"
$ksb = DocKq 'so_do_bc'; $ksbl = DocKq 'so_do_bc_loi'; $ksng = DocKq 'so_do_bc_ng'
$lng = @($ksng.loi | ForEach-Object { $_.ly_do })
Kiem ($ksng -and $ksng.ve -eq 0 -and $lng.Count -eq 5 -and $lng[0] -match 'nguon\.hs.+> 0' -and $lng[1] -match 'nguon\.hs.+> 0' -and $lng[2] -match 'nguon\.tq".+> 0' -and
  $lng[3] -match 'BC_NHIET.+sl.+>= 0' -and $lng[4] -match 'zone_tu.+\(5\).+\(12\)') `
  "so_do bc (review 13/11 NEN SUA 2, 3): nguon hs -1,25 / hs 0 / tq -24 / sl -59 va zone_tu 5 < 12 zone bao loi, khong ve ($($lng -join ' | '))"
# NEN SUA 1: so duoi thiet bi chi thi HL zone 4, 9 (chu "20" phia tren day) cach day zone >= 3 pt (1 pt = 33 mm). Day = goc nhan zone + 6 pt; chu cao 6 pt.
$chuSd = if ($ksb -and $ksb.doc -and $ksb.doc.Count -gt 2) { @($ksb.doc[2].ds) } else { @() }
$hlCach = foreach ($n in 4, 9) {
  $nh = @($chuSd | Where-Object { $_.t -match "ZONE $n\s*$" -and $_.t -match 'M' })
  if ($nh.Count -ne 1) { -99; continue }
  $yd = $nh[0].p[1] + 6 * 33
  $so = @($chuSd | Where-Object { $_.t -eq '20' -and $_.p[1] -gt $yd -and $_.p[1] -lt $yd + 40 * 33 })
  if ($so.Count -ne 1) { -98 } else { [math]::Round(($so[0].p[1] - 6 * 33 - $yd) / 33, 1) }
}
Kiem (@($hlCach).Count -eq 2 -and @($hlCach | Where-Object { $_ -lt 3 }).Count -eq 0) "so_do bc thiet bi chi thi HL lech (-25, +25,6) pt nhu trang 11: day so cach day zone 4, 9 >= 3 pt (pt: $($hlCach -join ', '))"
# Gian hang theo noi dung (viec 2, 13/11): ky hieu chi thi HL zone 4, 9 (dinh = so "20" + 3 + 17,2 pt ky hieu kem chu HL) khong cham day so cua hang tren (zone 5, 10).
# Chi zone 4: doc chu tra toi da 40 chu nen khong toi nhan "ZONE 10"; zone 9 cung cach tinh.
$hlTren = foreach ($n in @(4)) {
  # nhan ten zone canh bo day: chu "ZONE n" dat tai day + 1,5 pt (zone giam sat van khong co nhan 3 dong)
  $n5 = @($chuSd | Where-Object { $_.t -eq "ZONE $($n + 1)" }); $s20 = @($chuSd | Where-Object { $_.t -eq '20' })
  if ($n5.Count -ne 1 -or $s20.Count -lt 2) { -99; continue }
  $yd5 = $n5[0].p[1] - 1.5 * 33
  $soTren = @($chuSd | Where-Object { $_.t -match '^\d{2}$' -and $_.p[1] -lt $yd5 -and $_.p[1] -gt $yd5 - 15 * 33 })
  $p20 = @($s20 | Where-Object { $_.p[1] -lt $yd5 } | Sort-Object { $_.p[1] } -Descending)[0].p[1]
  if ($soTren.Count -eq 0) { -98 } else { [math]::Round((($soTren | ForEach-Object { $_.p[1] } | Measure-Object -Minimum).Minimum - 6 * 33 - $p20) / 33 - 20.2, 1) }
}
Kiem (@($hlTren).Count -eq 1 -and @($hlTren | Where-Object { $_ -lt 2 }).Count -eq 0) "so_do bc gian hang theo noi dung: ky hieu chi thi HL zone 4 cach day so hang tren >= 2 pt (pt: $($hlTren -join ', '))"
# Bang tinh nguon tinh tay (phu luc C TCVN 7568-14:2025, so lieu trang 11): IQ = 100 + (59 x 35 + 24 x 59) / 1000 = 103,481 mA;
# IA = 100 + 59 x 40 + 24 x 40 + 28 x 14,5 + 3 x 30 + 11 x 15 = 4081 mA; C20 = 1,25 x (0,103481 x 24 + 2 x 4,081 x 0,5) = 8,20568 Ah;
# IC = 1,25 x (0,103481 x 5 + 4,081 x 0,5) / 24 = 0,13322 A; IPSE = 0,103481 + 0,13322 = 0,2367 A (bang ghi 0.24).
$ng = if ($ksb) { $ksb.nguon }
$ngTa = (DocKq 'so_do_bc_ta').nguon
Kiem ($ngTa -and [math]::Abs($ngTa.c20_ah - 13.30693) -lt 1e-5 -and [math]::Abs($ngTa.ic_a - 0.133224) -lt 1e-6) "so_do bc ta 1 h: C20 13,30693 Ah, IC van 0,133224 A ($($ngTa | ConvertTo-Json -Compress))"
Kiem ($ng -and [math]::Abs($ng.ia_ma - 4081) -lt 1e-6 -and [math]::Abs($ng.iq_ma - 103.481) -lt 1e-6 -and [math]::Abs($ng.c20_ah - 8.20568) -lt 1e-6 -and
  [math]::Abs($ng.ic_a - 0.133224) -lt 1e-6 -and [math]::Abs($ng.ipse_a - 0.236705) -lt 1e-6) `
  "so_do bc bang tinh nguon dung trang 11: IA 4081 mA, IQ 103,481 mA, C20 8,20568 Ah, IC 0,133 A, IPSE 0,24 A (thay $($ng | ConvertTo-Json -Compress))"
$chuBang = if ($ksb -and $ksb.doc -and $ksb.doc.Count -gt 1) { @($ksb.doc[1].ds | ForEach-Object { $_.t }) } else { @() }
# Viec ke (1) 13/11: zone 4, 9 trang 11 dung dau bao khoi tren tran (S khung vuong, ma BC_KHOI_TRAN) -> bang ky hieu cot trai co dong rieng.
$chuKh = if ($ksb -and $ksb.doc -and $ksb.doc.Count -gt 3) { @($ksb.doc[3].ds | ForEach-Object { $_.t }) } else { @() }
Kiem (@($chuKh | Where-Object { $_ -like '*KH*I KI*U*TR*N TR*N*' }).Count -eq 1 -and $ksb.dem.BC_KHOI_TRAN -eq $null) `
  "so_do bc bang ky hieu co dong DAU BAO KHOI KIEU DIEM TREN TRAN (BC_KHOI_TRAN, zone 4, 9) ($($chuKh.Count) chu cot trai)"
Kiem ((@('4081', '8.20568', '103.481', '0.133', '0.24', '2360', '406', '(Kh*ng *ng k*)') | Where-Object { $p = $_; -not ($chuBang | Where-Object { $_ -like $p }) }).Count -eq 0) `
  "so_do bc bang tinh in so cham thap phan nhu trang 11: 4081, 8.20568, 103.481, 0.133, 0.24, 2360, 406, (Khong dang ke) ($($chuBang.Count) o chu)"
Kiem ($ksb -and $ksb.ok -eq $true -and $ksb.ve -gt 300 -and $ksb.dem.BC_KHOI -eq $ksd.dem.BC_KHOI -and $ksb.dem.BC_NHIET -eq $ksd.dem.BC_NHIET -and -not $ksb.dem.BC_DTCD -and
  -not $ksb.dem.BC_COI_DEN -and -not $ksb.dem.BC_CHI_THI -and -not $ksb.dem.SPR_CTDC) `
  "so_do bc trang 11 (12 zone, du phong, 5 lien dong, bang ky hieu, bang tinh): ve $($ksb.ve); block so do khong cong vao dem ($($ksb.dem | ConvertTo-Json -Compress))"
$lay = if ($ksb -and $ksb.doc) { @($ksb.doc[0].ds) } else { @() }
$nLay = { param($t) $x = @($lay | Where-Object { $_.l -eq $t }); if ($x.Count) { $x[0].n } else { 0 } }
Kiem ((& $nLay 'PCCC_SODO_DAY_TH') -ge 10 -and (& $nLay 'PCCC_SODO_DAY_TH_FR') -ge 16 -and (& $nLay 'PCCC_SODO_DAY_NGUON') -ge 8 -and (& $nLay 'PCCC_SODO_DAY_NGUON_FR') -eq 3) `
  "so_do bc moi loai day mot layer theo layer_so_do cua ma: zone 1-9 DAY_TH, bo day + zone van DAY_TH_FR, coi den DAY_NGUON, 2 nguon + mau DAY_NGUON_FR ($($lay | ForEach-Object { $_.l + '=' + $_.n }))"
$blk = if (Test-Path "$T\blk.txt") { @(Get-Content "$T\blk.txt") } else { @() }
$kieu = @($blk | Where-Object { $_ -match '^KIEU ' }); $blk = @($blk | Where-Object { $_ -notmatch '^KIEU ' })
$kn = if ($kieu.Count -eq 1) { $kieu[0].Split(' ') } else { @('', '0', '1') }
Kiem ([int]$kn[1] -gt 100 -and $kn[2] -eq '0') "so_do: moi MTEXT/TEXT tren layer PCCC_SODO* dung kieu chu PCCC_ARIAL co dau tieng Viet ($kieu)"
Kiem ($blk.Count -eq 2 -and $blk[0] -eq 'CIRCLE' -and $blk[1] -match '^LAYER 3 continuous$') `
  "so_do bc dung ky hieu cua ban ve: block BC_COI_DEN co san (1 CIRCLE) khong bi thu vien ghi de; layer day nguon co san giu mau 3, net Continuous ($($blk -join ' | '))"
Kiem ($ksbl -and $ksbl.ve -eq 0 -and @($ksbl.loi).Count -eq 2 -and $ksbl.loi[0].ly_do -match '26 .+toi_da 25' -and $ksbl.loi[1].ly_do -match 'toi_da') `
  "so_do bc: zone 26 dau bao > toi_da 25 bao loi; thieu toi_da bao loi; khong ve ($($ksbl.loi | ConvertTo-Json -Compress -Depth 3))"
$kbc2 = DocKq 'so_do_bc2'
$dc = { param($i) if ($kbc2 -and $kbc2.doc -and $kbc2.doc.Count -gt $i) { @($kbc2.doc[$i].ds) } else { @() } }
$c1 = @(& $dc 0); $c2 = @(& $dc 1); $c3 = @(& $dc 2); $c4 = @(& $dc 3)
$dong = { param($ds, $dau) @($ds | Where-Object { ($_.t -split "`r?`n")[0] -eq $dau } | ForEach-Object { , @($_.t -split "`r?`n") }) }
$lk = @(& $dong $c1 'T1 KARAOKE'); $lh = @(& $dong $c1 'T1 KHO'); $ld2 = @(& $dong $c2 'KHU B'); $l120 = @($c2 | Where-Object { $_.t -match ': 120 M' })
Kiem ($kbc2 -and $kbc2.ok -eq $true) "so_do bc: dem co DAY_BC (chep tu ket qua dem) bo qua day, khong bao loi ($($kbc2.loi | ConvertTo-Json -Compress -Depth 3))"
Kiem ($lk.Count -eq 1 -and $lk[0].Count -eq 3 -and $lk[0][1] -match '^DI.N T.CH B.O V.: 88\.11 M' -and $lk[0][2] -eq 'ZONE 1' -and
  $lh.Count -eq 1 -and $lh[0].Count -eq 2 -and $lh[0][1] -eq 'ZONE 2' -and $ld2.Count -eq 1 -and $ld2[0][1] -eq 'ZONE 2' -and
  $l120.Count -eq 1 -and @($l120[0].t -split "`r?`n").Count -eq 2) `
  "so_do bc: nhan duoi dien tro cuoi day nhu trang 11: khu vuc / DIEN TICH BAO VE: dt M2 / ZONE n; ghep ten tang + kv; thieu dt, thieu kv bo dong ($($c1 | ForEach-Object { $_.t -replace "`r?`n", ' / ' }))"
$yZ = { param($re) @($c3 | Where-Object { $_.t -match $re } | ForEach-Object { $_.p[1] }) }
$z1 = & $yZ '^ZONE 1$'; $z2 = & $yZ '^ZONE 2$'; $z3 = & $yZ '^ZONE 3$'; $dp = @($c3 | Where-Object { $_.t -eq 'ZONE 4 DU PHONG' })
Kiem ($z1.Count -eq 1 -and $z2.Count -eq 1 -and $z3.Count -eq 1 -and $z1[0] -lt $z2[0] -and $z2[0] -lt $z3[0] -and $dp.Count -eq 1 -and $dp[0].p[1] -gt $z1[0] -and $dp[0].p[1] -lt $z2[0] -and
  $dp[0].p[0] -lt 1700000 + 1000) "so_do bc: zone 1 duoi cung, xep len tren; dong du phong ben trai bo day giua zone 1 va 2 nhu trang 11 ($z1 / $z2 / $z3 / $($dp.p -join ','))"
$n21 = @($c2 | Where-Object { $_.t -eq '21' } | ForEach-Object { $_.p[1] }); $gs = @($c2 | Where-Object { $_.t -match '^VAN C.NG OS&Y' })
Kiem ($n21.Count -eq 1 -and $n21[0] -lt $z1[0] - 300 -and @($c2 + $c3 | Where-Object { $_.t -match '^x\d' }).Count -eq 0 -and $gs.Count -eq 1 -and $gs[0].t -match 'C.NG T.C D.NG CH.Y$') `
  "so_do bc: so luong ghi DUOI ky hieu; zone giam sat van ghi ten van OS&Y + cong tac dong chay ben phai ($n21 < $z1; $($gs.t -replace "`r?`n", ' / '))"
$ld = @($c4 | Where-Object { $_.t -eq 'LD THU' })
Kiem ($ld.Count -eq 1 -and $ld[0].p[0] -gt 1703900 -and $ld[0].p[1] -gt 43800 -and @($c1 + $c2 + $c3 + $c4 | Where-Object { $_.t -match '^[+-]\d\.\d{3}$|0\.000' }).Count -eq 0) `
  "so_do bc: lien dong di ngang sang phai tu canh tu (chu tren duong), khong cao do ($($ld.p -join ','))"
$ksm = DocKq 'so_do_m'
Kiem ($ksm -and $ksm.ok -eq $true -and $ksm.hop -and ($ksm.hop[2] - $ksm.hop[0]) -lt 50 -and ($ksm.hop[3] - $ksm.hop[1]) -lt 30) `
  "so_do ban ve don vi m: co chu nhan k, hop vai chuc m (thay $($ksm.hop -join ', '))"
$ksu = DocKq 'sua'
$dl = if ($ksu) { @($ksu.doc[0].ds) } else { @() }
$dLn = $dl | Where-Object { $_.loai -eq 'LWPOLYLINE' }; $dCh = $dl | Where-Object { $_.loai -eq 'MTEXT' }
Kiem ($ksu -and $ksu.sua -eq 4 -and $ksu.xoa -eq 0 -and @($ksu.loi).Count -eq 1 -and $ksu.loi[0].i -eq 5 -and $ksu.doc[0].n -eq 2 -and
  $dLn.mau -eq 1 -and $dLn.l -eq 'SUA_MOI' -and ($dLn.p[0] -join ',') -eq '5300500,200' -and ($dLn.p[1] -join ',') -eq '5301500,200' -and $dCh.t -eq 'MOI' -and $dLn.h -match '^[0-9A-F]+$') `
  "sua (Bot chat): doi 500,200 + l_moi + mau 1, doi chu MOI, doc gi dt tra handle; h sai bao loi ($($ksu | ConvertTo-Json -Compress -Depth 5))"
$kv = DocKq 'van'
Kiem ($kv -and $kv.ok -eq $true -and $kv.ve -eq 3 -and $kv.dem.SPR_VAN_OSY_DN100 -eq 2 -and $kv.dem.SPR_VAN_XK -eq 1) `
  "dat ma van moi: 2 SPR_VAN_OSY_DN100 + 1 SPR_VAN_XK, dem theo MA_VT (thay ve $($kv.ve), dem $($kv.dem | ConvertTo-Json -Compress))"
# PCCC_THEMBLOCK that bai o danh muc: thu vien DWG khong doi, khong file danh muc nao co ma moi
$out2 = DocRa 'kb2'
$kvd = DocKq 'vung_do'
$vd = if ($kvd) { @($kvd.vung_tu_dong) } else { @() }
# Lam gon vung (nguoi dung 16/11): cot goc 0,2 x 0,2 m lap vao vung (khac < 1 m): moi phong 5,8 x 4,8 = 27,84 m2, 4 dinh; thong nhau 55,88 m2.
Kiem ($kvd -and $vd.Count -eq 3 -and $vd[0].m2 -eq 55.88 -and $vd[1].m2 -eq 27.84 -and $vd[1].dinh -eq 4 -and $vd[2].m2 -eq 27.84 -and $vd[2].dinh -eq 4 -and
  ($vd[1].hop -join ',') -eq '100,100,5900,4900' -and ($vd[2].hop -join ',') -eq '6100,100,11900,4900') `
  "vung_tu_dong: bo truc (TRUC_T, CENTER tren NEN_A), cot hatch + cot polyline, noi o cua: 2 phong 27,84 m2 (khac cot lap); ho 500 thi 2 phong thong nhau 55,88 m2 ($($vd | ConvertTo-Json -Compress -Depth 3))"
Kiem ($kvd -and @($kvd.rai).Count -eq 2 -and @($kvd.loi).Count -eq 1 -and $kvd.loi[0].i -eq 4 -and $kvd.loi[0].ly_do -match '\[30000,30000\]: ') `
  "vung_tu_dong + rai l PCCC_VUNG: rai 2 phong; diem ngoai cong trinh bao loi ($($kvd.rai.n -join '/'), $($kvd.loi | ConvertTo-Json -Compress -Depth 3))"
Kiem ($out2 -match 'm2=27\.84 \(4 [\s\S]{0,400}PCCC_RAI SPR_DAU_DOWN n=\d+') 'PCCC_RAI bam diem trong phong khong co polyline: tu dung vung 27,84 m2 (4 dinh, khac cot lap) roi rai'
$vm = [regex]::Match($out2, 'layer VUNG_XANH[\s\S]*?trong (\d+) ph')
$vmXanh = ([regex]::Matches($vm.Value, 'm2=300 \(4 ')).Count; $vmDo = ([regex]::Matches($vm.Value, 'm2=150 \(4 ')).Count
Kiem ($vm.Success -and $vm.Groups[1].Value -eq '3' -and $vmXanh -eq 2 -and $vmDo -eq 1 -and $vm.Value -match 'layer VUNG_DO') "PCCC_RAI ban ve la 1 block, bam net mau xanh + do: dung dung 3 vung (2 x 300 + 150 m2), bo khung giay, o khung ten do layer khac ($($vm.Groups[1].Value) vung, xanh $vmXanh, do $vmDo)"
$vk = [regex]::Match($out2, 'File spec JSON: [^\r\n]*vung_khung\.json[\s\S]*?trong (\d+) ph')
Kiem ($vk.Success -and $vk.Groups[1].Value -eq '2' -and ([regex]::Matches($vk.Value, 'm2=80 \(4 ')).Count -eq 2) "PCCC_RAI Enter = moi phong (tu nhan tu tuong): khung giay chua 2 phong bi bo, rai dung 2 phong 80 m2 ($($vk.Groups[1].Value) vung)"
$krp = DocKq 'rai_phong'
$rp = if ($krp) { @($krp.rai) } else { @() }
Kiem ($krp -and $rp.Count -eq 2 -and $rp[0].vung -eq 2 -and $rp[0].n -eq 0 -and $rp[1].vung -eq 0 -and $rp[1].phong -eq 2 -and $rp[1].n -ge 2 -and
  @($krp.loi).Count -eq 1 -and $krp.loi[0].i -eq 2) `
  "spec rai_phong (= PCCC_RAI Enter moi phong): chi_vung dung 2 vung chua rai; lan 2 rai theo vung da co 2 phong; thieu hop bao loi ($($rp | ConvertTo-Json -Compress -Depth 3))"
$dm2 = Get-Content -Raw -Encoding UTF8 "$T\vat_tu.json" | ConvertFrom-Json
$dmGoc2 = Get-Content -Raw -Encoding UTF8 $fGoc | ConvertFrom-Json
Kiem ((Get-FileHash "$T\PCCC_Blocks.dwg").Hash -eq $bamTv -and $out2 -match 'VAN_TRUNG \S+ c. trong' -and $out2 -match 'kh\S+ng ghi \S+c' -and
  @($dm2.vat_tu | Where-Object { $_.ma -match '^VAN_(TRUNG|RO)$' }).Count -eq 0 -and @($dmGoc2.vat_tu | Where-Object { $_.ma -eq 'VAN_TRUNG' }).Count -eq 1 -and
  @($dmGoc2.vat_tu | Where-Object { $_.ma -eq 'VAN_RO' }).Count -eq 0) 'PCCC_THEMBLOCK: ma trung trong file goc, file goc chi doc: bao loi, PCCC_Blocks.dwg va danh muc khong doi'
Set-ItemProperty $fGoc IsReadOnly $false
# Viec 1: PCCC_RAI BC_KHOI khong hoi S, m2, cach tuong (chi hoi chieu cao tran, Enter), lay TCVN 7568-14 tu khoang_cach_rai.json: 30600 x 20400 ra 3 x 2 buoc 10200.
# Nguoi dung 16/11: tu dim sau khi rai, trung hang trung cot dim 1 lan: 3 cot + 2 tuong = 4 dim X, 2 hang + 2 tuong = 3 dim Y.
Kiem ($out2 -match 'PCCC_RAI BC_KHOI n=6 luoi=3x2 buoc=10200x10200 m2=104\.04 kt=7(\r|\n)') 'PCCC_RAI BC_KHOI: tri so TCVN 7568-14 tu file, khong hoi S, ra 3 x 2 buoc 10200; tu dim 1 chuoi X (4) + 1 chuoi Y (3)'
Kiem ($out2 -match 'PCCC_RAI BC_KHOI n=24 luoi=6x4 buoc=5100x5100 ') 'PCCC_RAI HeSo 50 (muc toi uu k, PCCC_BOTRI gui): cung phong ra 6 x 4 buoc 5100, gap 4 lan k = 100 %'
Kiem ($out2 -match 'PCCC_RAI BC_BEAM tia=2 buoc=10000 tuong=5000 kt=3') 'PCCC_RAI BC_BEAM (TCVN 7568-14 5.9.1.3.2): phong 30 x 20 m ra 2 tia song song canh dai, cach nhau 10 m, cach tuong 5 m; chuoi dim 5000/10000/5000'
Kiem ($out2 -match 'PCCC_RAI BC_KHOI n=6 luoi=3x2 buoc=10200x10200 m2=104\.04 \(xem') 'PCCC_RAI XemTruoc: dem 6 dau bao, bao (xem truoc, chua ve)'
Kiem ($out2 -match 'PCCC_RAI BC_NHIET n=6 luoi=3x2 buoc=4800x3600 ') 'PCCC_RAI Dam (5.9.2.1.5): dau nhiet buoc 7,2 x 0,7 = 5,04 m, phong 14,4 x 7,2 ra 3 x 2 (khong dam: 2 x 1)'
Kiem ($out2 -match 'PCCC_DAY DAY_BC thiet_bi=24 vong m=[\d.]+ zone=ZONE 1 m2=[1-9]') 'PCCC_DAY: day loop noi 24 dau bao cua phong HeSo 50, vong ve diem dau, nhan ZONE 1 + dien tich vung PCCC_VUNG'
Kiem ($out2 -match 'PCCC_DAY DAY_BC thiet_bi=24 m=[\d.]+ dtcd=1(\r|\n)') 'PCCC_DAY day ho: 1 dien tro cuoi day o mut, khong ghi zone'
Kiem ($out2 -match 'PCCC_TRUNG trung=1 thua=1') 'PCCC_TRUNG (CKC): 2 dau khoi trung diem ra 1 cum, 1 ban thua'
Kiem ($out2 -match 'PCCC_LOPCHUAN sai=1 sua=1') 'PCCC_LOPCHUAN (CKL, APL): dau khoi o layer 0 ve lai PCCC_BC'
Kiem ($out2 -match 'PCCC_DANHSO n=4\b') 'PCCC_DANHSO (AN): danh so 4 thiet bi'
Kiem ($out2 -match 'PCCC_XOAY n=4 goc=90' -and $out2 -match 'PCCC_TYLE n=4 he_so=2') 'PCCC_XOAY, PCCC_TYLE (MR, SCB): 4 block quanh diem chen'
Kiem ($out2 -match 'PCCC_DOIBLOCK n=4 BC_NHIET') 'PCCC_DOIBLOCK (SB): 4 dau khoi thanh dau nhiet'
Kiem ($out2 -match 'PCCC_CANDIM n=2') 'PCCC_CANDIM (AD): 2 dim dong ve mot moc'
Kiem ($out2 -match 'PCCC_DOIDN n=1 ONG_DN65') 'PCCC_DOIDN (DN): doan ong sang layer PCCC_ONG_DN65'
Kiem ($out2 -match 'xem_truoc=12' -and $out2 -match 'xoa_xem_truoc=12') 'XemTruoc ve tam 6 diem + 6 vong R tren PCCC_XEM_TRUOC, luot rai that sau xoa het 12'
Kiem ($out2 -match 'bo_loai_tru=1' -and $out2 -match 'PCCC_RAI BC_KHOI n=5 luoi=3x2') 'PCCC_LOAITRU: lo thang trum 1 diem luoi 3 x 2, con 5 dau bao'
Kiem ($out2 -match 'PCCC_KT phong=1 mu=0% diem_mu=0') 'PCCC_KT: phong rai k = 50 % phu kin'
Kiem ($out2 -match 'PCCC_KT ph\S+ng \d+: m2=4 [^\r\n]*=0 [^\r\n]*=100%') 'PCCC_KT: WC 2 x 2 m khong dau bao sat phong co dau bao: mu 100 % (khong tinh phu xuyen tuong)'
Kiem ($out2 -match 'khoang_dam nguong=9 lon=0 nho=2[\s\S]{0,1500}khoang_nho_chung n=1\b[\s\S]{0,600}khoang_nho_chung n=1\b') 'Khoang dam nho 2 phong cach 30 m: gom theo tung phong, moi phong 1 dau'
Kiem ($out2 -match 'khoang_dam nguong=4 lon=1 nho=0') 'Dam khong nhap tran: nguong 4 m2, khoang 6 m2 rai rieng'
$kin = DocKq 'rai_inch'; $kun = DocKq 'rai_unitless'
$kdl = DocKq 'dem_lon'; $krl = DocKq 'rai_lon'
Kiem ($kdl -and $kdl.doc[0].ds[0].n -ge 10000 -and $kdl.ms -ge 0) "DO: dem ca ban ve co 10 000 block noi that x 50 net: $($kdl.ms) ms"
Kiem ($krl -and $krl.rai[0].n -gt 1000 -and $krl.rai[0].ho -eq 0 -and $krl.ms -ge 0) "DO: rai vung da giac xien ~12 600 m2 s 3 m: n=$($krl.rai[0].n), $($krl.ms) ms"
Kiem ($kin -and $kin.rai[0].n -eq 6 -and [math]::Abs($kin.rai[0].bx - 401.57) -lt 0.1 -and $kin.don_vi -eq 'in') "INSUNITS 1 (inch): rai 30,6 x 20,4 m ra 6 dau, buoc 401,57 in ($($kin | ConvertTo-Json -Compress -Depth 4))"
Kiem ($kun -and $kun.rai[0].n -eq 6 -and $kun.don_vi -match '^mm') "INSUNITS 0: ban ve lon doan mm, bao don_vi ($($kun.don_vi))"
Kiem ($out2 -match 'PCCC_KT phong=1 mu=59\.5% diem_mu=952') 'PCCC_KT: phong 20 x 20 m, 1 dau khoi o tam, R 7,2 m: mu 59,5 % (952 / 1600 diem mau 0,5 m)'
Kiem ($out2 -match 'PCCC_TACHVUNG vung=2 m2=80\+120') 'PCCC_TACHVUNG (TZ): vung 20 x 10 m cat tai x = 8 m ra 80 + 120 m2'
Kiem ($out2 -match 'PCCC_KHUVUC vung=\d+ dat_ten=2 ') 'PCCC_KHUVUC (MZ): dat ten 2 vung'
Kiem ($out2 -match 'dich_ong_gio=1(\r|\n)[\s\S]{0,200}PCCC_RAI BC_KHOI n=6 luoi=3x2') 'Ong gio (layer ONG_GIO) trum 1 dau bao: dich ra ngoai bien, van 6 dau'
Kiem ($out2 -match 'o_x=1 [\s\S]{0,300}gach_cheo=1 [\s\S]{0,300}bo_phong=2 [\s\S]{0,2500}trong 6 ph') `
  'O X (lo thong tang) + hatch ANSI31 bo; cua 2 net 5 m, cung cua 4 m, cua khe chu T, goc hut 5 mm khep: 6 phong (khe 4 m khong cua van ho)'
Kiem ($out2 -match 'dam ky_hieu=3(\r|\n)[\s\S]{0,300}dam_sau=10 dam_nong=7[\s\S]{0,600}khoang_dam nguong=9 lon=5 nho=18[\s\S]{0,4000}khoang_nho_chung n=2\b') `
  'Khoang dam theo ky hieu b x h: 10 net dam sau giu, 7 net B2 (d = 0,3) bo; 4 khoang 50 m2 + phong B phang rai tung khoang, 18 khoang 4 m2 gom 2 dau'
Kiem ($out2 -match 'dam ky_hieu=0 d_chung=0.3[\s\S]{0,300}dam_sau=0 dam_nong=1[\s\S]{0,600}khoang_dam nguong=9 lon=1 nho=0') `
  'Dam khong ky hieu: hoi co chung 250x300 (d = 0,3) -> bo dam, phong 10 x 10 m rai nhu tran phang'
Kiem ($out2 -match 'tung_dam d=0.6 m: 1 [\s\S]{0,800}tung_dam d=0.25 m: 1 [\s\S]{0,300}dam ky_hieu=0 tung_dam=2[\s\S]{0,300}dam_sau=2 dam_nong=0[\s\S]{0,600}khoang_dam nguong=9 lon=2 nho=0') `
  'TungDam: line tim dam 400x600 doi ra 2 mep (+-200, mep dam = tuong) chia 2 khoang, line 200x250 bo (khong lam tuong, khong chia khoang)'
# Y tu video VPTTOOL 16/11: ghi m2 giua tung khoang, dau X o khoang duoi nguong (layer PCCC_KHOANG_M2); tat bang kd_ghi_m2 = Khong trong cai_dat.json.
Kiem ($out2 -match 'khoang_dam nguong=9 lon=5 nho=18[\s\S]{0,8000}ghi_khoang=23 dau_x=18 bo_nho_1m2=0' -and $out2 -match 'khoang_dam nguong=9 lon=0 nho=2[\s\S]{0,3000}ghi_khoang=2 dau_x=2 ') `
  'Ghi m2 tung khoang: 5 khoang lon + 18 khoang 4 m2 ghi 23 chu, 18 dau X; 2 khoang nho 2 phong: 2 chu, 2 dau X'
Kiem ($out2 -match 'PCCC_RAI BC_KHOI n=4 luoi=2x2 buoc=10000x10000 m2=100[\s\S]{0,600}PCCC_KT phong=1 mu=0% diem_mu=0[\s\S]{0,80}Command: PCCC_TACHVUNG') `
  'Vung tron PCCC_VUNG (CIRCLE r 10 m): PCCC_RAI 2 x 2 buoc 10 m trong vong tron, PCCC_KT phu kin'
$moi = if (Test-Path "$T\moi.txt") { Get-Content -Raw "$T\moi.txt" } else { '' }
Kiem ($moi -match 'XEM 0' -and $moi -match 'BEAM 2' -and $moi -match 'TIA 4') "XemTruoc khong chen block, BC_BEAM 2 block + 4 net PCCC_BC_TIA: $($moi -replace '\s+', ' ')"

# --- Kien truc (goi A 14/11): tuong, vach, cua, kt_chuoi, vung_tu_dong tren phong ve bang tuong; lenh PCCC_TRUC, PCCC_TUONG, PCCC_CUA, PCCC_ADIM, PCCC_CDIM ---
# Phong 6000 x 4000 (tim), tuong 200 kin + vach 100 o x 4000 (2 dau cham tim tuong ngoai), cua 900 tuong duoi, cua 800 tren vach.
# Mat trong: phong trai 3850 x 3800 = 14,63 m2, phong phai 1850 x 3800 = 7,03 m2; ho 500 < cua 900 thi phong trai ho ra ngoai: bao loi.
# kt_chuoi luoi 4 cot x 3 hang (1 diem lech 5 mm): phuong tu nhan X (qua o tren) ra 3 dim; phuong y ra 2 dim.
$ktG = @(1000, 4000, 7000, 10000) | ForEach-Object { $x = $_; @(10000, 12000, 14000) | ForEach-Object { , @($x, $_) } }
$ktG[3] = @(4005, 10000)
$ktP = ConvertTo-Json -Compress $ktG
('{"ops":[{"op":"tuong","p":[[0,0],[6000,0],[6000,4000],[0,4000]],"kin":true},{"op":"tuong","vach":true,"p":[[4000,0],[4000,4000]]},' +
 '{"op":"cua","p":[3000,0],"w":900,"ve":[3000,2000]},{"op":"cua","p":[4000,2000],"w":800,"ve":[5000,2000],"mo":"phai"},' +
 '{"op":"kt_chuoi","p":[[0,0],[4000,0],[6000,0],[6000,4000]],"qua":[0,-1000]},{"op":"kt_chuoi","p":[[0,0],[0,4000]],"phuong":"y","qua":[-1000,0]},' +
 '{"op":"vung_tu_dong","cach":"cu","p":[[2000,2000]],"ho":500,"l":"VUNG_X"},{"op":"vung_tu_dong","cach":"cu","p":[[2000,2000],[5000,2000]]},' +
 '{"op":"kt_chuoi","l":"DIM_C","p":' + $ktP + ',"qua":[0,16000]},{"op":"kt_chuoi","l":"DIM_D","p":' + $ktP + ',"phuong":"y"},' +
 '{"op":"doc","gi":"layer","l":"DIM*"},{"op":"doc","gi":"layer","l":"CUA"},{"op":"anh","hop":[-2500,-2500,8000,5500],"rong":800}]}') | Set-Content -Encoding ascii "$T\kt.json"
# ADIM: luoi BC_KHOI 3 cot x 4 hang (1 dau lech 3 mm), 2 moc tuong x 19500 / 28500 -> 5 moc, 4 dim; CDIM them 1 (diem trung moc cuoi bo qua);
# ADIM lan 2 khong moc tuong, phuong Y -> 3 dim. Tat ca tren layer hien hanh ADIM_L.
$adG = @(21000, 24000, 27000) | ForEach-Object { $x = $_; @(11000, 13000, 15000, 17000) | ForEach-Object { , @($x, $_) } }
$adG[5] = @(24003, 13000)
('{"ops":[{"op":"dat","ma":"BC_KHOI","p":' + (ConvertTo-Json -Compress $adG) + '}]}') | Set-Content -Encoding ascii "$T\kt_dat.json"
'{"ops":[{"op":"doc","gi":"layer","l":"ADIM_L"},{"op":"vung_tu_dong","p":[[43000,2000]]}]}' | Set-Content -Encoding ascii "$T\kt_tay.json"
# Lam gon vung (nguoi dung 16/11, test bao chay.dwg): phong 20 x 15 m co hoc tran 400 sau, buoc tuong 150, khac cot 400 x 400 goc, go cung cua 40,
# loi thang 3 x 3 m goc duoi trai. Vung ra 6 dinh: lap khac nho (< 1 m) ra duong ngoai, giu loi thang: 20 x 15 - 3,15 x 3 = 290,55 m2.
('{"goc":[200000,0],"ops":[{"op":"net","l":"KT_A","kin":true,"p":[[3150,0],[10000,0],[10050,40],[10150,40],[10200,0],[19600,0],[19600,400],[20000,400],' +
 '[20000,15000],[12000,15000],[12000,14600],[6000,14600],[6000,15000],[0,15000],[0,8000],[150,8000],[150,3000],[3150,3000]]},' +
 '{"op":"vung_tu_dong","p":[[10000,8000]]},' +
 # Vung PCCC_VUNG ve tay ve dung diem dau nhung khong khep (Closed = 0, nguoi dung 16/11): van la vung kin.
 '{"op":"net","l":"PCCC_VUNG","p":[[30000,0],[50000,0],[50000,15000],[30000,15000],[30000,0]]},{"op":"doc","gi":"vung","hop":[29000,-1000,51000,16000]},' +
 # doc "cat":true (27/11, TESTBCHAY T2 tuong ngan WC 349515..349715 dai qua hop soi): mac dinh chi tron hop nen bo sot tuong, cat thi thay.
 '{"op":"net","l":"KT_CAT","kin":true,"p":[[60000,0],[60200,0],[60200,6000],[60000,6000]]},' +
 '{"op":"doc","gi":"dt","l":"KT_CAT","hop":[59500,2000,60700,3000]},{"op":"doc","gi":"dt","l":"KT_CAT","hop":[59500,2000,60700,3000],"cat":true},' +
 # doc vung "du_dinh" (cong_vung.cjs 18/12): vung 16 dinh (8 x 6 m tru 3 khac 1 x 1 = 45 m2): mac dinh 12 dinh + "dinh":16, du_dinh tra du 16.
 '{"op":"net","l":"PCCC_VUNG","kin":true,"p":[[70000,20000],[78000,20000],[78000,26000],[77000,26000],[77000,25000],[76000,25000],[76000,26000],[75000,26000],' +
 '[75000,25000],[74000,25000],[74000,26000],[73000,26000],[73000,25000],[72000,25000],[72000,26000],[70000,26000]]},' +
 '{"op":"doc","gi":"vung","hop":[69000,19000,79000,27000]},{"op":"doc","gi":"vung","hop":[69000,19000,79000,27000],"du_dinh":true}]}') |
  Set-Content -Encoding ascii "$T\gon.json"
@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kt.dwg`"",
  'PCCC_SPEC', "$T\kt.json", 'PCCC_SPEC', "$T\kt_dat.json", '-LAYER', 'M', 'ADIM_L', '', '_.ZOOM', '_E', 'OSMODE', '0',
  'PCCC_ADIM', '', 'W', '19000,9000', '30000,20000', '', '19500,10000', '28500,10000', '', '20000,19000',
  'PCCC_CDIM', '30000,19000', '30000,25000', '',
  'PCCC_ADIM', 'Block', 'W', '19000,9000', '30000,20000', '', '', 'Y', '18000,12000', '-LAYER', 'S', '0', '',
  'PCCC_ADIMMOC', '1', '19500,10000', 'PCCC_ADIMMOC', '2', '28500,10000', 'PCCC_ADIM', 'Block', 'W', '19000,9000', '30000,20000', '', 'X', '20000,21000',
  '_.MLINE', '60000,0', '63000,0', '64000,0', '', '_.ZOOM', '_E', 'PCCC_ADIM', 'Mline', 'W', '59000,-1000', '65000,1000', '', '', 'X', '60000,-2000',
  'PCCC_TRUC', '6000,6000,4500', '5000', '-30000,0',
  'PCCC_TUONG', '', '', '40000,0', '46000,0', '46000,4000', '40000,4000', 'D',
  'PCCC_CUA', '43000,0', '', '43000,2000', '',
  'PCCC_SPEC', "$T\kt_tay.json", 'PCCC_SPEC', "$T\gon.json",
  # PCCC_DAYBC (nguoi dung 16/11): he thuong luoi 3 x 3 + nut nhan + 2 chuong, tu bam (8000,-3000); he dia chi 6 dau thuong + 2 dau dia chi + ZM + CM + nut nhan
  # + 2 chuong + tu BC_TT trong vung chon; he dia chi chon nhom he thuong (khong ZM) thi bao loi.
  'PCCC_DAT', 'BC_KHOI', '302000,2000', '308000,2000', '314000,2000', '302000,8000', '308000,8000', '314000,8000', '302000,14000', '308000,14000', '314000,14000', '',
  'PCCC_DAT', 'BC_NUTAN', '316500,500', '', 'PCCC_DAT', 'BC_CHUONG', '316500,1500', '300000,16000', '',
  'PCCC_DAT', 'BC_KHOI', '332000,2000', '338000,2000', '344000,2000', '332000,8000', '338000,8000', '344000,8000', '',
  'PCCC_DAT', 'BC_KHOI_DC', '332000,14000', '338000,14000', '', 'PCCC_DAT', 'BC_ZM', '346500,500', '', 'PCCC_DAT', 'BC_CM', '347500,500', '',
  'PCCC_DAT', 'BC_NUTAN', '346500,9000', '', 'PCCC_DAT', 'BC_CHUONG', '346500,10000', '330000,15000', '', 'PCCC_DAT', 'BC_TT', '338000,-3000', '', '_.ZOOM', '_E',
  'PCCC_DAYBC', 'Thuong', 'W', '299000,-1000', '317000,17000', '', '308000,-3000',
  'PCCC_DAYBC', 'DiaChi', 'W', '329000,-4000', '348000,17000', '',
  'PCCC_DAYBC', 'DiaChi', 'W', '299000,-1000', '317000,17000', '', '308000,-3000',
  # Nguoi dung 16/11 (anh rai linh tinh): ban ve mm de INSUNITS 1 (inch) -> PCCC_RAI tu doi ve mm truoc khi rai (kho 378 000 don vi = 9,6 km neu la inch).
  '_.ZOOM', '_E', 'INSUNITS', '1', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '199000,-1000', '221000,16000', '', '',
  '_.QSAVE') -join "`r`n" | Set-Content -Encoding ascii "$T\kb3.scr"
$p3 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb3.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb3.out.txt"
if (-not $p3.WaitForExit(180000)) { Stop-Process -Id $p3.Id -Force; throw "accoreconsole qua 3 phut (kien truc): $T\kb3.out.txt" }
$out3 = DocRa 'kb3'
$kk = DocKq 'kt'
$vk = if ($kk) { @($kk.vung_tu_dong) } else { @() }
$nDim = @{}; if ($kk -and $kk.doc) { foreach ($d in @($kk.doc[0].ds)) { $nDim[$d.l] = $d.n } }
Kiem ($kk -and $vk.Count -eq 2 -and $vk[0].m2 -eq 14.63 -and $vk[0].dinh -eq 4 -and $vk[1].m2 -eq 7.03 -and $vk[1].dinh -eq 4) `
  "tuong + vach + cua: vung_tu_dong dung 2 phong 14,63 / 7,03 m2, 4 dinh ($($vk | ConvertTo-Json -Compress -Depth 3))"
Kiem ($kk -and $kk.loi -and @($kk.loi).Count -eq 1 -and $kk.loi[0].i -eq 6) "cua 900 > ho 500: phong ho, vung_tu_dong bao loi ($($kk.loi | ConvertTo-Json -Compress -Depth 3))"
Kiem ($kk -and $kk.xoa -eq 3 -and $kk.doc[1].ds[0].n -eq 4) "cua: thay 3 polyline tuong (2 vong tuong ngoai + vach), 2 canh + 2 cung tren CUA (xoa $($kk.xoa))"
Kiem ($nDim['DIM'] -eq 3 -and $nDim['DIM_C'] -eq 3 -and $nDim['DIM_D'] -eq 2) "kt_chuoi: luoi 4 x 3 lech 5 mm phuong X ra 3 dim, Y ra 2 dim, khong dim 0 ($($nDim | ConvertTo-Json -Compress))"
$fk = if ($kk) { [string]@($kk.anh)[0] }
Kiem ($fk -and (Test-Path $fk) -and (DocAnh $fk).mau -gt 1) "anh phong tuong + cua + chuoi dim: $fk"
$kt2 = DocKq 'kt_tay'
Kiem ($out3 -match 'PCCC_ADIM n=4 phuong=X moc=5' -and $out3 -match 'PCCC_CDIM n=1' -and $out3 -match 'PCCC_ADIM n=3 phuong=Y' -and $kt2 -and $kt2.doc[0].ds[0].n -eq 8) `
  'PCCC_ADIM quet luoi 3 x 4 + 2 moc tuong ra 4 dim (1 cot 1 moc), CDIM noi 1, ADIM phuong Y ra 3 dim'
Kiem ($out3 -match 'PCCC_ADIM n=2 phuong=X moc=3') 'PCCC_ADIM loc Mline (spec ADIM buoc 3): mline 3 dinh ra 2 dim'
Kiem ($out3 -match 'PCCC_ADIMMOC 2 X=28500 Y=10000' -and ([regex]::Matches($out3, 'PCCC_ADIM n=4 phuong=X moc=5 \(\d+ diem, 2 moc tuong\)')).Count -eq 2) `
  'PCCC_ADIMMOC: 2 moc tuong bam truoc, PCCC_ADIM khong hoi lai, ra cung 4 dim nhu khi go moc trong lenh'
Kiem ($out3 -match 'PCCC_TRUC 4x2 truc ve=' -and $out3 -match 'PCCC_TUONG tuong d=200 ve=2' -and $out3 -match 'PCCC_CUA ve=\d+ thay=2' -and
  $kt2 -and @($kt2.vung_tu_dong).Count -eq 1 -and $kt2.vung_tu_dong[0].m2 -eq 22.04) `
  "PCCC_TRUC, PCCC_TUONG (kin), PCCC_CUA: phong 5800 x 3800 = 22,04 m2 dung duoc vung ($($kt2.vung_tu_dong | ConvertTo-Json -Compress -Depth 3))"
$kgon = DocKq 'gon'
Kiem ($kgon -and @($kgon.vung_tu_dong).Count -eq 1 -and $kgon.vung_tu_dong[0].dinh -eq 6 -and $kgon.vung_tu_dong[0].m2 -eq 290.55) `
  "Lam gon vung (nguoi dung 16/11): hoc tran, buoc tuong, khac cot, go cua lap ra duong ngoai, giu loi thang: 6 dinh 290,55 m2 ($($kgon.vung_tu_dong | ConvertTo-Json -Compress -Depth 3))"
$vgKin = @(if ($kgon -and $kgon.doc) { $kgon.doc[0].ds })  # @() ngoai: if tra 1 phan tu thi PowerShell 5 bo mang
Kiem ($vgKin.Count -eq 1 -and $vgKin[0].m2 -eq 300) "PCCC_VUNG ve ve dung diem dau ma Closed = 0 van la vung kin 300 m2 ($($vgKin | ConvertTo-Json -Compress -Depth 3))"
Kiem ($kgon -and @($kgon.doc).Count -eq 5 -and $kgon.doc[1].n -eq 0 -and $kgon.doc[2].n -eq 1) `
  "doc cat:true tra tuong dai vuot hop soi, mac dinh (tron hop) khong tra ($(if ($kgon) { $kgon.doc | ConvertTo-Json -Compress -Depth 2 }))"
$v16 = @(if ($kgon -and @($kgon.doc).Count -eq 5) { $kgon.doc[3].ds; $kgon.doc[4].ds })
Kiem ($v16.Count -eq 2 -and @($v16[0].p).Count -eq 12 -and $v16[0].dinh -eq 16 -and @($v16[1].p).Count -eq 16 -and $null -eq $v16[1].dinh -and $v16[1].m2 -eq 45) `
  "doc vung 16 dinh: mac dinh 12 dinh + dinh 16, du_dinh tra du 16 dinh, 45 m2 ($(@($v16 | ForEach-Object { '' + @($_.p).Count + '/' + $_.dinh + '/' + $_.m2 }) -join ' '))"
Kiem ($out3 -match 'PCCC_DAYBC he=thuong tin_hieu=10 m=[\d.]+ dtcd=1 chuong=2 m_chuong=[\d.]+ xeo=0') `
  'PCCC_DAYBC he thuong: 1 duong qua 9 dau bao + nut nhan, 1 dien tro cuoi day, chuong 1 duong rieng, khong doan xeo'
Kiem ($out3 -match 'PCCC_DAYBC he=dia_chi tin_hieu=9 m=[\d.]+ dtcd=1 chuong=2 m_chuong=[\d.]+ vong=4 m_vong=[\d.]+ xeo=0 \(t') `
  'PCCC_DAYBC he dia chi: mach vong tu BC_TT qua 2 dau dia chi + ZM + CM; 7 thiet bi thuong ve ZM (1 dien tro), 2 chuong ve CM, khong doan xeo'
$mInch = [regex]::Match($out3, 'don_vi_doi=1->4[\s\S]{0,1500}?PCCC_RAI BC_KHOI n=(\d+) ')
Kiem ($mInch.Success -and [int]$mInch.Groups[1].Value -ge 2 -and [int]$mInch.Groups[1].Value -le 8) `
  "INSUNITS 1 tren ban ve mm: PCCC_RAI tu dat INSUNITS 4 roi rai phong 20 x 15 m ra vai dau (thay $($mInch.Groups[1].Value); truoc sua: hang tram dau)"
Kiem ($out3 -match 'L\S+i: 10 [^\r\n]{0,40}module ZM') 'PCCC_DAYBC he dia chi khong co ZM ma co dau bao thuong: bao loi, khong ve'

# --- Nguoi dung 16/11 (rai "do" sau khi chep net PCCC_VUNG huong dan, block ca to co hinh chi tiet): 2 phong 15 x 20 m (tuong layer TUONG),
# 1 phong chi tiet 3 x 3 m cach xa 70 m, phong trai da co polyline PCCC_VUNG ve san (khong chon). Enter moi phong: bo cum chi tiet,
# phong trai rai theo vung ve san (khong ve chong), phong phai tu dung; 2 x 4 dau. Luoi 2 x 2 khong lech: moi phong 1 chuoi X (3) + 1 chuoi Y (3).
('{"ops":[{"op":"net","l":"TUONG","p":[[0,0],[30000,0],[30000,20000],[0,20000]],"kin":true},{"op":"net","l":"TUONG","p":[[15000,0],[15000,20000]]},' +
 '{"op":"net","l":"TUONG","p":[[100000,0],[103000,0],[103000,3000],[100000,3000]],"kin":true},' +
 '{"op":"net","l":"PCCC_VUNG","p":[[0,0],[15000,0],[15000,20000],[0,20000]],"kin":true}]}') | Set-Content -Encoding ascii "$T\cum.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\cum.dwg`"", 'PCCC_SPEC', "$T\cum.json", '_.ZOOM', '_E',
  '(setq ss (ssget "X" (list (cons 8 "TUONG"))))', 'PCCC_RAI', 'BC_KHOI', '', '', '!ss', '', '', '', '_.QSAVE') -join "`r`n") | Set-Content -Encoding ascii "$T\kb4.scr"
$p4 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb4.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb4.out.txt"
if (-not $p4.WaitForExit(180000)) { Stop-Process -Id $p4.Id -Force; throw "accoreconsole qua 3 phut (cum phong): $T\kb4.out.txt" }
$out4 = DocRa 'kb4'
$n4 = 0; foreach ($mm in [regex]::Matches($out4, 'PCCC_RAI BC_KHOI n=(\d+) luoi=2x2 [^\r\n]* kt=(\d+)')) { if ($mm.Groups[2].Value -eq '6') { $n4 += [int]$mm.Groups[1].Value } }
Kiem ($out4 -match 'bo_cum=1 phong=1 ' -and $out4 -match 'theo_vung_co_san=1 ' -and ([regex]::Matches($out4, 'V\S+ng t\S+ d\S+ng m2=300 ')).Count -eq 1 -and $n4 -eq 8) `
  "Enter moi phong: bo cum chi tiet xa, phong co PCCC_VUNG ve san rai theo vung do khong ve chong, 2 phong x 4 dau, moi phong 6 dim (n=$n4)"

# --- Sua 6 loi lo ra o tang 8 KOCHAM 16/11 (07_CAD/00_QUAN_LY_DU_AN/TIEN_DO.md): moi loi mot ca, cung mot ban ve ---
'{"ops":[{"op":"vung_tu_dong","p":[[12000,5000]],"l":"TAM"}]}' | Set-Content -Encoding ascii "$T\vtd6.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\sua6.dwg`"", 'OSMODE', '0',
  # 1: phong 20 x 15 m tuong layer TUONG, loi thang 5 x 5 m goc tren trai: tuong TUONG nam trong block CORE1 chen tren layer HANA_FURNITURE
  #    (truoc sua: block layer noi that bo ca net tuong ben trong, PCCC_RAI gop loi vao phong = 300 m2; vung_tu_dong cung vay)
  '-LAYER', 'M', 'TUONG', '', '_.RECTANG', '0,0', '20000,15000', 'PLINE', '0,10000', '5000,10000', '5000,15000', '0,15000', 'C',
  '-BLOCK', 'CORE1', '0,0', 'L', '', '-LAYER', 'M', 'HANA_FURNITURE', '', '-INSERT', 'CORE1', '0,0', '1', '', '0', '-LAYER', 'S', '0', '',
  '_.ZOOM', 'W', '-1000,-1000', '21000,16000', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '-500,-500', '20500,15500', '', '', '12000,5000', '',
  'PCCC_SPEC', "$T\vtd6.json",
  # 2: PCCC_ONG tu hoi diem (truoc sua: SendStringToExecute PLINE, trong .scr toa do bi doc thanh lenh "Unknown command")
  'PCCC_ONG', 'ONG_DN50', '100000,0', '105000,0', '105000,3000', '',
  # 3: vung A 10 x 6 m (4 dau UP), vung B cach 2 m (2 dau UP), vung C sat A 0,2 m (1 dau DOWN, nhu WC); khung W lay ca 7 dau -> giu 4 dau cua A
  '-LAYER', 'M', 'PCCC_VUNG', '', '_.RECTANG', '200000,0', '210000,6000', '_.RECTANG', '200000,8000', '210000,11000', '_.RECTANG', '210200,0', '213000,6000',
  '-LAYER', 'S', '0', '', 'PCCC_DAT', 'SPR_DAU_UP', '202500,1500', '207500,1500', '202500,4500', '207500,4500', '',
  'PCCC_DAT', 'SPR_DAU_UP', '202500,9500', '207500,9500', '', 'PCCC_DAT', 'SPR_DAU_DOWN', '211600,3000', '',
  'PCCC_ONG', 'ONG_DN50', '199000,-1000', '214000,-1000', '', '_.ZOOM', 'W', '198000,-2000', '215000,12000',
  'PCCC_TUYEN', 'ONG_DN25', 'W', '199000,-500', '214000,12000', '', 'L', '205000,3000',
  # 4 + 6: vung ve san 12 x 6 m, dam B1 (300x600) doc x = 4, 8 m, ngang y = 3 m -> 6 khoang 4 x 3 m, moi khoang 1 dau; dim chung tren vung
  #    (truoc sua: co vung ve san thi khong chia khoang, 1 vung 2 dau; dim tung khoang 6 x 4 = 24)
  '-LAYER', 'M', 'PCCC_VUNG', '', '_.RECTANG', '300000,0', '312000,6000', '-LAYER', 'M', 'DAM', '',
  '_.LINE', '304000,0', '304000,6000', '', '_.LINE', '308000,0', '308000,6000', '', '_.LINE', '300000,3000', '312000,3000', '',
  '_.TEXT', '304300,4500', '250', '0', 'B1 (300x600)', '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '299000,-1000', '313000,7000',
  'PCCC_RAI', 'BC_KHOI', 'Dam', '3.5', '', 'W', '299500,-500', '312500,6500', '', '', '304000,1000', '',
  # 5: sanh 4 x 3 m, van phong 9,7 x 14 m (cach sanh 0,3 m), dai tren loi 4 x 6 m; loi 4 x 5 m giua sanh va dai khong co vung.
  #    Tu o sanh, dau bao o dai va van phong: duong gay goc tu -> dai cat loi, phai vong qua van phong
  '-LAYER', 'M', 'PCCC_VUNG', '', '_.RECTANG', '400000,0', '404000,3000', '_.RECTANG', '404300,0', '414000,14000', '_.RECTANG', '400000,8000', '404000,14000',
  '-LAYER', 'S', '0', '', 'PCCC_DAT', 'BC_KHOI', '402000,11000', '409000,7000', '', '_.ZOOM', 'W', '399000,-1000', '415000,15000',
  'PCCC_DAYBC', 'Thuong', 'C', '399500,-500', '414500,14500', '', '401000,1500',
  # 7 (nguoi dung 16/11: loi thang, sanh thang may, buong thang, WC khong dat dau bao): 4 phong 15 / 5 / 5 / 5 x 10 m; chu "SANH THANG MAY",
  #    block BON_CAU, chu "THANG BO". Enter moi phong: chi rai phong 150 m2, bo 3 phong 50 m2
  '-LAYER', 'M', 'TUONG', '', '_.RECTANG', '500000,0', '530000,10000', '_.LINE', '520000,0', '520000,10000', '', '_.LINE', '525000,0', '525000,10000', '',
  '_.LINE', '515000,0', '515000,10000', '', '-LAYER', 'S', '0', '', '_.TEXT', '516000,5000', '250', '0', 'SANH THANG MAY', '-LAYER', 'S', 'TUONG', '',
  '-LAYER', 'S', '0', '', '_.CIRCLE', '522500,5000', '300', '-BLOCK', 'BON_CAU', '522500,5000', 'L', '', '-INSERT', 'BON_CAU', '522500,5000', '1', '', '0',
  '_.TEXT', '526000,5000', '250', '0', 'THANG BO', '_.ZOOM', 'W', '499000,-1000', '531000,11000',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '499500,-500', '530500,10500', '', '', '',
  # 8 (nguoi dung 16/11: d = h dam - day san): vung 12 x 6 m, luoi dam B2 (250x400), san 120 -> d = 0,28 <= 0,3: bo dam, khong chia khoang
  '-LAYER', 'M', 'PCCC_VUNG', '', '_.RECTANG', '600000,0', '612000,6000', '-LAYER', 'M', 'DAM', '',
  '_.LINE', '604000,0', '604000,6000', '', '_.LINE', '608000,0', '608000,6000', '', '_.LINE', '600000,3000', '612000,3000', '',
  '_.TEXT', '604300,4500', '250', '0', 'B2 (250x400)', '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '599000,-1000', '613000,7000',
  'PCCC_RAI', 'BC_KHOI', 'Dam', 'DaySan', '120', '4.5', '', 'W', '599500,-500', '612500,6500', '', '', '604000,1000', '',
  # 9 (nguoi dung 17/11: nhan KOCHAM "DS 1400X250" that la rong 1400 cao 700): vung 12 x 6 m, luoi dam nhan "DS 700X300" (so lon = h: 0,7, sau).
  #    SuaDam: net x = 704 m nhap 300x250 (nong, bo du nhan ghi sau), net x = 707 m nhap 1400x700 (doc dung b x h: d = 0,7, khong phai 1,4) -> 4 khoang
  #    7 x 3 / 5 x 3 m (khong 4 x 3 m de khoi lan voi dem cua loi 4)
  '-LAYER', 'M', 'PCCC_VUNG', '', '_.RECTANG', '700000,0', '712000,6000', '-LAYER', 'M', 'DAM', '',
  '_.LINE', '704000,0', '704000,6000', '', '_.LINE', '707000,0', '707000,6000', '', '_.LINE', '700000,3000', '712000,3000', '',
  '_.TEXT', '704300,4500', '250', '0', 'DS 700X300', '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '699000,-1000', '713000,7000',
  'PCCC_RAI', 'BC_KHOI', 'Dam', '4.5', '', 'W', '699500,-500', '712500,6500', '', '', '704000,1000', 'SuaDam', '704000,1000', '300x250', '707000,1000', '1400x700', '', '',
  # 10 (nguoi dung 17/11, tang 8 KOCHAM: sanh thang may khong ghi chu "SANH"): van phong 10 x 10 m, dai trai 5 m chia 3 phong: duoi 20 m2,
  #    giua 15 m2 (sanh), tren 15 m2 la gieng co block THANG_MAY. Enter moi phong: bo gieng + sanh (sat gieng 0,3 m), rai van phong 100 + phong 20 m2
  '-LAYER', 'M', 'TUONG', '', '_.RECTANG', '800000,0', '815000,10000', '_.LINE', '805000,0', '805000,10000', '',
  '_.LINE', '800000,4000', '805000,4000', '', '_.LINE', '800000,7000', '805000,7000', '', '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '799000,-1000', '816000,11000',
  '_.RECTANG', '800300,7300', '804700,9700', '_.LINE', '800300,7300', '804700,9700', '', '-BLOCK', 'THANG_MAY', '800000,7000', 'W', '800200,7200', '804800,9800', '',
  '-INSERT', 'THANG_MAY', '800000,7000', '1', '', '0', '_.ZOOM', 'W', '799000,-1000', '816000,11000',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '799500,-500', '815500,10500', '', '', '',
  # 11 (nguoi dung 17/11: vung la PHONG, dam chi chia khoang ben trong): phong tuong 12 x 6 m, dam B1 (300x600) doc x = 904, 908 m, Enter moi phong
  #    -> 1 vung 72 m2 tren PCCC_VUNG (truoc sua: 3 vung 24 m2), 3 khoang tren PCCC_KHOANG_M2
  '-LAYER', 'M', 'TUONG', '', '_.RECTANG', '900000,0', '912000,6000', '-LAYER', 'M', 'DAM', '',
  '_.LINE', '904000,0', '904000,6000', '', '_.LINE', '908000,0', '908000,6000', '',
  '_.TEXT', '904300,4500', '250', '0', 'B1 (300x600)', '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '899000,-1000', '913000,7000',
  'PCCC_RAI', 'BC_KHOI', 'Dam', '3.5', '', 'C', '899500,-500', '912500,6500', '', '', '904000,1000', '', '',
  # 12 (nguoi dung 17/11, file KOCHAM: truc ve bang net lien, khong co layer tuong; "ngoai duong truc thi khong phan vung"): phong 19,8 x 9,8 m
  #    layer KT, truc net lien layer 0 (y 0 / 5 / 10 m, x 0 / 10 / 20 m) co block KI_HIEU_TRUC (vong + chu) o dau; phong nho 6 x 1,4 m duoi truc y = 0.
  #    Truoc sua: truc cat phong thanh 6 vung, phong ngoai truc cung rai. Nay: 1 vung 194,04 m2, bo phong ngoai truc
  '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '998000,-2000', '1002000,2000', '_.CIRCLE', '1000000,0', '500', '_.TEXT', 'J', 'MC', '1000000,0', '250', '0', 'A',
  '-BLOCK', 'KI_HIEU_TRUC', '1000000,0', 'W', '999000,-1000', '1001000,1000', '', '_.ZOOM', 'W', '1096000,-4000', '1124000,13000',
  '_.LINE', '1098000,0', '1122000,0', '', '_.LINE', '1098000,5000', '1122000,5000', '', '_.LINE', '1098000,10000', '1122000,10000', '',
  '_.LINE', '1100000,-2000', '1100000,12000', '', '_.LINE', '1110000,-2000', '1110000,12000', '', '_.LINE', '1120000,-2000', '1120000,12000', '',
  '-INSERT', 'KI_HIEU_TRUC', '1097500,0', '1', '', '0', '-INSERT', 'KI_HIEU_TRUC', '1097500,5000', '1', '', '0', '-INSERT', 'KI_HIEU_TRUC', '1097500,10000', '1', '', '0',
  '-INSERT', 'KI_HIEU_TRUC', '1100000,-2500', '1', '', '0', '-INSERT', 'KI_HIEU_TRUC', '1110000,-2500', '1', '', '0', '-INSERT', 'KI_HIEU_TRUC', '1120000,-2500', '1', '', '0',
  '-LAYER', 'M', 'KT', '', '_.RECTANG', '1100100,100', '1119900,9900', '_.RECTANG', '1102000,-2000', '1108000,-600', '-LAYER', 'S', '0', '',
  # cach cu: kiem loc net truc (khung_truc, bo_ngoai_truc) cua cach cu; hai cach cung 194 m2
  (DatCach 'cu'), 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1096500,-3500', '1123000,12500', '', '', '', (DatCach ''),
  # 13 (nguoi dung 17/11: dau bao lap o mat duoi dam thi dat dung tim be rong dam; LoaiTran KhongTran): phong 12,6 x 8,4 m, dam 300 rong (2 mep)
  #    cach 2,1 m -> o 1,8 x 1,8 m < 4 m2 (h 3,5): truoc sua bo loc rong < 1 m bo het o, khong chia khoang; nay 24 khoang, 2 dau tren tim dam y = 4,2 m
  '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1199000,-1000', '1214000,9400', '_.RECTANG', '1200000,0', '1212600,8400', '-LAYER', 'M', 'DAM', '',
  '_.RECTANG', '1202050,0', '1202350,8400', '_.RECTANG', '1204150,0', '1204450,8400', '_.RECTANG', '1206250,0', '1206550,8400',
  '_.RECTANG', '1208350,0', '1208650,8400', '_.RECTANG', '1210450,0', '1210750,8400',
  '_.RECTANG', '1200000,1950', '1212600,2250', '_.RECTANG', '1200000,4050', '1212600,4350', '_.RECTANG', '1200000,6150', '1212600,6450',
  '_.TEXT', '1203000,7000', '150', '0', 'D1 (300x700)', '_.TEXT', '1209000,7000', '150', '0', 'D1 (300x700)', '_.TEXT', '1209000,1000', '150', '0', 'D1 (300x700)',
  '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'KhongTran', 'DaySan', '120', '3.5', '', 'W', '1199500,-500', '1213100,8900', '', '', '1202050,1000', '', '',
  # 14 (20/11, xuong Quyet Thang, LoaiTran MaiKeo): xuong 20 x 48 m, cot 400 x 400 hai tuong doc buoc 6 m; dai mai che 3,4 m phia nam co chu, khong tuong ngan;
  #    phan loi dau hoi 8 x 2 m phia bac; nha van phong 8 x 6 m cach xuong 4 m, hien 2,4 m co 3 cot 300 x 300 o mep ngoai (y = 7,8 m, trong 6 m quanh xuong).
  #    kho 4 x 3 m sat dai mai che (cach 0,1 m, khong chu PHONG).
  #    Truoc sua: cot hien thanh hang vi keo thua, dai loi va dai mai che thanh khoang rieng, hien rai dau bao. Nay: 8 khoang, bo khoang mai che, bo hien, bo kho sat mai che (L5b).
  '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1286000,-8000', '1322000,52000',
  '_.PLINE', '1300000,-3400', '1320000,-3400', '1320000,48000', '1316000,48000', '1316000,50000', '1308000,50000', '1308000,48000', '1300000,48000', 'C',
  '_.RECTANG', '1288000,10000', '1296000,16000', '_.RECTANG', '1288200,10200', '1295800,15800', '_.RECTANG', '1302000,-6400', '1306000,-3500', '_.PLINE', '1288000,10000', '1288000,7600', '1296000,7600', '1296000,10000', '',
  '_.TEXT', '1306000,-2000', '500', '0', 'KHU VUC MAI CHE', '_.TEXT', '1289000,13000', '400', '0', 'PHONG LAM VIEC', '-LAYER', 'M', 'COT', '',
  '_.RECTANG', '1300000,-200', '1300400,200', '_.RECTANG', '1319600,-200', '1320000,200', '_.RECTANG', '1300000,5800', '1300400,6200', '_.RECTANG', '1319600,5800', '1320000,6200', '_.RECTANG', '1300000,11800', '1300400,12200',
  '_.RECTANG', '1319600,11800', '1320000,12200', '_.RECTANG', '1300000,17800', '1300400,18200', '_.RECTANG', '1319600,17800', '1320000,18200', '_.RECTANG', '1300000,23800', '1300400,24200', '_.RECTANG', '1319600,23800', '1320000,24200',
  '_.RECTANG', '1300000,29800', '1300400,30200', '_.RECTANG', '1319600,29800', '1320000,30200', '_.RECTANG', '1300000,35800', '1300400,36200', '_.RECTANG', '1319600,35800', '1320000,36200', '_.RECTANG', '1300000,41800', '1300400,42200',
  '_.RECTANG', '1319600,41800', '1320000,42200', '_.RECTANG', '1300000,47800', '1300400,48200', '_.RECTANG', '1319600,47800', '1320000,48200', '_.RECTANG', '1288050,7650', '1288350,7950', '_.RECTANG', '1291850,7650', '1292150,7950',
  '_.RECTANG', '1295650,7650', '1295950,7950',
  # L7: thang bo trong phong lam viec, block ten vo nghia "XQZ" (9 bac 1 m cach 250, 2 limon), cach tuong phai 0,1 m -> khoet 1,1 x 2 m = 2,2 m2
  '-LAYER', 'S', '0', '', '_.LINE', '1294900,12000', '1294900,14000', '', '_.LINE', '1295900,12000', '1295900,14000', '',
  '_.LINE', '1294900,12000', '1295900,12000', '', '_.LINE', '1294900,12250', '1295900,12250', '', '_.LINE', '1294900,12500', '1295900,12500', '',
  '_.LINE', '1294900,12750', '1295900,12750', '', '_.LINE', '1294900,13000', '1295900,13000', '', '_.LINE', '1294900,13250', '1295900,13250', '',
  '_.LINE', '1294900,13500', '1295900,13500', '', '_.LINE', '1294900,13750', '1295900,13750', '', '_.LINE', '1294900,14000', '1295900,14000', '',
  '-BLOCK', 'XQZ', '1294900,12000', 'W', '1294850,11950', '1295950,14050', '', '-INSERT', 'XQZ', '1294900,12000', '1', '', '0',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'MaiKeo', '9', 'Khong', 'C', '1286500,-7500', '1321500,51500', '', '', '',
  # Ca 15 (Karaoke ABC 20/11): layer ten tuong chi co canh cua, tuong ve tren layer 0 -> Enter moi phong van dung phong 6,5 x 4 m (truoc sua: 0 vung)
  '-LAYER', 'M', 'tuong', '', '_.RECTANG', '1600500,-99900', '1601400,-99850', '-LAYER', 'S', '0', '', '_.RECTANG', '1600000,-100000', '1606500,-96000',
  '_.ZOOM', 'W', '1599000,-101000', '1607500,-95000', 'PCCC_RAI', 'BC_NHIET', '', 'Khong', 'C', '1599500,-100500', '1607000,-95500', '', '', '',
  '_.QSAVE') -join "`r`n") | Set-Content -Encoding ascii "$T\kb6.scr"
$p6 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb6.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb6.out.txt"
if (-not $p6.WaitForExit(180000)) { Stop-Process -Id $p6.Id -Force; throw "accoreconsole qua 3 phut (sua 6 loi): $T\kb6.out.txt" }
$out6 = DocRa 'kb6'
$v6 = DocKq 'vtd6'
Kiem ($out6 -match 'V\S+ng t\S+ d\S+ng m2=275 ' -and $v6 -and $v6.vung_tu_dong[0].m2 -eq 275) `
  "Loi 1: tuong TUONG trong block layer noi that van la tuong: PCCC_RAI bam diem va vung_tu_dong cung ra 275 m2, khong gop loi thang (vtd=$($v6.vung_tu_dong[0].m2))"
Kiem ($out6 -match 'PCCC_ONG ONG_DN50 doan=2 m=8(\r|\n)' -and $out6 -notmatch 'Unknown command "?100000') 'Loi 2: PCCC_ONG tu hoi diem, chay duoc trong .scr: 2 doan 8 m'
Kiem ($out6 -match 'tuyen_loc giu=4 bo=3 nhom=3 ' -and $out6 -match 'PCCC_TUYEN ONG_DN25 doan=\d+ m=') 'Loi 3: PCCC_TUYEN khung W lay 7 dau: bo 2 dau vung tach roi + 1 dau khac loai, noi 4 dau'
Kiem ($out6 -match 'chia_khoang=6 ' -and $out6 -match 'khoang_dam nguong=4 lon=6 nho=0' -and [regex]::Matches($out6, 'PCCC_RAI BC_KHOI n=1 luoi=1x1 buoc=4000x3000 m2=12(\r|\n)').Count -eq 6) `
  'Loi 4: Dam + vung PCCC_VUNG ve san: chia 6 khoang 12 m2, moi khoang 1 dau bao'
$m6 = [regex]::Match($out6, 'kt_gom n=6 kt=(\d+) ')
# 17/11: chuoi chung them moc mep dam (nguoi dung: dau bao trong khoang thi mep dam la tuong, dim tu mep dam): 7 -> 10 dim
Kiem ($m6.Success -and [int]$m6.Groups[1].Value -le 10) "Loi 6: 6 khoang cua mot vung ve san dim chung: 1 chuoi X + 1 chuoi Y, moc mep dam ($($m6.Groups[1].Value) dim; truoc sua 24)"
$m5 = [regex]::Match($out6, 'PCCC_DAYBC he=thuong tin_hieu=2 m=([\d.]+) [^\r\n]* ne_loi=(\d+)')
Kiem ($m5.Success -and [int]$m5.Groups[2].Value -ge 1 -and [double]$m5.Groups[1].Value -gt 25) `
  "Loi 5: PCCC_DAYBC: doan tu -> dai cat loi thang (ngoai vung) di vong qua van phong (m=$($m5.Groups[1].Value), ne_loi=$($m5.Groups[2].Value); duong thang 22 m)"
# Nguoi dung 16/11: day vong khong bam mep vung. Truoc: doan dung o x 404500 (cach mep van phong 0,2 m), 27 m; nay x 404750 (0,45 m), 27,5 m
Kiem ($m5.Success -and [double]$m5.Groups[1].Value -ge 27.4) "Day di vong cach mep vung >= 0,4 m, khong trung net tuong (m=$($m5.Groups[1].Value); bam mep 27)"
Kiem ($out6 -match 'bo_khu_khong_bao=3 m2=50,50,50 ' -and ([regex]::Matches($out6, 'V\S+ng t\S+ d\S+ng m2=150 ')).Count -eq 1) `
  'Enter moi phong: bo phong chu SANH THANG MAY, phong block BON_CAU, phong chu THANG BO (3 x 50 m2), chi rai phong 150 m2'
Kiem ($out6 -match 'dam ky_hieu=1 day_san=120[\s\S]{0,600}dam_sau=0 dam_nong=3 ') 'Dam + DaySan 120: dam 250x400 con d = 0,28 m <= 0,3: bo ca 3 net dam, khong chia khoang'
Kiem ($out6 -match 'sua_dam d=0.25 m doan=1 [\s\S]{0,400}sua_dam d=0.7 m doan=1 [\s\S]{0,400}dam ky_hieu=1 sua_dam=2[\s\S]{0,600}chia_khoang=4 [\s\S]{0,400}dam_sau=2 dam_nong=1 ') `
  'SuaDam: co nhap tay thang nhan (300x250 bo dam nhan 700X300), 1400x700 doc dung b x h (d 0,7): 2 dam sau, 1 nong, 4 khoang'
$c10 = [regex]::Match($out6, 'bo_sanh_thang=1 m2=15 [\s\S]{0,3000}?PCCC_RAI BC_KHOI n=')
$c10b = $out6.Substring([Math]::Max(0, $out6.IndexOf('bo_sanh_thang=')))
Kiem ($c10.Success -and $c10b -match '^[\s\S]{0,3000}?m2=100 ' -and $c10b -match '^[\s\S]{0,3000}?m2=20 ' -and $c10b -notmatch '^[\s\S]{0,1500}?V\S+ng t\S+ d\S+ng m2=15 ') `
  'Sanh thang may khong ghi chu: phong 15 m2 sat block THANG_MAY bo (bo_sanh_thang), gieng bo, rai van phong 100 m2 + phong 20 m2'
Kiem ($out6 -match 'chia_khoang=3 \(ph\S+ng t\S+ d\S+ng[\s\S]{0,600}V\S+ng t\S+ d\S+ng m2=72 ' -and ([regex]::Matches($out6, 'V\S+ng t\S+ d\S+ng m2=24 ')).Count -eq 0) `
  'Dam + tu dung phong: vung la phong 72 m2 (mot vung), dam sau chia 3 khoang 24 m2 ve tren PCCC_KHOANG_M2'
$c12 = $out6.Substring([Math]::Max(0, $out6.LastIndexOf('khung_truc')))
if ($c12.IndexOf('[CoTran/KhongTran/HonHop/MaiKeo]') -gt 0) { $c12 = $c12.Substring(0, $c12.IndexOf('[CoTran/KhongTran/HonHop/MaiKeo]')) } # bo phan ca 13
Kiem ($c12 -match '^khung_truc x=1100000\.\.1120000 y=0\.\.10000[\s\S]{0,300}bo_net_truc=\d+[\s\S]{0,600}bo_ngoai_truc=1 ' -and $c12 -match 'V\S+ng t\S+ d\S+ng m2=194\.04 ' `
  -and ([regex]::Matches($c12, 'V\S+ng t\S+ d\S+ng m2=')).Count -eq 1) `
  'Truc net lien co ky hieu truc: khong cat phong (1 vung 194,04 m2), phong ngoai truc ngoai cung khong phan vung (bo_ngoai_truc=1)'
$i14 = $out6.LastIndexOf('[CoTran/KhongTran/HonHop/MaiKeo]')
$i13 = [Math]::Max(0, $out6.LastIndexOf('[CoTran/KhongTran/HonHop/MaiKeo]', [Math]::Max(0, $i14 - 1)))
$c13 = $out6.Substring($i13, [Math]::Max(0, $i14 - $i13)) # ca 13, bo phan ca 14
$c14 = $out6.Substring([Math]::Max(0, $i14))
Kiem ($c13 -match 'tim_dam=8[\s\S]{0,600}chia_khoang=24 [\s\S]{0,400}nho=24 [\s\S]{0,400}khoang_nho_chung n=2 len_dam=2 ') `
  'LoaiTran KhongTran, o 1,8 x 1,8 m < 4 m2: chia 24 khoang (o hep < 1 m van la khoang), 2 dau bao dat tren tim dam (mat duoi dam, 5.9.1.1.6 c)'
Kiem ($c14 -match 'bo_hien=1 ' -and $c14 -match 'mai_keo bo_khoang_khu_ten=1 ' -and $c14 -match 'mai_keo bo_ke_mai_che=1 m2=11.6' -and $c14 -match 'mai_keo cot=21 phong_chia=1 khoang=8 ') `
  'LoaiTran MaiKeo: 8 khoang theo hang cot (cot hien nha ben khong thanh hang, phan loi dau hoi gop khoang dau), khoang mai che co chu bo, kho sat mai che bo, hien co cot bo'
Kiem ($c14 -match 'khoet_thang=1 m2=1.8 ' -and $c14 -match 'V\S+ng t\S+ d\S+ng m2=40.76 ') `
  'L7: thang bo block ten vo nghia (hinh 9 bac) trong phong lam viec 7,6 x 5,6 m (tuong 2 net): khoet hop 0,9 x 2 m (nan sat mat tuong 0,1 m), vung con 40,76 m2'
Kiem ($c14 -match 'V\S+ng t\S+ d\S+ng m2=26 [\s\S]{0,300}PCCC_RAI BC_NHIET n=1 ') `
  'Ca 15: layer "tuong" chi co canh cua (mat vun), tuong tren layer 0: Enter moi phong lui ve moi net lien, ra phong 26 m2 + 1 dau bao nhiet'

# Review 20/11 (moc L1-L8, cad-review Opus max: 4 CHAN). Ban ve rieng kb7, moi ca mot dau moc (princ "==Ex==") de cat dong lenh theo ca.
function NhaE2($x) { # van phong 20 x 8 m tuong 1 net, hanh lang 2 m phia nam, 3 phong 7 / 7 / 6 x 6 m, cot 300 x 300 tren tuong nam + bac buoc 5 m
  $r = @('-LAYER', 'M', 'TUONG', '', '_.RECTANG', "$x,0", "$($x + 20000),8000", '_.LINE', "$x,2000", "$($x + 20000),2000", '',
    '_.LINE', "$($x + 7000),2000", "$($x + 7000),8000", '', '_.LINE', "$($x + 14000),2000", "$($x + 14000),8000", '', '-LAYER', 'M', 'COT', '')
  foreach ($c in 0..4) { $cx = $x + 5000 * $c; $r += @('_.RECTANG', "$($cx - 150),-150", "$($cx + 150),150", '_.RECTANG', "$($cx - 150),7850", "$($cx + 150),8150") }
  $r + @('_.ZOOM', 'W', "$($x - 1000),-1000", "$($x + 21000),9000", '-LAYER', 'S', '0', '')
}
function Xuong($x, $y0, $y1) { # xuong 20 m tuong 1 net y0..y1, cot 400 x 400 sat trong hai tuong doc, tam y = 0, 6, 12 ... <= y1 m
  $r = @('-LAYER', 'M', 'TUONG', '', '_.RECTANG', "$x,$y0", "$($x + 20000),$y1", '-LAYER', 'M', 'COT', '')
  for ($y = 0; $y -le $y1; $y += 6000) { $r += @('_.RECTANG', "$x,$($y - 200)", "$($x + 400),$($y + 200)", '_.RECTANG', "$($x + 19600),$($y - 200)", "$($x + 20000),$($y + 200)") }
  $r + @('-LAYER', 'S', '0', '')
}
$e3 = @('-LAYER', 'M', 'TUONG', '', '_.RECTANG', '200000,0', '224000,48000', '-LAYER', 'M', 'COT', '')
foreach ($y in (0..8 | ForEach-Object { 6000 * $_ })) {
  $e3 += @('_.RECTANG', "200000,$($y - 200)", "200400,$($y + 200)", '_.RECTANG', "219800,$($y - 200)", "220200,$($y + 200)", '_.RECTANG', "223600,$($y - 200)", "224000,$($y + 200)")
}
# E57-E60 (30/11, phong khong vuong vuc + thang + gieng; nha thu hinh_phong dung lai bang thao tac spec tuong / cua / net trong kb7):
'{"ops":[{"op":"tuong","p":[[3400000.0,0.0],[3409000.0,0.0],[3409000.0,4500.0],[3406000.0,4500.0],[3406000.0,7500.0],[3403000.0,7500.0],[3403000.0,4500.0],[3400000.0,4500.0]],"d":200,"kin":true},{"op":"cua","p":[3404500.0,0.0],"w":900,"ve":[3404500.0,1500.0]},{"op":"tuong","p":[[3420000.0,0.0],[3427000.0,0.0],[3427000.0,5000.0],[3424500.0,5000.0],[3424500.0,5800.0],[3423000.0,5800.0],[3423000.0,5000.0],[3420000.0,5000.0]],"d":200,"kin":true},{"op":"cua","p":[3422000.0,0.0],"w":900,"ve":[3422000.0,1500.0]},{"op":"tuong","p":[[3440000.0,0.0],[3447000.0,0.0],[3447000.0,4500.0],[3446500.0,5000.0],[3440000.0,5000.0]],"d":200,"kin":true},{"op":"cua","p":[3443000.0,0.0],"w":900,"ve":[3443000.0,1500.0]},{"op":"tuong","p":[[3460000.0,0.0],[3467000.0,0.0],[3467000.0,5000.0],[3465000.0,5000.0],[3465000.0,5800.0],[3461500.0,5800.0],[3461500.0,5000.0],[3460000.0,5000.0]],"d":200,"kin":true},{"op":"cua","p":[3463000.0,0.0],"w":900,"ve":[3463000.0,1500.0]}]}' | Set-Content -Encoding ascii "$T\e57.json"
'{"ops":[{"op":"tuong","p":[[3500000.0,0.0],[3514000.0,0.0],[3514000.0,12000.0],[3500000.0,12000.0]],"d":200,"kin":true},{"op":"tuong","p":[[3502000.0,12000.0],[3502000.0,2000.0],[3514000.0,2000.0]],"d":100,"vach":true},{"op":"tuong","p":[[3505000.0,2000.0],[3505000.0,7000.0],[3502000.0,7000.0]],"d":100,"vach":true},{"op":"tuong","p":[[3508000.0,2000.0],[3508000.0,12000.0]],"d":100,"vach":true},{"op":"cua","p":[3503500.0,2000.0],"w":1000,"ve":[3503500.0,2600.0]},{"op":"cua","p":[3502000.0,9500.0],"w":900,"ve":[3504000.0,9500.0]},{"op":"cua","p":[3511000.0,2000.0],"w":900,"ve":[3511000.0,4000.0]},{"op":"cua","p":[3507000.0,0.0],"w":900,"ve":[3507000.0,1000.0]},{"op":"net","l":"THANG","p":[[3502050.0,3000.0],[3503450.0,3000.0]]},{"op":"net","l":"THANG","p":[[3502050.0,3280.0],[3503450.0,3280.0]]},{"op":"net","l":"THANG","p":[[3502050.0,3560.0],[3503450.0,3560.0]]},{"op":"net","l":"THANG","p":[[3502050.0,3840.0],[3503450.0,3840.0]]},{"op":"net","l":"THANG","p":[[3502050.0,4120.0],[3503450.0,4120.0]]},{"op":"net","l":"THANG","p":[[3502050.0,4400.0],[3503450.0,4400.0]]},{"op":"net","l":"THANG","p":[[3502050.0,4680.0],[3503450.0,4680.0]]},{"op":"net","l":"THANG","p":[[3502050.0,4960.0],[3503450.0,4960.0]]},{"op":"net","l":"THANG","p":[[3502050.0,5240.0],[3503450.0,5240.0]]},{"op":"net","l":"THANG","p":[[3502050.0,5520.0],[3503450.0,5520.0]]},{"op":"net","l":"THANG","p":[[3502050.0,5800.0],[3503450.0,5800.0]]},{"op":"net","l":"THANG","p":[[3502050.0,6080.0],[3503450.0,6080.0]]},{"op":"net","l":"THANG","p":[[3503550.0,3000.0],[3504950.0,3000.0]]},{"op":"net","l":"THANG","p":[[3503550.0,3280.0],[3504950.0,3280.0]]},{"op":"net","l":"THANG","p":[[3503550.0,3560.0],[3504950.0,3560.0]]},{"op":"net","l":"THANG","p":[[3503550.0,3840.0],[3504950.0,3840.0]]},{"op":"net","l":"THANG","p":[[3503550.0,4120.0],[3504950.0,4120.0]]},{"op":"net","l":"THANG","p":[[3503550.0,4400.0],[3504950.0,4400.0]]},{"op":"net","l":"THANG","p":[[3503550.0,4680.0],[3504950.0,4680.0]]},{"op":"net","l":"THANG","p":[[3503550.0,4960.0],[3504950.0,4960.0]]},{"op":"net","l":"THANG","p":[[3503550.0,5240.0],[3504950.0,5240.0]]},{"op":"net","l":"THANG","p":[[3503550.0,5520.0],[3504950.0,5520.0]]},{"op":"net","l":"THANG","p":[[3503550.0,5800.0],[3504950.0,5800.0]]},{"op":"net","l":"THANG","p":[[3503550.0,6080.0],[3504950.0,6080.0]]},{"op":"net","l":"THANG","p":[[3503500.0,3000.0],[3503500.0,6080.0]]},{"op":"cua","p":[3506500.0,2000.0],"w":900,"ve":[3506500.0,4000.0]}]}' | Set-Content -Encoding ascii "$T\e58.json"
'{"ops":[{"op":"tuong","p":[[3540000.0,0.0],[3548660.3,5000.0],[3545160.3,11062.2],[3536500.0,6062.2]],"d":200,"kin":true},{"op":"cua","p":[3544330.1,2500.0],"w":900,"ve":[3543580.1,3799.0]},{"op":"net","l":"THANG","p":[[3539336.6,1349.0],[3540375.8,1949.0]]},{"op":"net","l":"THANG","p":[[3539186.6,1608.8],[3540225.8,2208.8]]},{"op":"net","l":"THANG","p":[[3539036.6,1868.7],[3540075.8,2468.7]]},{"op":"net","l":"THANG","p":[[3538886.6,2128.5],[3539925.8,2728.5]]},{"op":"net","l":"THANG","p":[[3538736.6,2388.3],[3539775.8,2988.3]]},{"op":"net","l":"THANG","p":[[3538586.6,2648.1],[3539625.8,3248.1]]},{"op":"net","l":"THANG","p":[[3538436.6,2907.9],[3539475.8,3507.9]]},{"op":"net","l":"THANG","p":[[3538286.6,3167.7],[3539325.8,3767.7]]},{"op":"net","l":"THANG","p":[[3538136.6,3427.5],[3539175.8,4027.5]]},{"op":"net","l":"THANG","p":[[3537986.6,3687.3],[3539025.8,4287.3]]},{"op":"net","l":"THANG","p":[[3537836.6,3947.1],[3538875.8,4547.1]]},{"op":"net","l":"THANG","p":[[3537686.6,4206.9],[3538725.8,4806.9]]},{"op":"net","l":"THANG","p":[[3540375.8,1949.0],[3538725.8,4806.9]]}]}' | Set-Content -Encoding ascii "$T\e59.json"
'{"ops":[{"op":"tuong","p":[[3570000.0,0.0],[3580000.0,0.0],[3580000.0,7000.0],[3570000.0,7000.0]],"d":200,"kin":true},{"op":"cua","p":[3575000.0,0.0],"w":900,"ve":[3575000.0,1500.0]},{"op":"tuong","p":[[3572000.0,7000.0],[3572000.0,5000.0],[3570000.0,5000.0]],"d":100,"vach":true},{"op":"net","l":"XX","p":[[3570100.0,5050.0],[3571950.0,6900.0]]},{"op":"net","l":"XX","p":[[3570100.0,6900.0],[3571950.0,5050.0]]},{"op":"net","l":"XX","p":[[3576000.0,2000.0],[3577000.0,2000.0],[3577000.0,3000.0],[3576000.0,3000.0]],"kin":true},{"op":"net","l":"XX","p":[[3576000.0,2000.0],[3577000.0,3000.0]]},{"op":"net","l":"XX","p":[[3576000.0,3000.0],[3577000.0,2000.0]]}]}' | Set-Content -Encoding ascii "$T\e60.json"
'{"ops":[{"op":"tuong","p":[[3600000,500],[3603000,500],[3603000,0],[3606000,0],[3606000,4000],[3600000,4000]],"d":200,"kin":true},{"op":"tuong","p":[[3600000,500],[3600000,-1500],[3603000,-1500],[3603000,0]],"d":200,"kin":false},{"op":"chu","l":"CHU","p":[3601500,250],"t":"WC","cao":200}]}' | Set-Content -Encoding ascii "$T\e61.json"
'{"ops":[{"op":"tuong","p":[[3620000,0],[3628000,0],[3628000,6000],[3620000,6000]],"d":200,"kin":true},{"op":"net","l":"TDM NET THAY","p":[[3626000,5900],[3626000,4000],[3627900,4000]]},{"op":"net","l":"TDM NET THAY","p":[[3626100,5900],[3626100,4100],[3627900,4100]]},{"op":"chu","l":"CHU","p":[3622000,2000],"t":"CAN HO 12","cao":300},{"op":"chu","l":"CHU","p":[3626800,5000],"t":"WC","cao":200},{"op":"tuong","p":[[3640000,0],[3648000,0],[3648000,6000],[3640000,6000]],"d":200,"kin":true},{"op":"net","l":"TDM NET THAY","p":[[3646000,5900],[3646000,4000],[3647900,4000]]},{"op":"chu","l":"CHU","p":[3642000,2000],"t":"CAN HO 13","cao":300},{"op":"chu","l":"CHU","p":[3646800,5000],"t":"WC","cao":200}]}' | Set-Content -Encoding ascii "$T\e62.json"
'{"ops":[{"op":"tuong","p":[[3660000,0],[3666000,0],[3666000,4000],[3660000,4000]],"d":200,"kin":true},{"op":"chu","l":"CHU","p":[3662000,2000],"t":"VE\u00c4 SINH","cao":300},{"op":"tuong","p":[[3670000,0],[3676000,0],[3676000,4000],[3670000,4000]],"d":200,"kin":true},{"op":"chu","l":"CHU","p":[3672000,2000],"t":"PH\u00d2NG KH\u00c1CH","cao":300}]}' | Set-Content -Encoding ascii "$T\e63.json"
'{"ops":[{"op":"tuong","p":[[3690000,0],[3696000,0],[3696000,4000],[3690000,4000]],"d":200,"kin":true}]}' | Set-Content -Encoding ascii "$T\e64.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\rv.dwg`"", 'OSMODE', '0') + @(
  # E5 (CHAN 4): hai phong 2,8 x 3 m chung tuong 1 net, MaiKeo h 9. Truoc sua: gom nhu khoang dam nho, 1 dau bao tren tuong chung; nay moi phong 1 dau
  '(princ "\n==E5==")', '-LAYER', 'M', 'TUONG', '', '_.RECTANG', '0,0', '5600,3000', '_.LINE', '2800,0', '2800,3000', '', '_.ZOOM', 'W', '-1000,-1000', '6600,4000',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'MaiKeo', '9', 'Khong', 'C', '-500,-500', '6100,3500', '', '', '',
  # E2 (CHAN 2): van phong tuong 1 net co cot tren tuong ngoai, MaiKeo h 3,5. Truoc sua: bo_hien=2 (phong 6 x 6 + hanh lang); nay hien_nghi, du 4 phong
  '(princ "\n==E2M==")') + (NhaE2 100000) + @('PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'MaiKeo', '3.5', 'Khong', 'C', '99500,-500', '120500,8500', '', '', '',
  # E2 CoTran (L1 giu dung): cot giua tuong 1 net khong bac cau thanh tuong ao: hanh lang 40 m2, phong 42 m2
  '(princ "\n==E2C==")') + (NhaE2 500000) + @('PCCC_RAI', 'BC_KHOI', '', '', 'C', '499500,-500', '520500,8500', '', '', '',
  # E3 (CHAN 3): xuong 24 x 48 m, cot x = 0 / 20 / 24 m buoc 6 m, dai mai che x 20-24 m khong tuong ngan, chu MAI CHE o khoang giua (y 18-24 m).
  #    Truoc sua: bo_khoang_khu_ten m2=144 (120 m2 la xuong); nay giu khoang, chi bao
  '(princ "\n==E3==")') + $e3 + @('-LAYER', 'S', '0', '', '_.TEXT', '220800,21000', '500', '0', 'MAI CHE', '_.ZOOM', 'W', '199000,-1000', '225000,49000',
  'PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'MaiKeo', '9', 'Khong', 'C', '199500,-500', '224500,48500', '', '', '',
  # E1 (CHAN 1): xuong 24 x 18 m tuong 2 net 200, 3 cot 400 x 400 tuong nam (mat ngoai cot = mat ngoai tuong), cua cuon 5,2 m de trong giua 2 cot.
  #    Truoc sua: khe canh net cot khong khep, vung=0; nay 1 vung > 400 m2
  '(princ "\n==E1==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '299000,-1000', '325000,19000',
  '_.LINE', '300000,0', '306000,0', '', '_.LINE', '312000,0', '318000,0', '', '_.LINE', '318400,0', '324000,0', '',
  '_.LINE', '300200,200', '306000,200', '', '_.LINE', '312000,200', '318000,200', '', '_.LINE', '318400,200', '323800,200', '',
  '_.PLINE', '324000,0', '324000,18000', '300000,18000', '300000,0', '', '_.PLINE', '323800,200', '323800,17800', '300200,17800', '300200,200', '',
  '-LAYER', 'M', 'COT', '', '_.RECTANG', '306000,0', '306400,400', '_.RECTANG', '311600,0', '312000,400', '_.RECTANG', '318000,0', '318400,400',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '299500,-500', '324500,18500', '', '', '',
  # E8 (CHAN 1): tuong nam la 5 tru polyline kin 1000 x 220 (de hatch), cua so 1,5 m de trong; 3 tuong con lai polyline ho 2 net.
  #    Truoc sua: tru thanh cot, khe 1,5 m khong khep, vung=0; nay 1 vung
  '(princ "\n==E8==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '399000,-1000', '412000,7000',
  '_.RECTANG', '400000,0', '401000,220', '_.RECTANG', '402500,0', '403500,220', '_.RECTANG', '405000,0', '406000,220', '_.RECTANG', '407500,0', '408500,220',
  '_.RECTANG', '410000,0', '411000,220', '_.PLINE', '411000,0', '411000,6000', '400000,6000', '400000,0', '',
  '_.PLINE', '410780,220', '410780,5780', '400220,5780', '400220,220', '', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '399500,-500', '411500,6500', '', '', '',
  # Review 21/11 (NEN SUA). E4 (L8): mat bang 2 phong 10 x 15 m + hinh chi tiet cach 20 m: phong 4 x 3 m chu PHONG KY THUAT. Truoc sua: 3 vung; nay bo cum chi tiet
  '(princ "\n==E4==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '599000,-1000', '645000,16000', '_.RECTANG', '600000,0', '620000,15000', '_.LINE', '610000,0', '610000,15000', '',
  '_.RECTANG', '640000,0', '644000,3000', '-LAYER', 'S', '0', '', '_.TEXT', '640300,1300', '200', '0', 'PHONG KY THUAT',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '599500,-500', '644500,15500', '', '', '',
  # E9 (DuongViKeo): xuong 20 x 30 m cot 2 tuong doc buoc 6 m; cach 4 m phong 15 x 15 m chu PHONG HOP (dong) va phong 15 x 15 m khong chu (tay), khong cot.
  #    Truoc sua: muon hang cot xuong, chia ca 2 phong (phong_chia=3); nay chi chia xuong
  '(princ "\n==E9==")') + (Xuong 700000 0 30000) + @('-LAYER', 'M', 'TUONG', '', '_.RECTANG', '724000,0', '739000,15000', '_.RECTANG', '681000,0', '696000,15000',
  '-LAYER', 'S', '0', '', '_.TEXT', '725000,7000', '400', '0', 'PHONG HOP', '_.ZOOM', 'W', '680000,-1000', '740000,31000',
  'PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'MaiKeo', '9', 'Khong', 'C', '679500,-500', '739500,30500', '', '', '',
  # E9B (luot muon dung): xuong co cot + xuong ke ben chung tuong khong ve cot: xuong ke ben muon hang cot, 2 phong chia, 10 khoang
  '(princ "\n==E9B==")') + (Xuong 800000 0 30000) + @('-LAYER', 'M', 'TUONG', '', '_.RECTANG', '820000,0', '840000,30000', '-LAYER', 'S', '0', '',
  '_.ZOOM', 'W', '799000,-1000', '841000,31000', 'PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'MaiKeo', '9', 'Khong', 'C', '799500,-500', '840500,30500', '', '', '',
  # E10 (L5 phong bom): nha 20 x 10 m chia 16 / 4 m, chu PHONG BOM trong phong 40 m2 (trong nha: van rai); nha bom 4 x 3 m dung rieng cach 6 m (bo)
  '(princ "\n==E10==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '899000,-1000', '931000,11000', '_.RECTANG', '900000,0', '920000,10000', '_.LINE', '916000,0', '916000,10000', '',
  '_.RECTANG', '926000,0', '930000,3000', '-LAYER', 'S', '0', '', '_.TEXT', '916500,5000', '200', '0', 'PHONG BOM', '_.TEXT', '926300,1300', '200', '0', 'PHONG BOM',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '899500,-500', '930500,10500', '', '', '',
  # E11 (L5b): xuong 20 x 51,4 m dai mai che 3,4 m phia nam co chu; KHO 1 6 x 5,9 m cach dai 0,1 m, KHO 2 chi sat KHO 1. Truoc sua: bo_ke_mai_che=2; nay giu 2 kho
  '(princ "\n==E11==")') + (Xuong 1000000 (-3400) 48000) + @('-LAYER', 'M', 'TUONG', '', '_.RECTANG', '1002000,-9400', '1008000,-3500', '_.RECTANG', '1002000,-15300', '1008000,-9400',
  '-LAYER', 'S', '0', '', '_.TEXT', '1006000,-2000', '500', '0', 'KHU VUC MAI CHE', '_.TEXT', '1003000,-7000', '400', '0', 'KHO 1', '_.TEXT', '1003000,-13000', '400', '0', 'KHO 2',
  '_.ZOOM', 'W', '999000,-16000', '1021000,49000', 'PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'MaiKeo', '9', 'Khong', 'C', '999500,-15800', '1020500,48500', '', '', '',
  # E7 (L7): 3 phong tuong 1 net, block THANG_BO: 10 x 7 m thang 2 x 3 m sat goc (khoet), 8 x 8 m thang 6 x 6 m (buong thang, bo), 12 x 8 m thang giua phong (khong khoet)
  '(princ "\n==E7==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1099000,-1000', '1135000,9000',
  '_.RECTANG', '1100000,0', '1110000,7000', '_.RECTANG', '1112000,0', '1120000,8000', '_.RECTANG', '1122000,0', '1134000,8000', '-LAYER', 'S', '0', '',
  '_.RECTANG', '1100100,100', '1102100,3100', '-BLOCK', 'THANG_BO1', '1100100,100', 'W', '1100050,50', '1102150,3150', '', '-INSERT', 'THANG_BO1', '1100100,100', '1', '', '0',
  '_.RECTANG', '1113000,1000', '1119000,7000', '-BLOCK', 'THANG_BO2', '1113000,1000', 'W', '1112950,950', '1119050,7050', '', '-INSERT', 'THANG_BO2', '1113000,1000', '1', '', '0',
  '_.RECTANG', '1127000,2500', '1129000,5500', '-BLOCK', 'THANG_BO3', '1127000,2500', 'W', '1126950,2450', '1129050,5550', '', '-INSERT', 'THANG_BO3', '1127000,2500', '1', '', '0',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1099500,-500', '1134500,8500', '', '', '',
  # E12 (Karaoke ABC 21/11): hanh lang 20 x 2 m giua 2 phong bac + 2 phong nam, tuong ngan 200 hai ben thang hang (mat tuong cung x). Bac: nap dau
  #    tuong sat mat hanh lang (chu T tai dau khe). Nam: tuong 2 net, mat hanh lang y 4000 lien, mat trong phong y 3800 (khe 2,2 m cat ngang mat hanh lang).
  #    Truoc sua: khe ngang hanh lang khep nhu o cua, hanh lang vo 2 vung 19,8 m2; nay 1 vung 40 m2
  '(princ "\n==E12==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1199000,-1000', '1221000,11000',
  '_.RECTANG', '1200000,0', '1209900,3800', '_.RECTANG', '1210100,0', '1220000,3800', '_.RECTANG', '1200000,6000', '1209900,10000', '_.RECTANG', '1210100,6000', '1220000,10000',
  '_.LINE', '1200000,4000', '1220000,4000', '', '_.LINE', '1209900,6000', '1210100,6000', '', '_.LINE', '1200000,4000', '1200000,6000', '', '_.LINE', '1220000,4000', '1220000,6000', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1199500,-500', '1220500,10500', '', '', '',
  # E13: nhu E12 phia nam; phia bac 1 phong 20 x 3,8 m, tuong 200 co cua 0,9 m (canh mo vao phong ve bang cung ELIP ti le 0,9 nhu block cua Karaoke)
  #    ma cua x 9900 thang hang mat tuong ngan nam; tru loi 200 x 100 tren mat hanh lang bac x 15000-15200 thang hang tuong ngan nam thu hai.
  #    Truoc sua: khe tu nap ma cua / mat tru loi toi goc phong nam khep, hanh lang vo 3 vung; nay 1 vung ~40 m2
  '(princ "\n==E13==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1299000,-1000', '1321000,11000',
  '_.RECTANG', '1300000,0', '1309900,3800', '_.RECTANG', '1310100,0', '1315000,3800', '_.RECTANG', '1315200,0', '1320000,3800',
  '_.PLINE', '1315000,6000', '1315000,5900', '1315200,5900', '1315200,6000', '',
  '_.PLINE', '1309900,6200', '1300000,6200', '1300000,10000', '1320000,10000', '1320000,6200', '1310800,6200', '',
  '_.LINE', '1300000,4000', '1320000,4000', '', '_.LINE', '1300000,6000', '1309900,6000', '1309900,6200', '', '_.LINE', '1310800,6200', '1310800,6000', '1320000,6000', '',
  '_.LINE', '1300000,4000', '1300000,6000', '', '_.LINE', '1320000,4000', '1320000,6000', '',
  '_.ELLIPSE', 'A', 'C', '1309900,6200', '1310800,6200', '810', '0', '90', '_.LINE', '1309900,6200', '1309900,7100', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1299500,-500', '1320500,10500', '', '', '',
  # E14 (Karaoke ABC 21/11, nguoi dung khoanh do): loi 1,5 x 8 m giua 2 phong 4 x 8 m tuong 1 net; 2 block cua (cung + canh) tren layer TUONG o hai ben loi,
  #    canh mo vao phong, canh hai cua thang hang y 1000. Truoc sua: khe 1,5 m giua 2 canh cua khep ngang loi, loi mat dai 1 m cuoi; nay loi du 12 m2
  '(princ "\n==E14==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1399000,-1000', '1410500,9000',
  '_.ARC', 'C', '1404000,1000', '1404000,1900', '1403100,1000', '_.LINE', '1404000,1000', '1403100,1000', '',
  '-BLOCK', 'CUA_X', '1404000,1000', 'W', '1403050,950', '1404050,1950', '',
  '-INSERT', 'CUA_X', '1404000,1000', '1', '', '0', '-INSERT', 'CUA_X', '1405500,1000', '-1', '1', '0',
  '_.PLINE', '1404000,1000', '1404000,0', '1400000,0', '1400000,8000', '1404000,8000', '1404000,1900', '',
  '_.PLINE', '1405500,1000', '1405500,0', '1409500,0', '1409500,8000', '1405500,8000', '1405500,1900', '',
  '_.LINE', '1404000,0', '1405500,0', '', '_.LINE', '1404000,8000', '1405500,8000', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1399500,-500', '1410000,8500', '', '', '',
  # E15 (can ho 441, 21/11): phong 12 x 8 m, 2 tuong cut thang hang y 4000 (khe 6 m, khong cua); block xref gom moi cua cua tang (layer CUA, hop 12,2 x 8,3 m:
  #    cung canh + 2 diem goc) phu ca phong. Truoc sua: khe 6 m "co cua trong khe", khep doi phong 48 + 48 m2; nay 1 vung 96 m2
  '(princ "\n==E15==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1499000,-1000', '1533000,9000',
  '_.PLINE', '1500000,0', '1512000,0', '1512000,8000', '1500000,8000', 'C', '_.LINE', '1500000,4000', '1503000,4000', '', '_.LINE', '1509000,4000', '1512000,4000', '',
  '-LAYER', 'M', 'CUA', '', '_.ARC', 'C', '1521000,0', '1521900,0', '1521000,900', '_.POINT', '1519900,-100', '_.POINT', '1532100,8100',
  '-BLOCK', 'CUA_TANG', '1520000,0', 'W', '1519800,-200', '1532200,8200', '', '-INSERT', 'CUA_TANG', '1500000,0', '1', '', '0',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1499500,-500', '1512500,8500', '', '', '',
  # E16 (nguoi dung 21/11, can ho 441: sanh thang may chi bo khi la buong dem / trong buong thang): nhu ca 10 (dai trai 5 m: duoi 20 m2, sanh 15 m2,
  #    gieng THANG_MAY 15 m2) nhung sanh co 3 cung canh cua quanh bien = hanh lang chung: van rai sanh 15 m2 (ca 10 khong cua van bo).
  #    Moi cung quet 90 do (ARC C tam, dau, cuoi di nguoc chieu kim dong ho; cung 270 do khong phai canh cua -> chi 2 cua = buong dem, bi bo)
  '(princ "\n==E16==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1599000,-1000', '1616000,11000',
  '_.RECTANG', '1600000,0', '1615000,10000', '_.LINE', '1605000,0', '1605000,10000', '', '_.LINE', '1600000,4000', '1605000,4000', '', '_.LINE', '1600000,7000', '1605000,7000', '',
  '_.ARC', 'C', '1605000,5000', '1605900,5000', '1605000,5900', '_.ARC', 'C', '1601000,4000', '1601000,3100', '1601900,4000', '_.ARC', 'C', '1600000,5500', '1600000,6400', '1599100,5500',
  '-LAYER', 'S', '0', '', '_.RECTANG', '1600300,7300', '1604700,9700', '_.LINE', '1600300,7300', '1604700,9700', '', '-BLOCK', 'THANG_MAY2', '1600000,7000', 'W', '1600200,7200', '1604800,9800', '',
  '-INSERT', 'THANG_MAY2', '1600000,7000', '1', '', '0', '_.ZOOM', 'W', '1599000,-1000', '1616000,11000',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1599500,-500', '1615500,10500', '', '', '',
  # E17 (Karaoke 123 khung 4, 21/11): phong 5,8 x 4,8 m tuong 2 net 200; hatch gach cheo tuong DA NO thanh net 45 do cach 90 mm (x - y = k.127,28)
  #    trong ca 4 dai tuong, layer "TUONG HOAN THIEN" (la layer tuong). Truoc sua: mau cung duong gach o 2 tuong ke nhau khep ngang goc phong,
  #    vung canh cheo; nay 1 vung 27,84 m2
  '(princ "\n==E17==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1699000,-1000', '1707200,6200',
  '_.RECTANG', '1700000,0', '1706200,5200', '_.RECTANG', '1700200,200', '1706000,5000',
  '(defun hn (x0 y0 x1 y1 / c xa xb) (setq c (* 127.28 (1- (fix (/ (- x0 y1) 127.28))))) (while (< c (- x1 y0)) (setq xa (max x0 (+ y0 c)) xb (min x1 (+ y1 c))) (if (< (+ xa 1) xb) (entmake (list (cons 0 "LINE") (cons 8 "TUONG HOAN THIEN") (list 10 xa (- xa c) 0.0) (list 11 xb (- xb c) 0.0)))) (setq c (+ c 127.28))))',
  '(hn 1700000 0 1706200 200)', '(hn 1700000 5000 1706200 5200)', '(hn 1700000 200 1700200 5000)', '(hn 1706000 200 1706200 5000)',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1699500,-500', '1706700,5700', '', '', '',
  # E18 (Karaoke 123 khung 4, 21/11, mau co dau bao): o giao hanh lang 1,8 m voi loi doc 2 m = 2,0 x 1,8 m (khep boi tuong ngan + mau tuong treo).
  #    Truoc sua: PhongThat bo (2a/p = 0,95 < 1 nhu dai tuong); sau E18 co vung 3,6 m2; tu E22 (nguoi dung 21/11 toi) o giao gop vao hanh lang: 18 m2
  '(princ "\n==E18==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1796000,0', '1811000,8500',
  '_.RECTANG', '1797000,600', '1810000,7800', '_.LINE', '1800000,600', '1800000,7800', '', '_.LINE', '1797000,6000', '1800000,6000', '',
  '_.LINE', '1802000,600', '1802000,6000', '', '_.LINE', '1802000,6000', '1810000,6000', '', '_.LINE', '1802000,7800', '1802000,7600', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1796500,100', '1810500,8300', '', '', '',
  # E19 (Karaoke 123 tang 2, 21/11, mau co dau bao): hanh lang 12 x 1,8 m; giua phia duoi la o thang ho (khong tuong day, khe 6,5 m thong ra ngoai),
  #    mep san / lan can 2 net (layer THAY_1, cach 60 mm) noi 2 tuong. Truoc sua: luot chi-tuong bo net THAY, hanh lang khong kin; nay vung 21,6 m2
  '(princ "\n==E19==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1899000,-7000', '1913000,3000',
  '_.LINE', '1900000,-6000', '1900000,1800', '1912000,1800', '1912000,-6000', '', '_.LINE', '1900000,-6000', '1902750,-6000', '', '_.LINE', '1909250,-6000', '1912000,-6000', '',
  '_.LINE', '1902750,-6000', '1902750,100', '', '_.LINE', '1909250,-6000', '1909250,100', '', '_.LINE', '1900000,0', '1902750,0', '', '_.LINE', '1909250,0', '1912000,0', '',
  '-LAYER', 'M', 'THAY_1', '', '_.LINE', '1902750,0', '1909250,0', '', '_.LINE', '1902750,60', '1909250,60', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1899500,-6500', '1912500,2300', '', '', '',
  # E20 (nguoi dung 21/11: sanh thang may khong rai; sanh, sanh tiep tan thi rai): nhu ca 10 (sanh 15 m2 khong cua sat gieng THANG_MAY = buong dem, bi bo)
  #    nhung trong sanh co chu "SANH TIEP TAN": van rai 15 m2
  '(princ "\n==E20==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '1999000,-1000', '2016000,11000',
  '_.RECTANG', '2000000,0', '2015000,10000', '_.LINE', '2005000,0', '2005000,10000', '', '_.LINE', '2000000,4000', '2005000,4000', '', '_.LINE', '2000000,7000', '2005000,7000', '',
  '-LAYER', 'S', '0', '', '_.TEXT', '2000500,5300', '300', '0', 'SANH TIEP TAN',
  '_.RECTANG', '2000300,7300', '2004700,9700', '_.LINE', '2000300,7300', '2004700,9700', '', '-BLOCK', 'THANG_MAY3', '2000000,7000', 'W', '2000200,7200', '2004800,9800', '',
  '-INSERT', 'THANG_MAY3', '2000000,7000', '1', '', '0', '_.ZOOM', 'W', '1999000,-1000', '2016000,11000',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '1999500,-500', '2015500,10500', '', '', '',
  # E21 (truong hoc khung 6, 21/11): phong 10 x 8 m co chu "PHONG BO MON" (bo dau, bo cach = PHONGBOMON chua PHONGBOM): truoc sua bo nhu phong bom
  '(princ "\n==E21==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2099000,-1000', '2111000,9000',
  '_.RECTANG', '2100000,0', '2110000,8000', '-LAYER', 'S', '0', '', '_.TEXT', '2101000,4000', '300', '0', 'PHONG BO MON',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2099500,-500', '2110500,8500', '', '', '',
  # E22 (nguoi dung 21/11 Karaoke 123 tang 2: vung phong bao luon sanh nho truoc cua WC, chi chua buong xi): phong 4,8 x 5 m tuong 1 net; cot WC 1,2 m ben phai:
  #    kho duoi (0-1,5 m, canh trai lan tuong that), sanh giua (1,5-3 m, canh trai mo tron = cau), buong xi tren (co bon cau polyline kin 0,4 x 0,6 m).
  #    Truoc sua: phong 24 m2, sanh 1,8 m2 bi PhongThat bo; nay gop sanh: 25,8 m2, kho + buong xi khong gop
  '(princ "\n==E22==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2199000,-1000', '2207000,6000', '_.RECTANG', '2200000,0', '2206000,5000',
  '_.LINE', '2204800,0', '2204800,1400', '', '_.LINE', '2204800,3100', '2204800,3800', '', '_.LINE', '2204800,4500', '2204800,5000', '',
  '_.LINE', '2204800,1500', '2206000,1500', '', '_.LINE', '2204800,3000', '2206000,3000', '', '-LAYER', 'S', '0', '', '_.RECTANG', '2205200,3900', '2205600,4500',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2199500,-500', '2206500,5500', '', '', '',
  # E22B: nhu E22 nhung trong sanh co hinh kin co bon cau (lavabo / bon cau no roi): khong gop, phong 24 m2
  '(princ "\n==E22B==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2209000,-1000', '2217000,6000', '_.RECTANG', '2210000,0', '2216000,5000',
  '_.LINE', '2214800,0', '2214800,1400', '', '_.LINE', '2214800,3100', '2214800,3800', '', '_.LINE', '2214800,4500', '2214800,5000', '',
  '_.LINE', '2214800,1500', '2216000,1500', '', '_.LINE', '2214800,3000', '2216000,3000', '', '-LAYER', 'S', '0', '', '_.RECTANG', '2215200,3900', '2215600,4500',
  '_.RECTANG', '2215200,2000', '2215600,2600',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2209500,-500', '2216500,5500', '', '', '',
  # E23 (Karaoke 123 tang 2): hanh lang 14 x 1,8 m tuong 2 net, cot 200 x 200 trong dai tuong buoc 3,5 m; phia duoi tu cot giua la lan can 2 net (THAY_1)
  #    Khi plugin chi nhan cot mot phia (chay rieng sau E22: cot=3) cau giua 2 mat cot cat hanh lang thanh 12,6 + 6,3 + 6,65 m2, luat gop hanh lang gop lai 26,6 m2;
#    trong kb7 nhan du 6 cot nen khong co cau (27,16 m2). shortcut: chua tai hien on dinh cau cat hanh lang; luat gop hanh lang da kiem tren ban ve that Karaoke 123 tang 2.
  '(princ "\n==E23==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2299000,-2000', '2316000,4000',
  '_.RECTANG', '2300000,1800', '2303500,2000', '_.RECTANG', '2303700,1800', '2307000,2000', '_.RECTANG', '2307200,1800', '2310500,2000', '_.RECTANG', '2310700,1800', '2314000,2000',
  '_.RECTANG', '2300000,-200', '2303500,0', '_.RECTANG', '2303700,-200', '2307000,0', '_.LINE', '2300000,0', '2300000,1800', '', '_.LINE', '2314000,-200', '2314000,1800', '',
  '-LAYER', 'M', 'COT', '', '_.RECTANG', '2303500,1800', '2303700,2000', '_.RECTANG', '2303500,-200', '2303700,0', '_.RECTANG', '2307000,1800', '2307200,2000',
  '_.RECTANG', '2307000,-200', '2307200,0', '_.RECTANG', '2310500,1800', '2310700,2000', '_.RECTANG', '2310500,-200', '2310700,0',
  '-LAYER', 'M', 'THAY_1', '', '_.LINE', '2307200,-140', '2310500,-140', '', '_.LINE', '2307200,-200', '2310500,-200', '', '_.LINE', '2310700,-140', '2314000,-140', '',
  '_.LINE', '2310700,-200', '2314000,-200', '', '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2299500,-500', '2314500,2500', '', '', '',
  # E24 (nguoi dung 23/11 Karaoke 123 tang 2): sanh thong tang 10 x 8 m tuong 1 net, ho 3,5 m o canh duoi (khong khep: khong thanh mat kin),
  #    dau X tren layer TRUC (bi bo nhu truc); thang ho goc tren phai 2 x 1,2 m (bac + vien layer 0). Truoc sua: khong vung nao.
  #    Nay: vung rieng tu khung X; 24/12 L5 (b): thang nam trong o X thi vung om ca thang, 80 m2 (truoc khac mep thang 77,6). Gieng 2,5 x 2,5 m kin co dau X layer tuong: van khong rai (o_x=1;
#    dau X co gieng tren layer bo / layer thuong khong nhan: truong hoc khung 6 co 40 block ong thoat nuoc co dau X).
  '(princ "\n==E24==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2399000,-1000', '2416000,9000',
  '_.PLINE', '2405000,0', '2400000,0', '2400000,8000', '2410000,8000', '2410000,0', '2408500,0', '', '_.RECTANG', '2412000,0', '2414500,2500',
  '_.LINE', '2412000,0', '2414500,2500', '', '_.LINE', '2412000,2500', '2414500,0', '',
  '-LAYER', 'M', 'TRUC', '', '_.LINE', '2400000,0', '2410000,8000', '', '_.LINE', '2400000,8000', '2410000,0', '', '-LAYER', 'S', '0', '',
  '_.LINE', '2408000,6800', '2408000,8000', '',
  '_.LINE', '2408000,7700', '2410000,7700', '', '_.LINE', '2408000,7400', '2410000,7400', '', '_.LINE', '2408000,7100', '2410000,7100', '',
  '_.LINE', '2408000,6800', '2410000,6800', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2399500,-500', '2415000,8500', '', '', '',
  # E25 (nguoi dung 23/11): hanh lang 20 x 1,8 m, cot 300 x 300 tren hai tuong tai x 5,4 / 10 / 14,6 m. 1 hang 2 dau bao (giua be rong y 0,9 m):
  #    chuoi doc hanh lang lech khoi hang 1/4 be rong (chieu 23/11; truoc di tren hang y 900), chuoi ngang (tuong - dau bao - tuong) 1 lan, lech sang phia khong cat cot (x 4,5 m, khong phai 5,5 m)
  '(princ "\n==E25==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2419000,-1000', '2441000,3000', '_.RECTANG', '2420000,0', '2440000,1800',
  '-LAYER', 'M', 'COT', '', '_.RECTANG', '2425250,-150', '2425550,150', '_.RECTANG', '2425250,1650', '2425550,1950', '_.RECTANG', '2429850,-150', '2430150,150',
  '_.RECTANG', '2429850,1650', '2430150,1950', '_.RECTANG', '2434450,-150', '2434750,150', '_.RECTANG', '2434450,1650', '2434750,1950', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2419500,-500', '2440500,2500', '', '', '',
  '(setq ss (ssget "_X" (list (cons 0 "DIMENSION"))) i 0)(while (< i (sslength ss)) (setq d (entget (ssname ss i)) p (cdr (assoc 10 d)) a (cdr (assoc 13 d)) b (cdr (assoc 14 d))) (if (< 2419000 (car a) 2441000) (princ (strcat "\nKTD " (rtos (car p) 2 0) "," (rtos (cadr p) 2 0) " " (rtos (car a) 2 0) "," (rtos (cadr a) 2 0) " " (rtos (car b) 2 0) "," (rtos (cadr b) 2 0)))) (setq i (1+ i)))(princ)',
  # E26 (nguoi dung 23/11 "rectang con ho 1 khuc"): hanh lang tren y 5,2-7,2 m; phong trai 7 x 5 m, o phai 2,8 x 5 m, vach 2 net x 7,0-7,2 m;
  #    tuong 2 net y 5,0-5,2 m chi tu x 0 toi 7 m, phia phai chi co cot 0,2 x 0,2 m o x 9,8 m: dai 0,2 m giua o va hanh lang chi la 2 cau khep khe.
  #    Truoc sua: dai bi bo, o ho voi hanh lang; nay dai gop vao o (phong ke NHO nhat): o 14,56 m2. Net vach x 7,2 m ho dau o y 5 m (cau y 5 m khong khep
  #    vi dau cot cham net ngoai x 10 m thanh chu T xuyen): CacMat 1d bit dau vach (truoc: nhanh cut bi bo, o 15,6 m2 trum vach).
  '(princ "\n==E26==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2449000,-1000', '2461000,8000', '_.RECTANG', '2450000,0', '2460000,7200',
  '_.PLINE', '2450000,5000', '2457000,5000', '2457000,5200', '2450000,5200', '', '_.LINE', '2457000,0', '2457000,5000', '', '_.LINE', '2457200,0', '2457200,5000', '',
  '-LAYER', 'M', 'COT', '', '_.RECTANG', '2459800,5000', '2460000,5200', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2449500,-500', '2460500,7700', '', '', '',
  # E27 (nguoi dung 23/11 Bot chat "hoi lo, duong line dau tien cua lan can hay tuong chu"): hanh lang 10 x 1,8 m, dau phai 2 cot 0,2 x 0,2 m, giua 2 cot
  #    lan can polyline KIN 60 x 1800 (layer THAY_1) sang sanh 6 x 2,2 m. Truoc sua: polyline kin bi bo -> hanh lang dinh sanh mot vung 31,2 m2;
  #    23/11 vung dung o net trong lan can x 9,94 m: 17,89 m2; 27/11 nguoi dung "lan can thi cham toi sanh": 18 m2; sanh 13,2 m2.
  '(princ "\n==E27==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2469000,-1000', '2487000,3000',
  '_.LINE', '2479800,0', '2470000,0', '2470000,1800', '2479800,1800', '', '_.LINE', '2480000,2000', '2486000,2000', '2486000,-200', '2480000,-200', '',
  '_.RECTANG', '2479800,-200', '2480000,0', '_.RECTANG', '2479800,1800', '2480000,2000',
  '-LAYER', 'M', 'THAY_1', '', '_.PLINE', '2479940,0', '2480000,0', '2480000,1800', '2479940,1800', 'C', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2469500,-700', '2486500,2500', '', '', '',
  # E28 (nguoi dung 23/11 truong hoc khung 6 "hanh lang ben lam gi rai dau bao"): day 3 phong 6 x 6 m, hanh lang 2,3 m mo ra san: mep ngoai
  #    4 cot 0,2 x 0,2 + lan can 2 net (layer THAY_1) giua cac cot, ben kia khong co phong. Hanh lang bo (QCVN 10 1.5.11), 3 phong 36 m2 van rai.
  '(princ "\n==E28==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2499000,-1500', '2520000,9500',
  '_.LINE', '2500000,-200', '2500000,8300', '2518000,8300', '2518000,-200', '', '_.LINE', '2500000,2300', '2518000,2300', '',
  '_.LINE', '2506000,2300', '2506000,8300', '', '_.LINE', '2512000,2300', '2512000,8300', '',
  '-LAYER', 'M', 'COT', '', '_.RECTANG', '2500000,-200', '2500200,0', '_.RECTANG', '2505900,-200', '2506100,0',
  '_.RECTANG', '2511900,-200', '2512100,0', '_.RECTANG', '2517800,-200', '2518000,0',
  '-LAYER', 'M', 'THAY_1', '', '_.LINE', '2500200,-50', '2505900,-50', '', '_.LINE', '2500200,-150', '2505900,-150', '',
  '_.LINE', '2506100,-50', '2511900,-50', '', '_.LINE', '2506100,-150', '2511900,-150', '',
  '_.LINE', '2512100,-50', '2517800,-50', '', '_.LINE', '2512100,-150', '2517800,-150', '', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2499500,-1000', '2518500,9000', '', '', '',
  # E29 (cung ca): hanh lang TRONG nha 18 x 2,3 m (phong ca hai ben) van rai; phong 12 x 6 m chu "VE SINH NAM" 72 m2 (> 60) bo theo chu.
  '(princ "\n==E29==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2539000,-7000', '2560000,9500',
  '_.RECTANG', '2540000,-6000', '2558000,8300', '_.LINE', '2540000,0', '2558000,0', '', '_.LINE', '2540000,2300', '2558000,2300', '',
  '_.LINE', '2546000,2300', '2546000,8300', '', '_.LINE', '2552000,2300', '2552000,8300', '', '_.LINE', '2552000,-6000', '2552000,0', '',
  '-LAYER', 'S', '0', '', '_.TEXT', '2543000,-3000', '300', '0', 'VE SINH NAM',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2539500,-6500', '2558500,8800', '', '', '',
  # E30 (cung ca): thang ve NET ROI (khong block): 8 bac 1,8 m cach 0,3 m (layer 0, sat tuong trai) trong phong 3 x 4 m -> khoet ve thang 3,8 m2.
  '(princ "\n==E30==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2579000,-1000', '2584000,5000',
  '_.RECTANG', '2580000,0', '2583000,4000', '-LAYER', 'S', '0', '',
  '_.LINE', '2580000,500', '2581800,500', '', '_.LINE', '2580000,800', '2581800,800', '', '_.LINE', '2580000,1100', '2581800,1100', '',
  '_.LINE', '2580000,1400', '2581800,1400', '', '_.LINE', '2580000,1700', '2581800,1700', '', '_.LINE', '2580000,2000', '2581800,2000', '',
  '_.LINE', '2580000,2300', '2581800,2300', '', '_.LINE', '2580000,2600', '2581800,2600', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2579500,-500', '2583500,4500', '', '', '',
  # E31 (nguoi dung 25/11 Karaoke 123 quet tang 1 + 2 mot lan): 2 mat bang 24 x 10 m dat canh nhau (tang 2 doi 30 m), 3 phong 3 / 4 / 5 x 10 m giong nhau.
  #    Tang 1: x 12-24 la sanh mo 120 m2. Tang 2: tuong x 18 chia phong 60 m2 + o thong tang 6 x 10 m co dau X (layer TRUC). Ten mat bang: TEXT
  #    "MAT BANG TANG 1", block thuoc tinh DONG2 "MAT BANG ... TANG 2". Ky vong: tang 1 sanh tach 60 (nhu o X tang 2) + 60.
  '(princ "\n==E31==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2599000,-5000', '2656000,11000',
  '_.RECTANG', '2600000,0', '2624000,10000', '_.LINE', '2603000,0', '2603000,10000', '', '_.LINE', '2607000,0', '2607000,10000', '', '_.LINE', '2612000,0', '2612000,10000', '',
  '_.RECTANG', '2630000,0', '2654000,10000', '_.LINE', '2633000,0', '2633000,10000', '', '_.LINE', '2637000,0', '2637000,10000', '', '_.LINE', '2642000,0', '2642000,10000', '',
  '_.LINE', '2648000,0', '2648000,10000', '', '-LAYER', 'M', 'TRUC', '', '_.LINE', '2648000,0', '2654000,10000', '', '_.LINE', '2648000,10000', '2654000,0', '',
  '-LAYER', 'S', '0', '', '_.TEXT', '2605000,-3000', '500', '0', 'MAT BANG TANG 1',
  "(entmake '((0 . `"BLOCK`") (2 . `"TENMB31`") (70 . 2) (10 0.0 0.0 0.0)))(entmake '((0 . `"LINE`") (8 . `"0`") (10 -3000.0 -400.0 0.0) (11 3000.0 -400.0 0.0)))(entmake '((0 . `"ATTDEF`") (8 . `"0`") (10 0.0 0.0 0.0) (40 . 500.0) (1 . `"`") (3 . `"TEN`") (2 . `"DONG2`") (70 . 0)))(entmake '((0 . `"ENDBLK`")))(princ)",
  "(entmake '((0 . `"INSERT`") (2 . `"TENMB31`") (66 . 1) (10 2638000.0 -3000.0 0.0)))(entmake '((0 . `"ATTRIB`") (8 . `"0`") (10 2638000.0 -3000.0 0.0) (40 . 500.0) (1 . `"MAT BANG BAO CHAY DUOI TRAN TANG 2`") (2 . `"DONG2`") (70 . 0)))(entmake '((0 . `"SEQEND`")))(princ)",
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2599000,-5000', '2656000,11000', '', '', '', # tu chon: phong mot net, khoi cung chi thay 1 / 9 vung
  # E32 (nguoi dung 25/11 "dim nhay tum lum", Karaoke 123 tang 1): vung chu L = hanh lang 20 x 1,8 m + canh 2,7 x 5,4 m (dac 35 % hop bao).
  #    Truoc sua: mot luoi theo hop 20 x 7,2 m, 4 dau bao lech hang, dim cat ngang. Nay cat 2 manh: hanh lang 2 dau bao 5000 | 10000 | 5000, canh 1.
  '(princ "\n==E32==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2659000,-1000', '2681000,8200',
  '_.PLINE', '2660000,0', '2680000,0', '2680000,7200', '2677300,7200', '2677300,1800', '2660000,1800', 'C', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2659500,-500', '2680500,7700', '', '', '',
  '(setq ss (ssget "_X" (list (cons 0 "DIMENSION"))) i 0)(while (< i (sslength ss)) (setq d (entget (ssname ss i)) a (cdr (assoc 13 d)) b (cdr (assoc 14 d))) (if (< 2659000 (car a) 2681000) (princ (strcat "\nKTL " (rtos (car a) 2 0) "," (rtos (cadr a) 2 0) " " (rtos (car b) 2 0) "," (rtos (cadr b) 2 0)))) (setq i (1+ i)))(princ)',
  # E33 (nguoi dung 25/11 "chua bao quanh tuong WC trong phong"): nhu E22 nhung canh cua WC ve polyline kin 40 x 900 mm tren layer TUONG dung tu tuong sanh:
  #    khac vao sanh 1,2 x 1,5 m, 2A/P 0,497 < 0,5 -> truoc sua sanh khong gop (phong 24 m2); nay be rong theo hop bao: gop, 25,8 m2.
  '(princ "\n==E33==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2689000,-1000', '2697000,6000', '_.RECTANG', '2690000,0', '2696000,5000',
  '_.LINE', '2694800,0', '2694800,1400', '', '_.LINE', '2694800,3100', '2694800,3800', '', '_.LINE', '2694800,4500', '2694800,5000', '',
  '_.LINE', '2694800,1500', '2696000,1500', '', '_.LINE', '2694800,3000', '2696000,3000', '', '_.PLINE', '2695800,1500', '2695840,1500', '2695840,2400', '2695800,2400', 'C',
  '-LAYER', 'S', '0', '', '_.RECTANG', '2695200,3900', '2695600,4500',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2689500,-500', '2696500,5500', '', '', '',
  # E34 (nguoi dung 26/11 TESTBCHAY_20_11 "khong, phai tach rieng biet"): nhu E22 nhung o 1,2 x 1,5 m vao tu phong qua o cua phu kin canh o (y 1,5-3,0)
  #    CO CUNG CANH r 1,5 m (layer 0): khong gop sanh nhu E22 ma thanh vung rieng 1,8 m2; phong 24 m2. (Canh chi phu mot phan cho thong = sanh mo, van gop.)
  '(princ "\n==E34==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2709000,-1000', '2717000,6000', '_.RECTANG', '2710000,0', '2716000,5000',
  '_.LINE', '2714800,0', '2714800,1500', '', '_.LINE', '2714800,3100', '2714800,3800', '', '_.LINE', '2714800,4500', '2714800,5000', '',
  '_.LINE', '2714800,1500', '2716000,1500', '', '_.LINE', '2714800,3000', '2716000,3000', '', '-LAYER', 'S', '0', '', '_.RECTANG', '2715200,3900', '2715600,4500',
  '_.ARC', 'C', '2714800,1500', '2714800,3000', 'A', '90',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2709500,-500', '2716500,5500', '', '', '',
  # E35 (nguoi dung 26/11 "vung wc nho trong phong nay, khong duoc bao phong nay"): hanh lang 10 x 1,8 m; phong A 6 x 4,2 m co WC 1,8 x 2 m o goc,
  #    cua WC (cung 0,8 m) mo vao phong A; phong B 4 x 4,2 m co kho 1,8 x 2 m cua mo ra HANH LANG. Ky vong 26/11: WC khong vung (bo_wc_trong_phong=1).
  #    NGUOI DUNG CHOT 30/11 (THAY): o trong nho khong chu, khong thiet bi van khoanh -> o 1,8 x 2 m la vung 3,6 m2 rieng (khong gop vao phong A 21,6);
  #    kho 3,6 m2; phong B 13,2 m2; hanh lang 18 m2.
  '(princ "\n==E35==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2729000,-1000', '2741000,7000', '_.RECTANG', '2730000,0', '2740000,6000',
  '_.LINE', '2730000,1800', '2731000,1800', '', '_.LINE', '2732000,1800', '2736200,1800', '', '_.LINE', '2737000,1800', '2738800,1800', '', '_.LINE', '2739600,1800', '2740000,1800', '',
  '_.LINE', '2736000,1800', '2736000,6000', '', '_.LINE', '2734200,6000', '2734200,4800', '', '_.LINE', '2734200,4000', '2736000,4000', '',
  '_.LINE', '2738200,1800', '2738200,3800', '', '_.LINE', '2738200,3800', '2740000,3800', '', '-LAYER', 'S', '0', '',
  '_.ARC', 'C', '2731000,1800', '2732000,1800', 'A', '90', '_.ARC', 'C', '2736200,1800', '2737000,1800', 'A', '90',
  '_.ARC', 'C', '2738800,1800', '2739600,1800', 'A', '90', '_.ARC', 'C', '2734200,4000', '2734200,4800', 'A', '90',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2729500,-500', '2740500,6500', '', '', '',
  # E36 (nguoi dung 26/11 chieu "phong do cung kha to, co the la kho nen phai bao vung"): nhu E35 nhung o trong phong A 2,5 x 2,75 m (6,9 m2 > 5),
  #    cua chi mo vao phong A. Ky vong: khong bo_wc_trong_phong, o la vung 6,9 m2; phong A 7 x 4,2 m tru o = 22,5 m2.
  #    Phong B 3 x 4,2 m co WC 3 x 2 m (6 m2 > 5) chua lavabo net roi 0,5 x 0,4 m: "co thiet bi WC thi coi la WC" -> bo_wc_thiet_bi=1, phong B con 6,6 m2.
  '(princ "\n==E36==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2749000,-1000', '2761000,7000', '_.RECTANG', '2750000,0', '2760000,6000',
  '_.LINE', '2750000,1800', '2751000,1800', '', '_.LINE', '2752000,1800', '2758000,1800', '', '_.LINE', '2758800,1800', '2760000,1800', '',
  '_.LINE', '2757000,1800', '2757000,6000', '', '_.LINE', '2754500,6000', '2754500,3250', '', '_.LINE', '2754500,3250', '2755300,3250', '',
  '_.LINE', '2756100,3250', '2757000,3250', '', '_.LINE', '2757000,4000', '2757400,4000', '', '_.LINE', '2758200,4000', '2760000,4000', '',
  '-LAYER', 'S', '0', '', '_.RECTANG', '2758500,5300', '2759000,5700',
  '_.ARC', 'C', '2751000,1800', '2752000,1800', 'A', '90', '_.ARC', 'C', '2758000,1800', '2758800,1800', 'A', '90',
  '_.ARC', 'C', '2755300,3250', '2756100,3250', 'A', '-90', '_.ARC', 'C', '2757400,4000', '2758200,4000', 'A', '-90',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2749500,-500', '2760500,6500', '', '', '',
  # E37 (nguoi dung 27/11 TESTBCHAY T1 truc 2-3 "chua kep sat mep tuong"): phong 7 x 4,5 m, WC 1,1 x 3 m goc duoi phai (cua mo len sanh).
  #    Dau tuong tren dung o x 6950 (50 mm truoc mat tuong phai x 7000), ma cua WC cung o x 6950: hai dau thang hang cach 1,5 m bi khep nhu o cua,
  #    vung hut dai 50 x 1500 (28,13 m2). Ky vong: bo cau gia, vung 7 x 4,5 - 1,1 x 3 = 28,2 m2.
  '(princ "\n==E37==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2769000,-1000', '2778000,6000',
  '_.LINE', '2770000,4500', '2776950,4500', '', '_.LINE', '2776950,4500', '2776950,4700', '', '_.LINE', '2769800,4700', '2776950,4700', '',
  '_.LINE', '2777000,4500', '2777000,3000', '', '_.LINE', '2777000,3000', '2776950,3000', '', '_.LINE', '2776950,3000', '2776950,2900', '',
  '_.LINE', '2776950,2900', '2777000,2900', '', '_.LINE', '2777000,2900', '2777000,0', '', '_.LINE', '2777200,4500', '2777200,-200', '',
  '_.LINE', '2770000,0', '2777000,0', '', '_.LINE', '2769800,-200', '2777200,-200', '', '_.LINE', '2770000,0', '2770000,4500', '', '_.LINE', '2769800,-200', '2769800,4700', '',
  '_.LINE', '2775900,3000', '2776160,3000', '', '_.LINE', '2776160,3000', '2776160,2900', '', '_.LINE', '2776000,2900', '2776160,2900', '',
  '_.LINE', '2775900,3000', '2775900,0', '', '_.LINE', '2776000,2900', '2776000,0', '',
  '-LAYER', 'M', 'COT', '', '_.RECTANG', '2776950,4500', '2777250,4700', '-LAYER', 'S', '0', '',
  '_.ARC', 'C', '2776950,3000', '2776160,3000', 'A', '-90',
  (DatCach 'cu'), 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2769500,-500', '2777500,5000', '', '', '', (DatCach ''), # cach cu: ma cua 50 mm (KhepKhe) cua cach cu
  # E38 (nguoi dung 27/11, dam co thong so): phong 12 x 6 m, PCCC_DAM 400x600 theo tim x 6 m cat doi phong. PCCC_RAI LoaiTran KhongTran (khong day san:
  #    d 0,6 > 0,3 m) khong hoi net dam mau, chia 2 khoang 5,8 x 6 m theo mep dam; polyline dam khong lam tuong.
  '(princ "\n==E38==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2779000,-1000', '2793000,7000', '_.RECTANG', '2780000,0', '2792000,6000', '-LAYER', 'S', '0', '',
  'PCCC_DAM', '400x600', '2786000,0', '2786000,6000', '',
  'PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'KhongTran', '3.5', '', 'C', '2779500,-500', '2792500,6500', '', '', '',
  # E39: PCCC_GANDAM dam bet 1400x700 cho line co san (Enter = Giu, khong tu dao); spec "dam" ve 2 dam theo tim, "doc" tra truong dam.
  '(princ "\n==E39==")', '_.LINE', '2800000,0', '2806000,0', '', 'PCCC_GANDAM', '1400x700', '', 'L', '',
  'PCCC_SPEC', "$T\dam.json",
  # E40 (nguoi dung 28/11 TESTVUNGBCHAY lung, WC sau khu rua P.M03): phong 8 x 5 m tuong 1 net; vach 2 net CO NAP (rectang 100 x 4000) tu tuong duoi,
  #    dau tren cach tuong tren 1 m, cung canh cua mo vao WC. Truoc sua: dau co nap "da cham net khac", o cua chu T khong khep, 1 vung 39,6 m2.
  #    Ky vong: khep o cua, 2 vung 25 + 14,5 m2.
  '(princ "\n==E40==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2899000,-1000', '2909000,6000',
  '_.RECTANG', '2900000,0', '2908000,5000', '_.RECTANG', '2905000,0', '2905100,4000', '-LAYER', 'S', '0', '',
  '_.ARC', 'C', '2905100,4000', '2906000,4000', 'A', '90',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2899500,-500', '2908500,5500', '', '', '',
  # E41 (nguoi dung 28/11 lung truc 4/A-B, phong trong che doi): phong 6 x 4 m, 2 than tuong 3 x 0,2 m tu tuong phai (y 0,5 va 3,3 m), hai NAP dau tuong
  #    thang hang x 3 m cach 2,6 m. Truoc sua: khep khe giua hai nap nhu o cua, 2 vung. Ky vong: 1 vung 22,8 m2.
  '(princ "\n==E41==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2919000,-1000', '2927000,5000',
  '_.RECTANG', '2920000,0', '2926000,4000', '_.RECTANG', '2923000,500', '2926000,700', '_.RECTANG', '2923000,3300', '2926000,3500', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2919500,-500', '2926500,4500', '', '', '',
  # E42 (nguoi dung 28/11 lung P.101 dinh o thong tang qua vach 1 net): phong 8 x 4 m, vach x 5 m tren layer thuong (khong lam tuong), o 3 x 4 m co dau X
  #    NET KHUAT (HIDDEN). Truoc sua: X net dut khong nhan, 1 vung 32 m2. Ky vong: o X co gieng khoet khoi phong, 1 vung 20 m2.
  '(princ "\n==E42==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2939000,-1000', '2949000,5000',
  '_.RECTANG', '2940000,0', '2948000,4000', '-LAYER', 'M', 'NETTHAY', '', '_.LINE', '2945000,0', '2945000,4000', '',
  '-LAYER', 'M', 'NETKHUAT', 'L', 'HIDDEN', '', '', '_.LINE', '2945000,0', '2948000,4000', '', '_.LINE', '2945000,4000', '2948000,0', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2939500,-500', '2948500,4500', '', '', '',
  # E43 (nguoi dung 28/11 ram doc lung truc 7-8/A-B): nha 10 x 6 m chia 6 + 4 m; phong phai co 8 chevron ">" net xien 2,8 m buoc 0,3 m (nhu block *U126).
  #    Truoc sua: phong ram 24 m2 co vung. Ky vong: bo_ram_doc=1, chi con vung 36 m2.
  '(princ "\n==E43==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2959000,-1000', '2971000,7000',
  '_.RECTANG', '2960000,0', '2970000,6000', '_.LINE', '2966000,0', '2966000,6000', '', '-LAYER', 'M', 'NETMANH', '',
  '_.PLINE', '2966200,5800', '2966700,3000', '2966200,200', '', '_.PLINE', '2966500,5800', '2967000,3000', '2966500,200', '',
  '_.PLINE', '2966800,5800', '2967300,3000', '2966800,200', '', '_.PLINE', '2967100,5800', '2967600,3000', '2967100,200', '',
  '_.PLINE', '2967400,5800', '2967900,3000', '2967400,200', '', '_.PLINE', '2967700,5800', '2968200,3000', '2967700,200', '',
  '_.PLINE', '2968000,5800', '2968500,3000', '2968000,200', '', '_.PLINE', '2968300,5800', '2968800,3000', '2968300,200', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2959500,-500', '2970500,6500', '', '', '',
  # E44 (nguoi dung 28/11 lo thong tang nhieu tang): 2 mat bang 12 x 6 m (tang 2 doi 20 m), 3 phong 4 x 6 m; phong phai co o 2 x 2 m goc tren.
  #    Tang 1: o 2 x 2 m la phong co cua (khe 0,9 m + cung canh). Tang 2: o do co dau X net khuat (co gieng). Quet 2 tang mot lan.
  #    Ky vong: tang 1 phong 4 m2 duoi o X khong vung (bo_duoi_lo=4); 24/12 L5 (a) "Khong rai": o X tang 2 (cao nhat, khong thang) nho cung khong vung (truoc: vung rieng 4 m2, 7 vung): 6 vung.
  '(princ "\n==E44==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '2979000,-3000', '3013000,7000',
  '_.RECTANG', '2980000,0', '2992000,6000', '_.LINE', '2984000,0', '2984000,6000', '', '_.LINE', '2988000,0', '2988000,6000', '',
  '_.LINE', '2989000,4000', '2989500,4000', '', '_.LINE', '2990400,4000', '2991000,4000', '', '_.LINE', '2989000,4000', '2989000,6000', '', '_.LINE', '2991000,4000', '2991000,6000', '',
  '_.RECTANG', '3000000,0', '3012000,6000', '_.LINE', '3004000,0', '3004000,6000', '', '_.LINE', '3008000,0', '3008000,6000', '',
  '_.LINE', '3009000,4000', '3011000,4000', '', '_.LINE', '3009000,4000', '3009000,6000', '', '_.LINE', '3011000,4000', '3011000,6000', '',
  '-LAYER', 'M', 'NETKHUAT', '', '_.LINE', '3009000,4000', '3011000,6000', '', '_.LINE', '3009000,6000', '3011000,4000', '',
  '-LAYER', 'S', '0', '', '_.ARC', 'C', '2989500,4000', '2990400,4000', 'A', '-90',
  '_.TEXT', '2983000,-2000', '500', '0', 'MAT BANG TANG 1', '_.TEXT', '3003000,-2000', '500', '0', 'MAT BANG TANG 2',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '2979500,-3000', '3012500,6500', '', '', '',
  # E45 (nguoi dung 28/11 cot loi): phong 8 x 5 m, cot 600 x 1100 loi tu tuong tren 1,1 m (canh >= 1 m: LamGon cu con khac). Ky vong: 40 m2 (4 dinh).
  '(princ "\n==E45==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3019000,-1000', '3029000,6000',
  '_.RECTANG', '3020000,0', '3028000,5000', '-LAYER', 'M', 'COT', '', '_.RECTANG', '3023700,3900', '3024300,5000', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3019500,-500', '3028500,5500', '', '', '',
  # E46 (nguoi dung 28/11 sanh truoc thang bo + hanh lang): hanh lang 10 x 1,2 m, dau phai sanh 2,2 x 1,2 m truoc buong thang (block THANG_BO46,
  #    cua thang co cung canh), tru 0,2 x 0,8 m duoi chan tuong buong thang (khe 0,4 m khep). Truoc sua: sanh gop vao hanh lang 14,64 m2.
  #    Ky vong: sanh_thang_bo=1, hai vung 12 + 2,64 m2.
  '(princ "\n==E46==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3039000,-1000', '3053000,5000',
  '_.LINE', '3040000,0', '3052200,0', '', '_.LINE', '3040000,0', '3040000,1200', '', '_.LINE', '3040000,1200', '3050000,1200', '',
  '_.LINE', '3052200,0', '3052200,4200', '', '_.LINE', '3050000,1200', '3050000,4200', '', '_.LINE', '3050000,4200', '3052200,4200', '',
  '_.RECTANG', '3049800,0', '3050000,800', '_.LINE', '3050000,1200', '3050500,1200', '', '_.LINE', '3051400,1200', '3052200,1200', '',
  '-LAYER', 'S', '0', '', '_.RECTANG', '3050100,1700', '3052100,4100', '-BLOCK', 'THANG_BO46', '3050100,1700', 'L', '', '-INSERT', 'THANG_BO46', '3050100,1700', '1', '', '0',
  '_.ARC', 'C', '3050500,1200', '3051400,1200', 'A', '90',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3039500,-500', '3052700,4700', '', '', '',
  # E47 (nguoi dung 28/11 lung truc 6-7/A-B): phong 5 x 4,85 m co dau X NET KHUAT ve LECH (net 6 m va 4,8 m cat nhau o 40 % / 58 %, mot dau giua canh trai):
  #    OXKhuat khong nhan; nhan theo mat (OXMat) -> o thong tang (thong_tang=1). Nguoi dung 23/12: quet mot tang, o khong thang => 0 vung.
  '(princ "\n==E47==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3059000,-1000', '3066000,6000', '_.RECTANG', '3060000,0', '3065000,4850',
  '-LAYER', 'M', 'NETKHUAT', '', '_.LINE', '3060000,0', '3063500,4850', '', '_.LINE', '3063400,0', '3060000,3350', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3059500,-500', '3065500,5350', '', '', '',
  # E48 (nguoi dung 28/11 TESTVUNGBCHAY tang 1 P.104: cot truc 3 tren layer truc, tuong ho dung cho cot): phong 8 x 2,8 m; tuong tren 2 manh ho 0,2 m
  #    (cho cot), nap manh phai x 3 m; hop tuong nho duoi tuong duoi, mep x 3 m cham GIUA mat tuong duoi. Truoc sua: khep khe 2,8 m nap - hop, che 2 phong.
  #    Ky vong: 1 vung 22,4 m2.
  '(princ "\n==E48==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3069000,-1000', '3079000,4000',
  '_.LINE', '3070000,0', '3078000,0', '', '_.LINE', '3070000,0', '3070000,2900', '', '_.LINE', '3078000,0', '3078000,2900', '',
  '_.RECTANG', '3070000,2800', '3072800,2900', '_.RECTANG', '3073000,2800', '3078000,2900', '_.RECTANG', '3073000,-100', '3073100,0',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3069500,-500', '3078500,3400', '', '', '',
  # E49 (review 28/11 CHAN 1, TESTVUNGBCHAY tang 1 truc 7-8): phong chu L 22,21 m2 (4,89 x 3,18 + dai 1,525 x 4,365), dau X net khuat 4,5 x 3,2 m goc duoi
  #    trai cach tuong phai 0,39 m. Truoc sua: manh con lai co duoi hep 0,39 m bi PhongThat bo, chi con vung o 14,33. Ky vong: dai 6,63 m2 (nguoi dung 23/12: o X 14,33 khong thang, quet mot tang => khong vung).
  '(princ "\n==E49==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3089000,-1000', '3096000,8500',
  '_.PLINE', '3090000,0', '3094890,0', '3094890,7545', '3093365,7545', '3093365,3180', '3090000,3180', 'C',
  '-LAYER', 'M', 'NETKHUAT', '', '_.LINE', '3090000,0', '3094500,3200', '', '_.LINE', '3090000,3200', '3094500,0', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3089500,-500', '3095500,8000', '', '', '',
  # E49b (review lan 2 30/11): nhu E49 nhung tuong phai cach mep o X 0,55 m. Truoc sua (dai khe 0,5 m): manh 9,08 m2 van bi bo. Ky vong: 7,32 m2 (23/12: o X khong vung).
  '(princ "\n==E49b==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3209000,-1000', '3217000,8500',
  '_.PLINE', '3210000,0', '3215050,0', '3215050,7545', '3213365,7545', '3213365,3180', '3210000,3180', 'C',
  '-LAYER', 'M', 'NETKHUAT', '', '_.LINE', '3210000,0', '3214500,3200', '', '_.LINE', '3210000,3200', '3214500,0', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3209500,-500', '3216500,8000', '', '', '',
  # E50 (review 28/11 muc 2): hinh E41 (hai nap dau tuong thang hang cach 2,6 m) + CUA 2 CANH 1,3 m lap kin khe. Truoc sua: khe giua hai nap khong khep
  #    du co cua, 1 vung 22,8. Ky vong (luat 14/11 "co cua thi khep"): 2 vung 7,8 + 15 m2.
  '(princ "\n==E50==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3099000,-1000', '3107000,5000',
  '_.RECTANG', '3100000,0', '3106000,4000', '_.RECTANG', '3103000,500', '3106000,700', '_.RECTANG', '3103000,3300', '3106000,3500',
  '-LAYER', 'S', '0', '', '_.ARC', 'C', '3103000,700', '3104300,700', 'A', '90', '_.ARC', 'C', '3103000,3300', '3103000,2000', 'A', '90',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3099500,-500', '3106500,4500', '', '', '',
  # E83-E88 (P3 02/12 mot VUNG_TRUONGHOC_NHAPHO, truonghoc.dxf no block): nha 10 x 8 m, tuong ngang 0,2 m (y 4000-4200) chua khe 4,1 m (x +2000..+6100,
  #    > HO_CUA 3 m). E83 DUONG: cua 1 canh 1,0 m (24 % khe) + net cua so THAY3 3,1 m tren mat duoi => 2 vung 40 + 38. E84 AM: chi net cua so 1 mat,
  #    khong cua => khong khep. (Ca am nhom bac chua co: 3 net cach deu bi ThangRoi nhan thang; giao P5-L8.) E86 DUONG: net cua so ca HAI mat
  #    (o cua so trong long tuong, khong cua) => phong tren 38. Khe ho van bi buoc sau chia 40 + 40: kiem bang vung 38. E87 DUONG (b): hai khoi tuong kin lech nhau, khe 20 mm giua day khoi tren va dinh khoi
  #    duoi (goc khoi, khong dau ho) => 2 vung. E88 AM (b): nhu E87, khe 40 mm (> 30 mm) => 1 vung.
  '(princ "\n==E83==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '5599000,-1000', '5611000,9000',
  '_.RECTANG', '5600000,0', '5610000,8000', '_.RECTANG', '5600000,4000', '5602000,4200', '_.RECTANG', '5606100,4000', '5610000,4200',
  '-LAYER', 'M', 'THAY3', '', '_.LINE', '5603000,4000', '5606100,4000', '', '-LAYER', 'S', '0', '', '_.ARC', 'C', '5602000,4200', '5603000,4200', 'A', '90',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '5599500,-500', '5610500,8500', '', '', '',
  '(princ "\n==E84==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '5619000,-1000', '5631000,9000',
  '_.RECTANG', '5620000,0', '5630000,8000', '_.RECTANG', '5620000,4000', '5622000,4200', '_.RECTANG', '5626100,4000', '5630000,4200',
  '-LAYER', 'M', 'THAY3', '', '_.LINE', '5622000,4000', '5626100,4000', '', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '5619500,-500', '5630500,8500', '', '', '',
  '(princ "\n==E86==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '5659000,-1000', '5671000,9000',
  '_.RECTANG', '5660000,0', '5670000,8000', '_.RECTANG', '5660000,4000', '5662000,4200', '_.RECTANG', '5666100,4000', '5670000,4200',
  '-LAYER', 'M', 'THAY3', '', '_.LINE', '5662000,4000', '5666100,4000', '', '_.LINE', '5662000,4200', '5666100,4200', '', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '5659500,-500', '5670500,8500', '', '', '',
  '(princ "\n==E87==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '5679000,-1000', '5687000,5000',
  '_.RECTANG', '5680000,0', '5686000,4000', '_.RECTANG', '5680000,1900', '5683200,2100', '_.RECTANG', '5683000,2120', '5686000,2320', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '5679500,-500', '5686500,4500', '', '', '',
  '(princ "\n==E88==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '5689000,-1000', '5697000,5000',
  '_.RECTANG', '5690000,0', '5696000,4000', '_.RECTANG', '5690000,1900', '5693200,2100', '_.RECTANG', '5693000,2140', '5696000,2340', '-LAYER', 'S', '0', '',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '5689500,-500', '5696500,4500', '', '', '',
  # E51 (review 28/11 muc 3 + lan 3): ba phong 6 x 4 m co chu "DOC 1%", "DOC i=2%", "DOC i=" (doc thoat nuoc san, < 5 % nguoi dung chot 30/11).
  #    Truoc sua: coi la ram, bo phong. Ky vong: 3 vung.
  '(princ "\n==E51==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3109000,-1000', '3129000,5000',
  '_.RECTANG', '3110000,0', '3128000,4000', '_.LINE', '3116000,0', '3116000,4000', '', '_.LINE', '3122000,0', '3122000,4000', '',
  '-LAYER', 'S', '0', '', '_.TEXT', '3112000,2000', '250', '0', 'DOC 1%', '_.TEXT', '3118000,2000', '250', '0', 'DOC i=2%', '_.TEXT', '3124000,2000', '250', '0', 'DOC i=',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3109500,-500', '3128500,4500', '', '', '',
  # E54 (review lan 2 + lan 3 30/11): nha 42 x 4 m chia 7 phong 6 x 4 m; 6 phong dau co chu "DOC 1:8", "RAM DOC", "DOC LEN", "DOC 15%", "DOC i=15%",
  #    "DOC LEN i=12%" (nhan ram that). Ky vong: bo_ram_doc=6, chi con phong cuoi 24 m2 (phep kiem duong cho nhanh chu ram; E51 la chieu am).
  '(princ "\n==E54==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3229000,-1000', '3273000,5000',
  '_.RECTANG', '3230000,0', '3272000,4000', '_.LINE', '3236000,0', '3236000,4000', '', '_.LINE', '3242000,0', '3242000,4000', '',
  '_.LINE', '3248000,0', '3248000,4000', '', '_.LINE', '3254000,0', '3254000,4000', '', '_.LINE', '3260000,0', '3260000,4000', '', '_.LINE', '3266000,0', '3266000,4000', '',
  '-LAYER', 'S', '0', '', '_.TEXT', '3232000,2000', '250', '0', 'DOC 1:8', '_.TEXT', '3238000,2000', '250', '0', 'RAM DOC',
  '_.TEXT', '3244000,2000', '250', '0', 'DOC LEN', '_.TEXT', '3250000,2000', '250', '0', 'DOC 15%',
  '_.TEXT', '3256000,2000', '250', '0', 'DOC i=15%', '_.TEXT', '3262000,2000', '250', '0', 'DOC LEN i=12%',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3229500,-500', '3272500,4500', '', '', '',
  # E55 (nguoi dung 30/11, anh mau 3 thiet bi: phong chua lavabo / tieu nam / bon cau = WC, nhan theo HINH, moi co phong, ca phong co ten):
  #    nha 36 x 4 m chia 6 phong 6 x 4 m. P1 lavabo net roi (2 elip long nhau + lo thoat tron); P2 bon cau BLOCK ten vo nghia "KHOI55" (ket chu nhat
  #    + long elip + nap); P3 tieu nam net roi (khung chu nhat + chu V + lo thoat); P4 chu "P.105" + bon cau net roi; P5 chau bep chu nhat co lo thoat
  #    + bep 2 vong tron (khong phai WC); P6 trong. Ky vong: bo_wc_hinh=4 (bon_cau 2, lavabo 1, tieu_nam 1), con 2 vung 24 m2 (P5, P6).
  '(princ "\n==E55==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3279000,-1000', '3317000,5000',
  '_.RECTANG', '3280000,0', '3316000,4000', '_.LINE', '3286000,0', '3286000,4000', '', '_.LINE', '3292000,0', '3292000,4000', '',
  '_.LINE', '3298000,0', '3298000,4000', '', '_.LINE', '3304000,0', '3304000,4000', '', '_.LINE', '3310000,0', '3310000,4000', '',
  '-LAYER', 'S', '0', '',
  '_.ELLIPSE', 'C', '3283000,3700', '3283250,3700', '200', '_.ELLIPSE', 'C', '3283000,3680', '3283180,3680', '130', '_.CIRCLE', '3283000,3680', '25',
  '_.RECTANG', '3288750,3780', '3289250,3980', '_.ELLIPSE', 'C', '3289000,3480', '3289000,3760', '190', '_.ELLIPSE', 'C', '3289000,3460', '3289000,3680', '130',
  '-BLOCK', 'KHOI55', '3289000,3480', 'C', '3288600,3150', '3289400,3990', '', '-INSERT', 'KHOI55', '3289000,3480', '1', '', '0',
  '_.RECTANG', '3294800,3600', '3295200,3950', '_.LINE', '3294850,3900', '3295000,3650', '3295150,3900', '', '_.CIRCLE', '3295000,3700', '20',
  '_.TEXT', '3300000,1500', '300', '0', 'P.105',
  '_.RECTANG', '3300750,3780', '3301250,3980', '_.ELLIPSE', 'C', '3301000,3480', '3301000,3760', '190', '_.ELLIPSE', 'C', '3301000,3460', '3301000,3680', '130',
  '_.RECTANG', '3305000,3400', '3307200,3950', '_.RECTANG', '3305500,3500', '3306000,3900', '_.CIRCLE', '3305750,3700', '25',
  '_.CIRCLE', '3306600,3680', '100', '_.CIRCLE', '3306600,3680', '60',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3279500,-500', '3316500,4500', '', '', '',
  # E52 (review 28/11 muc 5): khong layer tuong (layer 0): phong 6 x 4 m + o khung ten 2 x 0,8 m chu "P. GIAM DOC" cach 9 m. Truoc sua: o khung ten thanh
  #    vung 1,6 m2 (phong_ten, L8 giu qua bo_cum). Ky vong: 1 vung 24 m2.
  '(princ "\n==E52==")', '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '3129000,-1000', '3148000,5000',
  '_.RECTANG', '3130000,0', '3136000,4000', '_.RECTANG', '3145000,0', '3147000,800', '_.TEXT', '3145200,300', '250', '0', 'P. GIAM DOC',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3129500,-500', '3147500,4500', '', '', '',
  # E53 (review 28/11 muc 4): nha vuong xoay 45 do canh 25 m chia doi, 2 truc giua layer TRUC53 net CENTER dai qua tuong 1,5 m. Truoc sua: 2 truc cheo
  #    thanh "dau X net khuat" > 300 m2, bo ca 2 phong (0 vung). Ky vong: 2 vung 312,51 m2.
  '(princ "\n==E53==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3160000,0', '3200000,40000',
  '_.PLINE', '3180000,2322', '3197678,20000', '3180000,37678', '3162322,20000', 'C', '_.LINE', '3180000,2322', '3180000,37678', '',
  '-LAYER', 'M', 'TRUC53', 'L', 'CENTER', '', '', '_.LINE', '3170100,10100', '3189900,29900', '', '_.LINE', '3170100,29900', '3189900,10100', '',
  '-LAYER', 'S', '0', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3160500,500', '3199500,39500', '', '', '',
  # E56 (30/11 nha pho: ghep tang theo khung nha khi khong co cap phong trung m2): tang 1 nha 12 x 6 m, 3 phong 3 / 4 / 5 x 6 m (truc 1-4 / A-B);
  #    tang 2 (doi x +30 m) chi truc 2-4: 2 phong 5,5 x 6 + 3,5 x 6 m (o X thong tang ben phai) -> khong cap phong cung m2 + cung co, hop 2 tang
  #    lech 3 m (DoiTang cu khong ghep). Bong truc = block ten vo nghia MODUL56 (vong tron r 400 + ATTRIBUTE ten truc), nhu MODUL-X nha pho.
  #    Ky vong: ghep_tang=1/2:truc(3x2) doi=-30000,0; phong 5 x 6 m tang 1 duoi o X: 30 -> 9 (bo_duoi_lo=21); 5 vung 18, 24, 9, 33, 21.
  '(princ "\n==E56==")', '-LAYER', 'M', 'TUONG', '', '_.ZOOM', 'W', '3327000,-3500', '3375000,7500',
  '_.RECTANG', '3330000,0', '3342000,6000', '_.LINE', '3333000,0', '3333000,6000', '', '_.LINE', '3337000,0', '3337000,6000', '',
  '_.RECTANG', '3363000,0', '3372000,6000', '_.LINE', '3368500,0', '3368500,6000', '',
  '-LAYER', 'M', 'TRUC', '', '_.LINE', '3368500,0', '3372000,6000', '', '_.LINE', '3368500,6000', '3372000,0', '', '-LAYER', 'S', '0', '',
  "(entmake '((0 . `"BLOCK`") (2 . `"MODUL56`") (70 . 2) (10 0.0 0.0 0.0)))(entmake '((0 . `"CIRCLE`") (8 . `"0`") (10 0.0 0.0 0.0) (40 . 400.0)))(entmake '((0 . `"ATTDEF`") (8 . `"0`") (10 -100.0 -150.0 0.0) (40 . 300.0) (1 . `"`") (3 . `"TEN`") (2 . `"X`") (70 . 0)))(entmake '((0 . `"ENDBLK`")))(princ)",
  "(defun tr56 (x y s) (entmake (list '(0 . `"INSERT`") '(2 . `"MODUL56`") '(8 . `"A_NOTE`") '(66 . 1) (list 10 x y 0.0))) (entmake (list '(0 . `"ATTRIB`") '(8 . `"A_NOTE`") (list 10 (- x 100.0) (- y 150.0) 0.0) '(40 . 300.0) (cons 1 s) '(2 . `"X`") '(70 . 0))) (entmake '((0 . `"SEQEND`"))))",
  '(tr56 3330000.0 -1500.0 "1")(tr56 3333000.0 -1500.0 "2")(tr56 3337000.0 -1500.0 "3")(tr56 3342000.0 -1500.0 "4")(tr56 3328500.0 0.0 "A")(tr56 3328500.0 6000.0 "B")(princ)',
  '(tr56 3363000.0 -1500.0 "2")(tr56 3367000.0 -1500.0 "3")(tr56 3372000.0 -1500.0 "4")(tr56 3361500.0 0.0 "A")(tr56 3361500.0 6000.0 "B")(princ)',
  '_.TEXT', '3333000,-3000', '400', '0', 'MAT BANG TANG 1', '_.TEXT', '3363000,-3000', '400', '0', 'MAT BANG TANG 2',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3327000,-3500', '3374500,7000', '', '', '', # tu chon: phong mot net, khoi cung chi thay 1 / 5 vung
  # E57 (nguoi dung 30/11 "phong khong vuong vuc, chu L / da giac"; phong_vung.md muc Phong khong vuong vuc): 4 nha tuong 200 cach 20 m.
  #    (1) phong chu T than 9 x 4,5 m chan 3 x 3 m: mieng 2,8 m giua 2 goc lom bi CacMat khep nhu o cua -> luat (e) gop: 1 vung 46,24 (truoc 37,84 + 8,4);
  #    (2) hoc 1,5 x 0,8 m tren tuong 7 m gop vao phong: 33,68 (truoc mat hoc 32,64); (3) vat goc 0,5 m giu vat: 32,54 (truoc 32,64 lan ra ngoai mat tuong);
  #    (4) hoc 3,5 x 0,8 m: LamGon giu bac (hoc), 35,28 (truoc 38,08 keo ca tuong ra duong ngoai).
  '(princ "\n==E57==")', 'PCCC_SPEC', "$T\e57.json", '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '3398000,-2000', '3470000,10000',
  (DatCach 'cu'), 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3398000,-2000', '3470000,10000', '', '', '', (DatCach ''), # cach cu: mieng phong, hoc (MiengPhong) cua cach cu
  # E58 (30/11 hinh phong hl_L_thang_goc): buong thang 3 x 5 m hai ve net roi (moi ve 1,4 x 3,1 m = 4,3 m2 < 50 % buong 14,2 m2) -> cong hai ve:
  #    buong thang bo (thang_2_ve=1). Ky vong 3 vung 57,62 / 43,94 / 43,12 (truoc them buong thang 9,9 m2).
  '(princ "\n==E58==")', 'PCCC_SPEC', "$T\e58.json", '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '3498000,-2000', '3516000,14000',
  (DatCach 'cu'), 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3498000,-2000', '3516000,14000', '', '', '', (DatCach ''), # cach cu: buong thang hai ve net roi (BuongThang) cua cach cu
  # E59 (30/11 thang_ho_x30): phong 10 x 7 m xoay 30 do, ve thang 1,2 x 3,3 m ap tuong: khoet theo 4 goc that (4 m2 gom noi 0,3 m),
  #    khong theo hop truc toa do (truoc khoet 6,9 m2, vung 59,7). Ky vong 1 vung 62,68.
  '(princ "\n==E59==")', 'PCCC_SPEC', "$T\e59.json", '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '3528000,-2000', '3552000,14000',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3528000,-2000', '3552000,14000', '', '', '',
  # E60 (30/11 gieng_X_x0): gieng 1,85 x 1,85 m vach 100 co dau X tren layer thuong XX (4 dau X la 4 goc mat kin) = o X: khoet, khong vung
  #    (truoc gieng thanh vung 3,42 m2); o vuong 1 x 1 m + X cung layer giua phong (nhu block ong thoat nuoc: < 1,5 m2, khong mat kin rieng) khong nhan.
  #    Ky vong: o_x_net_khuat=1, 1 vung 62,84.
  '(princ "\n==E60==")', 'PCCC_SPEC', "$T\e60.json", '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '3568000,-2000', '3582000,9000',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3568000,-2000', '3582000,9000', '', '', '',
  # E61-E64 (30/11 C, hoc_bao_chay khung 7 / TESTBCHAY): (61) phong co bac 0,5 m (< 0,6 t: LamGon gop ra duong ngoai) ma phan lap vao chua chu WC
  #    cua WC ke: giu duong bao goc (lam_gon_giu_goc=1), vung 20,54 (truoc 22,04 lan vao WC); (62) can ho 8 x 6 m chu "CAN HO 12" + WC vach 2 net cach
  #    100 tren layer thuong TDM NET THAY: mat nuot WC giu, dung lai bang vach 2 net (tach_vach_hai_net=1): phong 41,63, WC bo; can "CAN HO 13" vach
  #    1 net: giu ca mat 45,24 (giu_mat_nuot_wc=1) (truoc bo ca 2 can); (63) chu VNI "VE" + A-umlaut + " SINH" = VE SINH: phong 6 x 4 bo (truoc thanh vung), chu
  #    Unicode "PHONG KHACH" co dau van vung; (64) tru tay vin thang xoan (cung 270 do R 0,26 + duoi + vong kin D 0,22 o giua): khong phai lavabo, 1 vung 22,04.
  '(princ "\n==E61==")', 'PCCC_SPEC', "$T\e61.json", '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '3598000,-3000', '3608000,6000',
  (DatCach 'cu'), 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3598000,-3000', '3608000,6000', '', '', '', (DatCach ''), # cach cu: LamGon cua cach cu
  '(princ "\n==E62==")', 'PCCC_SPEC', "$T\e62.json", '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '3618000,-2000', '3650000,8000',
  (DatCach 'cu'), 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3618000,-2000', '3650000,8000', '', '', '', (DatCach ''), # cach cu: tach vach hai net (NhanMieng) cua cach cu
  '(princ "\n==E63==")', 'PCCC_SPEC', "$T\e63.json", '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '3658000,-2000', '3678000,6000',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3658000,-2000', '3678000,6000', '', '', '',
  '(princ "\n==E64==")', 'PCCC_SPEC', "$T\e64.json", '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '3688000,-2000', '3698000,6000',
  '_.ARC', 'C', '3693000,2000', '3693260,2000', '3693000,1740', '_.LINE', '3693260,2000', '3693340,1740', '', '_.CIRCLE', '3693000,2000', '110',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '3688000,-2000', '3698000,6000', '', '', '',
  '(princ "\n==EHET==")', '_.QSAVE')) -join "`r`n" | Set-Content -Encoding ascii "$T\kb7.scr"
'{"ops":[{"op":"dam","bxh":"300x500","p":[[2810000,0],[2816000,0],[2816000,4000]]},{"op":"doc","gi":"dt","l":"PCCC_DAM"},{"op":"dam","bxh":"abc","p":[[0,0],[1000,0]]}]}' |
  Set-Content -Encoding ascii "$T\dam.json"
$p7 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb7.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb7.out.txt"
if (-not $p7.WaitForExit(180000)) { Stop-Process -Id $p7.Id -Force; throw "accoreconsole qua 3 phut (review 20/11): $T\kb7.out.txt" }
$out7 = DocRa 'kb7'
function CaRv($ten) { $i = $out7.LastIndexOf("==$ten=="); if ($i -lt 0) { return '' }; $j = $out7.IndexOf('==E', $i + 6); if ($j -lt 0) { $j = $out7.Length }; $out7.Substring($i, $j - $i) }
function DtVung($c) { @([regex]::Matches($c, 'V\S+ng t\S+ d\S+ng m2=([\d.]+) ') | ForEach-Object { [double]$_.Groups[1].Value }) }
$e5 = CaRv 'E5'
Kiem ($e5 -match 'nho=0 ' -and ([regex]::Matches($e5, 'PCCC_RAI BC_KHOI n=1 ')).Count -eq 2) `
  'Review CHAN 4: MaiKeo khong gom phong nho nhu khoang dam: 2 phong 2,8 x 3 m chung tuong, moi phong 1 dau bao (truoc: 1 dau tren tuong chung)'
$e2m = CaRv 'E2M'
Kiem ($e2m -match 'hien_nghi=' -and $e2m -notmatch 'bo_hien=' -and (DtVung $e2m).Count -eq 4) `
  "Review CHAN 2: hanh lang / phong hep co cot trong tuong ngoai (tuong 1 net) khong bi coi la hien: hien_nghi, du 4 phong (vung=$((DtVung $e2m) -join ','))"
$e2c = CaRv 'E2C'
Kiem ((DtVung $e2c) -contains 40 -and (DtVung $e2c) -contains 42) "L1 giu dung (CoTran): cot giua tuong 1 net khong bac cau thanh tuong ao: hanh lang 40 m2, phong 42 m2 (vung=$((DtVung $e2c) -join ','))"
$e3c = CaRv 'E3'
Kiem ($e3c -match 'chu_khu_khoang_giua=1 ' -and $e3c -notmatch 'bo_khoang_khu_ten' -and $e3c -match 'mai_keo cot=27 phong_chia=1 khoang=8 ') `
  'Review CHAN 3: chu MAI CHE o khoang giua xuong (mai che doc canh dai, khong tuong ngan): giu khoang, chi bao; van 8 khoang'
$e1 = CaRv 'E1'
Kiem ((DtVung $e1).Count -eq 1 -and (DtVung $e1)[0] -gt 400) "Review CHAN 1: cua cuon 5,2 m de trong giua 2 cot trong tuong 2 net van khep: 1 vung > 400 m2 (vung=$((DtVung $e1) -join ','))"
$e8 = CaRv 'E8'
Kiem ((DtVung $e8).Count -eq 1 -and (DtVung $e8)[0] -gt 50) "Review CHAN 1: tru tuong polyline kin 1000 x 220 khong phai cot, cua so 1,5 m van khep: 1 vung (vung=$((DtVung $e8) -join ','))"
$e4 = CaRv 'E4'
Kiem ($e4 -match 'bo_cum=1 phong=1 ' -and (DtVung $e4).Count -eq 2) "Review NEN SUA 1 (L8): phong chu PHONG trong hinh chi tiet cach mat bang 20 m van bo theo cum, rai 2 phong (vung=$((DtVung $e4) -join ','))"
$e9 = CaRv 'E9'
Kiem ($e9 -match 'mai_keo cot=12 phong_chia=1 khoang=5 ') 'Review NEN SUA 2: phong hop co ten va phong khong ten khong cot canh xuong khong chia theo hang cot muon; chi xuong 5 khoang'
$e9b = CaRv 'E9B'
Kiem ($e9b -match 'mai_keo cot=12 phong_chia=2 khoang=10 ') 'DuongViKeo luot muon: xuong ke ben chung tuong khong ve cot van chia 5 khoang theo hang cot xuong ben'
$e10 = CaRv 'E10'
Kiem ($e10 -match 'phong_bom_trong_nha m2=40 ' -and $e10 -match 'bo_khu_ten=1 ' -and (DtVung $e10) -contains 40 -and (DtVung $e10) -contains 160) `
  "Review NEN SUA 3 (L5): phong bom trong nha van rai (40 m2), nha bom dung rieng bo (vung=$((DtVung $e10) -join ','))"
$e11 = CaRv 'E11'
Kiem ($e11 -match 'mai_keo bo_khoang_khu_ten=1 ' -and $e11 -notmatch 'bo_ke_mai_che' -and @(DtVung $e11 | Where-Object { $_ -eq 35.4 }).Count -eq 2) `
  "Review NEN SUA 4 (L5b): KHO 1, KHO 2 co chu ten sat dai mai che khong bo theo (vung=$((DtVung $e11) -join ','))"
$e7 = CaRv 'E7'
Kiem ($e7 -match 'khoet_thang=1 ' -and $e7 -match 'bo_buong_thang=1 m2=64 ' -and (DtVung $e7) -contains 96) `
  "Review NEN SUA 5 (L7): thang sat goc khoet, thang 6 x 6 m trong phong 8 x 8 m = buong thang bo, thang giua phong 12 x 8 m khong khoet (vung=$((DtVung $e7) -join ','))"
$e12 = CaRv 'E12'
Kiem ((DtVung $e12) -contains 40 -and (DtVung $e12) -notcontains 19.8) `
  "Karaoke ABC 21/11: tuong ngan hai ben hanh lang thang hang (chu T hai dau khe) khong khep khe ngang hanh lang: 1 vung 40 m2 (vung=$((DtVung $e12) -join ','))"
$e13 = CaRv 'E13'
Kiem (@(DtVung $e13 | Where-Object { $_ -gt 39.9 -and $_ -lt 40.1 }).Count -eq 1 -and @(DtVung $e13 | Where-Object { $_ -lt 15 }).Count -eq 0) `
  "Karaoke ABC 21/11: ma cua phong bac (canh elip) va tru loi thang hang tuong ngan nam khong khep khe ngang hanh lang: 1 vung ~40 m2 (vung=$((DtVung $e13) -join ','))"
$e14 = CaRv 'E14'
Kiem ((DtVung $e14) -contains 12 -and (DtVung $e14) -contains 32) `
  "Karaoke ABC 21/11: net trong block cua (canh, khuon) tren layer tuong khong lam tuong: loi 1,5 x 8 m du 12 m2, phong 32 m2 (vung=$((DtVung $e14) -join ','))"
$e15 = CaRv 'E15'
Kiem ((DtVung $e15) -contains 96 -and (DtVung $e15) -notcontains 48) `
  "Can ho 441 21/11: block gom moi cua cua tang (hop rong ca 2 chieu > 3,5 m) khong phai 1 cua: khe 6 m khong khep, 1 vung 96 m2 (vung=$((DtVung $e15) -join ','))"
$e16 = CaRv 'E16'
Kiem ($e16 -notmatch 'bo_sanh_thang' -and (DtVung $e16) -contains 15) `
  "Nguoi dung 21/11: sanh sat gieng thang co 3 cua quanh bien (hanh lang chung, khong phai buong dem) van rai 15 m2 (vung=$((DtVung $e16) -join ','))"
$e17 = CaRv 'E17'
Kiem ((DtVung $e17).Count -eq 1 -and (DtVung $e17) -contains 27.84) `
  "Karaoke 123 21/11: hatch tuong da no (net 45 do ngan trong dai tuong) khong khep ngang goc phong: 1 vung 27,84 m2 (vung=$((DtVung $e17) -join ','))"
$e18 = CaRv 'E18'
# Sua vong 1 (soat 01/12 S1; nguoi dung 30/11 20:50 (1/) + GIAN PHONG 01/12): loi doc 2 m (10,8) gap hanh lang 14,4 o GOC chu L, khong tuong / cua o y 6000
#   -> MOT vung hanh lang 28,8 (truoc: 18 + 10,8, buoc (e) cu doi hai dau cau la goc lom). O giao van khong bi bo (khong co 3,6).
Kiem ((DtVung $e18) -contains 28.8 -and (DtVung $e18) -notcontains 10.8 -and (DtVung $e18) -notcontains 3.6) `
  "Karaoke 123 21/11: o giao hanh lang 2,0 x 1,8 m khong bi bo nhu dai tuong; loi doc 2 m + o giao + hanh lang 14,4 (chu L, khong tuong / cua) MOT vung 28,8 m2 (vung=$((DtVung $e18) -join ','))"
$e19 = CaRv 'E19'
Kiem ((DtVung $e19) -contains 21.6 -and (DtVung $e19) -contains 16.5) `
  "Karaoke 123 21/11: lan can / mep san 2 net (layer thuong) noi 2 tuong khep hanh lang tren o thang ho: vung 21,6 m2 (vung=$((DtVung $e19) -join ','))"
$e20 = CaRv 'E20'
Kiem ($e20 -notmatch 'bo_sanh_thang' -and (DtVung $e20) -contains 15) `
  "Nguoi dung 21/11: phong sat gieng thang co chu SANH TIEP TAN la sanh chung, khong bo nhu sanh thang may: rai 15 m2 (vung=$((DtVung $e20) -join ','))"
$e21 = CaRv 'E21'
Kiem ($e21 -notmatch 'bo_khu_ten' -and (DtVung $e21) -contains 80) `
  "Truong hoc 21/11: chu PHONG BO MON (PHONGBOMON) khong phai phong bom: rai 80 m2 (vung=$((DtVung $e21) -join ','))"
$e22 = CaRv 'E22'
Kiem ($e22 -match 'gop_sanh=1 ' -and (DtVung $e22).Count -eq 1 -and (DtVung $e22) -contains 25.8) `
  "Nguoi dung 21/11: sanh nho truoc WC (canh mo tron = cau) gop vao phong; kho canh lan tuong, buong xi khong gop: 24 + 1,8 = 25,8 m2 (vung=$((DtVung $e22) -join ','))"
$e22b = CaRv 'E22B'
Kiem ($e22b -notmatch 'gop_sanh' -and (DtVung $e22b) -contains 24) `
  "Sanh co hinh kin co bon cau / lavabo (no roi) la buong xi: khong gop, phong 24 m2 (vung=$((DtVung $e22b) -join ','))"
$e23 = CaRv 'E23'
Kiem ((DtVung $e23).Count -eq 1 -and (DtVung $e23)[0] -ge 26.5 -and (DtVung $e23)[0] -le 26.6) `
  "Karaoke 123 21/11: hanh lang qua cot + lan can khong vo doan: 1 vung; 23/11 bam mat tuong, doan lan can khac ra; 27/11 nguoi dung: lan can thi cham sanh (qua long lan can 60 mm): 25,2 + 0,95 + 0,4 = 26,55 m2 (vung=$((DtVung $e23) -join ','))"
$e24 = CaRv 'E24'
Kiem ($e24 -match 'o_x=1 ' -and $e24 -match 'thong_tang=1 ' -and (DtVung $e24).Count -eq 1 -and (DtVung $e24) -contains 80) `
  "Nguoi dung 23/11 + L5 (b) (24/12 bo khac thang 77,6): sanh thong tang (dau X layer truc, tuong ho) co thang trong o: mot vung tron o 80 m2; gieng 2,5 x 2,5 m van khong rai (vung=$((DtVung $e24) -join ','))"
$e26 = CaRv 'E26'
Kiem ((DtVung $e26) -contains 14.56 -and (DtVung $e26) -contains 20 -and (DtVung $e26) -contains 35) `
  "Nguoi dung 23/11: dai 0,2 m giua o va hanh lang chi co cau khep khe gop vao o (khong ho): o 14,56 m2, vach 2 net 0,2 m ho dau ben trai khong vao o (vung=$((DtVung $e26) -join ','))"
$e27 = CaRv 'E27'
Kiem ((DtVung $e27) -contains 18 -and (DtVung $e27) -contains 13.2) `
  "Nguoi dung 27/11 (thay 23/11): lan can polyline kin 60 x 1800 giua 2 cot: vung hanh lang cham sanh (qua long lan can) 18 m2 (23/11: 17,89 dung net trong; truoc nua dinh sanh 31,2), sanh 13,2 m2 (vung=$((DtVung $e27) -join ','))"
$e28 = CaRv 'E28'
Kiem ($e28 -match 'bo_hanh_lang_ben=1 ' -and (DtVung $e28).Count -eq 3 -and ((DtVung $e28) | Where-Object { $_ -eq 36 }).Count -eq 3) `
  "Nguoi dung 23/11: hanh lang 2,3 m mo ra san (cot + lan can, ben kia khong phong) = hanh lang ben, khong rai; 3 phong 36 m2 van rai (vung=$((DtVung $e28) -join ','))"
$e29 = CaRv 'E29'
Kiem ($e29 -notmatch 'bo_hanh_lang_ben' -and $e29 -match 'bo_khu_khong_bao=1 m2=72 ' -and (DtVung $e29) -contains 41.4) `
  "Nguoi dung 23/11: hanh lang trong nha (phong 2 ben) van rai 41,4 m2; phong chu VE SINH 72 m2 (> 60) bo theo chu (vung=$((DtVung $e29) -join ','))"
$e30 = CaRv 'E30'
Kiem ($e30 -match 'khoet_thang=1 m2=3.8 ') "Nguoi dung 23/11: thang ve net roi 8 bac 1,8 m cach 0,3 m: nhan ve thang 1,8 x 2,1 m, khoet 3,8 m2 ($([regex]::Match($e30, 'khoet_thang=\S+ m2=\S+').Value))"
$e31 = CaRv 'E31'
# Nguoi dung 28/11: dau bao cot lo chi lap o tang cao nhat co X. Nguoi dung chot 30/11 (cua_thang_khu.md; THAY 25/11): phan tang 1
# duoi o X khong vung (25/11: vung rieng 60 m2): 10 -> 9 vung.
Kiem ($e31 -match 'mat_bang_tang=1,2 ' -and $e31 -match 'chieu_thong_tang=1 tang 1 duoi 2 m2=120->60 bo_duoi_lo=60 ' -and $e31 -match 'bo_o_x_lon=1 m2=60\(' -and (DtVung $e31).Count -eq 8 -and @(DtVung $e31 | Where-Object { $_ -eq 60 }).Count -eq 2) `
  "Nguoi dung 25/11 + chot 30/11: quet 2 tang, tang 2 co o X thong tang 6 x 10 m, tang 1 khong co: sanh tang 1 120 m2 tach 60 duoi o X (khong vung) + 60; 23/12: o X tang 2 (cao nhat, khong thang) khong vung; ten tang tu TEXT + thuoc tinh block ($([regex]::Match($e31, 'chieu_thong_tang=\S+ \S+ \S+ \S+ \S+ \S+').Value); vung=$((DtVung $e31) -join ','))"
$e32 = CaRv 'E32'
$ktl = @([regex]::Matches($e32, 'KTL (-?\d+),(-?\d+) (-?\d+),(-?\d+)') | ForEach-Object { , @($_.Groups[1..4] | ForEach-Object { [double]$_.Value }) })
$ktlN = @($ktl | Where-Object { $_[1] -eq $_[3] -and $_[1] -lt 1800 } | ForEach-Object { [math]::Abs($_[2] - $_[0]) } | Sort-Object)
Kiem ($e32 -match 'PCCC_RAI BC_KHOI n=3 manh=2 ' -and ($ktlN -join ',') -eq '5000,5000,10000') `
  "Nguoi dung 25/11: vung chu L (hanh lang 20 x 1,8 + canh 2,7 x 5,4 m) rai + dim theo 2 manh: hanh lang 5000 | 10000 | 5000, canh 1 dau bao ($([regex]::Match($e32, 'PCCC_RAI BC_KHOI n=\S+ \S+').Value); dim ngang hanh lang $($ktlN -join ','))"
$e33 = CaRv 'E33'
Kiem ($e33 -match 'gop_sanh=1 ' -and (DtVung $e33) -contains 25.8) `
  "Nguoi dung 25/11: canh cua WC (polyline 40 x 900 layer tuong) khac vao sanh truoc WC van gop sanh vao phong: 25,8 m2 (vung=$((DtVung $e33) -join ','))"
$e34 = CaRv 'E34'
Kiem ($e34 -match 'o_nho_qua_cua=1 ' -and $e34 -notmatch 'gop_sanh=[1-9]' -and $e34 -notmatch 'bo_wc_trong_phong' -and (DtVung $e34).Count -eq 2 -and (DtVung $e34) -contains 24 -and (DtVung $e34) -contains 1.8) `
  "Nguoi dung 26/11 + chot 30/11: o nho vao tu phong qua o cua co cung canh khong gop vao phong (24 m2, khong 25,8); o trong nho van khoanh: vung rieng 1,8 m2 (vung=$((DtVung $e34) -join ','))"
$e35 = CaRv 'E35'
Kiem ($e35 -notmatch 'bo_wc_trong_phong' -and (DtVung $e35) -contains 21.6 -and @(DtVung $e35 | Where-Object { $_ -eq 3.6 }).Count -eq 2 -and (DtVung $e35) -contains 13.2 -and (DtVung $e35) -contains 18 -and (DtVung $e35) -notcontains 25.2) `
  "Nguoi dung 26/11 + chot 30/11: o trong nho 1,8 x 2 m (cua chi mo vao phong) la vung rieng 3,6 m2, phong A chua o ra (21,6); kho cua mo ra hanh lang 3,6 m2 (vung=$((DtVung $e35) -join ','))"
$e36 = CaRv 'E36'
Kiem ($e36 -notmatch 'bo_wc_trong_phong=' -and @(DtVung $e36 | Where-Object { $_ -ge 6.8 -and $_ -le 7.0 }).Count -eq 1 -and @(DtVung $e36 | Where-Object { $_ -ge 22.4 -and $_ -le 22.6 }).Count -eq 1 `
  -and $e36 -match 'bo_wc_thiet_bi=1 ' -and (DtVung $e36) -contains 6.6 -and (DtVung $e36) -notcontains 6 -and (DtVung $e36).Count -eq 4) `
  "Nguoi dung 26/11 chieu: o 2,5 x 2,75 m (6,9 m2) trong, cua mo vao phong la kho, van co vung (WC rieng chi toi 5 m2); WC 6 m2 co lavabo net roi khong vung (vung=$((DtVung $e36) -join ','))"
$e37 = CaRv 'E37'
Kiem ((DtVung $e37) -contains 28.2 -and (DtVung $e37) -notcontains 28.13) `
  "Nguoi dung 27/11: dau tuong va ma cua thang hang canh mat tuong that 50 mm khong khep khe gia, vung kep sat tuong 28,2 m2 (vung=$((DtVung $e37) -join ','))"
$e38 = CaRv 'E38'
Kiem ($e38 -match 'PCCC_DAM n=1 bxh=400x600' -and $e38 -match 'dam_thong_so=1 sau=1 nong=0' -and $e38 -match 'khoang_dam nguong=4 lon=2 nho=0' -and $e38 -notmatch '\(layer \+ m') `
  "Nguoi dung 27/11: PCCC_DAM 400x600 cat doi phong, PCCC_RAI KhongTran doc co dam khong hoi net mau, chia 2 khoang ($([regex]::Match($e38, 'khoang_dam \S+ \S+ \S+').Value))"
$e39 = CaRv 'E39'
$kqDam = DocKq 'dam'
Kiem ($e39 -match 'PCCC_GANDAM n=1 bxh=1400x700' -and $kqDam -and @($kqDam.doc[0].ds | Where-Object { $_.dam -eq '300x500' }).Count -eq 2 -and @($kqDam.doc[0].ds | Where-Object { $_.dam -eq '400x600' }).Count -eq 1 -and @($kqDam.loi).Count -eq 1 -and $kqDam.loi[0].i -eq 2) `
  "Nguoi dung 27/11: PCCC_GANDAM giu dam bet 1400x700; spec dam ve 2 dam + doc tra dam=300x500 (2) va dam E38 400x600, bxh sai bao loi ($(if ($kqDam) { $kqDam | ConvertTo-Json -Compress -Depth 4 }))"
$e40 = CaRv 'E40'
Kiem ((DtVung $e40) -contains 25 -and (DtVung $e40) -contains 14.5 -and (DtVung $e40).Count -eq 2) `
  "Nguoi dung 28/11: dau vach 2 net co nap canh o cua chu T (cua 1 m) van khep: phong 25 m2 + WC 14,5 m2, khong mot vung 39,6 (vung=$((DtVung $e40) -join ','))"
$e41 = CaRv 'E41'
Kiem ((DtVung $e41).Count -eq 1 -and (DtVung $e41) -contains 22.8) `
  "Nguoi dung 28/11: hai nap dau tuong thang hang cach 2,6 m khong khep nhu o cua: phong trong 1 vung 22,8 m2 (vung=$((DtVung $e41) -join ','))"
$e42 = CaRv 'E42'
Kiem ($e42 -match 'tach_o_x=1 ' -and (DtVung $e42).Count -eq 1 -and (DtVung $e42) -contains 20) `
  "Nguoi dung 28/11: o dau X net khuat (HIDDEN) dinh phong qua vach 1 net: khoet o khoi phong, 20 m2, o co gieng khong vung (vung=$((DtVung $e42) -join ',')) $([regex]::Match($e42, 'tach_o_x=\S+ m2=\S+').Value)"
$e43 = CaRv 'E43'
Kiem ($e43 -match 'bo_ram_doc=1 ' -and (DtVung $e43).Count -eq 1 -and (DtVung $e43) -contains 36) `
  "Nguoi dung 28/11: ram doc nhan theo hinh (8 chevron net xien buoc 0,3 m): phong ram khong vung, con 36 m2 (vung=$((DtVung $e43) -join ','))"
$e44 = CaRv 'E44'
Kiem ($e44 -match 'lo_nho=1 ' -and $e44 -match 'bo_duoi_lo=4\b' -and $e44 -match 'bo_o_x_lon=1 m2=4\(' -and (DtVung $e44).Count -eq 6 -and @(DtVung $e44 | Where-Object { $_ -eq 4 }).Count -eq 0) `
  "Nguoi dung 28/11, 23/12: quet 2 tang, o X co gieng tang 2 tren phong co cua tang 1 = lo thong tang, tang cao nhat khong thang: khong vung, phong tang 1 duoi o khong vung (vung=$((DtVung $e44) -join ',')) $([regex]::Match($e44, 'chieu_thong_tang=[^\x28]*').Value)"
$e45 = CaRv 'E45'
Kiem ($e45 -match 'V\S+ng t\S+ d\S+ng m2=40 \(4 ') "Nguoi dung 28/11: cot loi 1,1 m (600 x 1100) khong khac, vung ke thang mat tuong 40 m2 (vung=$((DtVung $e45) -join ','))"
$e46 = CaRv 'E46'
Kiem ($e46 -match 'sanh_thang_bo=1 ' -and @(DtVung $e46 | Where-Object { $_ -ge 11.8 -and $_ -le 12 }).Count -eq 1 -and (DtVung $e46) -contains 2.64) `
  "Nguoi dung 28/11: sanh truoc thang bo o dau hanh lang la vung rieng chung canh: 12 + 2,64 m2, khong gop 14,64 (vung=$((DtVung $e46) -join ','))"
$e47 = CaRv 'E47'
Kiem ($e47 -match 'thong_tang=1 m2=24\.\d\(5x4\.\d\)' -and $e47 -match 'bo_o_x_lon=1 m2=24\.\d\(5x4\.\d\)@' -and (DtVung $e47).Count -eq 0) "Nguoi dung 28/11: dau X net khuat ve lech (cat nhau 40 % / 58 %) nhan theo mat kin: o thong tang; 23/12: quet mot tang, khong thang => khong vung ($([regex]::Match($e47, 'bo_o_x_lon=\S+ m2=\S+').Value))"
$e48 = CaRv 'E48'
Kiem ((DtVung $e48).Count -eq 1 -and (DtVung $e48) -contains 22.4) "Nguoi dung 28/11: khe tu nap tuong toi diem giua mat tuong vuong goc (xuyen long phong) khong khep: 1 vung 22,4 m2 (vung=$((DtVung $e48) -join ','))"
$e50 = CaRv 'E50'
Kiem ((DtVung $e50).Count -eq 2 -and (DtVung $e50) -contains 7.8 -and (DtVung $e50) -contains 15) `
  "Review 28/11 (muc 2): khe giua hai nap dau tuong co cua 2 canh van khep nhu o cua: 7,8 + 15 m2, khong 1 vung 22,8 (vung=$((DtVung $e50) -join ','))"
foreach ($c in @(@('E83', 1, 'duong: cua 1,0 m + net cua so 3,1 m phu khe 4,1 m => khep (phong tren 38)'), @('E84', 0, 'am: chi net cua so 1 mat, khong cua => khong khep'),
    @('E86', 1, 'duong: net cua so ca hai mat tuong => khep (phong tren 38)'))) {
  $v = DtVung (CaRv $c[0])
  Kiem ((@($v | Where-Object { $_ -eq 38 }).Count -eq $c[1]) -and $v.Count -eq 2) "P3 02/12 $($c[0]) $($c[2]) (vung=$($v -join ','))"
}
foreach ($c in @(@('E87', 2, 'duong (b): khe 20 mm giua hai khoi tuong kin => noi'), @('E88', 1, 'am (b): khe 40 mm > 30 mm => khong noi'))) {
  $v = DtVung (CaRv $c[0])
  Kiem ($v.Count -eq $c[1]) "P3 02/12 $($c[0]) $($c[2]) (vung=$($v -join ','))"
}
$e51 = CaRv 'E51'
Kiem ((DtVung $e51).Count -eq 3 -and $e51 -notmatch 'bo_ram_doc=') "Review 28/11 (muc 3) + lan 3: chu 'DOC 1%', 'DOC i=2%', 'DOC i=' (doc thoat nuoc < 5 %) khong phai ram doc: 3 vung 24 m2 (vung=$((DtVung $e51) -join ','))"
$e54 = CaRv 'E54'
Kiem ($e54 -match 'bo_ram_doc=6 ' -and (DtVung $e54).Count -eq 1 -and (DtVung $e54) -contains 24) "Review lan 2 + 3 30/11: chu 'DOC 1:8', 'RAM DOC', 'DOC LEN', 'DOC 15%', 'DOC i=15%', 'DOC LEN i=12%' la ram doc (khong vung), con 1 vung 24 m2 ($([regex]::Match($e54, 'bo_ram_doc=\S+ m2=\S+').Value); vung=$((DtVung $e54) -join ','))"
$e55 = CaRv 'E55'
Kiem ($e55 -match 'bo_wc_hinh=4 m2=24,24,24,24 tb=bon_cau:2,lavabo:1,tieu_nam:1 ' -and (DtVung $e55).Count -eq 2 -and @(DtVung $e55 | Where-Object { $_ -eq 24 }).Count -eq 2) `
  "Nguoi dung 30/11: phong co lavabo / tieu nam / bon cau (net roi + block ten vo nghia, ca phong ten P.105) = WC nhan theo hinh; chau bep chu nhat, bep tron va phong trong van vung ($([regex]::Match($e55, 'bo_wc_hinh=\S+ m2=\S+ tb=\S+').Value) vung=$((DtVung $e55) -join ','))"
$e56 = CaRv 'E56'
Kiem ($e56 -match 'ghep_tang=1/2:truc\(3x2\) doi=-30000,0 ' -and $e56 -match 'chieu_thong_tang=1 tang 1 duoi 2 m2=30->9 bo_duoi_lo=21' -and (DtVung $e56).Count -eq 4 -and
  (((DtVung $e56) | Sort-Object) -join ',') -eq '9,18,24,33') `
  "30/11 ghep tang theo truc (bong truc block ten la + attribute, khong cap phong trung m2): tang 1 duoi o X tang 2 tach 30 -> 9 ($([regex]::Match($e56, 'ghep_tang=\S+ \S+').Value); vung=$((DtVung $e56) -join ','))"
$e57 = CaRv 'E57'
Kiem ($e57 -match 'mieng_phong=1 gop=1 giu=0 hoc=1 ' -and (((DtVung $e57) | Sort-Object) -join ',') -eq '32.54,33.68,35.28,46.24') `
  "Nguoi dung 30/11 phong khong vuong vuc: chu T mieng 2,8 m mot vung 46,24; hoc 1,5 x 0,8 gop 33,68; vat goc giu 32,54; hoc 3,5 x 0,8 giu bac 35,28 ($([regex]::Match($e57, 'mieng_phong=\S+ gop=\S+ giu=\S+ hoc=\S+ m2=[^\x28]+').Value); vung=$((DtVung $e57) -join ','))"
$e58 = CaRv 'E58'
Kiem ($e58 -match 'bo_buong_thang=1 m2=14\.2 ' -and $e58 -match 'thang_2_ve=1 ' -and (((DtVung $e58) | Sort-Object) -join ',') -eq '43.12,43.94,57.62') `
  "30/11 buong thang hai ve net roi: cong hai ve xet 50 %, buong 14,2 m2 bo; 3 vung 43,12 / 43,94 / 57,62 (vung=$((DtVung $e58) -join ','))"
$e59 = CaRv 'E59'
Kiem ($e59 -match 'khoet_thang=1 m2=4 ' -and (((DtVung $e59) | Sort-Object) -join ',') -eq '62.68') `
  "30/11 ve thang ap tuong phong xoay 30 do: khoet theo 4 goc that 4 m2 (truoc hop truc 6,9), vung 62,68 ($([regex]::Match($e59, 'khoet_thang=\S+ m2=\S+').Value); vung=$((DtVung $e59) -join ','))"
$e60 = CaRv 'E60'
Kiem ($e60 -match 'o_x_net_khuat=1 ' -and (((DtVung $e60) | Sort-Object) -join ',') -eq '62.84') `
  "30/11 gieng co dau X layer thuong (4 dau la 4 goc mat kin): khoet, khong vung; o X 1 x 1 m giua phong khong nhan: 1 vung 62,84 (vung=$((DtVung $e60) -join ','))"
$e61 = CaRv 'E61'
Kiem ($e61 -match 'lam_gon_giu_goc=1 ' -and $e61 -match 'bo_khu_khong_bao=1 ' -and (((DtVung $e61) | Sort-Object) -join ',') -eq '20.54') `
  "30/11 C: LamGon khong lan sang WC ke (bac 0,5 m, chu WC trong phan lap): giu duong bao goc, vung 20,54 (truoc 22,04) (vung=$((DtVung $e61) -join ','))"
$e62 = CaRv 'E62'
Kiem ($e62 -match 'giu_mat_nuot_wc=1 m2=45\.2 ' -and $e62 -match 'tach_vach_hai_net=1 ' -and $e62 -match 'bo_khu_khong_bao=1 m2=3\.2 ' -and (((DtVung $e62) | Sort-Object) -join ',') -eq '41.63,45.24') `
  "30/11 C: can ho chua chu WC + ten can khong bo ca mat; vach WC 2 net layer thuong dung lai: phong 41,63, WC 3,24 bo; vach 1 net giu ca mat 45,24 (vung=$((DtVung $e62) -join ','))"
$e63 = CaRv 'E63'
Kiem ($e63 -match 'bo_khu_khong_bao=1 m2=22 ' -and (((DtVung $e63) | Sort-Object) -join ',') -eq '22.04') `
  "30/11 C: chu VNI VE + A-umlaut + SINH nhan la VE SINH (WC bo), chu Unicode PHONG KHACH co dau van vung (vung=$((DtVung $e63) -join ','))"
$e64 = CaRv 'E64'
Kiem ($e64 -notmatch 'bo_wc_hinh' -and (((DtVung $e64) | Sort-Object) -join ',') -eq '22.04') `
  "30/11 C: tru tay vin thang xoan (cung + vong kin D 0,22 giua) khong phai lavabo: phong 22,04 van vung (vung=$((DtVung $e64) -join ','))"
$e52 = CaRv 'E52'
Kiem ((DtVung $e52).Count -eq 1 -and (DtVung $e52) -contains 24) "Review 28/11 (muc 5): o khung ten 'P. GIAM DOC' 2 x 0,8 m cach xa khong thanh vung (L8 chi cho phong co hinh phong): 1 vung 24 m2 (vung=$((DtVung $e52) -join ','))"
$e53 = CaRv 'E53'
Kiem ((DtVung $e53).Count -eq 2 -and @(DtVung $e53 | Where-Object { $_ -ge 312 -and $_ -le 313 }).Count -eq 2) "Review 28/11 (muc 4): 2 truc CENTER cheo trong nha xoay 45 do khong thanh dau X: 2 vung 312,5 m2 (vung=$((DtVung $e53) -join ','))"
$e49b = CaRv 'E49b'
Kiem ((DtVung $e49b).Count -eq 1 -and @(DtVung $e49b | Where-Object { $_ -ge 7.2 -and $_ -le 7.45 }).Count -eq 1) `
  "Review lan 2 30/11 (CHAN): duoi hep 0,55 m (rong hon dai khe 0,5 m cu) van giu manh con lai: 7,32 m2; 23/12: o X khong vung (vung=$((DtVung $e49b) -join ','))"
$e49 = CaRv 'E49'
Kiem ($e49 -match 'bo_o_x_lon=1 m2=14\.4\(' -and (DtVung $e49).Count -eq 1 -and @(DtVung $e49 | Where-Object { $_ -ge 6.5 -and $_ -le 6.7 }).Count -eq 1) `
  "Review 28/11 (CHAN 1): khoet o X khoi phong chu L, manh con lai duoi hep 0,39 m van giu dai 1,5 x 4,4 m: 6,63 m2; 23/12: o X khong thang khong vung (vung=$((DtVung $e49) -join ',')) $([regex]::Match($e49, 'tach_o_x=\S+ m2=\S+').Value)"
$e25 = CaRv 'E25'
$ktd = @([regex]::Matches($e25, 'KTD (-?\d+),(-?\d+) (-?\d+),(-?\d+) (-?\d+),(-?\d+)') | ForEach-Object { , @($_.Groups[1..6] | ForEach-Object { [double]$_.Value }) })
$ktN = @($ktd | Where-Object { $_[3] -eq $_[5] }); $ktD = @($ktd | Where-Object { $_[2] -eq $_[4] })
Kiem ($ktN.Count -eq 3 -and @($ktN | Where-Object { $_[1] -ne $ktN[0][1] }).Count -eq 0 -and [math]::Abs($ktN[0][1] - 900) -ge 300 -and [math]::Abs($ktN[0][1] - 900) -le 500 -and $ktD.Count -eq 2 -and @($ktD | Where-Object { $_[0] -ne 2424500 }).Count -eq 0) `
  "Nguoi dung 23/11: hanh lang hep 1 hang: chuoi doc lech khoi hang dau bao (y 900) 1/4 be rong 0,45 m, khong ngang bang dau bao, khong sat tuong; chuoi ngang 1 lan o x 4,5 m khong cat cot ($(($ktd | ForEach-Object { $_ -join ',' }) -join ' | '))"

# E65-E68 (nguoi dung 30/11 tra loi B): (65) hanh lang chu T / L / U MOT vung (T truoc 28,44 + 12,6), ra hai buoc roi PCCC_KT mu 0 (phu du moi nhanh);
#   (66) hanh lang chu T co cua TRUOT o mieng (2 canh polyline kin 1000 x 40 layer CUA) va hanh lang thang co vach + cua di cat ngang: moi ca 2 vung;
#   (67) vach lung ho 1 m khong canh (can_ho_vach_ho1m): rai ra 2 vung 39,78 + 26,18 (truoc 1 vung 66,06), vach ho 3,9 m van 1 vung 66,35;
#        PCCC_DIENTICH bam trong phong: MOT phong (vach lung khong chia);
#   (68) PCCC_RAI HAI BUOC: lan 1 chi ve vung, 0 thiet bi; PCCC_TACHVUNG sua tay thanh 2 vung; lan 2 (Enter = Rai) rai theo 2 vung da sua; NhanLai xoa 2 vung, nhan lai 1 vung, chua rai.
#   Chay KHONG co TKPCCC_RAI_MOT_BUOC (cac kich ban cu dat bien nay de rai mot luot nhu truoc).
'{"ops":[{"op":"tuong","p":[[0,0],[16000,0],[16000,2000],[9000,2000],[9000,9000],[7000,9000],[7000,2000],[0,2000]],"d":200,"kin":true},{"op":"cua","p":[0,1000],"w":900,"ve":[1000,1000]},' +
  '{"op":"tuong","p":[[30000,0],[42000,0],[42000,10000],[40000,10000],[40000,2000],[30000,2000]],"d":200,"kin":true},{"op":"cua","p":[30000,1000],"w":900,"ve":[31000,1000]},' +
  '{"op":"tuong","p":[[50000,0],[64000,0],[64000,10000],[62000,10000],[62000,2000],[52000,2000],[52000,10000],[50000,10000]],"d":200,"kin":true},{"op":"cua","p":[57000,0],"w":900,"ve":[57000,1000]},' +
  '{"op":"tuong","p":[[80000,0],[96000,0],[96000,2000],[89000,2000],[89000,9000],[87000,9000],[87000,2000],[80000,2000]],"d":200,"kin":true},{"op":"cua","p":[80000,1000],"w":900,"ve":[81000,1000]},' +
  '{"op":"net","l":"CUA","p":[[87100,1880],[88100,1880],[88100,1920],[87100,1920]],"kin":true},{"op":"net","l":"CUA","p":[[87900,1920],[88900,1920],[88900,1960],[87900,1960]],"kin":true},' +
  '{"op":"tuong","p":[[110000,0],[122000,0],[122000,2000],[110000,2000]],"d":200,"kin":true},{"op":"tuong","p":[[116000,0],[116000,2000]],"d":100,"vach":true},' +
  '{"op":"cua","p":[116000,1000],"w":900,"ve":[116500,1000]},{"op":"cua","p":[110000,1000],"w":900,"ve":[111000,1000]},' +
  '{"op":"tuong","p":[[140000,0],[150000,0],[150000,7000],[140000,7000]],"d":200,"kin":true},{"op":"tuong","p":[[146000,0],[146000,5900]],"d":100,"vach":true},{"op":"cua","p":[143000,0],"w":900,"ve":[143000,1500]},' +
  '{"op":"tuong","p":[[160000,0],[170000,0],[170000,7000],[160000,7000]],"d":200,"kin":true},{"op":"tuong","p":[[166000,0],[166000,3000]],"d":100,"vach":true},{"op":"cua","p":[163000,0],"w":900,"ve":[163000,1500]},' +
  '{"op":"tuong","p":[[180000,0],[190000,0],[190000,6000],[180000,6000]],"d":200,"kin":true},{"op":"cua","p":[183000,0],"w":900,"ve":[183000,1500]}]}' |
  Set-Content -Encoding ascii "$T\e65.json"
# Hai buoc tren khung [x0,y0,x1,y1]: lan 1 (chua co PCCC_VUNG) ma, tran, theo hang, chon C, Enter, net mau Enter, Enter = moi phong; lan 2 Enter = Rai.
function HaiBuoc($x0, $y0, $x1, $y1) {
  @('PCCC_RAI', 'BC_KHOI', '', '', 'C', "$x0,$y0", "$x1,$y1", '', '', '', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', "$x0,$y0", "$x1,$y1", '', '')
}
$kbD = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\hai_buoc.dwg`"", 'OSMODE', '0', 'PCCC_SPEC', "$T\e65.json", '-LAYER', 'S', '0', '', '_.ZOOM', '_E',
  '(princ "\n==D65T==")') + (HaiBuoc -1000 -1000 17000 10000) + @('PCCC_KT', 'C', '-1000,-1000', '17000,10000', '',
  '(princ "\n==D65L==")') + (HaiBuoc 29000 -1000 43000 11000) + @('PCCC_KT', 'C', '29000,-1000', '43000,11000', '',
  (DatCach 'cu'), '(princ "\n==D65U==")') + (HaiBuoc 49000 -1000 65000 11000) + @('PCCC_KT', 'C', '49000,-1000', '65000,11000', '',
  '(princ "\n==D66T==")') + (HaiBuoc 79000 -1000 97000 10000) + @((DatCach ''),
  '(princ "\n==D66V==")') + (HaiBuoc 109000 -1000 123000 3000) + @(
  '(princ "\n==D67H==")') + (HaiBuoc 139000 -1000 151000 8000) + @('PCCC_DIENTICH', '142000,3000', '',
  (DatCach 'khoi'), '(princ "\n==D67L==")') + (HaiBuoc 159000 -1000 171000 8000) + @((DatCach ''),
  '(princ "\n==D68A==")', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '179000,-1000', '191000,7000', '', '', '',
  '(princ "\n==D68S==")', 'PCCC_TACHVUNG', 'L', '185000,-1000', '185000,7000',
  '(princ "\n==D68B==")', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '179000,-1000', '191000,7000', '', '',
  '(princ "\n==D68C==")', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '179000,-1000', '191000,7000', '', 'NhanLai', '', '',
  '(princ "\n==DHET==")', '_.QSAVE')
$kbD -join "`r`n" | Set-Content -Encoding ascii "$T\kbd.scr"
$motBuoc = $env:TKPCCC_RAI_MOT_BUOC; Remove-Item Env:TKPCCC_RAI_MOT_BUOC -ErrorAction SilentlyContinue
$pD = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbd.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbd.out.txt"
$env:TKPCCC_RAI_MOT_BUOC = $motBuoc
if (-not $pD.WaitForExit(180000)) { Stop-Process -Id $pD.Id -Force; throw "accoreconsole qua 3 phut (hai buoc, kich ban sai dau nhac?): $T\kbd.out.txt" }
$outD = DocRa 'kbd'
function CaD($ten) { $i = $outD.LastIndexOf("==$ten=="); if ($i -lt 0) { return '' }; $j = $outD.IndexOf('==D', $i + 6); if ($j -lt 0) { $j = $outD.Length }; $outD.Substring($i, $j - $i) }
function SoRai($c) { @([regex]::Matches($c, 'PCCC_RAI BC_KHOI n=(\d+) ') | ForEach-Object { [int]$_.Groups[1].Value }) }
$chuaRai = 'PCCC_VUNG \(\d+ ph\S+ng\), CH\S+A R\S+I'
foreach ($c in @(@('D65T', '41.04', 'hanh lang chu T (truoc 28,44 + 12,6)'), @('D65L', '35.64', 'hanh lang chu L'), @('D65U', '53.64', 'hanh lang chu U'))) {
  $s = CaD $c[0]
  Kiem ((((DtVung $s) | Sort-Object) -join ',') -eq $c[1] -and $s -match $chuaRai -and (SoRai $s).Count -eq 1 -and (SoRai $s)[0] -gt 0 -and $s -match 'PCCC_KT phong=1 mu=0% diem_mu=0') `
    "Nguoi dung 30/11 (1/): $($c[2]) MOT vung $($c[1]); lan 1 chi ve vung, lan 2 rai $((SoRai $s) -join '+') dau, PCCC_KT phu du moi nhanh ($([regex]::Match($s, 'hanh_lang=\d+ m2=\S+').Value); vung=$((DtVung $s) -join ',') $([regex]::Match($s, 'PCCC_KT phong=\S+ mu=\S+').Value))"
}
$s = CaD 'D66T'
Kiem ((((DtVung $s) | Sort-Object) -join ',') -eq '12.6,28.44' -and (SoRai $s).Count -eq 2) `
  "Nguoi dung 30/11 (1/): hanh lang chu T co CUA TRUOT o mieng (canh polyline mong layer CUA, khong cung): 2 vung 28,44 + 12,6 (vung=$((DtVung $s) -join ','))"
$s = CaD 'D66V'
Kiem ((((DtVung $s) | Sort-Object) -join ',') -eq '10.53,10.53' -and (SoRai $s).Count -eq 2) `
  "Nguoi dung 30/11 (1/): hanh lang thang co vach + cua di cat ngang: 2 vung 10,53 (vung=$((DtVung $s) -join ','))"
$s = CaD 'D67H'
# 23/12: D65U, D66T ep cach cu (san giua chu U khong la phong; cua truot layer CUA khong cung: duong rieng cua cach cu); D67H mac dinh tu chon; D67L ep khoi cung (luat 4).
# Dai o mo 1,0 x 0,1 m nhap vao mot trong hai vung (phong_vung.md khoi cung luat 5): 26,18 + 39,78 + 0,10 = 66,06.
$vH = @((DtVung $s) | ForEach-Object { [double]$_ } | Sort-Object)
Kiem ($vH.Count -eq 2 -and [Math]::Abs($vH[0] - 26.18) -le 0.11 -and [Math]::Abs($vH[1] - 39.78) -le 0.11 -and [Math]::Abs($vH[0] + $vH[1] - 66.06) -le 0.01 -and (SoRai $s).Count -eq 2 -and $s -match 'PCCC_DIENTICH phong=1 m2=66\.0\d tong=') `
  "Nguoi dung 30/11 (2/): vach lung ho 1 m khong canh: rai 2 vung 39,78 + 26,18 (truoc 1 vung 66,06); PCCC_DIENTICH 1 phong ($([regex]::Match($s, 'PCCC_DIENTICH phong=\S+ m2=\S+').Value); vung=$((DtVung $s) -join ','))"
$s = CaD 'D67L'
# 23/12: luat 4 khoi cung (nguoi dung chot 12/12, thang luat 30/11): dau vach nhin sang mat tuong vuong goc thi LUON khep, moi do rong => rai 2 vung 39,78 + 26,57 = 66,35
# (truoc 1 vung); dien tich van MOT phong 66,35, kiem o goi ca mac dinh khoi cung.
Kiem ((((DtVung $s) | Sort-Object) -join ',') -eq '26.57,39.78' -and (SoRai $s).Count -eq 2) "30/11 + 12/12: vach lung ho 3,9 m: rai 2 vung 39,78 + 26,57 (vung=$((DtVung $s) -join ','))"
$sa = CaD 'D68A'; $ss = CaD 'D68S'; $sb = CaD 'D68B'; $sc = CaD 'D68C'
Kiem ($sa -match $chuaRai -and (DtVung $sa).Count -eq 1 -and (SoRai $sa).Count -eq 0 -and $ss -match 'PCCC_TACHVUNG vung=2 ' -and (DtVung $sb).Count -eq 0 -and (SoRai $sb).Count -eq 2 -and @(SoRai $sb | Where-Object { $_ -gt 0 }).Count -eq 2 `
    -and $sc -match '\S+ xo\S+ 2 v\S+ng PCCC_VUNG c\S+' -and (DtVung $sc).Count -eq 1 -and $sc -match $chuaRai -and (SoRai $sc).Count -eq 0) `
  "Nguoi dung 30/11 (4/) PCCC_RAI hai buoc: lan 1 chi ve 1 vung, 0 thiet bi; sua tay PCCC_TACHVUNG 2 vung; lan 2 (Enter = Rai) rai theo 2 vung da sua ($((SoRai $sb) -join '+') dau); NhanLai xoa 2 vung, ve lai 1 vung, chua rai"

# 23/12: cac ca E70-E89 co "cach":"cu" kiem duong rieng cua cach cu (hanh lang ben / san trong / thang ho SanTamCap, vach hai net NhanMieng, mieng hanh lang, NetHinh va dong bao).
# E69-E72 (nguoi dung chot 30/11 22:05, khung 6 hoc_bao_chay; SanTamCap.cs): (69) TAM CAP: san truoc 1,8 x 2,8 m (tuong 2 ben, mat truoc HO 1,2 m
#   (sua 01/12 review muc 6: truoc kin 3 phia, phep kiem long), cua sang phong) co
#   5 vach bac + cham tron dac (donut) + mui ten, cham ngoai moi phong: khong vung (bo_tam_cap), phong 45,24 giu; (70) SAN TRONG 29,8 x 7,94 m giua
#   2 hanh lang 2,3 m (lan can 2 net), 6 phong co cua ra hanh lang, 2 phong dau: san + 2 hanh lang khong vung, 8 phong van vung; (71) AM: cung
#   mat bang nhung mep "san" la tuong co cua: sanh lon 232,44 khong chu VAN vung, 2 hanh lang van vung; (72) THANG HO + KHO gam thang: buong thang
#   2,8 m mo ra hanh lang ben (lan can 2 net), vach bac net roi, kho phia sau (tuong + cua, chu KHO): chi KHO co vung, thang + hanh lang bo.
@'
{"ops":[
{"op":"tuong","p":[[0,0],[8000,0],[8000,6000],[0,6000]],"d":200,"kin":true},{"op":"tuong","p":[[-2000,2400],[-2000,1500],[0,1500]],"d":200},{"op":"tuong","p":[[-2000,3600],[-2000,4500],[0,4500]],"d":200},{"op":"cua","p":[0,3000],"w":900,"ve":[1000,3000]},
{"op":"net","l":"0","p":[[-1800,1700],[-1800,4300]]},{"op":"net","l":"0","p":[[-1500,1700],[-1500,4300]]},{"op":"net","l":"0","p":[[-1200,1700],[-1200,4300]]},{"op":"net","l":"0","p":[[-900,1700],[-900,4300]]},
{"op":"net","l":"0","p":[[-600,1700],[-600,4300]]},{"op":"net","l":"0","p":[[-1900,3000],[-600,3000]]},{"op":"net","l":"0","p":[[-812,2788],[-600,3000],[-812,3212]]},
{"op":"tuong","p":[[94000,-8300],[136000,-8300],[136000,16300],[94000,16300]],"d":200,"kin":true},{"op":"tuong","p":[[100000,-2300],[130000,-2300]],"d":200},{"op":"tuong","p":[[100000,10300],[130000,10300]],"d":200},
{"op":"tuong","p":[[100000,-8300],[100000,16300]],"d":200},{"op":"tuong","p":[[130000,-8300],[130000,16300]],"d":200},{"op":"tuong","p":[[110000,-8300],[110000,-2300]],"d":200},
{"op":"tuong","p":[[110000,10300],[110000,16300]],"d":200},{"op":"tuong","p":[[120000,-8300],[120000,-2300]],"d":200},{"op":"tuong","p":[[120000,10300],[120000,16300]],"d":200},
{"op":"cua","p":[105000,-2300],"w":900,"ve":[105000,-3300]},{"op":"cua","p":[105000,10300],"w":900,"ve":[105000,11300]},{"op":"cua","p":[115000,-2300],"w":900,"ve":[115000,-3300]},
{"op":"cua","p":[115000,10300],"w":900,"ve":[115000,11300]},{"op":"cua","p":[125000,-2300],"w":900,"ve":[125000,-3300]},{"op":"cua","p":[125000,10300],"w":900,"ve":[125000,11300]},
{"op":"cua","p":[94000,4000],"w":900,"ve":[95000,4000]},{"op":"cua","p":[136000,4000],"w":900,"ve":[135000,4000]},{"op":"net","l":"THAY_1","p":[[100100,-30],[129900,-30]]},{"op":"net","l":"THAY_1","p":[[100100,30],[129900,30]]},
{"op":"net","l":"THAY_1","p":[[100100,7970],[129900,7970]]},{"op":"net","l":"THAY_1","p":[[100100,8030],[129900,8030]]},{"op":"tuong","p":[[194000,-8300],[236000,-8300],[236000,16300],[194000,16300]],"d":200,"kin":true},
{"op":"tuong","p":[[200000,-2300],[230000,-2300]],"d":200},{"op":"tuong","p":[[200000,10300],[230000,10300]],"d":200},{"op":"tuong","p":[[200000,-8300],[200000,16300]],"d":200},
{"op":"tuong","p":[[230000,-8300],[230000,16300]],"d":200},{"op":"tuong","p":[[210000,-8300],[210000,-2300]],"d":200},{"op":"tuong","p":[[210000,10300],[210000,16300]],"d":200},
{"op":"tuong","p":[[220000,-8300],[220000,-2300]],"d":200},{"op":"tuong","p":[[220000,10300],[220000,16300]],"d":200},{"op":"cua","p":[205000,-2300],"w":900,"ve":[205000,-3300]},
{"op":"cua","p":[205000,10300],"w":900,"ve":[205000,11300]},{"op":"cua","p":[215000,-2300],"w":900,"ve":[215000,-3300]},{"op":"cua","p":[215000,10300],"w":900,"ve":[215000,11300]},
{"op":"cua","p":[225000,-2300],"w":900,"ve":[225000,-3300]},{"op":"cua","p":[225000,10300],"w":900,"ve":[225000,11300]},{"op":"cua","p":[194000,4000],"w":900,"ve":[195000,4000]},
{"op":"cua","p":[236000,4000],"w":900,"ve":[235000,4000]},{"op":"tuong","p":[[200000,0],[230000,0]],"d":200},{"op":"cua","p":[207500,0],"w":900,"ve":[207500,1000]},{"op":"cua","p":[222500,0],"w":900,"ve":[222500,1000]},
{"op":"tuong","p":[[200000,8000],[230000,8000]],"d":200},{"op":"cua","p":[207500,8000],"w":900,"ve":[207500,7000]},{"op":"cua","p":[222500,8000],"w":900,"ve":[222500,7000]},
{"op":"tuong","p":[[294000,0],[294000,6000],[308800,6000],[308800,0]],"d":200},{"op":"tuong","p":[[294000,0],[300000,0]],"d":200},{"op":"tuong","p":[[302800,0],[308800,0]],"d":200},
{"op":"tuong","p":[[300000,0],[300000,6000]],"d":200},{"op":"tuong","p":[[302800,0],[302800,6000]],"d":200},{"op":"tuong","p":[[294000,0],[294000,-2300]],"d":200},{"op":"tuong","p":[[308800,0],[308800,-2300]],"d":200},
{"op":"cua","p":[297000,0],"w":900,"ve":[297000,1000]},{"op":"cua","p":[305800,0],"w":900,"ve":[305800,1000]},{"op":"net","l":"THAY_1","p":[[294100,-2270],[308700,-2270]]},
{"op":"net","l":"THAY_1","p":[[294100,-2330],[308700,-2330]]},{"op":"net","l":"0","p":[[300100,1000],[301300,1000]]},{"op":"net","l":"0","p":[[300100,1300],[301300,1300]]},{"op":"net","l":"0","p":[[300100,1600],[301300,1600]]},
{"op":"net","l":"0","p":[[300100,1900],[301300,1900]]},{"op":"net","l":"0","p":[[300100,2200],[301300,2200]]},{"op":"net","l":"0","p":[[300100,2500],[301300,2500]]},{"op":"net","l":"0","p":[[300100,2800],[301300,2800]]},
{"op":"net","l":"0","p":[[300100,3100],[301300,3100]]},{"op":"net","l":"0","p":[[300100,3400],[301300,3400]]},{"op":"net","l":"0","p":[[300100,3700],[301300,3700]]},{"op":"tuong","p":[[301300,3800],[302800,3800]],"d":200},
{"op":"cua","p":[302050,3800],"w":700,"ve":[302050,4800]},{"op":"chu","l":"0","p":[301500,5000],"t":"KHO","cao":300},
{"op":"tuong","p":[[94000,91700],[136000,91700],[136000,116300],[94000,116300]],"d":200,"kin":true},{"op":"tuong","p":[[100000,97700],[130000,97700]],"d":200},{"op":"tuong","p":[[100000,110300],[104500,110300]],"d":200},{"op":"tuong","p":[[105500,110300],[130000,110300]],"d":200},{"op":"tuong","p":[[100000,91700],[100000,116300]],"d":200},{"op":"tuong","p":[[130000,91700],[130000,116300]],"d":200},{"op":"tuong","p":[[110000,91700],[110000,97700]],"d":200},{"op":"tuong","p":[[110000,110300],[110000,116300]],"d":200},{"op":"tuong","p":[[120000,91700],[120000,97700]],"d":200},{"op":"tuong","p":[[120000,110300],[120000,116300]],"d":200},{"op":"cua","p":[105000,97700],"w":900,"ve":[105000,96700]},{"op":"cua","p":[115000,97700],"w":900,"ve":[115000,96700]},{"op":"cua","p":[115000,110300],"w":900,"ve":[115000,111300]},{"op":"cua","p":[125000,97700],"w":900,"ve":[125000,96700]},{"op":"cua","p":[125000,110300],"w":900,"ve":[125000,111300]},{"op":"cua","p":[94000,104000],"w":900,"ve":[95000,104000]},{"op":"cua","p":[136000,104000],"w":900,"ve":[135000,104000]},{"op":"net","l":"THAY_1","p":[[100100,99970],[129900,99970]]},{"op":"net","l":"THAY_1","p":[[100100,100030],[129900,100030]]},{"op":"net","l":"THAY_1","p":[[100100,107970],[129900,107970]]},{"op":"net","l":"THAY_1","p":[[100100,108030],[129900,108030]]}]}
'@ | Set-Content -Encoding ascii "$T\e69.json"
@'
{"ops":[
{"op":"rai_phong","ma":"BC_KHOI","hop":[-3000,-1000,9000,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[-3000,-1000,9000,7000]},{"op":"xoa","l":"PCCC_*","hop":[-3000,-1000,9000,7000]},
{"op":"rai_phong","cach":"cu","ma":"BC_KHOI","hop":[93000,-9300,137000,17300],"chi_vung":true},{"op":"doc","gi":"vung","hop":[93000,-9300,137000,17300]},{"op":"xoa","l":"PCCC_*","hop":[93000,-9300,137000,17300]},
{"op":"rai_phong","cach":"cu","ma":"BC_KHOI","hop":[193000,-9300,237000,17300],"chi_vung":true},{"op":"doc","gi":"vung","hop":[193000,-9300,237000,17300]},{"op":"xoa","l":"PCCC_*","hop":[193000,-9300,237000,17300]},
{"op":"rai_phong","cach":"cu","ma":"BC_KHOI","hop":[293000,-3500,309800,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[293000,-3500,309800,7000]},{"op":"xoa","l":"PCCC_*","hop":[293000,-3500,309800,7000]},
{"op":"rai_phong","ma":"SPR_DAU_DOWN","s":3.6,"hop":[-3000,-1000,9000,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[-3000,-1000,9000,7000]},{"op":"xoa","l":"PCCC_*","hop":[-3000,-1000,9000,7000]},
{"op":"rai_phong","cach":"cu","ma":"SPR_DAU_DOWN","s":3.6,"hop":[93000,-9300,137000,17300],"chi_vung":true},{"op":"doc","gi":"vung","hop":[93000,-9300,137000,17300]},{"op":"xoa","l":"PCCC_*","hop":[93000,-9300,137000,17300]},
{"op":"rai_phong","ma":"BC_KHOI","hop":[93000,90700,137000,117300],"chi_vung":true},{"op":"doc","gi":"vung","hop":[93000,90700,137000,117300]},{"op":"xoa","l":"PCCC_*","hop":[93000,90700,137000,117300]}]}
'@ | Set-Content -Encoding ascii "$T\e69r.json"
$kbE = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\e69.dwg`"", 'PCCC_SPEC', "$T\e69.json",
  # cham tron dac dau duong di bac: DONUT (LWPOLYLINE 2 dinh cung, be rong chung 75) - ve SAU spec ve de khong lam lech doan don vi (KiemDonVi)
  "(entmake '((0 . `"LWPOLYLINE`") (100 . `"AcDbEntity`") (8 . `"0`") (100 . `"AcDbPolyline`") (90 . 2) (70 . 1) (43 . 75.0) (10 -1837.5 3000.0) (42 . 1.0) (10 -1762.5 3000.0) (42 . 1.0)))",
  'PCCC_SPEC', "$T\e69r.json", '_.QUIT', '_Y')
$kbE -join "`r`n" | Set-Content -Encoding ascii "$T\kbe69.scr"
$pE = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbe69.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbe69.out.txt"
if (-not $pE.WaitForExit(180000)) { Stop-Process -Id $pE.Id -Force; throw "accoreconsole qua 3 phut (E69-E72): $T\kbe69.out.txt" }
$kE = DocKq 'e69r'
function VungE($i) { if ($kE -and @($kE.doc).Count -gt $i) { @($kE.doc[$i].ds | ForEach-Object { [double]$_.m2 } | Sort-Object) } else { @() } }
function DongE($i) { if ($kE -and @($kE.rai).Count -gt $i) { $kE.rai[$i].dong -join ' ' } else { '' } }
$v69 = VungE 0; $d69 = DongE 0
Kiem (($v69 -join ',') -eq '45.24' -and $d69 -match 'bo_tam_cap=1 m2=5\.04 ') `
  "E69 tam cap (cham + mui ten + 5 vach bac, cham ngoai moi phong): san truoc 5,04 m2 khong vung, phong 45,24 giu (vung=$($v69 -join ',') $([regex]::Match($d69, 'bo_tam_cap=\S+ m2=\S+').Value))"
$v70 = VungE 1; $d70 = DongE 1
Kiem ($v70.Count -eq 8 -and @($v70 | Where-Object { $_ -eq 56.84 }).Count -eq 6 -and @($v70 | Where-Object { $_ -eq 141.52 }).Count -eq 2 -and $d70 -match 'bo_san_trong=1 m2=236\.6 ' -and $d70 -match 'bo_hanh_lang_ben=2 m2=66\.5,66\.5 ') `
  "E70 san trong giua 2 hanh lang co lan can: san 236,6 + 2 hanh lang khong vung, 8 phong van vung (vung=$($v70 -join ',') $([regex]::Match($d70, 'bo_san_trong=\S+ m2=\S+').Value) $([regex]::Match($d70, 'bo_hanh_lang_ben=\S+ m2=\S+').Value))"
$v71 = VungE 2; $d71 = DongE 2
Kiem ($v71.Count -eq 11 -and $v71 -contains 232.44 -and @($v71 | Where-Object { $_ -eq 62.58 }).Count -eq 2 -and $d71 -notmatch 'bo_san_trong' -and $d71 -notmatch 'bo_hanh_lang_ben') `
  "E71 am: sanh lon 232,44 khong chu, mep la tuong co cua: VAN vung, 2 hanh lang van vung (vung=$($v71 -join ','))"
$v72 = VungE 3; $d72 = DongE 3
Kiem (($v72 -join ',') -eq '5.72,33.64,33.64' -and $d72 -match 'bo_hanh_lang_ben=1 ' -and $d72 -match 'bo_thang_ho=1 m2=9\.9 giu_phong_gam_thang=1 m2=5\.44 ') `
  "E72 thang ho cua hanh lang ben + KHO gam thang: thang + chieu nghi + hanh lang khong vung, KHO 5,72 vung rieng, 2 phong 33,64 (vung=$($v72 -join ',') $([regex]::Match($d72, 'bo_thang_ho=\S+ m2=\S+ giu_phong_gam_thang=\S+ m2=\S+').Value))"
# Sua vong 1 (review 01/12 muc 5, phien chinh quyet 01/12 02:45 (a)): rai SPRINKLER cung bo tam cap ngoai nha + san trong (ngoai troi, khong tran);
#   hanh lang ben + thang ho khi rai sprinkler giu vung (quyet (b), cho nguoi dung chot). HEAD: sprinkler san 236,61 + tam cap 5,04 co vung.
$v69s = VungE 4; $d69s = DongE 4
Kiem (($v69s -join ',') -eq '45.24' -and $d69s -match 'bo_tam_cap=1 m2=5\.04 ') "E69s SPRINKLER: tam cap ngoai nha 5,04 khong vung (vung=$($v69s -join ','))"
$v70s = VungE 5; $d70s = DongE 5
Kiem ($v70s.Count -eq 10 -and @($v70s | Where-Object { $_ -eq 66.45 }).Count -eq 2 -and $d70s -match 'bo_san_trong=1 m2=236\.6 hop=100100,30,129900,7970 ' -and $d70s -notmatch 'bo_hanh_lang_ben') `
  "E70s SPRINKLER: san trong 236,6 khong vung (in hop de duyet), 2 hanh lang ben 66,45 VAN vung, 8 phong (vung=$($v70s -join ','))"
# E82 AM (sua vong 1 phan 4/4, SanTamCap.cs NoHanhLangBen): nhu E70 (dich y +100 m) nhung phong tren trai KHONG chu, KHONG canh cua, chi lo mo 1 m ra
#   hanh lang ben (canh ao 1 m, mot phia): VAN vung 56,84, khong bo_no_hanh_lang_ben (chi mat hep thong hanh lang ben >= 2 phia hoac dai moi bo theo).
$v82 = VungE 6; $d82 = DongE 6
Kiem ($v82.Count -eq 8 -and @($v82 | Where-Object { $_ -eq 56.84 }).Count -eq 6 -and $d82 -match 'bo_hanh_lang_ben=2 ' -and $d82 -notmatch 'bo_no_hanh_lang_ben') `
  "E82 am: phong khong chu, lo mo 1 m khong canh ra hanh lang ben van vung (vung=$($v82 -join ',') $([regex]::Match($d82, 'bo_no_hanh_lang_ben=\S+').Value))"

# E73-E74 (E2 01/12, nguoi dung chot 30/11 22:05 cau B "tach WC ra, WC khong vung"; phong_vung.md (6) muc WC VE HO + GIAN PHONG): can ho 8 x 6 m
#   ten "CAN HO 21", WC 2,5 x 1,5 m goc tren phai dung bang vach 2 net layer thuong "TDM NET THAY" (khong phai layer tuong), vach doc HO o cua 0,7 m
#   khong ve canh; trong WC co lavabo + bon cau net roi (khong chu WC). (73) WC khong vung (bo_wc_hinh), phan con lai cua can co vung
#   (truoc E2: ca can 45 m2 chua thiet bi bi bo nhu WC). (74) AM: cung hinh, khong thiet bi, khong chu WC (phong trong): nhu cu, 1 vung ca can.
@'
{"ops":[
{"op":"tuong","p":[[400000,0],[408000,0],[408000,6000],[400000,6000]],"d":200,"kin":true},{"op":"chu","l":"CHU","p":[401500,1500],"t":"CAN HO 21","cao":300},
{"op":"net","l":"TDM NET THAY","p":[[405400,5900],[405400,5300],[405500,5300],[405500,5900]]},{"op":"net","l":"TDM NET THAY","p":[[405400,4600],[405400,4400],[407900,4400]]},
{"op":"net","l":"TDM NET THAY","p":[[405500,4600],[405500,4500],[407900,4500]]},{"op":"net","l":"TDM NET THAY","p":[[405400,4600],[405500,4600]]},
{"op":"tuong","p":[[420000,0],[428000,0],[428000,6000],[420000,6000]],"d":200,"kin":true},{"op":"chu","l":"CHU","p":[421500,1500],"t":"CAN HO 22","cao":300},
{"op":"net","l":"TDM NET THAY","p":[[425400,5900],[425400,5300],[425500,5300],[425500,5900]]},{"op":"net","l":"TDM NET THAY","p":[[425400,4600],[425400,4400],[427900,4400]]},
{"op":"net","l":"TDM NET THAY","p":[[425500,4600],[425500,4500],[427900,4500]]},{"op":"net","l":"TDM NET THAY","p":[[425400,4600],[425500,4600]]}]}
'@ | Set-Content -Encoding ascii "$T\e73.json"
@'
{"ops":[
{"op":"rai_phong","ma":"BC_KHOI","hop":[399000,-1000,409000,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[399000,-1000,409000,7000]},
{"op":"rai_phong","cach":"cu","ma":"BC_KHOI","hop":[419000,-1000,429000,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[419000,-1000,429000,7000]},
{"op":"xoa","l":"PCCC_*","hop":[399000,-1000,409000,7000]},{"op":"rai_phong","ma":"SPR_DAU_DOWN","s":3.6,"hop":[399000,-1000,409000,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[399000,-1000,409000,7000]}]}
'@ | Set-Content -Encoding ascii "$T\e73r.json"
$kbE73 = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\e73.dwg`"", 'PCCC_SPEC', "$T\e73.json",
  '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '399000,-1000', '429000,7000',
  '_.ELLIPSE', 'C', '406300,5650', '406550,5650', '200', '_.ELLIPSE', 'C', '406300,5630', '406480,5630', '130', '_.CIRCLE', '406300,5630', '25',
  '_.RECTANG', '407050,5680', '407550,5880', '_.ELLIPSE', 'C', '407300,5380', '407300,5660', '190', '_.ELLIPSE', 'C', '407300,5360', '407300,5580', '130',
  'PCCC_SPEC', "$T\e73r.json", '_.QUIT', '_Y')
$kbE73 -join "`r`n" | Set-Content -Encoding ascii "$T\kbe73.scr"
$pE73 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbe73.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbe73.out.txt"
if (-not $pE73.WaitForExit(180000)) { Stop-Process -Id $pE73.Id -Force; throw "accoreconsole qua 3 phut (E73-E74): $T\kbe73.out.txt" }
$kE73 = DocKq 'e73r'
$v73 = if ($kE73 -and @($kE73.doc).Count -ge 2) { @($kE73.doc[0].ds | ForEach-Object { [double]$_.m2 } | Sort-Object) } else { @() }
$v74 = if ($kE73 -and @($kE73.doc).Count -ge 2) { @($kE73.doc[1].ds | ForEach-Object { [double]$_.m2 } | Sort-Object) } else { @() }
$d73 = if ($kE73 -and @($kE73.rai).Count -ge 2) { $kE73.rai[0].dong -join ' ' } else { '' }
$d74 = if ($kE73 -and @($kE73.rai).Count -ge 2) { $kE73.rai[1].dong -join ' ' } else { '' }
Kiem (($v73 -join ',') -eq '41.49' -and $d73 -match 'tach_vach_hai_net=1 ' -and $d73 -match 'bo_wc_hinh=1 ') `
  "E73 can ho WC vach 2 net ho o cua 0,7 m, co lavabo + bon cau: WC 3,4 bo, can con vung 41,49 (HEAD: bo ca can 45,2 nhu WC) (vung=$($v73 -join ',') $([regex]::Match($d73, 'tach_vach_hai_net=[^(]*').Value) $([regex]::Match($d73, 'bo_wc_hinh=\S+ m2=\S+').Value))"
# Sua vong 1 khung 7 (soat S4; nguoi dung 30/11 20:50 (2/) vach + khe co o cua = hai vung, GIAN PHONG 01/12): mat can ho co chu ten can nay dung lai
#   bang vach hai net ca khi WC khong chu / thiet bi: (74) 45,24 -> 41,49 + 3,36 (phong trong 3,36 van vung theo luat 30/11, khong bo nhu WC).
Kiem (($v74 -join ',') -eq '3.36,41.49' -and $d74 -match 'tach_vach_hai_net=1 ' -and $d74 -notmatch 'bo_wc') `
  "E74 am: cung hinh, khong thiet bi / chu WC: phong 3,36 van vung (khong bo nhu WC), can 41,49 (truoc 1 vung 45,24) (vung=$($v74 -join ','))"
# Sua vong 1 (review 01/12 muc 4, chot B 30/11 22:05 "WC khong vung, khong dau bao hoac dau phun"; QCVN 10:2025 1.5.11 tru phong ve sinh):
#   loc WC ca khi rai SPRINKLER. HEAD: 1 vung 45,24 om ca WC.
$v73s = if ($kE73 -and @($kE73.doc).Count -ge 3) { @($kE73.doc[2].ds | ForEach-Object { [double]$_.m2 } | Sort-Object) } else { @() }
$d73s = if ($kE73 -and @($kE73.rai).Count -ge 3) { $kE73.rai[2].dong -join ' ' } else { '' }
Kiem (($v73s -join ',') -eq '41.49' -and $d73s -match 'bo_wc_hinh=1 ') "E73s SPRINKLER: WC 3,4 khong vung, can con 41,49 (vung=$($v73s -join ','))"

# E75-E78 (sua vong 1 review 01/12; ban ve rieng, chay KHONG co TKPCCC_RAI_MOT_BUOC): (75) muc 1 SanTrong: sanh 232,44 tuong kin, 4 cua mo RA hanh lang
#   (hop cua phia hanh lang, tam cach mat > 0,5 m) VAN vung; (75c) them chu HOI TRUONG: nhu vay; (76) muc 2 ThangHo: E72 + 10 vach bac trong phong trai
#   kin (tuong + cua 900 ra hanh lang ben) -> phong giu vung, chi thang ho 9,9 bo; (77) muc 6 tam cap: tien sanh kin (3 tuong + cua ngoai) co bac + cham
#   + mui ten VAN vung; (78) muc 7 chau BEP: phong chu BEP + chau bo goc R80 / chau tron co lo thoat giu vung (wc_hinh_nghi), PHONG Y TE chi lavabo van
#   bo (luat nguoi dung 30/11, cho nguoi dung chot lai); (79) muc 3 rai_phong khong chi_vung tren hop chua co PCCC_VUNG: buoc 1 (0 thiet bi), goi lai: buoc 2.
@'
{"ops":[
{"op":"tuong","p":[[294000,0],[294000,6000],[308800,6000],[308800,0]],"d":200},{"op":"tuong","p":[[294000,0],[300000,0]],"d":200},{"op":"tuong","p":[[302800,0],[308800,0]],"d":200},{"op":"tuong","p":[[300000,0],[300000,6000]],"d":200},
{"op":"tuong","p":[[302800,0],[302800,6000]],"d":200},{"op":"tuong","p":[[294000,0],[294000,-2300]],"d":200},{"op":"tuong","p":[[308800,0],[308800,-2300]],"d":200},{"op":"cua","p":[297000,0],"w":900,"ve":[297000,1000]},
{"op":"cua","p":[305800,0],"w":900,"ve":[305800,1000]},{"op":"net","l":"THAY_1","p":[[294100,-2270],[308700,-2270]]},{"op":"net","l":"THAY_1","p":[[294100,-2330],[308700,-2330]]},{"op":"net","l":"0","p":[[300100,1000],[301300,1000]]},
{"op":"net","l":"0","p":[[300100,1300],[301300,1300]]},{"op":"net","l":"0","p":[[300100,1600],[301300,1600]]},{"op":"net","l":"0","p":[[300100,1900],[301300,1900]]},{"op":"net","l":"0","p":[[300100,2200],[301300,2200]]},
{"op":"net","l":"0","p":[[300100,2500],[301300,2500]]},{"op":"net","l":"0","p":[[300100,2800],[301300,2800]]},{"op":"net","l":"0","p":[[300100,3100],[301300,3100]]},{"op":"net","l":"0","p":[[300100,3400],[301300,3400]]},
{"op":"net","l":"0","p":[[300100,3700],[301300,3700]]},{"op":"tuong","p":[[301300,3800],[302800,3800]],"d":200},{"op":"cua","p":[302050,3800],"w":700,"ve":[302050,4800]},{"op":"chu","l":"0","p":[301500,5000],"t":"KHO","cao":300},
{"op":"net","l":"0","p":[[297500,2000],[298700,2000]]},{"op":"net","l":"0","p":[[297500,2300],[298700,2300]]},{"op":"net","l":"0","p":[[297500,2600],[298700,2600]]},{"op":"net","l":"0","p":[[297500,2900],[298700,2900]]},
{"op":"net","l":"0","p":[[297500,3200],[298700,3200]]},{"op":"net","l":"0","p":[[297500,3500],[298700,3500]]},{"op":"net","l":"0","p":[[297500,3800],[298700,3800]]},{"op":"net","l":"0","p":[[297500,4100],[298700,4100]]},
{"op":"net","l":"0","p":[[297500,4400],[298700,4400]]},{"op":"net","l":"0","p":[[297500,4700],[298700,4700]]},{"op":"tuong","p":[[194000,-8300],[236000,-8300],[236000,16300],[194000,16300]],"d":200,"kin":true},{"op":"tuong","p":[[200000,-2300],[230000,-2300]],"d":200},
{"op":"tuong","p":[[200000,10300],[230000,10300]],"d":200},{"op":"tuong","p":[[200000,-8300],[200000,16300]],"d":200},{"op":"tuong","p":[[230000,-8300],[230000,16300]],"d":200},{"op":"tuong","p":[[210000,-8300],[210000,-2300]],"d":200},
{"op":"tuong","p":[[210000,10300],[210000,16300]],"d":200},{"op":"tuong","p":[[220000,-8300],[220000,-2300]],"d":200},{"op":"tuong","p":[[220000,10300],[220000,16300]],"d":200},{"op":"cua","p":[205000,-2300],"w":900,"ve":[205000,-3300]},
{"op":"cua","p":[205000,10300],"w":900,"ve":[205000,11300]},{"op":"cua","p":[215000,-2300],"w":900,"ve":[215000,-3300]},{"op":"cua","p":[215000,10300],"w":900,"ve":[215000,11300]},{"op":"cua","p":[225000,-2300],"w":900,"ve":[225000,-3300]},
{"op":"cua","p":[225000,10300],"w":900,"ve":[225000,11300]},{"op":"cua","p":[194000,4000],"w":900,"ve":[195000,4000]},{"op":"cua","p":[236000,4000],"w":900,"ve":[235000,4000]},{"op":"tuong","p":[[200000,0],[230000,0]],"d":200},
{"op":"cua","p":[207500,0],"w":900,"ve":[207500,-1000]},{"op":"cua","p":[222500,0],"w":900,"ve":[222500,-1000]},{"op":"tuong","p":[[200000,8000],[230000,8000]],"d":200},{"op":"cua","p":[207500,8000],"w":900,"ve":[207500,9000]},
{"op":"cua","p":[222500,8000],"w":900,"ve":[222500,9000]},{"op":"tuong","p":[[494000,-8300],[536000,-8300],[536000,16300],[494000,16300]],"d":200,"kin":true},{"op":"tuong","p":[[500000,-2300],[530000,-2300]],"d":200},{"op":"tuong","p":[[500000,10300],[530000,10300]],"d":200},
{"op":"tuong","p":[[500000,-8300],[500000,16300]],"d":200},{"op":"tuong","p":[[530000,-8300],[530000,16300]],"d":200},{"op":"tuong","p":[[510000,-8300],[510000,-2300]],"d":200},{"op":"tuong","p":[[510000,10300],[510000,16300]],"d":200},
{"op":"tuong","p":[[520000,-8300],[520000,-2300]],"d":200},{"op":"tuong","p":[[520000,10300],[520000,16300]],"d":200},{"op":"cua","p":[505000,-2300],"w":900,"ve":[505000,-3300]},{"op":"cua","p":[505000,10300],"w":900,"ve":[505000,11300]},
{"op":"cua","p":[515000,-2300],"w":900,"ve":[515000,-3300]},{"op":"cua","p":[515000,10300],"w":900,"ve":[515000,11300]},{"op":"cua","p":[525000,-2300],"w":900,"ve":[525000,-3300]},{"op":"cua","p":[525000,10300],"w":900,"ve":[525000,11300]},
{"op":"cua","p":[494000,4000],"w":900,"ve":[495000,4000]},{"op":"cua","p":[536000,4000],"w":900,"ve":[535000,4000]},{"op":"tuong","p":[[500000,0],[530000,0]],"d":200},{"op":"cua","p":[507500,0],"w":900,"ve":[507500,-1000]},
{"op":"cua","p":[522500,0],"w":900,"ve":[522500,-1000]},{"op":"tuong","p":[[500000,8000],[530000,8000]],"d":200},{"op":"cua","p":[507500,8000],"w":900,"ve":[507500,9000]},{"op":"cua","p":[522500,8000],"w":900,"ve":[522500,9000]},
{"op":"chu","l":"0","p":[514000,4000],"t":"HOI TRUONG","cao":500},{"op":"tuong","p":[[600000,0],[608000,0],[608000,6000],[600000,6000]],"d":200,"kin":true},{"op":"tuong","p":[[600000,1500],[598000,1500],[598000,4500],[600000,4500]],"d":200},{"op":"cua","p":[600000,3000],"w":900,"ve":[601000,3000]},
{"op":"cua","p":[598000,3000],"w":900,"ve":[597000,3000]},{"op":"net","l":"0","p":[[598200,1700],[598200,4300]]},{"op":"net","l":"0","p":[[598500,1700],[598500,4300]]},{"op":"net","l":"0","p":[[598800,1700],[598800,4300]]},
{"op":"net","l":"0","p":[[599100,1700],[599100,4300]]},{"op":"net","l":"0","p":[[599400,1700],[599400,4300]]},{"op":"net","l":"0","p":[[598100,3000],[599400,3000]]},{"op":"net","l":"0","p":[[599188,2788],[599400,3000],[599188,3212]]},
{"op":"tuong","p":[[700000,0],[708000,0],[708000,5000],[700000,5000]],"d":200,"kin":true},{"op":"cua","p":[700000,2500],"w":900,"ve":[701000,2500]},{"op":"tuong","p":[[800000,0],[806000,0],[806000,7000],[800000,7000]],"d":200,"kin":true},{"op":"cua","p":[800000,2000],"w":900,"ve":[801000,2000]},
{"op":"chu","l":"CHU","p":[802000,2000],"t":"PHONG Y TE","cao":300},{"op":"tuong","p":[[820000,0],[824000,0],[824000,5000],[820000,5000]],"d":200,"kin":true},{"op":"cua","p":[820000,2000],"w":900,"ve":[821000,2000]},{"op":"chu","l":"CHU","p":[821500,1500],"t":"BEP","cao":300},
{"op":"tuong","p":[[840000,0],[844000,0],[844000,5000],[840000,5000]],"d":200,"kin":true},{"op":"cua","p":[840000,2000],"w":900,"ve":[841000,2000]},{"op":"chu","l":"CHU","p":[841500,1500],"t":"BEP","cao":300}]}
'@ | Set-Content -Encoding ascii "$T\e75.json"
@'
{"ops":[
{"op":"rai_phong","ma":"BC_KHOI","hop":[193000,-9300,237000,17300],"chi_vung":true},{"op":"doc","gi":"vung","hop":[193000,-9300,237000,17300]},{"op":"xoa","l":"PCCC_*","hop":[193000,-9300,237000,17300]},
{"op":"rai_phong","ma":"BC_KHOI","hop":[493000,-9300,537000,17300],"chi_vung":true},{"op":"doc","gi":"vung","hop":[493000,-9300,537000,17300]},{"op":"xoa","l":"PCCC_*","hop":[493000,-9300,537000,17300]},
{"op":"rai_phong","cach":"cu","ma":"BC_KHOI","hop":[293000,-3500,309800,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[293000,-3500,309800,7000]},{"op":"xoa","l":"PCCC_*","hop":[293000,-3500,309800,7000]},
{"op":"rai_phong","ma":"BC_KHOI","hop":[596500,-1000,609000,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[596500,-1000,609000,7000]},{"op":"xoa","l":"PCCC_*","hop":[596500,-1000,609000,7000]},
{"op":"rai_phong","ma":"BC_KHOI","hop":[799000,-1000,807000,8000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[799000,-1000,807000,8000]},{"op":"xoa","l":"PCCC_*","hop":[799000,-1000,807000,8000]},
{"op":"rai_phong","ma":"BC_KHOI","hop":[819000,-1000,825000,6000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[819000,-1000,825000,6000]},{"op":"xoa","l":"PCCC_*","hop":[819000,-1000,825000,6000]},
{"op":"rai_phong","ma":"BC_KHOI","hop":[839000,-1000,845000,6000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[839000,-1000,845000,6000]},{"op":"xoa","l":"PCCC_*","hop":[839000,-1000,845000,6000]},
{"op":"rai_phong","ma":"BC_KHOI","hop":[699000,-1000,709000,6000],"h":3.5},{"op":"doc","gi":"vung","hop":[699000,-1000,709000,6000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[699000,-1000,709000,6000],"h":3.5},{"op":"dem","hop":[699000,-1000,709000,6000]}]}
'@ | Set-Content -Encoding ascii "$T\e75r.json"
$kbE75 = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\e75.dwg`"", 'PCCC_SPEC', "$T\e75.json",
  "(entmake '((0 . `"LWPOLYLINE`") (100 . `"AcDbEntity`") (8 . `"0`") (100 . `"AcDbPolyline`") (90 . 2) (70 . 1) (43 . 75.0) (10 598162.5 3000.0) (42 . 1.0) (10 598237.5 3000.0) (42 . 1.0)))",
  '-LAYER', 'S', '0', '', '_.ZOOM', 'W', '799000,-1000', '845000,8000', '_.ELLIPSE', 'C', '803000,6650', '803250,6650', '200', '_.ELLIPSE', 'C', '803000,6630', '803180,6630', '130', '_.CIRCLE', '803000,6630', '25', '_.CIRCLE', '822000,4600', '200', '_.CIRCLE', '822000,4600', '25', '_.RECTANG', '_F', '80', '841000,4450', '841450,4850', '_.CIRCLE', '841225,4650', '25', '_.ZOOM', '_E',
  'PCCC_SPEC', "$T\e75r.json", '_.QUIT', '_Y')
$kbE75 -join "`r`n" | Set-Content -Encoding ascii "$T\kbe75.scr"
$motBuoc75 = $env:TKPCCC_RAI_MOT_BUOC; Remove-Item Env:TKPCCC_RAI_MOT_BUOC -ErrorAction SilentlyContinue
$pE75 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbe75.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbe75.out.txt"
$env:TKPCCC_RAI_MOT_BUOC = $motBuoc75
if (-not $pE75.WaitForExit(180000)) { Stop-Process -Id $pE75.Id -Force; throw "accoreconsole qua 3 phut (E75-E79): $T\kbe75.out.txt" }
$kE75 = DocKq 'e75r'
function Vung75($i) { if ($kE75 -and @($kE75.doc).Count -gt $i) { @($kE75.doc[$i].ds | ForEach-Object { [double]$_.m2 } | Sort-Object) } else { @() } }
function Dong75($i) { if ($kE75 -and @($kE75.rai).Count -gt $i) { $kE75.rai[$i].dong -join ' ' } else { '' } }
foreach ($c in @(@(0, 'E75 cua mo RA hanh lang'), @(1, 'E75c cua mo ra + chu HOI TRUONG'))) {
  $v = Vung75 $c[0]; $d = Dong75 $c[0]
  Kiem ($v.Count -eq 11 -and $v -contains 232.44 -and $d -notmatch 'bo_san_trong') "$($c[1]): sanh 232,44 tuong kin co cua KHONG la san trong, 11 vung (vung=$($v -join ','))"
}
$v = Vung75 2; $d = Dong75 2
Kiem (($v -join ',') -eq '5.72,33.64,33.64' -and $d -match 'bo_thang_ho=1 m2=9\.9 ') `
  "E76 phong kin co thang ben trong, cua ra hanh lang ben: KHONG la thang ho, giu vung; chi thang ho 9,9 bo (vung=$($v -join ',') $([regex]::Match($d, 'bo_thang_ho=\S+ m2=\S+').Value))"
$v = Vung75 3; $d = Dong75 3
Kiem (($v -join ',') -eq '5.04,45.24' -and $d -notmatch 'bo_tam_cap') "E77 am: tien sanh kin (3 tuong + cua ngoai) co bac + cham + mui ten VAN vung 5,04 (vung=$($v -join ','))"
$v = Vung75 4; $d = Dong75 4
Kiem ($v.Count -eq 0 -and $d -match 'bo_wc_hinh=1 m2=39\.4 ') "E78 PHONG Y TE chi co lavabo: bo nhu WC (luat nguoi dung 30/11 'bat ke co, co ten hay khong', cho nguoi dung chot lai)"
foreach ($c in @(@(5, 'chau tron + lo thoat'), @(6, 'chau chu nhat bo goc R80 + lo thoat'))) {
  $v = Vung75 $c[0]; $d = Dong75 $c[0]
  Kiem (($v -join ',') -eq '18.24' -and $d -match 'wc_hinh_nghi=1 ' -and $d -notmatch 'bo_wc_hinh') "E78 phong chu BEP, $($c[1]) giong lavabo: GIU vung 18,24 (bep can dau bao nhiet), in wc_hinh_nghi (vung=$($v -join ','))"
}
$r75a = if ($kE75 -and @($kE75.rai).Count -ge 9) { $kE75.rai[7] } else { $null }; $r75b = if ($r75a) { $kE75.rai[8] } else { $null }
Kiem ($r75a -and $r75a.buoc -eq 1 -and $r75a.n -eq 0 -and ((Vung75 7) -join ',') -eq '37.44' -and $r75b.buoc -eq 2 -and $r75b.n -ge 1 -and $kE75.dem.BC_KHOI -eq $r75b.n) `
  "E79 rai_phong (MCP / Bot chat) khong chi_vung, hop chua co PCCC_VUNG: buoc 1 chi ve vung, 0 dau; goi lai: buoc 2 rai $(if ($r75b) { $r75b.n }) dau"

# E80 (sua vong 1, soat 01/12 S1 S2; nguoi dung 30/11 20:50 (1/) + NGUYEN TAC GIAN PHONG 01/12: hanh lang moi hinh MOT vung, chi chia o tuong / vach / cua;
#   MiengPhong.cs gopHl, buoc (f), NoiLo; Rai.cs vongO): (A) hanh lang vong chu O quanh khoi phong (nhu TESTBCHAY T1: tren + duoi + 2 doan noi doc 1,8 x 2,4 m,
#   moi noi bi khep khe vi tuong khoi phong thang hang): HEAD 31,68 + 31,68 + 4,16 + 4,16 -> 1 vung 71,67; (B) am: vong O co vach + cua di cat ngang 2 cho: 2 vung
#   35,68; (C) am: doan noi doc co chu ten phong (PHONG CHO) khong gop: 67,52 + 4,16; (D) chu thap deu 1,8 m (HEAD da 1 vung 52,8, giu); (E) nhu khung 7 T1:
#   o giua 3,9 x 2,8 m + hanh lang chinh + nhanh len 1,6 + nhanh xuong 1,5 ra cua ngoai: HEAD 26,1 + 26,26 -> 1 vung 52,36; (F) am: sanh 2,8 x 4 m thong
#   hanh lang qua MOT cau van tach (luat 26/11 (1), C2 cho nguoi dung chot): 18,88 + 10,92.
@'
{"ops":[
{"op":"tuong","p":[[0,0],[20000,0],[20000,14000],[0,14000]],"d":200,"kin":true},{"op":"tuong","p":[[0,10000],[20000,10000]],"d":200},{"op":"tuong","p":[[10000,10000],[10000,14000]],"d":200},{"op":"cua","p":[5000,10000],"w":900,"ve":[5000,11000]},{"op":"cua","p":[15000,10000],"w":900,"ve":[15000,11000]},{"op":"tuong","p":[[0,4000],[20000,4000]],"d":200},
{"op":"tuong","p":[[10000,0],[10000,4000]],"d":200},{"op":"cua","p":[5000,4000],"w":900,"ve":[5000,3000]},{"op":"cua","p":[15000,4000],"w":900,"ve":[15000,3000]},{"op":"tuong","p":[[0,5800],[3000,5800],[3000,8200],[0,8200]],"d":200},{"op":"cua","p":[1500,8200],"w":900,"ve":[1500,7200]},{"op":"tuong","p":[[4800,5800],[15200,5800],[15200,8200],[4800,8200]],"d":200,"kin":true},
{"op":"cua","p":[10000,8200],"w":900,"ve":[10000,7200]},{"op":"tuong","p":[[20000,5800],[17000,5800],[17000,8200],[20000,8200]],"d":200},{"op":"cua","p":[18500,8200],"w":900,"ve":[18500,7200]},{"op":"tuong","p":[[30000,0],[50000,0],[50000,14000],[30000,14000]],"d":200,"kin":true},{"op":"tuong","p":[[30000,10000],[50000,10000]],"d":200},{"op":"tuong","p":[[40000,10000],[40000,14000]],"d":200},
{"op":"cua","p":[35000,10000],"w":900,"ve":[35000,11000]},{"op":"cua","p":[45000,10000],"w":900,"ve":[45000,11000]},{"op":"tuong","p":[[30000,4000],[50000,4000]],"d":200},{"op":"tuong","p":[[40000,0],[40000,4000]],"d":200},{"op":"cua","p":[35000,4000],"w":900,"ve":[35000,3000]},{"op":"cua","p":[45000,4000],"w":900,"ve":[45000,3000]},
{"op":"tuong","p":[[30000,5800],[33000,5800],[33000,8200],[30000,8200]],"d":200},{"op":"cua","p":[31500,8200],"w":900,"ve":[31500,7200]},{"op":"tuong","p":[[34800,5800],[45200,5800],[45200,8200],[34800,8200]],"d":200,"kin":true},{"op":"cua","p":[40000,8200],"w":900,"ve":[40000,7200]},{"op":"tuong","p":[[50000,5800],[47000,5800],[47000,8200],[50000,8200]],"d":200},{"op":"cua","p":[48500,8200],"w":900,"ve":[48500,7200]},
{"op":"tuong","p":[[37000,8200],[37000,10000]],"d":100,"vach":true},{"op":"cua","p":[37000,9100],"w":900,"ve":[37500,9100]},{"op":"tuong","p":[[43000,4000],[43000,5800]],"d":100,"vach":true},{"op":"cua","p":[43000,4900],"w":900,"ve":[43500,4900]},{"op":"tuong","p":[[60000,0],[80000,0],[80000,14000],[60000,14000]],"d":200,"kin":true},{"op":"tuong","p":[[60000,10000],[80000,10000]],"d":200},
{"op":"tuong","p":[[70000,10000],[70000,14000]],"d":200},{"op":"cua","p":[65000,10000],"w":900,"ve":[65000,11000]},{"op":"cua","p":[75000,10000],"w":900,"ve":[75000,11000]},{"op":"tuong","p":[[60000,4000],[80000,4000]],"d":200},{"op":"tuong","p":[[70000,0],[70000,4000]],"d":200},{"op":"cua","p":[65000,4000],"w":900,"ve":[65000,3000]},
{"op":"cua","p":[75000,4000],"w":900,"ve":[75000,3000]},{"op":"tuong","p":[[60000,5800],[63000,5800],[63000,8200],[60000,8200]],"d":200},{"op":"cua","p":[61500,8200],"w":900,"ve":[61500,7200]},{"op":"tuong","p":[[64800,5800],[75200,5800],[75200,8200],[64800,8200]],"d":200,"kin":true},{"op":"cua","p":[70000,8200],"w":900,"ve":[70000,7200]},{"op":"tuong","p":[[80000,5800],[77000,5800],[77000,8200],[80000,8200]],"d":200},
{"op":"cua","p":[78500,8200],"w":900,"ve":[78500,7200]},{"op":"chu","l":"CHU","p":[75600,7000],"t":"PHONG CHO","cao":300},{"op":"tuong","p":[[90000,0],[110000,0],[110000,15000],[90000,15000]],"d":200,"kin":true},{"op":"tuong","p":[[90000,6600],[99100,6600],[99100,0]],"d":200},{"op":"cua","p":[94500,6600],"w":900,"ve":[94500,5600]},{"op":"tuong","p":[[110000,6600],[100900,6600],[100900,0]],"d":200},
{"op":"cua","p":[105500,6600],"w":900,"ve":[105500,5600]},{"op":"tuong","p":[[90000,8400],[99100,8400],[99100,15000]],"d":200},{"op":"cua","p":[94500,8400],"w":900,"ve":[94500,9400]},{"op":"tuong","p":[[110000,8400],[100900,8400],[100900,15000]],"d":200},{"op":"cua","p":[105500,8400],"w":900,"ve":[105500,9400]},{"op":"tuong","p":[[120000,0],[144000,0],[144000,15000],[120000,15000]],"d":200,"kin":true},
{"op":"cua","p":[133150,0],"w":900,"ve":[133150,1000]},{"op":"tuong","p":[[130000,0],[130000,15000]],"d":200},{"op":"cua","p":[130000,12000],"w":900,"ve":[129000,12000]},{"op":"tuong","p":[[132400,0],[132400,6000],[130000,6000]],"d":200},{"op":"cua","p":[132400,3000],"w":900,"ve":[131400,3000]},{"op":"tuong","p":[[133900,0],[133900,6000],[144000,6000]],"d":200},
{"op":"cua","p":[138000,6000],"w":900,"ve":[138000,5000]},{"op":"tuong","p":[[131600,15000],[131600,8800],[133900,8800],[133900,15000]],"d":200},{"op":"cua","p":[131600,12000],"w":900,"ve":[132600,12000]},{"op":"tuong","p":[[133900,8800],[144000,8800]],"d":200},{"op":"cua","p":[138000,8800],"w":900,"ve":[138000,9800]},{"op":"tuong","p":[[150000,0],[162000,0],[162000,6000],[150000,6000]],"d":200,"kin":true},
{"op":"tuong","p":[[150000,4200],[154600,4200],[154600,0]],"d":200},{"op":"cua","p":[152000,4200],"w":900,"ve":[152000,3200]},{"op":"tuong","p":[[162000,4200],[157400,4200],[157400,0]],"d":200},{"op":"cua","p":[160000,4200],"w":900,"ve":[160000,3200]},{"op":"cua","p":[156000,0],"w":900,"ve":[156000,1000]}]}
'@ | Set-Content -Encoding ascii "$T\e80.json"
@'
{"ops":[
{"op":"rai_phong","ma":"BC_KHOI","hop":[-1000,-1000,21000,15000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[-1000,-1000,21000,15000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[29000,-1000,51000,15000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[29000,-1000,51000,15000]},
{"op":"rai_phong","ma":"BC_KHOI","hop":[59000,-1000,81000,15000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[59000,-1000,81000,15000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[89000,-1000,111000,16000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[89000,-1000,111000,16000]},
{"op":"rai_phong","cach":"cu","ma":"BC_KHOI","hop":[119000,-1000,145000,16000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[119000,-1000,145000,16000]},{"op":"rai_phong","cach":"cu","ma":"BC_KHOI","hop":[149000,-1000,163000,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[149000,-1000,163000,7000]}]}
'@ | Set-Content -Encoding ascii "$T\e80r.json"
$kbE80 = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\e80.dwg`"", 'PCCC_SPEC', "$T\e80.json", '_.ZOOM', '_E', 'PCCC_SPEC', "$T\e80r.json", '_.QUIT', '_Y')
$kbE80 -join "`r`n" | Set-Content -Encoding ascii "$T\kbe80.scr"
$pE80 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbe80.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbe80.out.txt"
if (-not $pE80.WaitForExit(180000)) { Stop-Process -Id $pE80.Id -Force; throw "accoreconsole qua 3 phut (E80): $T\kbe80.out.txt" }
$kE80 = DocKq 'e80r'
function Vung80($i) { if ($kE80 -and @($kE80.doc).Count -gt $i) { @($kE80.doc[$i].ds | ForEach-Object { [double]$_.m2 } | Sort-Object) -join ',' } else { '' } }
foreach ($c in @(@(0, '6.16,6.16,22.44,37.24,37.24,37.24,37.24,71.67', 'E80A hanh lang vong chu O (doan noi doc, nhu TESTBCHAY T1) MOT vung 71,67 (HEAD 31,68 + 31,68 + 4,16 + 4,16)'),
    @(1, '6.16,6.16,22.44,35.68,35.68,37.24,37.24,37.24,37.24', 'E80B am: vong O co vach + cua di cat ngang 2 cho: 2 vung 35,68'),
    @(2, '4.16,6.16,6.16,22.44,37.24,37.24,37.24,37.24,67.52', 'E80C am: doan noi co chu ten phong khong gop: 67,52 + 4,16'),
    @(3, '52.8,56.96,56.96,56.96,56.96', 'E80D hanh lang chu thap deu 1,8 m MOT vung 52,8'),
    @(4, '12.6,12.76,52.36,57.42,59.4,145.04', 'E80E hanh lang chu thap nhu khung 7 T1 (o giua 3,9 x 2,8 + 3 nhanh) MOT vung 52,36 (HEAD 26,1 + 26,26)'),
    @(5, '10.92,17.6,17.6,18.88', 'E80F am: sanh thong hanh lang qua MOT cau van tach (26/11 (1), C2 cho chot): 18,88 + 10,92'))) {
  $v = Vung80 $c[0]
  Kiem ($v -eq $c[1]) "Nguoi dung 30/11 (1/) + GIAN PHONG: $($c[2]) (vung=$v)"
}

# E81 (sua vong 1 khung 7, review 01/12 muc 8 + soat S3 S4 S6): (A) gieng thang may 2,2 x 2,9 m, X ve trong CABIN 1,6 x 2,2 m (LINE layer truc, cabin
#   layer thuong; NhanVung.cs vong xThuong): X phu >= 40 % mat kin nho nhat co gieng, khong ky hieu cua chong mat => ca mat la o X: HEAD 6,38 + 30 -> 30;
#   (B) am: kho 2 x 1,8 m CO CUA + ban ve X (layer thuong, 49 % mat): giu vung 3,6; (B2) nhu B khong cua: mat kin cho X chiem gan nua = hop, khong vung;
#   (C) buong thang 2,7 x 6,2 m hai ve 2,7 + 2,4 m2 (37 % < 50 %) phu tron be ngang, chieu nghi hai dau (Rai.cs buongHai): HEAD 13,5 -> bo ca buong;
#   (D) am: sanh 12 x 8 m co thang 2 ve sat tuong (phu 22 % be ngang): van khoet ve, giu vung 85,32;
#   (E) can ho (chu CAN HO 21) co WC vach hai net layer thuong KHONG chu WC (Rai.cs thuTach + TenCan, GIAN PHONG): HEAD 1 vung 45,24 -> 41,63 + 3,24
#   (WC khong chu / thiet bi: luat 30/11 o trong van khoanh; cho nguoi dung chot).
@'
{"ops":[{"op":"tuong","p":[[0,0],[8000,0],[8000,5000],[0,5000]],"d":200,"kin":true},{"op":"tuong","p":[[2400,0],[2400,3100],[0,3100]],"d":200},{"op":"net","l":"VTH-NETMANH","p":[[300,350],[1900,350]]},{"op":"net","l":"VTH-NETMANH","p":[[1900,350],[1900,2550]]},{"op":"net","l":"VTH-NETMANH","p":[[1900,2550],[300,2550]]},{"op":"net","l":"VTH-NETMANH","p":[[300,2550],[300,350]]},{"op":"tuong","p":[[20000,0],[28000,0],[28000,5000],[20000,5000]],"d":200,"kin":true},{"op":"tuong","p":[[22200,0],[22200,2000],[20000,2000]],"d":200},{
"op":"cua","p":[21100,2000],"w":800,"ve":[21100,1000]},{"op":"net","l":"BAN","p":[[20300,250],[21900,250]]},{"op":"net","l":"BAN","p":[[21900,250],[21900,1350]]},{"op":"net","l":"BAN","p":[[21900,1350],[20300,1350]]},{"op":"net","l":"BAN","p":[[20300,1350],[20300,250]]},{"op":"tuong","p":[[30000,0],[38000,0],[38000,5000],[30000,5000]],"d":200,"kin":true},{"op":"tuong","p":[[32200,0],[32200,2000],[30000,2000]],"d":200},{"op":"net","l":"BAN","p":[[30300,250],[31900,250]]},{"op":"net","l":"BAN","p":[[31900,250],[31900,1350]]},{
"op":"net","l":"BAN","p":[[31900,1350],[30300,1350]]},{"op":"net","l":"BAN","p":[[30300,1350],[30300,250]]},{"op":"tuong","p":[[40000,0],[52000,0],[52000,9000],[40000,9000]],"d":200,"kin":true},{"op":"tuong","p":[[42900,0],[42900,6400],[40000,6400]],"d":200},{"op":"cua","p":[41450,6400],"w":900,"ve":[41450,7400]},{"op":"net","l":"THANG","p":[[40100,1900],[41300,1900]]},{"op":"net","l":"THANG","p":[[40100,2170],[41300,2170]]},{"op":"net","l":"THANG","p":[[40100,2440],[41300,2440]]},{"op":"net","l":"THANG","p":[[40100,2710],[41300,2710]]},{
"op":"net","l":"THANG","p":[[40100,2980],[41300,2980]]},{"op":"net","l":"THANG","p":[[40100,3250],[41300,3250]]},{"op":"net","l":"THANG","p":[[40100,3520],[41300,3520]]},{"op":"net","l":"THANG","p":[[40100,3790],[41300,3790]]},{"op":"net","l":"THANG","p":[[40100,4060],[41300,4060]]},{"op":"net","l":"THANG","p":[[40100,4330],[41300,4330]]},{"op":"net","l":"THANG","p":[[40100,4600],[41300,4600]]},{"op":"net","l":"THANG","p":[[41550,1900.0],[42750,1900.0]]},{"op":"net","l":"THANG","p":[[41550,2166.67],[42750,2166.67]]},{
"op":"net","l":"THANG","p":[[41550,2433.34],[42750,2433.34]]},{"op":"net","l":"THANG","p":[[41550,2700.01],[42750,2700.01]]},{"op":"net","l":"THANG","p":[[41550,2966.6800000000003],[42750,2966.6800000000003]]},{"op":"net","l":"THANG","p":[[41550,3233.3500000000004],[42750,3233.3500000000004]]},{"op":"net","l":"THANG","p":[[41550,3500.02],[42750,3500.02]]},{"op":"net","l":"THANG","p":[[41550,3766.69],[42750,3766.69]]},{"op":"net","l":"THANG","p":[[41550,4033.36],[42750,4033.36]]},{"op":"net","l":"THANG","p":[[41550,4300.030000000001],[42750,4300.030000000001]]},{
"op":"tuong","p":[[60000,0],[72000,0],[72000,8000],[60000,8000]],"d":200,"kin":true},{"op":"net","l":"THANG","p":[[60100,1900],[61300,1900]]},{"op":"net","l":"THANG","p":[[60100,2170],[61300,2170]]},{"op":"net","l":"THANG","p":[[60100,2440],[61300,2440]]},{"op":"net","l":"THANG","p":[[60100,2710],[61300,2710]]},{"op":"net","l":"THANG","p":[[60100,2980],[61300,2980]]},{"op":"net","l":"THANG","p":[[60100,3250],[61300,3250]]},{"op":"net","l":"THANG","p":[[60100,3520],[61300,3520]]},{"op":"net","l":"THANG","p":[[60100,3790],[61300,3790]]},{
"op":"net","l":"THANG","p":[[60100,4060],[61300,4060]]},{"op":"net","l":"THANG","p":[[60100,4330],[61300,4330]]},{"op":"net","l":"THANG","p":[[60100,4600],[61300,4600]]},{"op":"net","l":"THANG","p":[[61550,1900.0],[62750,1900.0]]},{"op":"net","l":"THANG","p":[[61550,2166.67],[62750,2166.67]]},{"op":"net","l":"THANG","p":[[61550,2433.34],[62750,2433.34]]},{"op":"net","l":"THANG","p":[[61550,2700.01],[62750,2700.01]]},{"op":"net","l":"THANG","p":[[61550,2966.6800000000003],[62750,2966.6800000000003]]},{
"op":"net","l":"THANG","p":[[61550,3233.3500000000004],[62750,3233.3500000000004]]},{"op":"net","l":"THANG","p":[[61550,3500.02],[62750,3500.02]]},{"op":"net","l":"THANG","p":[[61550,3766.69],[62750,3766.69]]},{"op":"net","l":"THANG","p":[[61550,4033.36],[62750,4033.36]]},{"op":"net","l":"THANG","p":[[61550,4300.030000000001],[62750,4300.030000000001]]},{"op":"tuong","p":[[80000,0],[88000,0],[88000,6000],[80000,6000]],"d":200,"kin":true},{"op":"chu","l":"CHU","p":[82000,2000],"t":"CAN HO 21","cao":300},{
"op":"net","l":"TDM NET THAY","p":[[86000,5900],[86000,4000],[87900,4000]]},{"op":"net","l":"TDM NET THAY","p":[[86100,5900],[86100,4100],[87900,4100]]}]}
'@ -replace "`r?`n", '' | Set-Content -Encoding ascii "$T\e81.json"
'{"ops":[{"op":"rai_phong","cach":"cu","ma":"BC_KHOI","hop":[-1000,-1000,9000,6000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[-1000,-1000,9000,6000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[19000,-1000,29000,6000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[19000,-1000,29000,6000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[29000,-1000,39000,6000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[29000,-1000,39000,6000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[39000,-1000,53000,10000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[39000,-1000,53000,10000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[59000,-1000,73000,9000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[59000,-1000,73000,9000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[79000,-1000,89000,7000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[79000,-1000,89000,7000]}]}' | Set-Content -Encoding ascii "$T\e81r.json"
$kbE81 = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\e81.dwg`"", 'PCCC_SPEC', "$T\e81.json", 'OSMODE', '0', '-LAYER', 'M', 'VTH-TRUC', '', '_.LINE', '300,350', '1900,2550', '', '_.LINE', '300,2550', '1900,350', '', '-LAYER', 'M', 'BAN', '', '_.LINE', '20300,250', '21900,1350', '', '_.LINE', '20300,1350', '21900,250', '', '_.LINE', '30300,250', '31900,1350', '', '_.LINE', '30300,1350', '31900,250', '', '-LAYER', 'S', '0', '', '_.ZOOM', '_E', 'PCCC_SPEC', "$T\e81r.json", '_.QUIT', '_Y')
$kbE81 -join "`r`n" | Set-Content -Encoding ascii "$T\kbe81.scr"
$pE81 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbe81.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbe81.out.txt"
if (-not $pE81.WaitForExit(180000)) { Stop-Process -Id $pE81.Id -Force; throw "accoreconsole qua 3 phut (E81): $T\kbe81.out.txt" }
$kE81 = DocKq 'e81r'
function Vung81($i) { if ($kE81 -and @($kE81.doc).Count -gt $i) { @($kE81.doc[$i].ds | ForEach-Object { [double]$_.m2 } | Sort-Object) -join ',' } else { '' } }
foreach ($c in @(@(0, '30', 'E81A gieng thang may X trong cabin (layer truc) khong vung (HEAD 6,38 + 30)'),
    @(1, '3.6,33.04', 'E81B am: kho co cua + ban ve X giu vung 3,6'),
    @(2, '33.04', 'E81B2 kho khong cua, X phu gan nua mat = hop: khong vung (HEAD 3,6 + 33,04)'),
    @(3, '85.28', 'E81C buong thang 2 ve phu tron be ngang, chieu nghi hai dau: bo ca buong (HEAD 13,5 + 85,28)'),
    @(4, '85.32', 'E81D am: sanh co thang 2 ve sat tuong van khoet ve, giu vung 85,32'),
    @(5, '3.24,41.63', 'E81E can ho WC vach hai net khong chu WC: tach 41,63 + 3,24 (HEAD 45,24)'))) {
  $v = Vung81 $c[0]
  Kiem ($v -eq $c[1]) "Sua vong 1 khung 7 (gieng, buong thang, WC can ho): $($c[2]) (vung=$v)"
}

# E89 (luat 05/12 S1, NetHinh.cs: phan loai net theo HINH, ten layer chi la goi y phu; nha 8 x 5 m tuong 200):
#   (A) tuong ngoai layer TUONG khong hatch, vach giua layer 0 co hatch ANSI31 (2 dai hatch moi khong net tuong bao >= 1/4 so dai: bo luot chi-tuong, dung moi net; S1 vong 2): HEAD 34,96 -> 17,48 + 16,56;
#   (B) nha layer 0 + 3 bong truc (block vong r 350 + 4 vach) layer TUONG duoi nha: HEAD vung ma 14,4 ngoai nha -> chu_thich=3, chi 34,96;
#   (C) kinh 4 net (cach 60/80/60) layer A-WINDOW giua hai doan vach, khe 3,8 m khong cua: HEAD 34,96 -> kinh=4, 17,48 + 16,56;
#   (D) lan can chu U 2 net cach 50 ngoai tuong phai (layer thuong, khong hatch): lan_can=6 (S3 dung nhan ban cong);
#   (E) vanh tuong 2 polyline kin + chu giua phong, hatch ANSI37 chon ca chu: vong textbox bo (textbox=1), phong 34,96.
function RectE89($x1, $y1, $x2, $y2, $h) { $r = @('_.RECTANG', "$x1,$y1", "$x2,$y2"); if ($h) { $r += @('-HATCH', 'P', $h, '100', '0', 'S', 'L', '', '') }; $r }
function TuongE89($x0, $h) { (RectE89 $x0 0 ($x0 + 8000) 200 $h) + (RectE89 $x0 4800 ($x0 + 8000) 5000 $h) + (RectE89 $x0 200 ($x0 + 200) 4800 $h) + (RectE89 ($x0 + 7800) 200 ($x0 + 8000) 4800 $h) }
$kbE89 = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\e89.dwg`"", 'OSMODE', '0', '-LAYER', 'M', 'TUONG', '') + (TuongE89 0 $null) +
  @('-LAYER', 'M', '0', '') + (RectE89 4000 200 4200 2000 'ANSI31') + (RectE89 4000 2900 4200 4800 'ANSI31') + (TuongE89 20000 'ANSI31') +
  @('-LAYER', 'M', 'TUONG', '', '_.CIRCLE', '20000,-1800', '350', '_.LINE', '20350,-1800', '20572,-1800', '', '_.LINE', '19650,-1800', '19428,-1800', '', '_.LINE', '20000,-1450', '20000,-1228', '',
  '_.LINE', '20000,-2150', '20000,-2372', '', '_.ZOOM', 'W', '19000,-3000', '29000,1000', '-BLOCK', 'BT', '20000,-1800', 'C', '19400,-2400', '20600,-1200', '',
  '-INSERT', 'BT', '20000,-1800', '1', '', '0', '-INSERT', 'BT', '24000,-1800', '1', '', '0', '-INSERT', 'BT', '28000,-1800', '1', '', '0', '-LAYER', 'M', '0', '') +
  (TuongE89 40000 'ANSI31') + (RectE89 44000 200 44200 600 'ANSI31') + (RectE89 44000 4400 44200 4800 'ANSI31') + @('-LAYER', 'M', 'A-WINDOW', '') +
  @(44000, 44060, 44140, 44200 | ForEach-Object { @('_.LINE', "$_,600", "$_,4400", '') }) + @('-LAYER', 'M', '0', '') + (TuongE89 60000 'ANSI31') +
  @('-LAYER', 'M', 'LAN_CAN', '', '_.PLINE', '68000,1000', '69500,1000', '69500,4000', '68000,4000', '', '_.PLINE', '68000,1050', '69450,1050', '69450,3950', '68000,3950', '',
  '-LAYER', 'M', '0', '') + (RectE89 80000 0 88000 5000 $null) + (RectE89 80200 200 87800 4800 $null) +
  @('_.TEXT', 'J', 'MC', '84000,2500', '600', '0', 'PHONG HOC 01', '_.ZOOM', 'W', '79000,-1000', '89000,6000', '-HATCH', 'P', 'ANSI37', '100', '0', 'S', 'C', '79900,-100', '88100,5100', '', '',
  '-LAYER', 'S', '0', '', '_.ZOOM', '_E', 'PCCC_SPEC', "$T\e89r.json", '_.QUIT', '_Y')
# 23/12: E89A co "cach":"cu": kiem vach layer 0 co hatch o luot chi-tuong (tuong_hatch) cua cach cu.
$hopE89 = @('[-1000,-3000,9000,6000]', '[19000,-3000,29000,6000]', '[39000,-1000,49000,6000]', '[59000,-1000,71000,6000]', '[79000,-1000,89000,6000]')
'{"ops":[' + (($hopE89 | ForEach-Object { "{`"op`":`"rai_phong`",$(if ($_ -eq $hopE89[0]) { '"cach":"cu",' })`"ma`":`"BC_KHOI`",`"hop`":$_,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$_}" }) -join ',') + ']}' | Set-Content -Encoding ascii "$T\e89r.json"
$kbE89 -join "`r`n" | Set-Content -Encoding ascii "$T\kbe89.scr"
$pE89 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbe89.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbe89.out.txt"
if (-not $pE89.WaitForExit(180000)) { Stop-Process -Id $pE89.Id -Force; throw "accoreconsole qua 3 phut (E89): $T\kbe89.out.txt" }
$kE89 = DocKq 'e89r'
function Vung89($i) { if ($kE89 -and @($kE89.doc).Count -gt $i) { @($kE89.doc[$i].ds | ForEach-Object { [double]$_.m2 } | Sort-Object) -join ',' } else { '' } }
function Hinh89($i) { if ($kE89 -and @($kE89.rai).Count -gt $i) { [regex]::Match(($kE89.rai[$i].dong -join ' '), 'net_hinh [^(]*').Value } else { '' } }
foreach ($c in @(@(0, '16.56,17.48', 'tuong_hatch=2', 'E89A tuong khong ten layer: vach layer 0 co hatch van la tuong o luot chi-tuong (HEAD 34,96)'),
    @(1, '34.96', 'chu_thich=3 ', 'E89B bong truc layer TUONG nhan theo hinh, khong vung ma ngoai nha (HEAD 14,4 + 34,96)'),
    @(2, '16.56,17.48', 'kinh=4 ', 'E89C kinh 4 net tren layer A-WINDOW la ranh phong (HEAD 34,96)'),
    @(3, '34.96', 'lan_can=6 ', 'E89D lan can chu U 2 net cach 50 khong hatch: 3 cap'),
    @(4, '34.96', 'textbox=1 ', 'E89E vong textbox cua hatch bo, khong lam tuong'))) {
  $v89 = Vung89 $c[0]; $h89 = Hinh89 $c[0]
  Kiem ($v89 -eq $c[1] -and $h89.Contains($c[2])) "Luat 05/12 S1 net theo hinh: $($c[3]) (vung=$v89 $h89)"
}

# Thoi gian dung phong tren ban ve that cua nguoi dung (gitignore, chi chay khi co): truoc sua 78 s (23 trieu diem cat), chay rieng 9,7-9,9 s (21/11), ca bo test may ban 11-13 s: moc 15 s.
$bvThat = Get-ChildItem "$GOC_DL\07_CAD\04_KIEM_THU\file_cad_test" -Filter 'test b*o ch*y.dwg' -ErrorAction SilentlyContinue | Select-Object -First 1
if ($bvThat) {
  Copy-Item $bvThat.FullName "$T\that.dwg"
  (@('NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '(setq ss (ssget "X" (list (cons 0 "INSERT") (cons 2 "Factory 1A4- 1st"))))',
    'PCCC_RAI', 'BC_KHOI', '', '', '!ss', '', '', '', '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kb5.scr"
  $p5 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\that.dwg`" /s `"$T\kb5.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb5.out.txt"
  if (-not $p5.WaitForExit(300000)) { Stop-Process -Id $p5.Id -Force; throw "accoreconsole qua 5 phut (ban ve that): $T\kb5.out.txt" }
  $out5 = DocRa 'kb5'
  $mT = [regex]::Match($out5, 'thoi_gian dung_phong=(\d+)ms')
  Kiem ($mT.Success -and [int]$mT.Groups[1].Value -lt 15000 -and $out5 -match 'thoi_gian rai=\d+ms vung=[1-9]') `
    "Ban ve that test bao chay.dwg: dung phong $($mT.Groups[1].Value) ms (< 15 s; truoc sua 78 s), rai duoc"
} else { 'BO    ban ve that 07_CAD\04_KIEM_THU\file_cad_test\test bao chay.dwg khong co: bo ca thoi gian' }

# Ban chep ban ve mau (12_KET_QUA/, khong commit; chi chay khi may co): moc so vung / so dau bao de bat hoi quy.
# Quyet Thang 23/11: luat khe xuyen (1bd93ea) tinh vach dau tuong 0,2 m la chu T, o cua 5,6 m tuong xuong 2 khong khep -> 25 vung / 57 DB con 12 / 20.
$qt = "$GOC_DL\12_KET_QUA\QUYET_THANG\cad\thu_maikeo\qt_maikeo.dwg"
if (Test-Path $qt) {
  Copy-Item $qt "$T\qt.dwg"
  (@('NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '(if (setq ss (ssget "_X" (list (cons 8 "PCCC_*")))) (command "_.ERASE" ss "") (princ))',
    'PCCC_RAI', 'BC_KHOI', 'LoaiTran', 'MaiKeo', '9', 'Khong', 'C', '1305000,-1655000', '1397000,-1575000', '', '', '', '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbqt.scr"
  $pq = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\qt.dwg`" /s `"$T\kbqt.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbqt.out.txt"
  if (-not $pq.WaitForExit(300000)) { Stop-Process -Id $pq.Id -Force; throw "accoreconsole qua 5 phut (Quyet Thang): $T\kbqt.out.txt" }
  $oq = DocRa 'kbqt'
  Kiem ($oq -match 'thoi_gian rai=\d+ms vung=25\b' -and $oq -match '\b57 \S+ b\S+o kh\S+i trong') `
    "Ban chep Quyet Thang (MaiKeo 9 m): 25 vung / 57 dau bao nhu dap an ($([regex]::Match($oq, 'vung=\d+').Value) $([regex]::Match($oq, '\d+ \S+ b\S+o kh').Value))"
} else { 'BO    ban chep Quyet Thang 12_KET_QUA\QUYET_THANG\cad\thu_maikeo\qt_maikeo.dwg khong co' }
# Karaoke 123 tang 2 (hoc_bao_chay.dwg, ban chep y -50 m): nguoi dung ve tay 15 vung (sanh WC gop vao phong, o giao gop hanh lang; 23/11).
# Tu 23/11 toi: + 1 vung sanh thong tang (dau X tren layer truc, nguoi dung: vung rai rieng) = 16.
$hb = "$GOC_DL\12_KET_QUA\HOC_BAO_CHAY\cad\hoc_bao_chay.dwg"
if (Test-Path $hb) {
  Copy-Item $hb "$T\hb.dwg"
  (@('NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.ZOOM', 'W', '334000,-62500', '379000,-41500',
    "(if (setq ss (ssget `"_W`" '(334000 -62500) '(379000 -41500) '((8 . `"PCCC_*`")))) (command `"_.ERASE`" ss `"`") (princ))",
    'PCCC_RAI', 'BC_KHOI', '', 'Khong', 'C', '334000,-62500', '379000,-41500', '', '', '', '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbhb.scr"
  $ph = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\hb.dwg`" /s `"$T\kbhb.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbhb.out.txt"
  if (-not $ph.WaitForExit(300000)) { Stop-Process -Id $ph.Id -Force; throw "accoreconsole qua 5 phut (Karaoke 123): $T\kbhb.out.txt" }
  $oh = DocRa 'kbhb'
  # Sua vong 1 (soat 01/12 S1; nguoi dung 30/11 20:50 (1/) + GIAN PHONG 01/12): hanh lang tren 60,66 + noi doc 9,72 + hanh lang duoi 35,64 (cham sanh thong
  #   tang qua lan can 60 mm, 27/11) khong tuong / cua o cho noi -> MOT vung chu U 106,02 (MiengPhong.cs gopHl): 16 -> 14 vung. O 14,58 ke lo thong tang
  #   giu rieng (luat 27/11 muc 6, C1 cho nguoi dung chot).
  # 24/12 (nguoi dung "dang ra bao het vung chu. Tai vi tren no la 1 cai tran roi"): sanh thong tang 61,78 khac theo mep thang -> tron khoang 73,71 (6,3 x 11,7 m); tu chon nay lay khoi cung: hanh lang + o 14,58 noi nhau mot vung 119,73, 14 -> 13 vung.
  Kiem ($oh -match 'thoi_gian rai=\d+ms vung=13\b' -and $oh -match 'gop_sanh=\d+ gop_o_nho=\d+' -and $oh -match 'thong_tang=1 m2=64\.3' -and $oh -match 'khoang_thong_tang=1 m2=73\.7\(6\.3x11\.7\)' -and $oh -match 'm2=119\.73 ' -and $oh -match 'm2=73\.71 ') `
    "Ban chep Karaoke 123 tang 2: 12 vung (hanh lang noi nhau MOT vung 119,73) + sanh thong tang tron khoang 73,71 (loi 24/12; 23/11: 61,78 khac theo mep thang) ($([regex]::Match($oh, 'vung=\d+').Value) $([regex]::Match($oh, 'gop_sanh=\d+ gop_o_nho=\d+').Value))"
  # Nguoi dung 25/11: quet tang 1 (y -100 m) + tang 2 mot lan. Tep nay da co san tang 2 canh tang 1 (dy -49390,8 so voi ban y -50 m), chi them ten mat bang.
  #   24/12: bo buoc COPY tang 2 xuong do (net trung doi sinh vung gia 26,32 m2 ngoai nha, so vung 26 dung nho trung so); quet that 25 vung.
  # Truoc sua: khung truc chi nhan o tang 1 -> 16 phong tang 2 bi bo_ngoai_truc; sanh tang 1 duoi o X tang 2 gop chung hanh lang 122,22 m2.
  # Nay: tang 1 122,22 -> 61,77 (nhu vung o X tang 2) + 49,88 hanh lang bam tuong thang (nhu nguoi dung sua tay 25/11), bo ve thang 10,6 m2 (thang net roi
  # khong nhan, duoi lo thang tang 2); 31 vung. Hanh lang chu L rai 2 manh: 3 dau bao.
  Copy-Item $hb "$T\hb12.dwg"
  (@('NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.ZOOM', 'W', '330000,-120000', '380000,-40000',
    '_.ZOOM', 'W', '274000,-118000', '378500,-87000', '_.TEXT', '290000,-116500', '500', '0', 'MAT BANG BAO CHAY DUOI TRAN TANG 1',
    '_.TEXT', '346000,-115500', '500', '0', 'MAT BANG BAO CHAY DUOI TRAN TANG 2',
    "(setq ss (ssget `"_W`" '(274000 -118000) '(378500 -87000) '((8 . `"PCCC_*`"))))(if ss (command `"_.ERASE`" ss `"`"))",
    'PCCC_RAI', 'BC_KHOI', '', 'Khong', 'C', '274000,-118000', '378500,-87000', '', '', '', '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbhb12.scr"
  $p12 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\hb12.dwg`" /s `"$T\kbhb12.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbhb12.out.txt"
  if (-not $p12.WaitForExit(300000)) { Stop-Process -Id $p12.Id -Force; throw "accoreconsole qua 5 phut (Karaoke 123 tang 1 + 2): $T\kbhb12.out.txt" }
  $o12 = DocRa 'kbhb12'
    # Nguoi dung chot 30/11 (dau bao chi o tang cao nhat co X; THAY 25/11): phan sanh tang 1 duoi o X tang 2 (61,77 m2) khong con la vung: 31 -> 30 vung.
    # 30/11 toi (B, LamGon giu cung): sanh tang 1 chua ca mui bac dau tron (R ~0,3 m) cua thang xoan: 122,22 -> 122,08, bo_duoi_lo 61,77 -> 61,63
    #   (phong_vung.md 'Phong khong vuong vuc' (1) + AI ve vung muc 3 'chua thang va thang xoan'); hanh lang 49,88 va 30 vung khong doi.
  # 23/12: hanh lang vong chu O 116,83 m2 rai 8 dau (truoc 7): hang dau dat giua be rong tung doan (moc T3), dieu phoi nhan; vung khong doi.
  Kiem ($o12 -match 'mat_bang_tang=1,2 ' -and $o12 -notmatch 'bo_ngoai_truc' -and $o12 -match 'chieu_thong_tang=1 tang 1 duoi 2 m2=189\.0\d->116\.8\d bo_duoi_lo=72\.0\d ' -and $o12 -match 'khoang_thong_tang=1 m2=73\.7\(6\.3x11\.7\)' -and $o12 -match 'thoi_gian rai=\d+ms vung=25\b' -and $o12 -match 'cach_tang=' -and $o12 -match 'm2=119\.73 ' -and $o12 -match 'PCCC_RAI BC_KHOI n=8 manh=4 ') `
    "Ban chep Karaoke 123 tang 1 + 2 quet mot lan: tang 2 giu (khong bo ngoai truc), sanh thong tang tang 2 tron khoang 73,71, phan tang 1 duoi khoang bo ca (72,06; truoc 24/12: 61,63 + ve thang 10,6), hanh lang vong chu O tang 1 MOT vung 116,83 (57,24 + 9,72 + 49,88; truoc 3 vung) rai 4 manh ($([regex]::Match($o12, 'chieu_thong_tang=\S+ \S+ \S+ \S+ \S+ \S+ \S+ \S+').Value) $([regex]::Match($o12, 'rai=\d+ms vung=\d+').Value))"
  # Nguoi dung 30/11 (khung 5, 6, 7 hoc_bao_chay, "Enter moi phong" rai_phong chi_vung): WC nhan theo HINH thiet bi (lavabo, tieu nam, bon cau);
  # phong trong khong thiet bi, khong chu WC van khoanh; dai hep khong phai phong khong thanh vung.
  # Khung 5 (Karaoke ABC): 7 o 2,59-2,75 m2 trong (chi tuong + cua, khong thiet bi, khong chu) van vung: 33 vung (truoc 30/11: 26, bo_wc_trong_phong).
  # Khung 6 (truong hoc): 84 -> 74: 5 dai 0,7-0,8 m trong be day tuong ngoai co block cua so (4, 4, 4, 2,59, 2,26 m2) khong la o qua cua (RongHepNhat < 0,9 m);
  #   5 phong khoi WC hoc sinh / giao vien khong chu (12,92 x 2, 13,67 x 2, 80,24) chua bon cau, lavabo, tieu: bo_wc_hinh=6 (them 16,8 truoc la bo_mat_con_wc).
  # Khung 7 (nha o XH 2 tang; hop khung trong ban goc rong): chep 2 block mat bang (16A3A tang 2, 16AF3 tang 1) xuong 250 m, no 1 cap, quet 2 tang: 79 vung,
  #   WC Ban quan ly (bon cau block + lavabo net roi luc giac lo thoat) khong vung.
  Copy-Item $hb "$T\hb567.dwg"
  # 23/12: moi khung mot goi spec (han 75 s / goi; tu chon dung ca hai cach nen khung 6 mat ~62 s moi lan), ghep ket qua lai nhu mot goi cu.
  $goi567 = @(
    '{"op":"xoa","l":"PCCC_*"},{"op":"rai_phong","ma":"BC_KHOI","hop":[386638,-68000,449075,-18000],"chi_vung":true}',
    '{"op":"xoa","l":"PCCC_*"},{"op":"rai_phong","ma":"BC_KHOI","hop":[461967,-218000,747884,-90000],"chi_vung":true}',
    '{"op":"xoa","l":"PCCC_*"},{"op":"rai_phong","ma":"BC_KHOI","hop":[764067,-260000,889565,-100000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[811000,-144000,818000,-138000],"cat":true}',
    '{"op":"xoa","l":"PCCC_*"},{"op":"rai_phong","ma":"SPR_DAU_DOWN","s":3.6,"hop":[461967,-218000,747884,-90000],"chi_vung":true}')
  for ($i = 0; $i -lt 4; $i++) { "{`"ops`":[$($goi567[$i])]}" | Set-Content -Encoding ascii "$T\hb567_$i.json" }
  (@('NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.ZOOM', 'W', '760000,-270000', '900000,-15000',
    # EXPLODE goi tu LISP: may ADMIN (30/11) chi chon 1 doi tuong roi ket thuc, "" thua lap lai lenh ZOOM truoc -> lech dau nhac, treo 6,5 phut.
    #   Nay: khong gui "" co dinh, chi Enter khi lenh con chay (bit 1 cua CMDACTIVE; bit 4 = dang chay script luon bat).
    '(setq c1 (handent "16A3A"))(command "_.COPY" c1 "" "_D" "0,-250000")(command "_.EXPLODE" (entlast))(while (= 1 (logand 1 (getvar "CMDACTIVE"))) (command ""))',
    '(setq c2 (handent "16AF3"))(command "_.COPY" c2 "" "_D" "0,-250000")(command "_.EXPLODE" (entlast))(while (= 1 (logand 1 (getvar "CMDACTIVE"))) (command ""))',
    'PCCC_SPEC', "$T\hb567_0.json", 'PCCC_SPEC', "$T\hb567_1.json", 'PCCC_SPEC', "$T\hb567_2.json", 'PCCC_SPEC', "$T\hb567_3.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbhb567.scr"
  $p567 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\hb567.dwg`" /s `"$T\kbhb567.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbhb567.out.txt"
  if (-not $p567.WaitForExit(400000)) { Stop-Process -Id $p567.Id -Force; throw "accoreconsole qua 6,5 phut (hoc_bao_chay khung 5, 6, 7): $T\kbhb567.out.txt" }
  $kq4 = @(0..3 | ForEach-Object { DocKq "hb567_$_" })
  $k567 = [pscustomobject]@{ rai = @($kq4 | ForEach-Object { $_.rai }); doc = @($kq4 | ForEach-Object { $_.doc } | Where-Object { $_ }) }
  $r5 = if ($k567 -and @($k567.rai).Count -ge 3) { $k567.rai[0] } else { $null }; $r6 = if ($r5) { $k567.rai[1] } else { $null }; $r7 = if ($r5) { $k567.rai[2] } else { $null }
  function TongM2($r) { [math]::Round((@($r.m2) | ForEach-Object { [double]$_ } | Measure-Object -Sum).Sum, 2) }
  $m5 = if ($r5) { @($r5.m2 | ForEach-Object { [double]$_ }) } else { @() }
  # 01/12 (D, nguoi dung 30/11 cau 1/ "hanh lang 1 vung, chi chia o vach / tuong / cua"): hanh lang chinh 31,3 x 1,7 m + 2 nhanh cut 1,5 / 1,6 x 8,1 m
  #   (khong cua o mieng nhanh) gop: 53,21 + 12,15 + 12,96 -> 78,32; 33 -> 31 vung, tong 723,75 khong doi (anh lap_trinh_D/k5/anh/k5_dll_head_1_zoom.png -> k5_dll3_1_zoom.png).
  Kiem ($r5 -and $m5.Count -eq 31 -and @($m5 | Where-Object { $_ -eq 2.59 }).Count -eq 6 -and $m5 -contains 2.75 -and $m5 -contains 6.85 -and $m5 -contains 78.32 -and (TongM2 $r5) -eq 723.75 -and ($r5.dong -join ' ') -notmatch 'bo_wc_' -and ($r5.dong -join ' ') -match 'hanh_lang=2 ') `
    "hoc_bao_chay khung 5: o trong khong thiet bi van vung, hanh lang chu luoc 1 vung 78,32, 31 vung tong 723,75 m2 (vung=$($m5.Count) tong=$(if ($r5) { TongM2 $r5 }))"
  # 30/11 toi (B): khung 6 sanh thang + kho truc giua: hoc 0,6 x 3,8 m giua hang cot va tuong kinh ngoai gop vao (32,28 -> 34,56; 8357,94 -> 8360,22);
  #   hoc chi gop vao phong, khong vao hanh lang (4 hanh lang ben 116 / 113 / 49 / 18 m2 van bo). Khung 7: 3 can ho 25,83 -> 23,36 chua WC 2,47 m2
  #   (LamGon giu bac sau >= 0,6 t, truoc vung keo thang qua WC; phong_vung.md luat 26/11 (4) vung phong chu chay theo tuong ngoai WC): 1447,87 -> 1440,46.
  # 30/11 toi (C): chu VNI doc duoc (BoVni): 2 phong khoi WC 13,6 / 79,4 nay bo theo chu VE SINH (bo_khu_khong_bao) truoc khi xet hinh: bo_wc_hinh 6 -> 4,
  #   vung va m2 khong doi.
  $m6 = if ($r6) { @($r6.m2 | ForEach-Object { [double]$_ }) } else { @() }; $d6 = if ($r6) { $r6.dong -join ' ' } else { '' }
  # 01/12 (E1, nguoi dung chot 30/11 22:05; cua_thang_khu.md muc TAM CAP / SAN TRONG / thang ho, phong_vung.md (3) (5)): 74 vung 8360,22 -> 68 vung 4560,39.
  #   Tam cap: dai 0,6 x 3,8 m (cham + mui ten) khong gop vao sanh thang (bo_tam_cap=1 m2=2.24). San trong tang 2 (3352,52 m2, tach theo lan can: san 2890
  #   + dai dau X 3 m giua bon hoa va lan can) bo; hanh lang quanh san 204,11 / 110,4 / 83,33 + manh hanh lang phia nam thanh hanh lang ben. Thang ho cua
  #   hanh lang ben: 2 buong thang 34,56 / 35 -> chi KHO / P. THIET BI 8,36 m2 moi phong; 2 thang 32,17 day lop hoc phia bac (mo thang ra hanh lang ben) bo.
  #   Con lai goc tay nam san 77,14 m2 (truoc P. ngoai ngu, co cua) la vung. Anh 12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_E1/anh/.
  # Sua vong 1 (soat 01/12 S5, NhanVung.cs cuaCuaKhe): khe song song tuong trong long hop cung canh cua (hop phu < 80 % khe, co o cua that tren mat
  #   tuong) khong khep nhu o cua: 6 lop hoc tu mep khe ao toi mat tuong co cua (+0,3 m): 25,84/26,52/28,6/32,87/32,95/33,63 -> 26,98/27,69/29,92/34,01/
  #   34,09/34,77; 68 vung, 4560,39 -> 4567,44 m2.
  # Sua vong 1 phan 4/4 (soat 01/12 S8 S9 S10; cua_thang_khu.md 23/11 "phan no rong cua chinh hanh lang do cung bo" + GIAN PHONG; SanTamCap.cs NoHanhLangBen):
  #   mat hep (rong TB 2A/P <= 3,2 m) khong chu thong hanh lang ben qua canh ao o >= 2 phia, hoac la dai: o goc 4,1 / 4,9 / 4,9 (truoc 4,84), o giua hai
  #   cot truoc tam cap 33,62, dai hanh lang dong 73,6 bo theo: 68 vung 4567,44 -> 63 vung 4446,32. P3 02/12 (VUNG_TRUONGHOC_NHAPHO (a) o cua so hai mat
  #   = tuong theo GIAN PHONG, (b) khe 10-30 mm giua khoi tuong / cot): 64 vung 4452,88 (phong hoc 68,96 / 69,95 -> 69,97 / 70,86 ke thang qua cot;
  #   84,05 -> 71,8 + 11,88 duoi dai tay S11 ngoai cua so; dai S11 39,25 -> 38,46); dai 54,57 tu bo_hanh_lang_ben sang bo_no_hanh_lang_ben, van khong vung; sprinkler 5994,01 -> 6069,33 (them dai hanh lang ben tay 73,6 lien
  #   mot dai, dai nam san 72,76 thanh vung, dai 13,2 dong ngoai kinh mat vung: P4 soat anh). GIU: sanh T1 51,35 (rong TB 3,57, mo 7,4 m hai dau) va
  #   goc tay nam san 77,14 (rong TB 3,77, tuong 3 phia co cua lop): luat 26/11 (1) + C5 cho nguoi dung chot.
  # 23/12: WC 13,2 m2 @503497,-101368 (6 lavabo) nay bo theo hinh thiet bi: bo_wc_hinh 4 -> 5; 64 vung, tong 4452,88 khong doi.
  # 24/12: phong "P. Dung cu ve sinh" 14,94 m2 (chu ghi 15m2) la kho, khong phai WC: 64 -> 65 vung, 4452,88 -> 4467,82 (ban duyet truong Nguyen Hue tang 2 co dau bao trong phong loai nay).
  # 24/12: khoi cung chay khoang 30 s (HAN_KHOI_S). Kip: them SANH CHUNG co chu 386,9 tu khoi cung (ghep_cum) = 66 vung 4854,71; khong kip ("chua so duoc hai cach"): 65 vung 4467,82.
  # 26/12: doc so m2 ghi kem ten phong khong co "S =" (68.25m2, 139m2): P. Sinh hoat doan 53,72 -> 68,93, P. Hoi dong 108,12 -> 138,55 theo khoi cung (ghep_cum=3); kip: 66 vung 4900,35.
  # 27/12: P. Hoi dong 138,55 -> 138,23 (nhan 139): bo dai o mo 3,2 x 0,1 m nam trong vach ma luat noi dai o mo cu lay nham (NhapDaiMo); kip: 4900,03.
  # 28/12: o goc 4,1 gop voi khuc hanh lang ben 9,29 (mot goc, ho qua 1,5 m) roi bo chung trong bo_hanh_lang_ben (13,4): bo_no_hanh_lang_ben 6 -> 5; 66 vung 4900,03 khong doi.
  $kip6 = $d6 -match 'cach_vung=cu \(t\S+ ch\S+n, s\S+ v\S+ng'; $dung6 = if ($kip6) { $m6.Count -eq 66 -and (TongM2 $r6) -eq 4900.03 -and $d6 -match 'ghep_cum=3: 0 => 386\.9' -and $m6 -contains 68.93 -and $m6 -contains 138.23 } else { $d6 -match 'cach_vung=cu \(t\S+ ch\S+n: kh\S+i c\S+ng ch\S+y qu' -and $m6.Count -eq 65 -and (TongM2 $r6) -eq 4467.82 }
  Kiem ($r6 -and $dung6 -and $m6 -contains 14.94 -and $m6 -contains 26.98 -and $m6 -notcontains 25.84 -and $d6 -match 'bo_wc_hinh=5 ' -and $d6 -notmatch 'o_nho_qua_cua' -and $m6 -notcontains 4 -and $m6 -notcontains 2.26 -and $m6 -notcontains 80.24 -and $m6 -notcontains 4.1 `
      -and $d6 -match 'bo_no_hanh_lang_ben=5 m2=32\.8,4\.84,73\.6,54\.57,4\.9 ' -and $m6 -notcontains 33.62 -and $m6 -notcontains 73.6 -and $m6 -contains 51.35 -and $m6 -contains 77.14 `
      -and $d6 -match 'bo_tam_cap=1 m2=2\.24 ' -and $d6 -match 'bo_san_trong=1 ' -and $d6 -match 'giu_phong_gam_thang=2 m2=8\.36,8\.36 ' -and @($m6 | Where-Object { $_ -eq 8.36 }).Count -eq 2 -and $m6 -notcontains 3352.52) `
    "hoc_bao_chay khung 6: dai cua so 0,7-0,8 m khong vung, khoi WC nhan theo thiet bi bo, tam cap / san trong / thang ho cua hanh lang ben khong vung, KHO + P. THIET BI gam thang vung rieng, o goc / phan no / dai noi hanh lang ben bo (sanh 51,35 + goc 77,14 giu), 65 vung tong 4467,82 m2 hoac 66 vung 4900,03 khi khoi cung chay kip (kip=$kip6) (24/12 them phong dung cu ve sinh 14,94; P3 02/12: 64 / 4452,88) ($([regex]::Match($d6, 'bo_no_hanh_lang_ben=\S+ m2=\S+').Value) $([regex]::Match($d6, 'bo_wc_hinh=\S+ m2=\S+ tb=\S+').Value) $([regex]::Match($d6, 'bo_san_trong=\S+ m2=\S+').Value) vung=$($m6.Count) tong=$(if ($r6) { TongM2 $r6 }))"
  # 30/11 toi (C): tang 1 (16AF3) vach WC / phong ngu 2 net tren layer "TDM NET THAY" -> ca can ho mot mat chua chu WC + "CAN TM-xx", truoc bo ca can
  #   (bo_khu_khong_bao=20). Nay mat > 15 m2 con ten can / phong khong bo ca mat: 16 can dung lai bang vach 2 net (WC bo, phong ngu / khach co vung),
  #   4 can vach khong khep giu ca mat (giu_mat_nuot_wc=4); 79 -> 117 vung, 1440,46 -> 2060,81 m2 (phong_vung.md (6) muc "(b) KHONG BO CA MAT NUOT WC").
  $m7 = if ($r7) { @($r7.m2 | ForEach-Object { [double]$_ }) } else { @() }; $v7 = if ($k567 -and $k567.doc) { @($k567.doc[0].ds) } else { @() }; $d7 = if ($r7) { $r7.dong -join ' ' } else { '' }
  # 01/12 (E2, nguoi dung chot 30/11 22:05 cau B + 01/12 cau C, NGUYEN TAC GIAN PHONG; phong_vung.md muc GIAN PHONG + (6) WC VE HO): 117 -> 124 vung,
  #   2060,81 -> 2121,98 m2. 4 can giu ca mat (24,78 / 24,88 / 26,46 / 34,97) nay tach WC: tuong lay rong 1 m quanh mat (dau vach WC tua dung mep hop 0,3 m
  #   bi roi), giu_mat_nuot_wc=4 -> 0; nua can TM-04 31,1 m2 khong chu ten (truoc bo ca nhu WC) tach: 11,18 + 12,15 + 3,0; 2 mat WC 15,6 / 15,7 tach ra phong
  #   ngu 12,15; phong trai TM-03 12,04 (truoc mat vung). Tien phong 2,52 TM-03 / TM-21 (mot phia de trong) gop: 21,08 -> 23,74 (x2); phong 2 TM-21
  #   10,08 -> 12,04 (dai 0,7 x 2,8 sau khe khep ao); lam gon khong lan vung ke: 3 cho chong nhau tang 2 het (23,67 -> 22,2, 13,92 -> 13,35).
  #   Anh 12_KET_QUA/NHAN_VUNG_30_11/lap_trinh_E2/anh/.
  # Sua vong 1 (soat 01/12 S2, S5; nguoi dung 30/11 20:50 (1/) + GIAN PHONG): T1 hanh lang chu thap 131,22 + 11,7 + 8,96 + 9,3 -> MOT vung 161,18; T2
  #   187,35 + 9,3 -> 196,65; can T2 17,41 -> 18,89 va 6 phong tu mep khe ao trong hop cung canh cua toi mat tuong (21,78 -> 22,29, 23,36 x2 -> 24,24,
  #   23,36 -> 23,6, 23,47 -> 23,94, 23,76 -> 24,24, 26,88 -> 27,93): 124 vung 2121,98 -> 120 vung 2127,97 m2.
  # Sua vong 1 khung 7 (review 01/12 muc 8, soat S3 S4 S6; cua_thang_khu.md, phong_vung.md 'SUA VONG 1 01/12'): 2 gieng thang may (X trong cabin, layer truc)
  #   6,81 x 2 khong vung; 3 buong thang 2 ve (chieu nghi 11,16 x 2 + 10,35) bo ca buong; can TM-10 27,93 (WC vach hai net khong chu) tach: 24,24, WC sau
  #   khoet hop gen con manh hep, khong vung: 120 vung 2127,97 -> 115 vung 2077,99 m2. Anh 12_KET_QUA/NHAN_VUNG_30_11/sua_khung7/anh/.
  Kiem ($r7 -and $m7.Count -eq 115 -and (TongM2 $r7) -eq 2077.99 -and $m7 -contains 161.18 -and $m7 -contains 196.65 -and $m7 -contains 18.89 -and $m7 -notcontains 17.41 -and $d7 -notmatch 'giu_mat_nuot_wc' -and $d7 -match 'tach_vach_hai_net=21 khong_ten=1 gop_gian_phong=6 ' -and $d7 -match 'bo_buong_thang=3 ' -and $m7 -notcontains 6.81 -and $m7 -notcontains 11.16 -and $m7 -notcontains 10.35 -and $m7 -notcontains 27.93 -and $m7 -notcontains 2.52 `
      -and @($m7 | Where-Object { $_ -eq 23.74 }).Count -eq 2 -and $d7 -match 'lam_gon_giu_goc=4 ' -and $v7.Count -ge 1 -and @($v7 | Where-Object { TrongDg $_.p 814500 -141000 }).Count -eq 0) `
    "hoc_bao_chay khung 7 (chep no 2 tang, quet 2 tang): 115 vung tong 2077,99 m2 (gieng thang may, buong thang 2 ve khong vung; WC can TM-10 tach) (hanh lang chu thap T1 161,18 + T2 196,65 mot vung; WC ve ho tach khoi can, tien phong mot phia trong gop), WC Ban quan ly khong vung ($([regex]::Match($d7, 'tach_vach_hai_net=\S+ \S+ \S+').Value) vung=$($m7.Count) tong=$(if ($r7) { TongM2 $r7 }))"
  # Sua vong 1 (review 01/12 muc 4, 5; phien chinh quyet 01/12 02:45 (a)): khung 6 rai SPRINKLER: san trong (2992,1) + tam cap 2,24 + khoi WC (chu, hinh
  #   thiet bi, mat con) khong vung; hanh lang ben + thang ho van vung (quyet (b), cho nguoi dung chot). HEAD 119 vung 9446,33 -> 109 vung 5986,96.
  $r6s = if ($k567 -and @($k567.rai).Count -ge 4) { $k567.rai[3] } else { $null }; $d6s = if ($r6s) { $r6s.dong -join ' ' } else { '' }
  Kiem ($r6s -and @($r6s.m2).Count -eq 109 -and (TongM2 $r6s) -eq 6069.33 -and $d6s -match 'bo_san_trong=1 ' -and $d6s -match 'bo_tam_cap=1 m2=2\.24 ' -and $d6s -match 'bo_wc_hinh=5 ' -and $d6s -notmatch 'bo_hanh_lang_ben') `
    "hoc_bao_chay khung 6 SPRINKLER: san trong, tam cap, khoi WC khong vung; hanh lang ben van vung: 109 vung tong 6069,33 m2 (P3 02/12: truoc 5994,01; sua vong 1 S5: 6 lop hoc toi mat tuong, truoc 5986,96) (vung=$(if ($r6s) { @($r6s.m2).Count }) tong=$(if ($r6s) { TongM2 $r6s }))"
} else { 'BO    ban chep Karaoke 123 12_KET_QUA\HOC_BAO_CHAY\cad\hoc_bao_chay.dwg khong co' }

# Nguoi dung 28/11 (TESTVUNGBCHAY: tang 1 + tang lung cung mot nha, truc 1-8 / A-C, lung = tang 1 doi x +36,1 m): ban chep chay "Enter moi phong"
# (rai_phong chi_vung) quet rieng lung, roi quet ca 2 tang. Moc: WC sau khu rua khong vao P.M03; P.101 khong chua o thong tang truc 6-7; phong trong
# truc 3-4 / A-B mot vung; ram doc truc 7-8 / A-B khong vung; hanh lang va sanh thang bo truc 4-5 hai vung; quet 2 tang: o X lung co vung, tang 1 duoi
# o X khong vung. Chi chay khi may co file.
$tvb = "$GOC_DL\07_CAD\04_KIEM_THU\file_cad_test\TESTVUNGBCHAY.dwg"
if (Test-Path $tvb) {
  Copy-Item $tvb "$T\tvb.dwg"
  ('{"ops":[{"op":"xoa","l":"PCCC_*","hop":[10000,48000,84000,68000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[40000,50000,82000,68000],"chi_vung":true},' +
   '{"op":"doc","gi":"vung","hop":[40000,50000,82000,68000]},{"op":"xoa","l":"PCCC_*","hop":[10000,48000,84000,68000]},' +
   '{"op":"rai_phong","ma":"BC_KHOI","hop":[10000,48000,84000,68000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[10000,48000,84000,68000]},' +
   '{"op":"xoa","l":"PCCC_*","hop":[10000,48000,84000,68000]},{"op":"rai_phong","ma":"BC_KHOI","hop":[10000,48000,48000,68000],"chi_vung":true},' +
   '{"op":"doc","gi":"vung","hop":[10000,48000,48000,68000]},{"op":"xoa","l":"PCCC_*","hop":[10000,48000,84000,68000]},' +
   '{"op":"rai_phong","ma":"SPR_DAU_DOWN","s":3.6,"hop":[10000,48000,84000,68000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[10000,48000,84000,68000]}]}') |
    Set-Content -Encoding ascii "$T\tvb.json"
  (@('NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\tvb.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbtv.scr"
  $ptv = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\tvb.dwg`" /s `"$T\kbtv.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbtv.out.txt"
  if (-not $ptv.WaitForExit(300000)) { Stop-Process -Id $ptv.Id -Force; throw "accoreconsole qua 5 phut (TESTVUNGBCHAY): $T\kbtv.out.txt" }
  $ktv = DocKq 'tvb'
  $vl = if ($ktv -and $ktv.doc) { @($ktv.doc[0].ds) } else { @() }
  $v2 = if ($ktv -and @($ktv.doc).Count -ge 2) { @($ktv.doc[1].ds) } else { @() }
  $v1 = if ($ktv -and @($ktv.doc).Count -ge 3) { @($ktv.doc[2].ds) } else { @() }
  $vs = if ($ktv -and @($ktv.doc).Count -ge 4) { @($ktv.doc[3].ds) } else { @() }
  $dongS = if ($ktv -and @($ktv.rai).Count -ge 4) { ($ktv.rai[3].dong -join ' ') } else { '' }
  function VungTai($ds, $x, $y) { @($ds | Where-Object { TrongDg $_.p $x $y }) }
  $dongL = if ($ktv -and $ktv.rai) { ($ktv.rai[0].dong -join ' ') } else { '' }
  $dong2 = if ($ktv -and @($ktv.rai).Count -ge 2) { ($ktv.rai[1].dong -join ' ') } else { '' }
  # 24/12 toi: can ho nay nay do khoi cung nhan (ChonKhoi), dung mau ve tay 02/12: dieu kien duoi cham theo diem co / khong co vung, dong nhat ky va so le m2 nhan ca hai cach.
  $kL = $ktv -and @($ktv.rai).Count -ge 1 -and $ktv.rai[0].cach -eq 'khoi'; $k2 = $ktv -and @($ktv.rai).Count -ge 2 -and $ktv.rai[1].cach -eq 'khoi'
  $pm03 = @(VungTai $vl 56000 61500); $p101 = @(VungTai $vl 71000 61000); $pt34 = @(VungTai $vl 62000 56500); $hl = @(VungTai $vl 58000 59200); $sth = @(VungTai $vl 64300 59100)
  Kiem ($pm03.Count -eq 1 -and $pm03[0].m2 -lt 23 -and @(VungTai $vl 62160 60850).Count -eq 0) "TESTVUNGBCHAY lung: WC sau khu rua tach khoi P.M03 (P.M03 $(($pm03 | ForEach-Object { $_.m2 }) -join ',') m2, truoc 25,07), WC khong vung"
  Kiem ($p101.Count -eq 1 -and $p101[0].m2 -lt 10 -and @(VungTai $vl 74363 60500 | Where-Object { $_.m2 -ge 9.6 -and $_.m2 -le 9.8 }).Count -eq 1) "TESTVUNGBCHAY lung: P.101 khong chua o X thong tang truc 6-7 (P.101 $(($p101 | ForEach-Object { $_.m2 }) -join ',') m2, truoc 16,02); quet 1 tang, o X co thang la vung tron o 9,72 (24/12 L5 (b), mau ve tay; truoc: khong vung)"
  Kiem ($pt34.Count -eq 1 -and @(VungTai $vl 63800 56000).Count -eq 1 -and @(VungTai $vl 63800 56000)[0].h -eq $pt34[0].h) "TESTVUNGBCHAY lung: phong trong truc 3-4 / A-B mot vung ($(($pt34 | ForEach-Object { $_.m2 }) -join ',') m2, truoc 5,95 che o x 63060)"
  Kiem ($vl.Count -gt 0 -and @(VungTai $vl 79500 56700).Count -eq 0 -and ($kL -or $dongL -match 'bo_ram_doc=')) "TESTVUNGBCHAY lung: ram doc truc 7-8 / A-B khong vung (truoc 13,36 m2) ($([regex]::Match($dongL, 'bo_ram_doc=\S+ m2=\S+').Value))"
  Kiem ($hl.Count -eq 1 -and $sth.Count -eq 0 -and $dongL -match 'bo_sanh_thang_bo=1 |bo_mat_hep=1 m2=3\.3 @644\d\d') "TESTVUNGBCHAY lung: hanh lang $(($hl | ForEach-Object { $_.m2 }) -join ',') m2; sanh thang bo sau cua co canh khong vung (L6, nguoi dung chot 02/12; ban duyet khong co dau)"
  # 28/11 (soat lan 3): tang 1 P.104 mot vung ~19 m2 (truoc che o truc 3: 12,04 + 7,1 bi bo nhu WC vi bep); P.giat (ten "P.giat", hep, 2 bac day): 24/12 nguoi dung "phong giat khong lay vung" (truoc: vung 3,33).
  $p104 = @(VungTai $v2 19500 62000); $p104b = @(VungTai $v2 23000 62000)
  Kiem ($p104.Count -eq 1 -and $p104b.Count -eq 1 -and $p104[0].h -eq $p104b[0].h -and $p104[0].m2 -ge 18.5 -and @(VungTai $v2 26200 62200).Count -eq 0 -and $dong2 -match 'bo_phong_giat=1 m2=3\.[35] ') `
    "TESTVUNGBCHAY tang 1: P.104 mot vung $(($p104 | ForEach-Object { $_.m2 }) -join ',') m2 (truoc 12,04 + 7,1 bo), P.giat khong vung ($([regex]::Match($dong2, 'bo_phong_giat=\S+ m2=\S+').Value))"
  # 28/11 (soat ban chep 2 tang): o X lung truc 6-7/A-B ve lech (OXMat) la thong tang: lung co vung, tang 1 duoi do (10,79 m2) khong vung;
  # sanh thang bo tang 1 truc 4-5 bi cat vun: chua dung vung, phai bao sanh_thang_bo_vun.
  # review 28/11 muc 9: kiem m2 (o X lech lung la vung rieng 19,68 = 21,8 tru phan ram, khong gop phong ke)
  # 23/12: lung la tang cao nhat da quet, o X khong thang khong vung (truoc 19,68).
  Kiem (@(VungTai $v2 74000 57000).Count -eq 0 -and $dong2 -match 'bo_o_x_lon=\d+ m2=\S*(17|16\.8)\(3\.5x4\.9\)@744\d\d,57424' -and @(VungTai $v2 38200 57300).Count -eq 0 -and @(VungTai $v2 28400 59200).Count -eq 0 -and ($k2 -or $dong2 -match 'sanh_thang_bo_vun=\d+ m2=[^ ]*@28\d{3},59\d{3}')) `
    "TESTVUNGBCHAY quet tang 1 + lung: o X lech truc 6-7/A-B lung (tang cao nhat, khong thang) khong vung, tang 1 duoi o khong vung (truoc 10,79 m2); sanh thang bo tang 1 truc 4-5 khong vung, cach cu phai bao cat vun ($([regex]::Match($dong2, 'sanh_thang_bo_vun=\S+ m2=\S+').Value))"
  Kiem (@(VungTai $v2 74363 60500).Count -eq 1 -and @(VungTai $v2 74363 60500)[0].m2 -ge 9.6 -and @(VungTai $v2 74363 60500)[0].m2 -le 9.8 -and @(VungTai $v2 60160 55500).Count -eq 0 -and @(VungTai $v2 38251 61400).Count -eq 0 -and @(VungTai $v2 24048 56113).Count -eq 0 -and $dong2 -match 'chieu_thong_tang=') `
    "TESTVUNGBCHAY quet tang 1 + lung: 24/12 L5: o X lung truc 6-7 co thang mot vung tron o 9,72 (truoc khoet thang, 7), truc 3-4 khong thang khong vung (truoc 2,48), tang 1 duoi o X khong vung ($([regex]::Match($dong2, 'o_x_nhieu_tang=[^\x28]*').Value)$([regex]::Match($dong2, 'chieu_thong_tang=[^\x28]*').Value))"
  # Review 28/11 (CHAN 1): tang 1 truc 7-8 o X net khuat 14,31 m2 @43108,57314 duoi ram lung; dai 1,5 x 4,4 m truoc cua 2 canh canh thang (ngoai o X,
  # x 44223-45748) phai la vung rieng ca khi quet mot tang (o X la vung thong tang rieng) lan quet 2 tang (o X khong vung: mai_ram, nguoi dung chot 28/11).
  # Nguoi dung 23/12: quet mot tang, o X khong thang khong vung; dai truoc cua van la vung (hoac can_soat chi cho).
  # 24/12: ban ve Hoang Van Thu da duyet khong co dau bao o dai nay (hien) va duoi o X; quet mot tang gio tu ghep tang lung ngay tren (ghep_tang=1/1.5) nen o X xet theo tang lung,
  # khong con vao bo_o_x_lon. Dap an cu (dai 6,66 co vung hoac can_soat) trai ban duyet.
  $dong1 = if ($ktv -and @($ktv.rai).Count -ge 3) { ($ktv.rai[2].dong -join ' ') } else { '' }
  $d1 = @(VungTai $v1 44900 61000); $o1 = @(VungTai $v1 43108 57314); $d2 = @(VungTai $v2 44900 61000)
  Kiem ($v1.Count -gt 0 -and $d1.Count -eq 0 -and $o1.Count -eq 0 -and $dong1 -match 'ghep_tang=1/1\.5:' -and $dong1 -match 'thong_tang=\d+ m2=\S*14\.3\(') `
    "TESTVUNGBCHAY quet tang 1 (truc 1-8), tu ghep tang lung: dai truoc cua 2 canh truc 7-8 va o X 14,31 khong vung nhu ban duyet (co: $(($d1 + $o1 | ForEach-Object { $_.m2 }) -join ',') m2; $([regex]::Match($dong1, 'ghep_tang=\S+').Value))"
  # Review lan 2 (30/11): dai nay nam ~5 m2 duoi o X thong tang lung 13 m2 @80251,60497. Theo luat hien hanh (phan duoi o X tang tren khong vung:
  # NGUOI DUNG CHOT 30/11) quet 2 tang dai bi bo (23/12: 6,13 duoi khung dau X + 0,53 manh vun; truoc 5,04 + 1,62 theo vung o X lung), bao chay va sprinkler cung ket qua.
  Kiem ($d2.Count -eq 0 -and @(VungTai $v2 43108 57314).Count -eq 0 -and $dong2 -match 'm2=(6\.66-> bo_duoi_lo=6\.13|5\.3-> bo_duoi_lo=4\.77) bo_vun=0\.53' -and $dongS -match 'm2=(6\.66-> bo_duoi_lo=6\.13|5\.3-> bo_duoi_lo=4\.77)') `
    "TESTVUNGBCHAY quet tang 1 + lung (nguoi dung chot 30/11): dai truoc cua 2 canh truc 7-8 duoi o X lung khong vung, bao chay = sprinkler; o X duoi ram lung khong vung ($([regex]::Match($dong2, 'm2=(6\.66|5\.3)->\S* \S+ \S+').Value))"
  # Review 28/11 (muc 6): ram doc chi ap cho bao chay. Sprinkler quet 2 tang: o X tang 1 duoi ram lung van co vung (truoc: mai_ram, sanh loi vao khong vung).
  Kiem ($dongS -match 'mai_ram=0 ' -and @(VungTai $vs 43108 57314).Count -eq 1 -and $dongS -notmatch 'bo_ram_doc=') `
    "TESTVUNGBCHAY sprinkler quet 2 tang: ram khong xet, sanh tang 1 truc 7-8 co vung $((@(VungTai $vs 43108 57314) | ForEach-Object { $_.m2 }) -join ',') m2 ($([regex]::Match($dongS, 'o_x_nhieu_tang=\S+ \S+ \S+ \S+ \S+').Value))"
} else { 'BO    ban chep TESTVUNGBCHAY 07_CAD\04_KIEM_THU\file_cad_test\TESTVUNGBCHAY.dwg khong co' }

# 30/11 doan don vi theo HINH (05_NEN_TANG\cad\DonVi.cs, 01_TRI_THUC_VE\nhan_dang\don_vi.md): ban ve moi, phong 8 x 5 m + 3 cua co canh (cung 90 do,
# canh moc o tam). Moi ca mot ban ve (KiemDonVi xet mot lan moi ban ve). E-a mm de INSUNITS 1 (kho 8 m: luat kho cu > 2 km bo sot) -> doi 1->4, 1 vung 40 m2;
# E-e (cung ban ve) go lai INSUNITS 1 -> giu in, khong doi lai; E-b m de INSUNITS 4 -> doi 4->6, vung 40 m2; E-c INSUNITS 0: ban mm -> "mm (doan)",
# ban m -> "m (doan)" (doan theo cua); E-d inch that (cua 35,4 in) -> giu in.
function KbDv($ten, $u, $k, $ops) {
  $f = { param($v) ([double]$v * $k).ToString([Globalization.CultureInfo]::InvariantCulture) }
  $kb = @('INSUNITS', $u, 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'OSMODE', '0', '-LAYER', 'M', 'TUONG', '', '_.RECTANG', '0,0', "$(& $f 8000),$(& $f 5000)", '-LAYER', 'M', 'CUA', '')
  foreach ($x in 1000, 3500, 6000) { $kb += @('_.LINE', "$(& $f $x),0", "$(& $f $x),$(& $f 900)", '', '_.ARC', 'C', "$(& $f $x),0", "$(& $f ($x + 900)),0", 'A', '90') }
  $kb += @('-LAYER', 'S', '0', '', '_.ZOOM', '_E') + $ops + @('_.QUIT', '_Y')
  ($kb -join "`r`n") | Set-Content -Encoding ascii "$T\kb_$ten.scr"
  Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb_$ten.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb_$ten.out.txt"
}
'{"ops":[{"op":"rai_phong","ma":"BC_KHOI","hop":[-500,-500,8500,5500],"chi_vung":true},{"op":"doc","gi":"vung"}]}' | Set-Content -Encoding ascii "$T\dva_rai.json"
'{"ops":[{"op":"rai_phong","ma":"BC_KHOI","hop":[-0.5,-0.5,8.5,5.5],"chi_vung":true},{"op":"doc","gi":"vung"}]}' | Set-Content -Encoding ascii "$T\dvb_rai.json"
foreach ($ten in 'dva_dem', 'dvc1_dem', 'dvc2_dem', 'dvd_dem') { '{"ops":[{"op":"dem"}]}' | Set-Content -Encoding ascii "$T\$ten.json" }
$pdv = @((KbDv 'dva' '1' 1 @('PCCC_SPEC', "$T\dva_rai.json", 'INSUNITS', '1', 'PCCC_SPEC', "$T\dva_dem.json")),
  (KbDv 'dvb' '4' 0.001 @('PCCC_SPEC', "$T\dvb_rai.json")), (KbDv 'dvc1' '0' 1 @('PCCC_SPEC', "$T\dvc1_dem.json")),
  (KbDv 'dvc2' '0' 0.001 @('PCCC_SPEC', "$T\dvc2_dem.json")), (KbDv 'dvd' '1' (1 / 25.4) @('PCCC_SPEC', "$T\dvd_dem.json")))
foreach ($pq in $pdv) { if (-not $pq.WaitForExit(180000)) { Stop-Process -Id $pq.Id -Force } }
function OutDv($ten) { DocRa "kb_$ten" }
$oa = OutDv 'dva'; $ob = OutDv 'dvb'; $oc1 = OutDv 'dvc1'; $oc2 = OutDv 'dvc2'; $od = OutDv 'dvd'
$kDa = DocKq 'dva_rai'; $kDe = DocKq 'dva_dem'; $kDb = DocKq 'dvb_rai'; $kDc1 = DocKq 'dvc1_dem'; $kDc2 = DocKq 'dvc2_dem'; $kDd = DocKq 'dvd_dem'
Kiem ($oa -match 'don_vi_doi=1->4' -and $kDa -and $kDa.don_vi -eq 'mm' -and @($kDa.doc[0].ds).Count -eq 1 -and $kDa.doc[0].ds[0].m2 -eq 40) `
  "E-a don vi: ban ve mm de INSUNITS 1, 3 cua co canh -> doi 1->4, rai_phong 1 vung 40 m2 ($([regex]::Match($oa, 'cua co canh [^\x29]*').Value); don_vi=$($kDa.don_vi) vung=$(if ($kDa) { @($kDa.doc[0].ds | ForEach-Object { $_.m2 }) -join ',' }))"
Kiem ($kDe -and $kDe.don_vi -eq 'in' -and ([regex]::Matches($oa, 'don_vi_doi=')).Count -eq 1) "E-e don vi: nguoi dung go lai INSUNITS 1 sau khi plugin doi -> spec sau giu in, khong doi lai (don_vi=$($kDe.don_vi))"
Kiem ($ob -match 'don_vi_doi=4->6' -and $kDb -and $kDb.don_vi -eq 'm' -and @($kDb.doc[0].ds).Count -eq 1 -and $kDb.doc[0].ds[0].m2 -eq 40) `
  "E-b don vi: ban ve m de INSUNITS 4 (cua r 0,9) -> doi 4->6, vung 40 m2 (don_vi=$($kDb.don_vi) vung=$(if ($kDb) { @($kDb.doc[0].ds | ForEach-Object { $_.m2 }) -join ',' }))"
Kiem ($kDc1 -and $kDc1.don_vi -eq 'mm (doan)' -and $oc1 -match 'cua mm:3\)' -and $kDc2 -and $kDc2.don_vi -eq 'm (doan)' -and $oc2 -match 'cua m:3\)') `
  "E-c don vi: INSUNITS 0 doan theo cua: ban mm '$($kDc1.don_vi)', ban m '$($kDc2.don_vi)'"
Kiem ($kDd -and $kDd.don_vi -eq 'in' -and $od -notmatch 'don_vi_doi=') "E-d don vi: ban ve inch that (cua 35,4 in, INSUNITS 1) giu in, khong doi (don_vi=$($kDd.don_vi))"

# 12/12 GIAN PHONG = KHOI CUNG (KE_HOACH_KHOI_CUNG.md, phong_vung.md muc GIAN PHONG = KHOI CUNG): TESTVUNGGIANPHONG.dwg (KARAOKE V18 + WC chep tu
# Hoang Yen, ban trai co cua D1, ban phai o trong). vung_tu_dong "cach":"khoi" moi phong mot diem -> 2 vung 20,655 m2, 4 dinh, trung PCCC_VUNG nguoi dung ve
# (3D6 / 466): ke thang qua D1, Dw (ma xien, khac khung cua), cot loi 106 mm; WC khong lay. Ban ve ghi INSUNITS 1 ma ve mm: ep INSUNITS 4. Chi chay khi may co file.
$tgp = "$GOC_DL\07_CAD\04_KIEM_THU\file_cad_test\TESTVUNGGIANPHONG.dwg"
if (Test-Path $tgp) {
  Copy-Item $tgp "$T\tgp.dwg"
  '{"ops":[{"op":"vung_tu_dong","p":[[59000,13300],[70800,13300]],"cach":"khoi","l":"KC_VUNG"},{"op":"doc","gi":"vung","l":"PCCC_VUNG"},{"op":"doc","gi":"vung","l":"KC_VUNG"},' +
   '{"op":"xoa","l":"PCCC_VUNG"},{"op":"rai_phong","ma":"BC_KHOI","hop":[53800,8800,74200,15600],"chi_vung":true,"cach":"khoi"},{"op":"doc","gi":"vung","hop":[53800,8800,74200,15600]}]}' |
    Set-Content -Encoding ascii "$T\tgp.json"
  (@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\tgp.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbgp.scr"
  $pgp = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\tgp.dwg`" /s `"$T\kbgp.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbgp.out.txt"
  if (-not $pgp.WaitForExit(180000)) { Stop-Process -Id $pgp.Id -Force; throw "accoreconsole qua 3 phut (TESTVUNGGIANPHONG): $T\kbgp.out.txt" }
  $kgp = DocKq 'tgp'
  $vgp = if ($kgp) { @($kgp.vung_tu_dong) } else { @() }
  $gpMau = if ($kgp -and @($kgp.doc).Count -ge 2) { @($kgp.doc[0].ds) } else { @() }
  $kcv = if ($kgp -and @($kgp.doc).Count -ge 2) { @($kgp.doc[1].ds) } else { @() }
  # moi dinh cua vung may cach dinh gan nhat cua vung mau cung phong <= 1 mm
  function TrungMau($v) {
    $m0 = @($gpMau | Where-Object { TrongDg $_.p (($v.hop[0] + $v.hop[2]) / 2) (($v.hop[1] + $v.hop[3]) / 2) })
    if ($m0.Count -ne 1) { return $false }
    foreach ($q in @($v.p)) { if (-not (@($m0[0].p | Where-Object { [Math]::Abs($_[0] - $q[0]) -le 1 -and [Math]::Abs($_[1] - $q[1]) -le 1 }).Count)) { return $false } }
    $true
  }
  Kiem ($kgp -and $kgp.ok -eq $true -and $vgp.Count -eq 2 -and @($vgp | Where-Object { [Math]::Abs($_.m2 - 20.655) -le 0.01 -and $_.dinh -eq 4 -and $_.cach -eq 'khoi' }).Count -eq 2 -and
    $kcv.Count -eq 2 -and @($kcv | Where-Object { [Math]::Abs($_.m2 - 20.655) -le 0.01 -and (TrungMau $_) }).Count -eq 2) `
    "Khoi cung 12/12: TESTVUNGGIANPHONG 2 phong karaoke (co cua D1 / o trong) moi phong 20,655 m2, 4 dinh, trung PCCC_VUNG nguoi dung (vung=$(($vgp | ForEach-Object { "$($_.m2)/$($_.dinh)" }) -join ','); khoi=$($vgp[0].khoi | ConvertTo-Json -Compress))"
  $rgp = if ($kgp -and @($kgp.doc).Count -ge 3) { @($kgp.doc[2].ds) } else { @() }
  Kiem ($rgp.Count -eq 2 -and @($rgp | Where-Object { [Math]::Abs($_.m2 - 20.655) -le 0.01 -and (TrungMau $_) }).Count -eq 2 -and ($kgp.rai[0].dong -join ' ') -match 'cach_vung=khoi') `
    "Khoi cung 12/12: rai_phong chi_vung cach khoi tren file mau -> 2 vung karaoke 20,655 trung vung nguoi dung, WC khong vung (vung=$(($rgp | ForEach-Object { $_.m2 }) -join ','))"
} else { 'BO    ban ve mau 07_CAD\04_KIEM_THU\file_cad_test\TESTVUNGGIANPHONG.dwg khong co' }

# 12/12 khoi cung ca tong hop A-D (ban ve moi, tuong ve bang "tuong" kin + vach ho, khong hatch: tuong 2 net noi mang): A cua sat goc ("cua" cat vach,
# co cung canh) -> 2 vung 47,04, dai o cua khong nhap; B dau vach ra hanh lang 1,4 m -> hanh lang 21,24 + phong 68,44, dai khong nhap (hinh C);
# C o trong 8 m trong mot phong -> 116,44 (nhap dai 8 x 0,2) + 75,24, khep_dai; C' phong - hanh lang 1,8 m -> 114,84 + 35,64, dai khong nhap;
# D mang tuong trong 1 ben 7,1 m -> 48,46 (nhap dai) + 37,24, khep_dai.
('{"ops":[{"op":"tuong","p":[[0,0],[10000,0],[10000,10000],[0,10000]],"kin":true},{"op":"tuong","p":[[0,5000],[10000,5000]]},{"op":"cua","p":[9450,5000],"w":900,"ve":[5000,2500]},{"o' +
   'p":"tuong","p":[[30000,0],[42000,0],[42000,8000],[30000,8000]],"kin":true},{"op":"tuong","p":[[30000,2000],[40500,2000]]},{"op":"tuong","p":[[60000,0],[80000,0],[80000,10000],[6000' +
   '0,10000]],"kin":true},{"op":"tuong","p":[[60000,6000],[64000,6000]]},{"op":"tuong","p":[[72000,6000],[80000,6000]]},{"op":"tuong","p":[[90000,0],[110000,0],[110000,8000],[90000,800' +
   '0]],"kin":true},{"op":"tuong","p":[[90000,6000],[94000,6000]]},{"op":"tuong","p":[[102000,6000],[110000,6000]]},{"op":"tuong","p":[[120000,0],[130000,0],[130000,9000],[120000,9000]' +
   '],"kin":true},{"op":"tuong","p":[[120000,5000],[122800,5000]]},{"op":"vung_tu_dong","p":[[5000,2500],[5000,7500],[36000,1000],[36000,5000],[70000,3000],[70000,8000],[100000,3000],[' +
   '100000,7000],[125000,2500],[125000,7000]],"cach":"khoi","l":"KC_VUNG"}]}') | Set-Content -Encoding ascii "$T\kcad.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kcad.dwg`"", 'PCCC_SPEC', "$T\kcad.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkcad.scr"
$pkc = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkcad.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkcad.out.txt"
if (-not $pkc.WaitForExit(180000)) { Stop-Process -Id $pkc.Id -Force; throw "accoreconsole qua 3 phut (khoi cung A-D): $T\kbkcad.out.txt" }
$kkc = DocKq 'kcad'
$vkc = if ($kkc) { @($kkc.vung_tu_dong) } else { @() }
$dsKc = ($vkc | ForEach-Object { "$($_.m2)/$($_.dinh)$(if ($_.nhap_dai) { 'n' })$(if ($_.khep_dai) { 'k' })" }) -join ','
Kiem ($kkc -and $kkc.ok -eq $true -and $dsKc -eq '47.04/4,47.04/4,21.24/4,68.44/4,116.44/8nk,75.24/4k,114.84/4k,35.64/4k,48.46/6nk,37.24/4k') `
  "Khoi cung 12/12 ca A-D: A cua sat goc 2 vung, B vach ra hanh lang, C o trong 8 m nhap dai vao vung lon, C' phong - hanh lang dai bo, D tuong trong 7,1 m (vung=$dsKc)"

# 12/12 review buoc 4 khoi cung (12_KET_QUA/KHOI_CUNG_12_12/review_buoc4.md): (1) tien phong 1,6 m2 giua phong A va B, o trong hai ben -> manh chi nhap
# MOT phong (lon nhat: A 20,02, B 18,42 chi nhap dai), hai vung khong chong; (2) hanh lang vong quanh 2 phong giua, cot dung giua hanh lang: tia cat bo
# qua cot -> 6 vung 2 x 83,47 / 62,64 / 23,55; (3) cua 2 canh ve 2 block trong o 1,6 m: hop doan chieu -> co cua, dai khong nhap (2 x 44,84).
# 14/12 luat 8c (phong_vung.md khoi cung 8): dai dau khoi rong 3,8 m >= 3 m la MOT vung, hanh lang dung o mep khoi -> 2 x 44,85 / 2 x 62,16 / 2 x 62,64
# (cot o hanh lang trai nay nam giua dai dau: cot giua vung bo qua); dai o mo chi xet theo bien GOC cua vung (A nhap tien phong roi khong lay dai cua B).
('{"ops":[{"op":"tuong","p":[[0,0],[11200,0],[11200,4000],[0,4000]],"kin":true},{"op":"tuong","p":[[5000,0],[5000,500]]},{"op":"tuong","p":[[5000,1400],' +
   '[5000,4000]]},{"op":"tuong","p":[[6200,0],[6200,500]]},{"op":"tuong","p":[[6200,1400],[6200,4000]]},{"op":"tuong","p":[[5000,1800],[6200,1800]]},{"op"' +
   ':"chu","l":"TEXT","p":[2500,2000],"t":"PHONG A","cao":300},{"op":"chu","l":"TEXT","p":[8700,2000],"t":"PHONG B","cao":300},{"op":"chu","l":"TEXT","p":' +
   '[5600,3000],"t":"KHO","cao":300},{"op":"net","l":"TUONG","kin":true,"p":[[55000.0,-100.0],[39900.0,-100.0],[39900.0,12100.0],[55000.0,12100.0],[55000.' +
   '0,11900.0],[40100.0,11900.0],[40100.0,100.0],[55000.0,100.0]]},{"op":"net","l":"TUONG","kin":true,"p":[[55000.0,-100.0],[55000.0,100.0],[69900.0,100.0' +
   '],[69900.0,11900.0],[55000.0,11900.0],[55000.0,12100.0],[70100.0,12100.0],[70100.0,-100.0]]},{"op":"net","l":"TUONG","kin":true,"p":[[55000.0,2900.0],' +
   '[43900.0,2900.0],[43900.0,9100.0],[55000.0,9100.0],[55000.0,8900.0],[44100.0,8900.0],[44100.0,3100.0],[55000.0,3100.0]]},{"op":"net","l":"TUONG","kin"' +
   ':true,"p":[[55000.0,2900.0],[55000.0,3100.0],[65900.0,3100.0],[65900.0,8900.0],[55000.0,8900.0],[55000.0,9100.0],[66100.0,9100.0],[66100.0,2900.0]]},{' +
   '"op":"net","l":"TUONG","kin":true,"p":[[54900.0,3000.0],[55100.0,3000.0],[55100.0,9000.0],[54900.0,9000.0]]},{"op":"chu","l":"TEXT","p":[55000,10500],' +
   '"t":"HANH LANG","cao":300},{"op":"chu","l":"TEXT","p":[49000,6000],"t":"PHONG A","cao":300},{"op":"chu","l":"TEXT","p":[61000,6000],"t":"PHONG B","cao' +
   '":300},{"op":"net","l":"COT","kin":true,"p":[[41500,8900],[41900,8900],[41900,9300],[41500,9300]]},{"op":"tuong","p":[[90000,0],[102000,0],[102000,800' +
   '0],[90000,8000]],"kin":true},{"op":"tuong","p":[[90000,4000],[102000,4000]]},{"op":"cua","p":[95600,4000],"w":800,"ve":[95600,3000],"mo":"trai"},{"op"' +
   ':"cua","p":[96400,4000],"w":800,"ve":[96400,3000],"mo":"phai"},{"op":"rai_phong","ma":"BC_KHOI","hop":[-500,-500,11700,4500],"cach":"khoi","chi_vung":' +
   'true},{"op":"doc","gi":"vung","hop":[-500,-500,11700,4500]},{"op":"rai_phong","ma":"BC_KHOI","hop":[39500,-500,70500,12500],"cach":"khoi","chi_vung":t' +
   'rue},{"op":"doc","gi":"vung","hop":[39500,-500,70500,12500]},{"op":"vung_tu_dong","p":[[93000,2000],[93000,6000]],"cach":"khoi","l":"KC_VUNG"}]}') | Set-Content -Encoding ascii "$T\kcrv.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kcrv.dwg`"", 'PCCC_SPEC', "$T\kcrv.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkcrv.scr"
$prv = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkcrv.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkcrv.out.txt"
if (-not $prv.WaitForExit(180000)) { Stop-Process -Id $prv.Id -Force; throw "accoreconsole qua 3 phut (khoi cung review): $T\kbkcrv.out.txt" }
$krv = DocKq 'kcrv'
$drv = if ($krv -and @($krv.doc).Count -ge 2) { @($krv.doc | ForEach-Object { (@($_.ds | ForEach-Object { $_.m2 }) | Sort-Object) -join ',' }) } else { @() }
$vrv = if ($krv) { (@($krv.vung_tu_dong) | ForEach-Object { "$($_.m2)$(if ($_.nhap_dai) { 'n' })" }) -join ',' } else { '' }
Kiem ($krv -and $krv.ok -eq $true -and $drv.Count -eq 2 -and $drv[0] -eq '2,18.42,20.02' -and $drv[1] -eq '44.85,44.85,62.16,62.16,62.64,62.64' -and $vrv -eq '44.84,44.84') `
  "Khoi cung review 12/12: manh nho nhap mot phong (khong chong), cot giua hanh lang khong chan cat vong, cua 2 canh la co cua (vung=$($drv -join ' | ') ; $vrv)"

# Review 14/12 toi (2), sua 15/12 (khoi cung luat 8d): A1 phong co ten chua o X net don + buong thang (25 net bac) ke qua o mo khong cua => phong khoet o
# (35,28: + dai o mo 0,24 sang buong thang), buong thang bo, KHONG gom khu X (goc f0 co ten); A2 o X mat rieng 45,24; nguoi dung 23/12: o X khong thang, quet mot tang => o 18 va 45,24 khong vung, buong thang sau CUA
# 0,9 m khong nhap (cau co cua) va bi bo; B vach 2 net 60 mm giua 2 phong la TUONG (khong phai lan can dai 8a): 18,51 + 10,91.
('{"ops":[{"op":"tuong","p":[[0,0],[12000,0],[12000,8000],[0,8000]],"kin":true},{"op":"tuong","p":[[7000,0],[7000,3000]]},{"op":"tuong","p":[[7000,4200]' +
   ',[7000,8000]]},{"op":"chu","l":"TEXT","p":[1500,7000],"t":"PHONG KHACH","cao":300},{"op":"net","l":"TUONG","p":[[2000,1000],[6000,1000]]},{"op":"net",' +
   '"l":"TUONG","p":[[6000,1000],[6000,5500]]},{"op":"net","l":"TUONG","p":[[6000,5500],[2000,5500]]},{"op":"net","l":"TUONG","p":[[2000,5500],[2000,1000]' +
   ']},{"op":"net","l":"TUONG","p":[[2000,1000],[6000,5500]]},{"op":"net","l":"TUONG","p":[[6000,1000],[2000,5500]]},{"op":"net","l":"0","p":[[7400,600],[' +
   '11600,600]]},{"op":"net","l":"0","p":[[7400,880],[11600,880]]},{"op":"net","l":"0","p":[[7400,1160],[11600,1160]]},{"op":"net","l":"0","p":[[7400,1440' +
   '],[11600,1440]]},{"op":"net","l":"0","p":[[7400,1720],[11600,1720]]},{"op":"net","l":"0","p":[[7400,2000],[11600,2000]]},{"op":"net","l":"0","p":[[740' +
   '0,2280],[11600,2280]]},{"op":"net","l":"0","p":[[7400,2560],[11600,2560]]},{"op":"net","l":"0","p":[[7400,2840],[11600,2840]]},{"op":"net","l":"0","p"' +
   ':[[7400,3120],[11600,3120]]},{"op":"net","l":"0","p":[[7400,3400],[11600,3400]]},{"op":"net","l":"0","p":[[7400,3680],[11600,3680]]},{"op":"net","l":"' +
   '0","p":[[7400,3960],[11600,3960]]},{"op":"net","l":"0","p":[[7400,4240],[11600,4240]]},{"op":"net","l":"0","p":[[7400,4520],[11600,4520]]},{"op":"net"' +
   ',"l":"0","p":[[7400,4800],[11600,4800]]},{"op":"net","l":"0","p":[[7400,5080],[11600,5080]]},{"op":"net","l":"0","p":[[7400,5360],[11600,5360]]},{"op"' +
   ':"net","l":"0","p":[[7400,5640],[11600,5640]]},{"op":"net","l":"0","p":[[7400,5920],[11600,5920]]},{"op":"net","l":"0","p":[[7400,6200],[11600,6200]]}' +
   ',{"op":"net","l":"0","p":[[7400,6480],[11600,6480]]},{"op":"net","l":"0","p":[[7400,6760],[11600,6760]]},{"op":"net","l":"0","p":[[7400,7040],[11600,7' +
   '040]]},{"op":"net","l":"0","p":[[7400,7320],[11600,7320]]},{"op":"rai_phong","ma":"BC_KHOI","hop":[-500,-500,12500,8500],"cach":"khoi","chi_vung":true' +
   '},{"op":"doc","gi":"vung","hop":[-500,-500,12500,8500]},{"op":"tuong","p":[[20000,0],[32000,0],[32000,8000],[20000,8000]],"kin":true},{"op":"tuong","p' +
   '":[[26000,0],[26000,8000]]},{"op":"cua","p":[26000,4000],"w":900,"ve":[25000,4000],"mo":"trai"},{"op":"net","l":"0","p":[[20100,100],[25900,100],[2590' +
   '0,7900],[20100,7900]],"kin":true},{"op":"net","l":"0","p":[[20100,100],[25900,7900]]},{"op":"net","l":"0","p":[[25900,100],[20100,7900]]},{"op":"net",' +
   '"l":"0","p":[[26400,600],[31600,600]]},{"op":"net","l":"0","p":[[26400,880],[31600,880]]},{"op":"net","l":"0","p":[[26400,1160],[31600,1160]]},{"op":"' +
   'net","l":"0","p":[[26400,1440],[31600,1440]]},{"op":"net","l":"0","p":[[26400,1720],[31600,1720]]},{"op":"net","l":"0","p":[[26400,2000],[31600,2000]]' +
   '},{"op":"net","l":"0","p":[[26400,2280],[31600,2280]]},{"op":"net","l":"0","p":[[26400,2560],[31600,2560]]},{"op":"net","l":"0","p":[[26400,2840],[316' +
   '00,2840]]},{"op":"net","l":"0","p":[[26400,3120],[31600,3120]]},{"op":"net","l":"0","p":[[26400,3400],[31600,3400]]},{"op":"net","l":"0","p":[[26400,3' +
   '680],[31600,3680]]},{"op":"net","l":"0","p":[[26400,3960],[31600,3960]]},{"op":"net","l":"0","p":[[26400,4240],[31600,4240]]},{"op":"net","l":"0","p":' +
   '[[26400,4520],[31600,4520]]},{"op":"net","l":"0","p":[[26400,4800],[31600,4800]]},{"op":"net","l":"0","p":[[26400,5080],[31600,5080]]},{"op":"net","l"' +
   ':"0","p":[[26400,5360],[31600,5360]]},{"op":"net","l":"0","p":[[26400,5640],[31600,5640]]},{"op":"net","l":"0","p":[[26400,5920],[31600,5920]]},{"op":' +
   '"net","l":"0","p":[[26400,6200],[31600,6200]]},{"op":"net","l":"0","p":[[26400,6480],[31600,6480]]},{"op":"net","l":"0","p":[[26400,6760],[31600,6760]' +
   ']},{"op":"net","l":"0","p":[[26400,7040],[31600,7040]]},{"op":"net","l":"0","p":[[26400,7320],[31600,7320]]},{"op":"tuong","p":[[40000,0],[48000,0],[4' +
   '8000,4000],[40000,4000]],"kin":true},{"op":"tuong","p":[[45000,0],[45000,4000]],"d":60},{"op":"chu","l":"TEXT","p":[42000,2000],"t":"PHONG NGU","cao":' +
   '300},{"op":"chu","l":"TEXT","p":[46000,2000],"t":"PHONG LAM VIEC","cao":300},{"op":"rai_phong","ma":"BC_KHOI","hop":[19500,-500,32500,8500],"cach":"kh' +
   'oi","chi_vung":true},{"op":"doc","gi":"vung","hop":[19500,-500,32500,8500]},{"op":"rai_phong","ma":"BC_KHOI","hop":[39500,-500,48500,4500],"cach":"kho' +
   'i","chi_vung":true},{"op":"doc","gi":"vung","hop":[39500,-500,48500,4500]}]}') | Set-Content -Encoding ascii "$T\kc8.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kc8.dwg`"", 'PCCC_SPEC', "$T\kc8.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkc8.scr"
$pk8 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkc8.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkc8.out.txt"
if (-not $pk8.WaitForExit(180000)) { Stop-Process -Id $pk8.Id -Force; throw "accoreconsole qua 3 phut (khoi cung 8d): $T\kbkc8.out.txt" }
$kk8 = DocKq 'kc8'
$dk8 = if ($kk8 -and @($kk8.doc).Count -eq 3) { @($kk8.doc | ForEach-Object { (@($_.ds | ForEach-Object { [double]$_.m2 }) | Sort-Object | ForEach-Object { $_.ToString([Globalization.CultureInfo]::InvariantCulture) }) -join ',' }) } else { @() }
$lk8 = if ($kk8 -and @($kk8.rai).Count -eq 3) { @($kk8.rai | ForEach-Object { $_.dong -join ' ' }) } else { @('', '', '') }
Kiem ($kk8 -and $kk8.ok -eq $true -and $dk8.Count -eq 3 -and $dk8[0] -eq '35.28' -and $dk8[1] -eq '' -and $dk8[2] -eq '10.91,18.51' -and
  $lk8[0] -match 'bo_buong_thang_bac=1' -and $lk8[1] -match 'bo_buong_thang_bac=1' -and $lk8[0] -match 'bo_o_x_lon=1 ' -and $lk8[1] -match 'bo_o_x_lon=1 ' -and ($lk8 -join ' ') -notmatch 'khu_x_8d') `
  "Khoi cung 8d review 14/12: o X trong phong co ten khoet rieng, buong thang sau cua khong nhap khu X, vach 60 mm la tuong, buong thang theo net bac bo (vung=$($dk8 -join ' | '))"

# Review 15/12 (khoi cung 8d, ca dung trong 04_KIEM_THU\ca_khoi_cung_8d.json, moi ca mot khung cach 40 m): 0 o X + buong thang qua o mo, lan can 60 mm
# x 0..6000 dai hon canh vung ngan HANH LANG nho hon => lan can ve hanh lang CAT theo canh (21,99), khu 79,53; 1 hanh lang lon hon => dai ve khu (45,07);
# (8g 15/12: lam gon khong lap dai tuong 200 mm lech 70 mm so mat lan can: hanh lang ca 0 22,41 => 21,99, ca 1 57,47 => 57,05)
# 2 o X dung rieng: lan can van ve hanh lang (11,19, khong de ho); 3 vach 60 mm giua khu va PHONG NGU la tuong (16,65); 4 hai o X + buong thang giua =
# mot vung 101,4; 5 o X net don nam trong mat khong ten (trongKhu bang phep tru) 67,52; 6 vach 70 mm co CUA giua o X va buong thang: o X 34,02 rieng, buong bo.
# Nguoi dung 23/12: quet mot tang, o X khong thang khong vung => ca 2 bo o 39,85, ca 6 bo o 34,02 (vung con lai nhu cu).
Copy-Item "$PSScriptRoot\ca_khoi_cung_8d.json" "$T\kc9.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kc9.dwg`"", 'PCCC_SPEC', "$T\kc9.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkc9.scr"
$pk9 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkc9.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkc9.out.txt"
if (-not $pk9.WaitForExit(300000)) { Stop-Process -Id $pk9.Id -Force; throw "accoreconsole qua 5 phut (khoi cung 8d review 15/12): $T\kbkc9.out.txt" }
$kk9 = DocKq 'kc9'
$dk9 = if ($kk9 -and @($kk9.doc).Count -eq 7) { @($kk9.doc | ForEach-Object { (@($_.ds | ForEach-Object { [double]$_.m2 }) | Sort-Object | ForEach-Object { $_.ToString([Globalization.CultureInfo]::InvariantCulture) }) -join ',' }) } else { @() }
Kiem ($kk9 -and $kk9.ok -eq $true -and ($dk9 -join '|') -eq '21.99,79.53|45.07,57.05|11.19|16.24,16.65,67.93|101.4|67.52|' -and
  ($kk9.rai[2].dong -join ' ') -match 'bo_o_x_lon=1 ' -and ($kk9.rai[6].dong -join ' ') -match 'bo_o_x_lon=1 ' -and
  ($kk9.rai[6].dong -join ' ') -match 'bo_buong_thang_bac=1' -and ($kk9.rai[6].dong -join ' ') -notmatch 'khu_x_8d') `
  "Khoi cung 8d review 15/12: lan can bien khu X cat theo canh, ve vung nho hon (ke ca o X dung rieng), vach ke phong co ten la tuong, hai o X mot khu, buong thang vach mong co cua khong nhap (vung=$($dk9 -join ' | '))"

# 24/12 (W2) BAN CONG, LO GIA (LaLoGia, L7 (b) (c); ban ve da duyet can ho mau): phong A 8 x 5 = 40, o ngoai 3 x 5 = 15 sau cua so khung 4 net, tuong 200 to hatch ANSI31. Ca hai cach, dap an tinh tay.
#   0 mep ngoai la tuong thap hai net 100 mm khong hatch, co cua di: lo gia, khong vung; 1 mep ngoai la tuong co hatch: phong that; 2 nhu 0 nhung ban ve khong hatch tuong nao: khong biet, giu;
#   3 mep ngoai la khung kinh 4 net layer CUA: phong mat kinh, giu (cach cu khong khep mep kinh nay nen khong co o 15: cot 5); 4 lan can 3 net ke o X khong thang: ban cong, khong vung; 5 nhu 4 nhung vao bang cua co canh, khong cua so (sanh lung nhin xuong thong tang): giu, bao can_soat;
#   6 nhu 0 nhung cach lan can 4 m con tuong nha khac: khong phai mep ngoai, giu.
#   Soat 24/12, giu vung: 7 nhu 3 nhung khung kinh tren layer KINH; 8, 9 hanh lang 10 x 1,5 khong chu, vach 100, dau hoi co cua di 1,4 m ra ngoai, cua so 1,2 m / quay kinh 2,4 m nhin vao phong;
#   10 ban ve khong hatch tuong, o 3 x 3,5 khong ten giua hai phong lat gach (hatch NET), cua lua 1,6 m vao phong khach, mat ngoai tuong dac 200.
function LgH($l, $x0, $y0, $x1, $y1) { "{`"op`":`"net`",`"l`":`"$l`",`"kin`":true,`"p`":[[$x0,$y0],[$x1,$y0],[$x1,$y1],[$x0,$y1]]}" }
function LgN($l, $x, $y0, $y1) { "{`"op`":`"net`",`"l`":`"$l`",`"p`":[[$x,$y0],[$x,$y1]]}" }
$dsLg = @(@('lo gia sau tuong thap', '40', '^15 @', 0), @('phong that, tuong ngoai co hatch', '15 | 40', '', 0), @('ban ve khong hatch', '15 | 40', '', 0), @('phong mat kinh', '15 | 40', '', 0, '40'),
  @('ban cong ke o X', '40', '^15 @', 0), @('sanh lung ke o X, vao bang cua', '15 | 40', '', 1), @('ngoai lan can con nha khac', '15 | 40', '', 0),
  @('phong mat kinh layer KINH', '15 | 40', '', 0), @('hanh lang co cua thoat dau hoi, cua so', '15 | 19.8 | 19.8 | 40', '', 0), @('hanh lang co cua thoat dau hoi, quay kinh', '15 | 19.8 | 19.8 | 40', '', 0),
  @('phong giua hai phong lat gach, khong hatch tuong', '10.5 | 10.5 | 10.5 | 87.2', '', 0))
function LgHl($x, $b, $hat) { # tuong hanh lang; $hat: hatch chua o cua
  $(if ($hat) { @(10000, -4100, 10200, 50), @(10000, 1450, 10200, 5600), @(0, -100, 4550, 0), @(5450, -100, 10000, 0), @((400 + $b), 1500, 3550, 1600), @(4450, 1500, 7050, 1600), @(7950, 1500, 10000, 1600) }
    else { @(10000, -4100, 10200, 5600), @(0, -100, 10000, 0), @((400 + $b), 1500, 10000, 1600) }) + @(@(-200, -4300, 10200, -4100), @(-200, 5600, 10200, 5800), @(-200, -4100, 0, 5600), @(0, 1500, 400, 1600), @(4950, 1600, 5050, 5600)) | ForEach-Object { , @(($x + $_[0]), $_[1], ($x + $_[2]), $_[3]) } }
function LgCua($x, $y, $w, $vx, $vy) { "{`"op`":`"cua`",`"p`":[$x,$y],`"w`":$w,`"ve`":[$vx,$vy],`"mo`":`"trai`"}" }
function LgChu($x, $y, $t) { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$x,$y],`"t`":`"$t`",`"cao`":200,`"can`":`"giua`"}" }
$tuongLg = { param($i, $cat) $x = 40000 * $i; $y0 = $(if ($i -eq 5) { 1000 } else { 3400 }) # tuong duoi, tren, trai, giua (chua cua so y 1000..3400); $cat: hatch chua o cua di y 3800..4700, con tuong thi op cua tu cat
  $t = @(@(-200, -200, 11200, 0), @(-200, 5000, 11200, 5200), @(-200, 0, 0, 5000), @(8000, 0, 8200, 1000)) + @(if ($cat -and $i -ne 4) { @(@(8000, $y0, 8200, 3800), @(8000, 4700, 8200, 5000)) } else { , @(8000, $y0, 8200, 5000) }) + @(if ($i -eq 1) { , @(11200, -200, 11400, 5200) })
  $t | ForEach-Object { , @(($x + $_[0]), $_[1], ($x + $_[2]), $_[3]) } }
$hinhLg = foreach ($i in 0..7) { $x = 40000 * $i
  & $tuongLg $i $false | ForEach-Object { LgH 'TUONG' $_[0] $_[1] $_[2] $_[3] }
  if ($i -ne 5) { 0, 80, 120, 200 | ForEach-Object { LgN 'CUA' ($x + 8000 + $_) 1000 3400 } }
  if ($i -ne 4) { "{`"op`":`"cua`",`"p`":[$($x + 8100),4250],`"w`":900,`"ve`":[$($x + 9000),4250],`"mo`":`"trai`"}" }
  if (@(0, 2, 6) -contains $i) { LgH 'TUONG' ($x + 11200) 0 ($x + 11300) 5000 }
  if (@(3, 7) -contains $i) { 0, 80, 120, 200 | ForEach-Object { LgN $(if ($i -eq 3) { 'CUA' } else { 'KINH' }) ($x + 11200 + $_) 0 5000 } }
  if ($i -eq 6) { LgH 'TUONG' ($x + 15300) 0 ($x + 15500) 5000 }
  if (@(4, 5) -contains $i) { 0, 150, 200 | ForEach-Object { LgN 'TUONG' ($x + 11200 + $_) 0 5000 }; LgH 'TUONG' ($x + 11400) 0 ($x + 15400) 5000
    "{`"op`":`"net`",`"l`":`"TUONG`",`"p`":[[$($x + 11400),0],[$($x + 15400),5000]]},{`"op`":`"net`",`"l`":`"TUONG`",`"p`":[[$($x + 11400),5000],[$($x + 15400),0]]}" } }
$hinhLg += foreach ($i in 8, 9) { $x = 40000 * $i; $b = $(if ($i -eq 8) { 1200 } else { 2400 }); LgHl $x $b $false | ForEach-Object { LgH 'TUONG' $_[0] $_[1] $_[2] $_[3] }
  0, 40, 60, 100 | ForEach-Object { "{`"op`":`"net`",`"l`":`"CUA`",`"p`":[[$($x + 400),$(1500 + $_)],[$($x + 400 + $b),$(1500 + $_)]]}" }
  LgCua ($x + 5000) -50 900 ($x + 5000) -1000; LgCua ($x + 4000) 1550 900 ($x + 4000) 2400; LgCua ($x + 7500) 1550 900 ($x + 7500) 2400; LgCua ($x + 10100) 750 1400 ($x + 11000) 750
  LgChu ($x + 2500) 4000 'PHONG KHAM 1'; LgChu ($x + 7500) 4000 'PHONG KHAM 2'; LgChu ($x + 3000) -2500 'PHONG HOP' }
$hinhLg += @(@(-200, -200, 11400, 0), @(-200, 10900, 11400, 11100), @(-200, 0, 0, 10900), @(11200, 0, 11400, 10900), @(8200, 3500, 11200, 3700), @(8200, 7200, 11200, 7400), @(8000, 0, 8200, 4500), @(8000, 6100, 8200, 10900)) | ForEach-Object { LgH 'TUONG' (400000 + $_[0]) $_[1] (400000 + $_[2]) $_[3] }
$hinhLg += @(0, 80, 120, 200 | ForEach-Object { LgN 'CUA' (408000 + $_) 4500 6100 }) + @((LgCua 408100 1500 900 409000 1500), (LgCua 408100 9000 900 409000 9000), (LgChu 409900 1700 'BEP'), (LgChu 409900 9200 'PHONG AN'), (LgChu 404000 5500 'PHONG KHACH'))
$opLg = foreach ($i in 0..10) { foreach ($cach in 'khoi', 'cu') { $h = "[$(40000 * $i - 1000),$(if ($i -lt 8) { '-1000' } else { '-5500' }),$(40000 * $i + 16000),$(if ($i -lt 8) { 6000 } else { 12000 })]"; "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true,`"cach`":`"$cach`"},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_VUNG*`"}" } }
"{`"ops`":[$($hinhLg -join ','),$($opLg -join ',')]}" | Set-Content -Encoding ascii "$T\lgia.json"
$hatLg = foreach ($i in 0, 1, 3, 4, 5, 6, 7, 8, 9) { $(if ($i -lt 8) { & $tuongLg $i $true } else { LgHl (40000 * $i) $(if ($i -eq 8) { 1200 } else { 2400 }) $true }) | ForEach-Object { '-HATCH', 'P', 'ANSI31', '20', '0', 'W', 'N', "$($_[0]),$($_[1])", "$($_[2]),$($_[1])", "$($_[2]),$($_[3])", "$($_[0]),$($_[3])", 'C', '', '' } }
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\lgia.dwg`"", 'OSMODE', '0', '_.ZOOM', 'W', '-2000,-6000', '430000,20000') + $hatLg + @('-HATCH', 'P', 'NET', '100', '0', 'W', 'N', '408200,0', '411200,0', '411200,3500', '408200,3500', 'C', '', '', '-HATCH', 'P', 'NET', '100', '0', 'W', 'N', '408200,7400', '411200,7400', '411200,10900', '408200,10900', 'C', '', '') + @('PCCC_SPEC', "$T\lgia.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kblgia.scr"
$plg = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kblgia.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kblgia.out.txt"
if (-not $plg.WaitForExit(60000)) { Stop-Process -Id $plg.Id -Force; $plg.WaitForExit() }
$klg = DocKq 'lgia'
for ($i = 0; $i -lt 2 * $dsLg.Count; $i++) { $c = $dsLg[[Math]::Floor($i / 2)]; $v = $(if ($i % 2 -and $c.Count -gt 4) { $c[4] } else { $c[1] }); $r = if ($klg) { @($klg.rai)[$i] }; $m = @(if ($klg) { @($klg.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object }) -join ' | '
  $bo = [regex]::Match("$(if ($r) { $r.dong })", 'bo_ngoai_nha=\d+ m2=([\d.,]+ @[-\d.,]+)').Groups[1].Value; $soat = @(if ($r) { $r.can_soat | Where-Object { $_ -match 'l\S+ gia ngo' } }).Count
  Kiem ($r -and $m -eq $v -and $soat -eq $c[3] -and $(if ($c[2]) { $bo -match $c[2] } else { -not $bo })) "Ban cong lo gia, cach $(('khoi', 'cu')[$i % 2]), $($c[0]): vung $v (co: $m; bo_ngoai_nha $bo; can_soat $soat)" }

# 30/11 dau-cuoi: ban chep "nha pho.dwg" GOC (INSUNITS 1 ma ve mm) quet 2 tang khong ep don vi: plugin tu doi 1->4, ghep tang (phong + truc).
# 24/12: nguoi dung luu lai tep 02/12 (tang lung doi xuong y -39000, them ban chep tang 1 canh do) nen quet hai khung: tang 1 ban chep hai + tang lung.
# Dap an = mau ve tay 02/12 + ban tham duyet: P.M01 26,76 / phong 9,84 / P.M02 21,46 / hanh lang 12,5 / P.M03 21,12 / P.101 lung 9,0 / o X co thang 9,72 / sanh thang may 2,86; tang 1 nhu ban T1.
$npb = Join-Path "$GOC_DL\07_CAD\04_KIEM_THU\file_cad_test" 'nha pho.dwg'
$msDv = @()
if (Test-Path -LiteralPath $npb) {
  Copy-Item -LiteralPath $npb "$T\np.dwg"
  '{"ops":[{"op":"rai_phong","ma":"BC_KHOI","hop":[[9000,-37000,43000,-25000],[45500,-37000,80000,-25000]],"chi_vung":true},{"op":"doc","gi":"vung","hop":[9000,-37000,80000,-25000]}]}' | Set-Content -Encoding ascii "$T\np.json"
  (@('NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\np.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbnp.scr"
  $pnp = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\np.dwg`" /s `"$T\kbnp.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbnp.out.txt"
  if (-not $pnp.WaitForExit(300000)) { Stop-Process -Id $pnp.Id -Force; throw "accoreconsole qua 5 phut (nha pho): $T\kbnp.out.txt" }
  $onp = DocRa 'kbnp'
  $knp = DocKq 'np'
  $vn = if ($knp -and $knp.doc) { @($knp.doc[0].ds) } else { @() }
  $dongN = if ($knp -and $knp.rai) { ($knp.rai[0].dong -join ' ') } else { '' }
  $dsN = (@($vn | ForEach-Object { [double]$_.m2 }) | Sort-Object | ForEach-Object { $_.ToString([Globalization.CultureInfo]::InvariantCulture) }) -join ','
  Kiem ($onp -match 'don_vi_doi=1->4' -and $knp.don_vi -eq 'mm' -and $dongN -match 'ghep_tang=1/1\.5:phong\+truc\(8x3\) ' -and
    $dsN -eq '2.86,6.86,8.3,8.7,8.96,9.7,9.83,9.85,12.49,15.5,19.18,20.42,21.11,21.12,21.45,26.76') `
    "nha pho goc (INSUNITS 1) quet 2 tang: tu doi 1->4, ghep tang ($([regex]::Match($dongN, 'ghep_tang=\S+').Value)), 16 vung khop mau ve tay 02/12 + ban tham duyet (P.giat, o X khong thang, ban cong, lo gia khong vung) (vung=$dsN)"
  function DtTai($x, $y) { (@($vn | Where-Object { TrongDg $_.p $x $y } | ForEach-Object { $_.m2 })) -join ',' }
  Kiem ((DtTai 30529 -28685) -eq '8.3' -and (DtTai 27887 -30535) -eq '8.96' -and (DtTai 21826 -28355) -eq '' -and (DtTai 38686 -33215) -eq '' -and (DtTai 11426 -33640) -eq '' -and
    (DtTai 52500 -32000) -eq '21.45' -and (DtTai 56674 -33103) -eq '' -and (DtTai 75152 -28112) -eq '' -and (DtTai 48512 -28106) -eq '' -and (DtTai 63274 -29503) -eq '2.86' -and (DtTai 70877 -27304) -eq '9.7') `
    "nha pho: P.101 8,3 / hanh lang 8,96 / P.giat, o X duoi san lung, lo gia khong vung / P.M02 21,45 / o X lung khong thang, ban cong cong, buong thang khong vung / sanh thang may 2,86 / o X co thang 9,7"
  $msDv += @([regex]::Matches($onp, 'cua co canh mm:\d+, (\d+) ms') | ForEach-Object { [int]$_.Groups[1].Value })
  # 16/12 khoi cung luat 8(i) (phong_vung.md khoi cung 8 (i), de xuat cho cau (m)): T1 P.101 mo thang ra khoang thang duoi san lung (mui ten thang
  # o dau x 23722, net khuat mep san x 23816) => ranh o net bac dau mui ten, P.101 8,3; khoang thang khong vung (bo_khoang_thang 9,82); duong di thang
  # (y 12692, cach mep ve 350) khong ghep tuong 2 net; may giat / tu lanh layer Defpoints khong la cot. Khung phu ca khoang (khung ban.py cat o x 25222).
  Copy-Item -LiteralPath $npb "$T\npk.dwg"
  '{"ops":[{"op":"rai_phong","ma":"BC_KHOI","hop":[1716,4042,29000,14842],"cach":"khoi","chi_vung":true},{"op":"doc","gi":"vung","hop":[1716,4042,29000,14842]}]}' | Set-Content -Encoding ascii "$T\npk.json"
  (@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\npk.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbnpk.scr"
  $pnk = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\npk.dwg`" /s `"$T\kbnpk.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbnpk.out.txt"
  if (-not $pnk.WaitForExit(300000)) { Stop-Process -Id $pnk.Id -Force; throw "accoreconsole qua 5 phut (nha pho khoi cung 8i): $T\kbnpk.out.txt" }
  $knk = DocKq 'npk'
  $vk = if ($knk -and $knk.doc) { @($knk.doc[0].ds) } else { @() }
  $dongK = if ($knk -and $knk.rai) { ($knk.rai[0].dong -join ' ') } else { '' }
  function DtTaiK($x, $y) { (@($vk | Where-Object { TrongDg $_.p $x $y } | ForEach-Object { $_.m2 })) -join ',' }
  Kiem ((DtTaiK 22219 11823) -eq '8.3' -and (DtTaiK 25500 11000) -eq '' -and $dongK -match 'bo_khoang_thang=1 m2=(9|10)\.\d+@') `
    "Khoi cung 8(i) nha pho T1: P.101 cat o net bac dau mui ten x 23722, khoang thang duoi san lung khong vung (P.101=$(DtTaiK 22219 11823), khoang=$(DtTaiK 25500 11000), $([regex]::Match($dongK, 'bo_khoang_thang=\S+ m2=\S+').Value))"
  # 16/12 chieu khoi cung 9 (a)-(c) (cung lan chay): cua so *U73 / *U69 la ranh (P.103 21,11; bep + P.102 20,42), bac 3 net P.giat (dai bac ve P.giat 3,26),
  # block thang may layer THIET BI van doc cot + vach gieng (hanh lang phai 8,96), block dong bo net an + ranh cua qua ban le (hanh lang trai 15,5 cat o y 10942)
  # 21/12 (moc D 5b): P.giat 3,26 => 3,46 do luat 9 (g): day nap hop polyline 13966..14216 x 12343..13442 tua tuong hatch x 14216 chay tiep (goc lom) nen
  # khong bac cau 1,9 m xuong san; hoc 250 x 796 giua hop do va hop ky thuat X ben duoi khong co tuong o x 13966 => thuoc P.giat (anh moc_D/p_nhapho.png)
  $mk = @($vk | ForEach-Object { $_.m2 })
  Kiem (($mk -contains 21.11) -and ($mk -contains 20.42) -and ((DtTaiK 13516 12152) -eq '') -and $dongK -match 'bo_phong_giat=1 m2=3\.5 ' -and ($mk -contains 8.96) -and ($mk -contains 15.5)) `
    "Khoi cung 9 (a)-(c) nha pho T1: P.103 21,11 / bep+P.102 20,42 / P.giat 3,46 khong vung (24/12) / hanh lang phai 8,96 / trai 15,5 (co: $(($mk | Sort-Object) -join ','))"
} else { 'BO    ban chep nha pho 07_CAD\04_KIEM_THU\file_cad_test\nha pho.dwg khong co' }
# 24/12 W1 PHONG GIAT + O X CO THANG (nguoi dung 24/12 "phong giat khong lay vung nha"; L5 (b) 02/12 "o X co thang o tang cao nhat: mot vung om ca thang"), ca hai cach nhan vung.
# Giat: day phong kin cao 4 m, rong 3,0 / 3,1 / 3,2 / 3,3 (P.GIAT, PHONG GIAT, GIAT LA, LAUNDRY: bo ca bon, bao chay va dau phun) / 3,4 MAY GIAT (nhan may) / 3,5 K.GIAT (kho giat, ban duyet co
#   dau bao) / 3,6 GIA TREO (bo dau + khoang trang cung bat dau bang GIAT) / 5,0 P.GIAT + PHONG KHACH chung mot mat (khong tach duoc: giu, vao can_soat): con 13,6 / 14 / 14,4 / 20.
# O X (quet mot tang, canh phong 4 x 4): 'thang' 3,6 x 2,7 co 13 bac 0,7 m sat mot canh = 9,72 tron o, khong khoet; ca am: 'trong' cung o khong thang, 'gieng' 2 x 2 m, 'buong' 2,6 x 4 m hai ve
#   phu het be ngang (buong thang) deu khong vung.
# Soat 24/12: day phong thu hai rong 3,7 SANH + GIAT CAP TRAN (giat cap, khong phai giat do: giu) / 3,8 BEP + GIAT (giu, vao can_soat) / 3,9 "GIAAT COAT" ma VNI (giat cot: giu) / 4,1 GIAT CAP khong dau (giu) /
#   4,2 "GIAET UUI" ma VNI va 4,3 GIAT + MAY GIAT va 4,4 P.GIAT + COS -0.05 + GACH 300x300 (ghi chu cao do, vat lieu khong phai ten) va 4,5 P.GIAT + DT: 4,5 m2 + SAN -50 va 4,6 P.GIAT + CUA D3 (phong giat: bo, khong can_soat) / 4,7 P.GIAT + BEP 12,5 m2 (giu, vao can_soat): con 14,8 / 15,2 / 15,6 / 16,4 / 18,8. O X: 2,4 x 3,6 ve 0,9 m (canh o khong phai bac) = 8,64 tron o; 2,7 x 3,6 ve 1,7 m chiem 54 % o = buong thang, khong
#   vung, khong in o_x_co_thang; o X 3,6 x 2,7 co thang + sanh thang 3,6 x 4,5 sau lan can (khu 8d): khong hai vung nao chong nhau, moi cho chi in mot lan.
function W1Hcn($x0, $y0, $x1, $y1) { "{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":[[$x0,$y0],[$x1,$y0],[$x1,$y1],[$x0,$y1]]}" }
function W1Net($x0, $y0, $x1, $y1) { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$x0,$y0],[$x1,$y1]]}" }
function W1Chu($x, $y, $t) { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$x,$y],`"t`":`"$t`",`"cao`":200,`"can`":`"giua`"}" }
function W1OX($x, $w, $h) { "$(W1Hcn ($x - 200) -200 ($x + $w + 200) ($h + 200)),$(W1Hcn $x 0 ($x + $w) $h),$(W1Hcn ($x + $w + 800) -200 ($x + $w + 5200) 4200),$(W1Hcn ($x + $w + 1000) 0 ($x + $w + 5000) 4000),$(W1Net $x 0 ($x + $w) $h),$(W1Net $x $h ($x + $w) 0)" }
$gW = '\u1eb6'; $x = 0; $opW = @()
foreach ($c in @(3000, "P.GI${gW}T"), @(3100, "PH\u00d2NG GI${gW}T"), @(3200, "GI${gW}T L\u00c0"), @(3300, 'LAUNDRY'), @(3400, "M\u00c1Y GI${gW}T"), @(3500, "K.GI${gW}T"), @(3600, 'GI\u00c1 TREO'), @(5000, "P.GI${gW}T")) {
  $opW += (W1Hcn $x 0 ($x + $c[0]) 4000), (W1Chu ($x + 1500) 2500 $c[1]); $x += $c[0] + 200 }
$opW += (W1Hcn -200 -200 $x 4200), (W1Chu ($x - 1800) 1000 'PHONG KHACH')
$opW += (W1OX 100000 3600 2700), ((0..12 | ForEach-Object { W1Net (100250 + 250 * $_) 1900 (100250 + 250 * $_) 2600 }) -join ',')
$opW += (W1OX 200000 3600 2700), (W1OX 300000 2000 2000), (W1OX 400000 2600 4000), ((0..8 | ForEach-Object { W1Net 400000 (800 + 280 * $_) 401200 (800 + 280 * $_); W1Net 401400 (800 + 280 * $_) 402600 (800 + 280 * $_) }) -join ',')
$opW += foreach ($c in @(-1000, 32000, '"ma":"BC_KHOI"'), @(-1000, 32000, '"ma":"SPR_DAU_DOWN","s":3.6'), @(99000, 109000, '"ma":"BC_KHOI"'), @(199000, 209000, '"ma":"BC_KHOI"'), @(299000, 308000, '"ma":"BC_KHOI"'), @(399000, 408000, '"ma":"BC_KHOI"')) {
  $h = "[$($c[0]),-1000,$($c[1]),6000]"; foreach ($k in 'khoi', 'cu') { "{`"op`":`"rai_phong`",$($c[2]),`"cach`":`"$k`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_*`",`"hop`":$h}" } }
$x = 500000
foreach ($c in @(3700, "S\u1ea2NH", "GI\u1eacT C\u1ea4P TR\u1ea6N 200"), @(3800, "B\u1ebeP", "GI${gW}T"), @(3900, "GIA\u00c4T CO\u00c1T -50"), @(4100, 'GIAT CAP TRAN'), @(4200, "GIA\u00cbT U\u00dbI"), @(4300, "GI${gW}T", "M\u00c1Y GI${gW}T"), @(4400, "P.GI${gW}T", 'COS -0.05', "G\u1ea0CH 300x300"),
  @(4500, "P.GI${gW}T", 'DT: 4,5 m2', 'S\u00c0N -50'), @(4600, "P.GI${gW}T", 'C\u1eecA D3'), @(4700, "P.GI${gW}T", 'B\u1ebeP 12,5 m2')) {
  $opW += (W1Hcn $x 0 ($x + $c[0]) 4000), (W1Chu ($x + 1800) 2800 $c[1]); if ($c[2]) { $opW += W1Chu ($x + 1800) 1500 $c[2] }; if ($c[3]) { $opW += W1Chu ($x + 1800) 800 $c[3] }; $x += $c[0] + 200 }
$opW += (W1Hcn 499800 -200 $x 4200), (("$(W1OX 600000 2400 3600),$(W1OX 700000 2700 3600)") -replace '"l":"0"', '"l":"TUONG"'), ((0..11 | ForEach-Object { W1Net 600000 (200 + 280 * $_) 600900 (200 + 280 * $_); W1Net 700000 (200 + 280 * $_) 701700 (200 + 280 * $_) }) -join ',')
$opW += (W1Hcn 799800 -200 803800 7460), (W1Hcn 800000 0 803600 7260), (W1Hcn 804400 -200 808800 4200), (W1Hcn 804600 0 808600 4000), (W1Net 800000 0 803600 2700), (W1Net 800000 2700 803600 0), (W1Hcn 800000 2700 803600 2760),
  ((0..12 | ForEach-Object { W1Net (800250 + 250 * $_) 1900 (800250 + 250 * $_) 2600 }) -join ','), ((0..9 | ForEach-Object { W1Net 802200 (3300 + 300 * $_) 803400 (3300 + 300 * $_) }) -join ',')
$opW += foreach ($c in @(499000, 545500), @(599000, 609000), @(699000, 709000), @(799000, 810000)) { $h = "[$($c[0]),-1000,$($c[1]),8500]"; foreach ($k in 'khoi', 'cu') { "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"cach`":`"$k`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_*`",`"hop`":$h}" } }
"{`"ops`":[$($opW -join ',')]}" | Set-Content -Encoding ascii "$T\w1.json"
# 27/12 CHO KHONG DUOC CO VUNG (6 ho so that): day o kin cao 4 m. Bo: BE NUOC 3,0 / BE PCCC 3,1 / HAM PHAN 3,2 / HO GA 2,0 (8 m2) / SAN SAU 3,7 / SAN MAI 3,8 / F.WC 3,9. Giu: BE TU HOAI 3,3 = 13,2 (be duoi san, can_soat) / BE BOI 3,4 = 13,6 /
#   BE NUOC + P. BOM 3,5 = 14 / HO GA trong san lon 3,6 = 14,4 (can_soat) / SAN THUONG 4,2 = 16,8 (can_soat). San (16 m2) thong qua o mo 2 m khong cua sang o khong ten 18 + 0,4 m2 (o mo): san bo, o kia giu; tu chon cach thi co dau soat.
# Ram ve bang hai hatch net song song soi guong 12 x 1,5 m, buoc 400 (nha 12 x 8,2): 'phong' ram sau tuong: bo, con sanh 60; 'chung' ram trong ham, canh kia la lan can: bo, con 62,4; 'son' khong lan can (vach son): giu 98,4; 'song' hai hatch cung goc va 'ten' co ten phong
#   (san lat chu V): giu 36 + 60. Goc 0; xoay 20 (30 thi hatch thanh 135 do = hatch tuong); lat guong; 'khuat' 18 chu V polyline net khuat buoc 600,2 (ve lech): bo, con 60; 'trung' nhu khuat ma ve hai lan net lien + net khuat: con 60; 'showroom' lat guong: giu 36 + 60. Dap an tinh tay.
# 27/12 vong 2: nha ong 4 phong 24 m2, SAN SAU 5 x 3, BEP 18 sau san: BEP con vung (nam ngang, xoay 90). Ten: BE DU TRU, BE XU LY, BE TACH MO, SAN SAU (S=12m2), SAN TRUOC NHA, P.WC, NAM WC bo; BE NUOC NGAM 14,8, SAN PHOI 15,2 giu va can_soat; KHO 15,6;
#   BE NUOC 5 x 4 co o mo 1 m khong ky hieu cua: giu 20, can_soat. BEP mo suot ra SAN SAU: giu 40 (doc) va 40,8 (ngang), can_soat. SAN MAI 17 x 12 (qua nguong): giu 204, can_soat. Xuong mai keo 48 x 20 chi co chu HO GA: van ghi_khoang, giu vung.
#   Hai PHONG HOC 56 m2, hanh lang ben 2 m sau lan can co chu HO GA: chu ho ga khong phai ten phong, hanh lang khong vung.
$x = 0; $opB = @()
foreach ($c in @(3000, "B\u1ec2 N\u01af\u1edaC 16m3"), @(3100, "B\u1ec2 PCCC 24m3"), @(3200, "H\u1ea6M PH\u00c2N"), @(3300, "B\u1ec2 T\u1ef0 HO\u1ea0I"), @(2000, "H\u1ed0 GA"), @(3700, "S\u00c2N SAU"), @(3800, "S\u00c2N M\u00c1I"), @(3900, 'F.WC'), @(3400, "B\u1ec2 B\u01a0I"),
  @(3500, "B\u1ec2 N\u01af\u1edaC + P. B\u01a0M"), @(3600, "H\u1ed0 GA"), @(4200, "S\u00c2N TH\u01af\u1ee2NG")) { $opB += (W1Hcn $x 0 ($x + $c[0]) 4000), (W1Chu ($x + $c[0] / 2) 2500 $c[1]); $x += $c[0] + 200 }
$opB += (W1Hcn -200 -200 $x 4200), (W1Hcn 99800 -200 108900 4200), (W1Chu 102000 2500 "S\u00c2N SAU"),
  '{"op":"net","l":"TUONG","kin":true,"p":[[100000,0],[104000,0],[104000,1000],[104200,1000],[104200,0],[108700,0],[108700,4000],[104200,4000],[104200,3000],[104000,3000],[104000,4000],[100000,4000]]}'
function RamP($i, [double]$x, [double]$y) { $d = 200000 + 40000 * $i; if ($i -in 5, 9) { return @(($d + 15000 - $x), $y) }; if ($i -notin 4, 30, 31) { return @(($d + $x), $y) }; @([Math]::Round($d + 10000 + $x * [Math]::Cos([Math]::PI / 9) - $y * [Math]::Sin([Math]::PI / 9), 3), [Math]::Round($x * [Math]::Sin([Math]::PI / 9) + $y * [Math]::Cos([Math]::PI / 9), 3)) }
function RamHcn($i, $x0, $y0, $x1, $y1) { "{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":[" + ((@(@($x0, $y0), @($x1, $y0), @($x1, $y1), @($x0, $y1)) | ForEach-Object { "[$((RamP $i $_[0] $_[1]) -join ',')]" }) -join ',') + ']}' }
function RamHat($i, $y0, $goc) { @('-HATCH', 'P', 'U', $goc, '400', 'N', 'W', 'N') + @(@(@(0, $y0), @(12000, $y0), @(12000, ($y0 + 1500)), @(0, ($y0 + 1500))) | ForEach-Object { (RamP $i $_[0] $_[1]) -join ',' }) + @('C', '', '') }
$hatB = @('-LAYER', 'M', 'NETKHUAT', 'L', 'HIDDEN', '', 'S', '0', '', 'OSMODE', '0', '_.ZOOM', 'W', '190000,-5000', '620000,20000')
foreach ($i in 0..9) { # 0 phong, 1 chung, 2 song, 3 ten, 4 phong xoay 20, 5 phong lat guong, 6 khuat, 7 son, 8 trung, 9 showroom lat guong
  $opB += RamHcn $i -200 -200 12200 8400
  if ($i -in 1, 7) { $opB += RamHcn $i 0 0 12000 8200 } else { $opB += (RamHcn $i 0 0 12000 3000), (RamHcn $i 0 3200 12000 8200) }
  if ($i -eq 1) { $opB += '{"op":"net","l":"LANCAN","p":[[240000,3000],[252000,3000]]}' }; if ($i -eq 3) { $opB += W1Chu 326000 1000 'PHONG HOC 1' }; if ($i -eq 9) { $opB += W1Chu 569000 1000 'SHOWROOM' }
  if ($i -in 6, 8) { $d = 200500 + 40000 * $i; $opB += foreach ($l in @('NETKHUAT', 'RAM')[0..[int]($i -eq 8)]) { 0..17 | ForEach-Object { "{`"op`":`"net`",`"l`":`"$l`",`"p`":[[$($d + 600 + 600.2 * $_),20],[$($d + 600.2 * $_),1500],[$($d + 600 + 600.2 * $_),2980]]}" } }; continue }
  $q = @(20, 0)[[int]($i -ne 4)]; $hatB += (RamHat $i 0 (105 + $q)) + (RamHat $i 1500 $(if ($i -eq 2) { 105 } else { 75 + $q })) }
$x = 700000; $y = 0; foreach ($c in @(4800, "P. KH\u00c1CH"), @(4800, "P. NG\u1ee6 1"), @(4800, "P. NG\u1ee6 2"), @(4800, "P. NG\u1ee6 3"), @(3000, "S\u00c2N SAU"), @(3600, "B\u1ebeP")) {
  $opB += (W1Hcn $x 0 ($x + $c[0]) 5000), (W1Chu ($x + $c[0] / 2) 2500 $c[1]), (W1Hcn 740000 $y 745000 ($y + $c[0])), (W1Chu 742500 ($y + $c[0] / 2) $c[1]); $x += $c[0] + 200; $y += $c[0] + 200 }
$opB += (W1Hcn 699800 -200 $x 5200), (W1Hcn 739800 -200 745200 $y); $x = 780000
foreach ($c in @(3000, "B\u1ec2 D\u1ef0 TR\u1eee N\u01af\u1edaC"), @(3100, "B\u1ec2 X\u1eec L\u00dd N\u01af\u1edaC TH\u1ea2I"), @(3200, "B\u1ec2 T\u00c1CH M\u1ee0"), @(3300, "S\u00c2N SAU (S=12m2)"), @(3400, "S\u00c2N TR\u01af\u1edaC NH\u00c0"), @(3500, 'P.WC'), @(3600, 'NAM WC'),
  @(3700, "B\u1ec2 N\u01af\u1edaC NG\u1ea6M"), @(3800, "S\u00c2N PH\u01a0I"), @(3900, "B\u1ed2N N\u01af\u1edaC N\u00d3NG"), @(2900, "B\u1ed2N N\u01af\u1edaC PCCC")) { $opB += (W1Hcn $x 0 ($x + $c[0]) 4000), (W1Chu ($x + $c[0] / 2) 2500 $c[1]); $x += $c[0] + 200 }
$opB += (W1Hcn 779800 -200 $x 4200), '{"op":"net","l":"TUONG","kin":true,"p":[[839800,-200],[842000,-200],[842000,0],[840000,0],[840000,4000],[845000,4000],[845000,0],[843000,0],[843000,-200],[845200,-200],[845200,4200],[839800,4200]]}', (W1Chu 842500 2500 "B\u1ec2 N\u01af\u1edaC"),
  (W1Hcn 879800 -200 885200 8200), (W1Hcn 880000 0 885000 8000), (W1Chu 882500 2000 "B\u1ebeP + \u0102N"), (W1Chu 882500 6500 "S\u00c2N SAU"), (W1Hcn 889800 -200 898360 5200), (W1Hcn 890000 0 898160 5000), (W1Chu 892000 2500 "B\u1ebeP + \u0102N"), (W1Chu 896500 2500 "S\u00c2N SAU"),
  (W1Hcn 919800 -200 937200 12200), (W1Hcn 920000 0 937000 12000), (W1Chu 928500 6000 "S\u00c2N M\u00c1I"),
  (W1Hcn 1019800 -2300 1020000 7200), (W1Hcn 1036200 -2300 1036400 7200), (W1Hcn 1028000 0 1028200 7000), (W1Hcn 1020000 7000 1036200 7200), (W1Hcn 1020000 -200 1020600 0), (W1Hcn 1021600 -200 1028800 0), (W1Hcn 1029800 -200 1036200 0),
  '{"op":"net","l":"LANCAN","p":[[1020000,-2300],[1036200,-2300]]},{"op":"net","l":"LANCAN","p":[[1020000,-2200],[1036200,-2200]]}', (W1Chu 1024000 3500 'PHONG HOC 1'), (W1Chu 1032000 3500 'PHONG HOC 2'), (W1Chu 1028000 -1300 "H\u1ed0 GA")
$opB += foreach ($c in (@(@(-1000, 46000), @(99000, 110000)) + @(0..9 | ForEach-Object { , @((199000 + 40000 * $_), (226000 + 40000 * $_)) }) + @(@(699000, 730000), @(739000, 746000), @(779000, 821000), @(839000, 846000), @(879000, 900000), @(919000, 938000), @(1019000, 1037500)))) { $h = "[$($c[0]),$(@(-1000, -3000)[[int]($c[0] -eq 1019000)]),$($c[1]),28000]"; foreach ($k in 'khoi', 'cu') { "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"cach`":`"$k`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_*`",`"hop`":$h}" } }
$opB += '{"op":"rai_phong","ma":"BC_KHOI","hop":[99000,-1000,110000,15000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[99000,-1000,110000,15000]}'
$opB += (W1Hcn 959800 -200 1008200 20200), (W1Hcn 960000 0 1008000 20000), ((0..6 | ForEach-Object { $c0 = [Math]::Max(960000, 959850 + 8000 * $_); $c1 = [Math]::Min(1008000, 960150 + 8000 * $_); (W1Hcn $c0 0 $c1 300), (W1Hcn $c0 19700 $c1 20000) }) -join ',').Replace('TUONG', 'COT'), (W1Chu 980000 10000 "H\u1ed0 GA"), '{"op":"rai_phong","ma":"BC_KHOI","loai_tran":"MaiKeo","h":6,"hop":[959000,-1000,1009000,21000],"chi_vung":true},{"op":"doc","gi":"vung","hop":[959000,-1000,1009000,21000]}'
"{`"ops`":[$($opB -join ',')]}" | Set-Content -Encoding ascii "$T\w1b.json"
# 27/12 vong 3, goi w1c (hai nguoi soat ban ghep), dap an tinh tay. San: hai khoi KHO 12 x 5 = 60 hai ben SAN TRONG 12 x 6 = 72, nha BAO VE 5 x 4 = 20 cach 5 m: moc 20 % cua cum lay tung khoi, khong cong qua san. Ram chu V buoc 600 (canh nga 1000: nga 600 thi xoay 20 mot canh gan thang dung, RamDoc khong nhan) trong o 12 x 3 canh phong 12 x 5 = 60,
#   xoay 20 (RamP so 30, 31), net lien va net khuat: phong khong bi khoet. Phong truoc 5 x 12 chi co chu SAN TRUOC: bo theo san nhung co dau soat, BEP 5 x 4 = 20 con; hinh nguoc SAN SAU 5 x 3 mot cua: khong dau soat. Hai tang 12,4 x 9,8: tang 2 phong 5 x 3,8 co hai net cheo thut 100 va
#   cua lua (XLon), tang 1 cho do la phong khong ten = 19: mat thi phai co dau soat; con 22,3 (hanh lang) / 22,8 / 23,6 / 27,4 moi tang. sua xoay 90 block chi co XLINE va chu nhat 900 x 35: quanh tam (1300450; 500017,5) cua chinh no, hop thanh 35 x 900.
function W1cO($x, $o) { ($o | ForEach-Object { W1Hcn ($x + $_[0]) $_[1] ($x + $_[2]) $_[3] }) -join ',' }
function W1cCua($x, $y, $w, $vx, $vy) { "{`"op`":`"cua`",`"p`":[$x,$y],`"w`":$w,`"ve`":[$vx,$vy],`"mo`":`"trai`"}" }
function W1cTang($x, $ten, $o) { "$(W1cO $x ($o + @(@(-200, -200, 12600, 0), @(-200, 9800, 12600, 10000), @(-200, 0, 0, 4300), @(-200, 5300, 0, 9800), @(12400, 0, 12600, 9800), @(10000, 3800, 12400, 4000), @(0, 5800, 1000, 6000), @(2000, 5800, 9000, 6000), @(10000, 5800, 12400, 6000), @(6000, 6000, 6200, 9800), @(5000, 0, 5200, 3800)))),$(W1cCua ($x - 100) 4800 1000 ($x + 1000) 4800),$(W1cCua ($x + 9500) 3900 1000 ($x + 9500) 3000),$(W1cCua ($x + 1500) 5900 1000 ($x + 1500) 7000),$(W1cCua ($x + 9500) 5900 1000 ($x + 9500) 7000),$(W1Chu ($x + 3000) 8000 "P. NG\u1ee6 1"),$(W1Chu ($x + 9000) 8000 "P. NG\u1ee6 2"),$(W1Chu ($x + 9000) 1900 "V\u0102N PH\u00d2NG"),$(W1Chu ($x + 6200) -1500 $ten)" }
$opC = @((W1cO 1100000 @(@(-200, -200, 12200, 16600), @(0, 0, 12000, 5000), @(0, 5200, 12000, 11200), @(0, 11400, 12000, 16400), @(17200, -200, 22600, 4200), @(17400, 0, 22400, 4000))), (W1Chu 1106000 2500 'KHO'), (W1Chu 1106000 8200 "S\u00c2N TRONG"), (W1Chu 1106000 13900 'KHO'), (W1Chu 1119900 2000 "B\u1ea2O V\u1ec6"))
foreach ($i in 30, 31) { $opC += (RamHcn $i -200 -200 12200 8400), (RamHcn $i 0 0 12000 3000), (RamHcn $i 0 3200 12000 8200); $opC += 0..17 | ForEach-Object { "{`"op`":`"net`",`"l`":`"$(('RAM', 'NETKHUAT')[$i - 30])`",`"p`":[" + ((@(@((1000 + 600 * $_), 20), @((600 * $_), 1500), @((1000 + 600 * $_), 2980)) | ForEach-Object { "[$((RamP $i $_[0] $_[1]) -join ',')]" }) -join ',') + ']}' } }
$opC += (W1cO 1150000 @(@(-200, -200, 5200, 16400), @(0, 0, 5000, 12000), @(0, 12200, 5000, 16200))), (W1Chu 1152500 1600 "S\u00c2N TR\u01af\u1edaC"), (W1Chu 1152500 14200 "B\u1ebeP"),
  (W1cO 1200000 @(@(-200, -200, 5200, 0), @(-200, 0, 0, 7200), @(5000, 0, 5200, 7200), @(-200, 7200, 5200, 7400), @(0, 4000, 2000, 4200), @(2900, 4000, 5000, 4200))), (W1cCua 1202450 4100 900 1202450 3000), (W1Chu 1202500 1600 "B\u1ebeP"), (W1Chu 1202500 5900 "S\u00c2N GI\u1eeeA"),
  (W1cTang 1250000 "M\u1eb6T B\u1eb0NG T\u1ea6NG 1" @(@(0, 3800, 1200, 4000), @(2200, 3800, 9000, 4000))), (W1cCua 1251700 3900 1000 1251700 3000), (W1cTang 1282000 "M\u1eb6T B\u1eb0NG T\u1ea6NG 2" @(@(0, 3800, 1000, 4000), @(2400, 3800, 9000, 4000))),
  ((60, 90, 110, 140 | ForEach-Object { W1Net 1283000 (3800 + $_) 1284400 (3800 + $_) }) -join ',').Replace('"l":"0"', '"l":"CUADI"'), "$(W1Net 1282100 100 1286900 3700),$(W1Net 1282100 3700 1286900 100)".Replace('"l":"0"', '"l":"NETMANH"')
$opC += foreach ($c in @(1099000, -1000, 1124000), @(1399000, -1000, 1426000), @(1439000, -1000, 1466000), @(1149000, -1000, 1157000), @(1199000, -1000, 1207000), @(1249000, -3000, 1296000)) { $h = "[$($c -join ','),18000]"; foreach ($k in @('khoi', 'cu')[0..[int]($c[0] -ne 1249000)]) { "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"cach`":`"$k`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_*`",`"hop`":$h}" } }
"{`"ops`":[$($opC -join ','),{`"op`":`"sua`",`"l`":`"W1CXL`",`"xoay`":90},{`"op`":`"doc`",`"gi`":`"dt`",`"l`":`"W1CXL`"}]}" | Set-Content -Encoding ascii "$T\w1c.json"
$blkC = '(entmake (quote ((0 . "BLOCK") (2 . "CUAXL") (70 . 0) (10 0.0 0.0 0.0))))', '(entmake (quote ((0 . "XLINE") (100 . "AcDbEntity") (8 . "0") (100 . "AcDbXline") (10 0.0 0.0 0.0) (11 1.0 0.0 0.0))))',
  '(entmake (quote ((0 . "LWPOLYLINE") (100 . "AcDbEntity") (8 . "0") (100 . "AcDbPolyline") (90 . 4) (70 . 1) (10 0.0 0.0) (10 900.0 0.0) (10 900.0 35.0) (10 0.0 35.0))))', '(entmake (quote ((0 . "ENDBLK"))))', '(entmake (quote ((0 . "INSERT") (2 . "CUAXL") (8 . "W1CXL") (10 1300000.0 500000.0 0.0))))'
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\w1.dwg`"", 'PCCC_SPEC', "$T\w1.json", '_.ERASE', 'ALL', '') + $hatB + @('PCCC_SPEC', "$T\w1b.json") + $blkC + @('PCCC_SPEC', "$T\w1c.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbw1.scr"
$pw1 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbw1.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbw1.out.txt"
if (-not $pw1.WaitForExit(120000)) { Stop-Process -Id $pw1.Id -Force; throw "accoreconsole qua 2 phut (W1): $T\kbw1.out.txt" }
$kw1 = DocKq 'w1'
$mW = @(if ($kw1) { $kw1.doc | ForEach-Object { (@($_.ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ',') } })
$dW = @(if ($kw1) { $kw1.rai | ForEach-Object { $_.dong -join ' ' } })
Kiem ($mW.Count -eq 20 -and (@($mW[0..3] | Select-Object -Unique) -join '|') -eq '13.6,14,14.4,20' -and @($dW[0..3] | Where-Object { $_ -match 'bo_phong_giat=4 m2=12,12\.4,12\.8,13\.2 @' -and $_ -match 'can_soat=1: 20@' -and $_ -notmatch 'ten_khong_vung' }).Count -eq 4) `
  "W1 phong giat (P. / PHONG / GIAT LA / LAUNDRY) khong vung, may giat, kho giat, gia treo, phong chung co ten khac giu vung; bao chay khoi | cu, dau phun khoi | cu (co: $($mW[0..3] -join ' | '))"
Kiem ($mW.Count -eq 20 -and $mW[4] -eq '9.7,16' -and $mW[5] -eq '9.7,16' -and @($dW[4..5] | Where-Object { $_ -match 'o_x_co_thang=1 ' -and $_ -notmatch 'khoet_thang=' }).Count -eq 2) `
  "W1 o X 3,6 x 2,7 m co thang, quet mot tang: mot vung tron o 9,7 m2, khong khoet thang (khoi $($mW[4]); cu $($mW[5]))"
Kiem ($mW.Count -eq 20 -and (@($mW[6..11] | Select-Object -Unique) -join '|') -eq '16' -and ($dW[6..11] -join ' ') -notmatch 'o_x_co_thang=') `
  "W1 o X khong thang, gieng 2 x 2 m, buong thang hai ve co dau X: khong vung (khoi | cu: $($mW[6..11] -join ' | '))"
Kiem ((@($mW[12..13] | Select-Object -Unique) -join '|') -eq '14.8,15.2,15.6,16.4,18.8' -and @($dW[12..13] | Where-Object { $_ -match 'bo_phong_giat=5 m2=16\.8,17\.2,17\.6,18,18\.4 @' -and $_ -match 'can_soat=2: 15\.2@[^;]*; 18\.8@' }).Count -eq 2) `
  "W1 giat cap, giat cot (co dau, VNI, khong dau) khong phai phong giat; BEP + GIAT giu vung va bao can_soat; P.GIAT + ghi chu cao do, gach, dien tich, san, cua khong vung, khong can_soat; P.GIAT + BEP 12,5 m2 giu vung (khoi | cu: $($mW[12..13] -join ' | '))"
Kiem ((@($mW[14..15] | Select-Object -Unique) -join '|') -eq '8.6,16' -and (@($mW[16..17] | Select-Object -Unique) -join '|') -eq '16' -and ($dW[16..17] -join ' ') -notmatch 'o_x_co_thang=') `
  "W1 o X rong 2,4 m co thang: mot vung tron o; thang chiem 54 % o X: buong thang, khong vung, khong in o_x_co_thang (khoi | cu: $($mW[14..17] -join ' | '))"
Kiem ($mW[18] -eq '16,26.1' -and $mW[19] -eq '9.7,12.4,16' -and $dW[18] -match 'khu_x_8d=' -and $dW[18] -notmatch 'o_x_co_thang=' -and $dW[18] -match 'sanh_thang_bo_vun=1 ' -and $dW[18] -notmatch 'bo_mat_hep=') `
  "W1 o X co thang + sanh thang sau lan can: khu 8d mot vung, khong vung nao chong vung nao, mat vun chi in mot lan (khoi $($mW[18]); cu $($mW[19]))"
$kw1b = DocKq 'w1b'
$mB = @(if ($kw1b) { $kw1b.doc | ForEach-Object { (@($_.ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ',') } })
$dB = @(if ($kw1b) { $kw1b.rai | ForEach-Object { $_.dong -join ' ' } })
Kiem ($mB.Count -eq 40 -and (@($mB[0..1] | Select-Object -Unique) -join '|') -eq '13.2,13.6,14,14.4,16.8' -and @($dB[0..1] | Where-Object { $_ -match 'bo_be=4 m2=12,12\.4,12\.8,8 @' -and $_ -match 'bo_khu_ten=2 ' -and $_ -match 'can_soat=3: ' -and $_ -match ' 13\.2@' -and $_ -match '14\.4@' -and $_ -match '16\.8@[^;]* s\u00e2n th\u01b0\u1ee3ng' }).Count -eq 2) `
  "W1b be nuoc, be PCCC, ham phan, ho ga, san sau, san mai, F.WC khong vung; be tu hoai, be boi, be nuoc + phong bom, ho ga trong san lon, san thuong giu (khoi | cu: $($mB[0..1] -join ' | '))"
Kiem ($mB.Count -eq 40 -and $mB[38] -eq '18.4' -and $dB[38] -match ' 18\.4@[^;]* th\u00f4ng v\u1edbi s\u00e2n') "W1b o khong ten thong voi san khong qua cua: giu vung, co dau soat (tu: $($mB[38]))"
Kiem ($mB.Count -eq 40 -and (@($mB[4..5] + $mB[12..17] + $mB[20..21] | Select-Object -Unique) -join '|') -eq '60' -and (@($mB[6..7] | Select-Object -Unique) -join '|') -eq '62.4' -and (@($mB[8..11] + $mB[22..23] | Select-Object -Unique) -join '|') -eq '36,60' -and (@($mB[18..19] | Select-Object -Unique) -join '|') -eq '98.4' `
  -and @($dB[4..7] | Where-Object { $_ -match ' 36@[^;]* ram d\u1ed1c \(hatch' }).Count -eq 4) `
  "W1b ram doc hai hatch soi guong: khong vung, can_soat, ram trong ham sau lan can thi khoet; hai hatch cung goc, san chu V co ten, vach son giua ham thi giu; xoay 20, lat; chu V net khuat, ve trung net lien (co: $($mB[4..23] -join ' | '))"
Kiem ($mB.Count -eq 40 -and (@($mB[24..27] | Select-Object -Unique) -join '|') -eq '18,24,24,24,24') "W1b nha ong: BEP sau san giua nha con vung, san khong vung; nam ngang, xoay 90 (khoi | cu: $($mB[24..27] -join ' | '))"
Kiem ($mB.Count -eq 40 -and (@($mB[28..29] | Select-Object -Unique) -join '|') -eq '14.8,15.2,15.6' -and @($dB[28..29] | Where-Object { $_ -match 'bo_be=4 ' -and $_ -match 'bo_khu_ten=2 ' -and $_ -match 'can_soat=3: 14@[^;]* b. v. ch. WC[^;]*; 14\.8@[^;]*; 15\.2@' }).Count -eq 2) `
  "W1b ten be, san, WC viet khac: khong vung, P.WC 14 m2 co dau soat (co the la phong ngu nuot WC), NAM WC thi khong; be nuoc ngam, san phoi giu va can_soat (khoi | cu: $($mB[28..29] -join ' | '))"
Kiem ($mB.Count -eq 40 -and $mB[30] -eq '20' -and $dB[30] -match ' 20@[^;]* c\u00f3 ch\u1eef b\u1ec3' -and (@($mB[32..33] | Select-Object -Unique) -join '|') -eq '40,40.8' -and @($dB[32..33] | Where-Object { ([regex]::Matches($_, 'ph\u00f2ng th\u00f4ng v\u1edbi s\u00e2n')).Count -eq 2 }).Count -eq 2 `
  -and (@($mB[34..35] | Select-Object -Unique) -join '|') -eq '204' -and @($dB[34..35] | Where-Object { $_ -match ' 204@[^;]* s\u00e2n, s\u00e2n th\u01b0\u1ee3ng' }).Count -eq 2 -and (@($mB[36..37] | Select-Object -Unique) -join '|') -eq '56,56' -and $mB[39] -eq '960' -and $dB[39] -match 'ghi_khoang=6 ') `
  "W1b phong co chu be ma co o mo, bep mo suot ra san, san rong: giu vung, can_soat; xuong chi co chu ho ga van ghi khoang; hanh lang ben co chu ho ga khong thanh phong (co: $($mB[30..39] -join ' | '))"
$kw1c = DocKq 'w1c'
$mC = @(if ($kw1c) { $kw1c.doc | Select-Object -First 11 | ForEach-Object { (@($_.ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ',') } })
$dC = @(if ($kw1c) { $kw1c.rai | ForEach-Object { $_.dong -join ' ' } })
Kiem ($mC.Count -eq 11 -and (@($mC[0..1] | Select-Object -Unique) -join '|') -eq '20,60,60') "W1c nha nho 20 m2 cach hai khoi 60 m2 noi qua san kin: con vung, khong bi bo theo cum (khoi | cu: $($mC[0..1] -join ' | '))"
Kiem ($mC.Count -eq 11 -and (@($mC[2..5] | Select-Object -Unique) -join '|') -eq '60') "W1c ram chu V net lien, net khuat, nha xoay 20: phong canh ram con du 60 m2 (co: $($mC[2..5] -join ' | '))"
Kiem ($mC.Count -eq 11 -and (@($mC[6..7] | Select-Object -Unique) -join '|') -eq '20' -and @($dC[6..7] | Where-Object { $_ -match ' 60@115[0-5]\d\d\d,\d+ b\S+ v\S+ ch\S+ s\S+n:' }).Count -eq 2) "W1c phong truoc mot mat voi san truoc: bo theo san nhung co dau soat (khoi | cu: $($mC[6..7] -join ' | '))"
Kiem ($mC.Count -eq 11 -and (@($mC[8..9] | Select-Object -Unique) -join '|') -eq '20' -and @($dC[8..9] | Where-Object { $_ -match 'bo_khu_ten=1 ' -and $_ -notmatch ' b\S+ v\S+ ch\S+ s\S+n:' }).Count -eq 2) "W1c hinh nguoc: san sau 15 m2 mot cua: bo, khong dau soat (khoi | cu: $($mC[8..9] -join ' | '))"
Kiem ($mC.Count -eq 11 -and $mC[10] -eq '22.3,22.3,22.8,22.8,23.6,23.6,27.4,27.4' -and $dC[10] -match ' 19@125[0-5]\d\d\d,\d+ t\S+ng tr\S+n c\S+ hai n\S+t ch\S+o') "W1c tang 2 co hai net cheo tren phong cua lua: phong tang 1 o do bo thi phai co dau soat (co: $($mC[10]))"
$xC = @(if ($kw1c) { @($kw1c.doc)[11].ds })
Kiem ($xC.Count -eq 1 -and (@($xC[0].hop | ForEach-Object { [Math]::Round([double]$_, 1) }) -join ',') -eq '1300432.5,499567.5,1300467.5,500467.5') "W1c sua xoay 90 block co XLINE: quanh tam cua chinh no (hop: $($xC[0].hop -join ','))"
# 16/12 toi khoi cung 9 (g)-(h) (karaoke HA1 L1, mau tay 08/12): nap khong tu do khong bac cau (tuong VIP 14/15 hatch xuyen qua tuong hanh lang; mau tuong
# 100 x 200 giua cot va cua o goc trong chu L); be rong dai dau khoi lay nho nhat (giua dai, giua hai lan) => loi 1,9 m + khoang 2,1 m sau hang cot khong la sanh 8c
$kab = Get-ChildItem -LiteralPath "$GOC_DL\07_CAD\04_KIEM_THU\file_cad_test" -Filter '*KARAOKE*1 20-12.dwg' -ErrorAction SilentlyContinue | Select-Object -First 1
if ($kab) {
  Copy-Item -LiteralPath $kab.FullName "$T\kal1.dwg"
  '{"ops":[{"op":"rai_phong","ma":"BC_KHOI","hop":[144459.03,21071.71,174059.03,44271.71],"cach":"khoi","chi_vung":true},{"op":"doc","gi":"vung","hop":[144459.03,21071.71,174059.03,44271.71]}]}' | Set-Content -Encoding ascii "$T\kal1.json"
  (@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\kal1.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkal1.scr"
  $pkl = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\kal1.dwg`" /s `"$T\kbkal1.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkal1.out.txt"
  if (-not $pkl.WaitForExit(300000)) { Stop-Process -Id $pkl.Id -Force; throw "accoreconsole qua 5 phut (karaoke L1): $T\kbkal1.out.txt" }
  $kkl = DocKq 'kal1'
  $ml = @(if ($kkl -and $kkl.doc) { @($kkl.doc[0].ds) | ForEach-Object { [double]$_.m2 } })
  Kiem ($ml.Count -eq 14 -and ($ml -contains 44.1) -and ($ml -contains 34.56) -and ($ml -contains 23.96) -and ($ml -contains 17.33)) `
    "Khoi cung 9 (g)-(h) karaoke HA1 L1: 14 vung khop mau tay, hanh lang tren 44,1 / duoi 34,56 toi tuong dau, dai trai 23,96 / phai 17,33 (truoc: 12 vung, V1 106,45) (co: $(($ml | Sort-Object) -join ','))"
} else { 'BO    ban karaoke HA1 07_CAD\04_KIEM_THU\file_cad_test\*KARAOKE*1 20-12.dwg khong co' }
# 21/12 khoi cung 9 (g) ca dung (review moc D, NEN SUA 3), moi nha 20 x 10 m tuong kin: A goc lom = tuong 100 noi tuong 200 lech nhau (chung mat y 5000),
# hai nap deu khong bac cau doc mat tuong kia (tat 9 (g): 95,04 / 93,06); B hai goc phang = vach 100 ve xuyen qua tuong hanh lang 200, nap tren mat xa
# khong bac cau ngang hanh lang (tat 9 (g): 47 + 46,06); C goc chu L o goc ho (CHAN 1, OGocL): nhanh ngang 100 + nhanh dung 200 ve 2 net, net ngoai khep
# o goc => nap nhanh day chi lap o goc, khong cau ngang hanh lang (truoc: 38,61 | 95,86); D goc chu L ma nhanh kia CHI CO NET (22/12, OGocNet): mau tuong
# 100 dai 400 tren cot + tai 100 dai 300 noi vao tuong 200 (net trong 200 < 0,3 m nen khong thanh khoi) => dau mau tuong chi lap o goc, khong cau 4,9 m ngang hanh lang (truoc: 41,44 | 93,9).
# 28/12 nguoi dung "Mot vung thoi" (hai phan thong nhau qua 1,5 m, khong tuong, khong cua): E, F, G, J, K, L (goc chu L doi goc, cot o goc, ho 2,0-3,9 m) doi tu hai vung sang mot. Tinh tay: E, K 19,8 x 4,7 + 2,0 x 5,1 = 103,26;
# F + 3,9 x 5,1 = 112,95; L 19,8 x 4,8 + 2,0 x 5,0 = 105,04; G 93,06 + 2,1 x 5,1 = 103,77 (cot loi ke thang); J = 12,44 + 76,32 cu.
# E..N (22/12): goc chu L phai GIU cau khi trong o co vat ve san (H, I); M, N la mat tuong chay
# suot, giua trong nen MOT vung (vach xuyen tuong hanh lang, cot nam trong tuong khong phai ma), nhanh dai 3,9 m = 1,95 lan mieng 2,0 m nen khong phai
# mieng hanh lang: 13,8 x 7,9 - 3,9 x 5,9 = 86,01. Ky vong tinh tu hinh hoc: phong + dai o mo (be day tuong x khoang giua hai nap).
# J sua dap an 23/12: 77,22 = 19,8 x 3,9 tinh ca dai 3,2 x 0,2 = 0,64 da nam trong 12,44 (hai vung chong nhau). Ranh theo mat hop ky thuat (nguoi dung 22/12):
# 77,22 - 2 hop 0,8 x 0,3 - dai giua hai hop 2,2 x 0,2 = 76,30; may 76,32 vi con hai mau thanh hop 0,1 x 0,1. No: 12,44 con gom long + thanh hop 2 x 0,5 x 0,2 (dung ra 12,24).
('{"ops":[{"op":"tuong","p":[[0,0],[20000,0],[20000,10000],[0,10000]],"kin":true},{"op":"net","l":"TUONG","kin":true,"p":[[100,5000],[10000,5000],[10000,5100],' +
 '[100,5100]]},{"op":"net","l":"TUONG","kin":true,"p":[[10000,4800],[19900,4800],[19900,5000],[10000,5000]]},' +
 '{"op":"tuong","p":[[30000,0],[50000,0],[50000,10000],[30000,10000]],"kin":true},{"op":"net","l":"TUONG","kin":true,"p":[[30100,5000],[49900,5000],[49900,5200],' +
 '[30100,5200]]},{"op":"net","l":"TUONG","kin":true,"p":[[40000,100],[40100,100],[40100,5200],[40000,5200]]},' +
 '{"op":"vung_tu_dong","p":[[5000,8000],[5000,2000]],"cach":"khoi","hop":[-500,-500,20500,10500]},' +
 '{"op":"vung_tu_dong","p":[[35000,8000],[45000,8000],[35000,2000],[45000,2000]],"cach":"khoi","hop":[29500,-500,50500,10500]},' +
 '{"op":"tuong","p":[[60000,0],[80000,0],[80000,10000],[60000,10000]],"kin":true},{"op":"net","l":"TUONG","p":[[60100,6000],[70200,6000]]},' +
 '{"op":"net","l":"TUONG","p":[[60100,5900],[70000,5900]]},{"op":"net","l":"TUONG","p":[[70000,100],[70000,5900]]},{"op":"net","l":"TUONG","p":[[70200,100],[70200,6000]]},' +
 '{"op":"vung_tu_dong","p":[[65000,8000],[75000,8000],[65000,3000]],"cach":"khoi","hop":[59500,-500,80500,10500]},' +
 '{"op":"tuong","p":[[90000,0],[110000,0],[110000,10000],[90000,10000]],"kin":true},{"op":"net","l":"TUONG","kin":true,"p":[[90100,5700],[100000,5700],[100000,100],' +
 '[100200,100],[100200,5900],[90100,5900]]},{"op":"net","l":"TUONG","kin":true,"p":[[100200,4300],[100500,4300],[100500,4600],[100200,4600]]},{"op":"net","l":"TUONG","p":[[100200,5100],[100500,5100]]},{"op":"net","l":"TUONG","p":[[100500,4600],[100500,5100]]},' +
 '{"op":"net","l":"TUONG","p":[[100200,5000],[100400,5000]]},{"op":"net","l":"TUONG","p":[[100400,4600],[100400,5000]]},' +
 '{"op":"vung_tu_dong","p":[[95000,8000],[105000,8000],[105000,2000],[95000,2000]],"cach":"khoi","hop":[89500,-500,110500,10500]},' +
 '{"op":"tuong","p":[[120000,0],[140000,0],[140000,10000],[120000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","p":[[120100,5200],[127000,5200],[127000,100]]},{"op":"net","l":"TUONG","p":[[120100,5000],[126900,5000],[126900,100]]},' +
 '{"op":"net","l":"TUONG","p":[[139900,5200],[129000,5200],[129000,100]]},{"op":"net","l":"TUONG","p":[[139900,5000],[129100,5000],[129100,100]]},' +
 '{"op":"vung_tu_dong","p":[[128000,2500],[130000,8000]],"cach":"khoi","hop":[119500,-500,140500,10500]},' +
 '{"op":"tuong","p":[[150000,0],[170000,0],[170000,10000],[150000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","p":[[150100,5200],[158100,5200],[158100,100]]},{"op":"net","l":"TUONG","p":[[150100,5000],[158000,5000],[158000,100]]},' +
 '{"op":"net","l":"TUONG","p":[[169900,5200],[162000,5200],[162000,100]]},{"op":"net","l":"TUONG","p":[[169900,5000],[162100,5000],[162100,100]]},' +
 '{"op":"vung_tu_dong","p":[[160000,2500],[160000,8000]],"cach":"khoi","hop":[149500,-500,170500,10500]},' +
 '{"op":"tuong","p":[[180000,0],[200000,0],[200000,10000],[180000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","p":[[180100,5200],[187000,5200],[187000,100]]},{"op":"net","l":"TUONG","p":[[180100,5000],[186900,5000],[186900,100]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[189000,4900],[189400,4900],[189400,5300],[189000,5300]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[189400,5000],[199900,5000],[199900,5200],[189400,5200]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[189100,100],[189300,100],[189300,4900],[189100,4900]]},' +
 '{"op":"vung_tu_dong","p":[[188000,2500],[190000,8000]],"cach":"khoi","hop":[179500,-500,200500,10500]},' +
 '{"op":"tuong","p":[[210000,0],[230000,0],[230000,10000],[210000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","p":[[210100,6000],[220100,6000],[220100,100]]},{"op":"net","l":"TUONG","p":[[210100,5800],[220000,5800],[220000,100]]},' +
 '{"op":"net","l":"TUONG","p":[[220100,5880],[229900,5880]]},{"op":"net","l":"TUONG","p":[[220100,5920],[229900,5920]]},' +
 '{"op":"vung_tu_dong","p":[[225000,8000],[225000,3000]],"cach":"khoi","hop":[209500,-500,230500,10500]},' +
 '{"op":"tuong","p":[[240000,0],[260000,0],[260000,10000],[240000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[240100,7200],[259900,7200],[259900,7400],[240100,7400]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[246800,6000],[247000,6000],[247000,7200],[246800,7200]]},' +
 '{"op":"net","l":"TUONG","p":[[240100,6000],[250200,6000],[250200,100]]},{"op":"net","l":"TUONG","p":[[240100,5900],[250000,5900],[250000,100]]},' +
 '{"op":"net","l":"TUONG","p":[[250100,6000],[250100,7200]]},' +
 '{"op":"vung_tu_dong","p":[[248500,6600],[255000,3000]],"cach":"khoi","hop":[239500,-500,260500,10500]},' +
 '{"op":"tuong","p":[[270000,0],[290000,0],[290000,10000],[270000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[270100,4000],[278000,4000],[278000,9900],[277800,9900],[277800,4200],[270100,4200]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[280000,4000],[289900,4000],[289900,4200],[280200,4200],[280200,9900],[280000,9900]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[277100,3700],[277400,3700],[277400,4000],[277100,4000]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[280600,3700],[280900,3700],[280900,4000],[280600,4000]]},' +
 '{"op":"net","l":"TUONG","p":[[277400,3700],[277900,3700],[277900,4000]]},{"op":"net","l":"TUONG","p":[[277400,3800],[277800,3800],[277800,4000]]},' +
 '{"op":"net","l":"TUONG","p":[[280600,3700],[280100,3700],[280100,4000]]},{"op":"net","l":"TUONG","p":[[280600,3800],[280200,3800],[280200,4000]]},' +
 '{"op":"vung_tu_dong","p":[[279000,7000],[273000,2000]],"cach":"khoi","hop":[269500,-500,290500,10500]},' +
 '{"op":"tuong","p":[[300000,0],[320000,0],[320000,10000],[300000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","p":[[300100,4800],[307000,4800],[307000,9900]]},{"op":"net","l":"TUONG","p":[[300100,5000],[306800,5000],[306800,9900]]},' +
 '{"op":"net","l":"TUONG","p":[[319900,4800],[309000,4800],[309000,9900]]},{"op":"net","l":"TUONG","p":[[319900,5000],[309200,5000],[309200,9900]]},' +
 '{"op":"vung_tu_dong","p":[[308000,7500],[310000,2000]],"cach":"khoi","hop":[299500,-500,320500,10500]},' +
 '{"op":"tuong","p":[[330000,0],[350000,0],[350000,10000],[330000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","p":[[330100,5100],[337000,5100],[337000,100]]},{"op":"net","l":"TUONG","p":[[330100,5000],[336800,5000],[336800,100]]},' +
 '{"op":"net","l":"TUONG","p":[[349900,5100],[339000,5100],[339000,100]]},{"op":"net","l":"TUONG","p":[[349900,5000],[339200,5000],[339200,100]]},' +
 '{"op":"vung_tu_dong","p":[[338000,2500],[340000,8000]],"cach":"khoi","hop":[329500,-500,350500,10500]},' +
 '{"op":"tuong","p":[[360000,0],[374000,0],[374000,10000],[360000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","p":[[360100,6000],[364000,6000],[364000,100]]},{"op":"net","l":"TUONG","p":[[360100,5900],[363800,5900],[363800,100]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[360100,8000],[373900,8000],[373900,8200],[360100,8200]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[363850,8000],[363950,8000],[363950,9900],[363850,9900]]},' +
 '{"op":"vung_tu_dong","p":[[362000,7000],[369000,3000]],"cach":"khoi","hop":[359500,-500,374500,10500]},' +
 '{"op":"tuong","p":[[390000,0],[404000,0],[404000,10000],[390000,10000]],"kin":true},' +
 '{"op":"net","l":"TUONG","p":[[390100,6000],[394000,6000],[394000,100]]},{"op":"net","l":"TUONG","p":[[390100,5900],[393800,5900],[393800,100]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[390100,8000],[393700,8000],[393700,8200],[390100,8200]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[394100,8000],[403900,8000],[403900,8200],[394100,8200]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[393700,7900],[394100,7900],[394100,8300],[393700,8300]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[393850,8300],[393950,8300],[393950,9900],[393850,9900]]},' +
 '{"op":"vung_tu_dong","p":[[392000,7000],[399000,3000]],"cach":"khoi","hop":[389500,-500,404500,10500]}]}') | Set-Content -Encoding ascii "$T\kcg.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kcg.dwg`"", 'PCCC_SPEC', "$T\kcg.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkcg.scr"
$pkg = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkcg.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkcg.out.txt"
if (-not $pkg.WaitForExit(180000)) { Stop-Process -Id $pkg.Id -Force; throw "accoreconsole qua 3 phut (khoi cung 9 (g) ca dung): $T\kbkcg.out.txt" }
$kkg = DocKq 'kcg'
$vg = @(if ($kkg) { @($kkg.vung_tu_dong) | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" } })
Kiem ($kkg -and $kkg.ok -eq $true -and ($vg[0..1] -join ' | ') -eq '96.03@100,5000,19900,9900 | 95.04@100,100,19900,5000') `
  "Khoi cung 9 (g) ca dung A goc lom: tuong 100 noi tuong 200 lech, khong cau doc mat tuong, tren 96,03 / duoi 95,04 (co: $($vg[0..1] -join ' | '))"
Kiem ($kkg -and ($vg[2..5] -join ' | ') -eq '93.06@30100,5200,49900,9900 | 93.06@30100,5200,49900,9900 | 48.51@30100,100,40000,5000 | 48.02@40100,100,49900,5000') `
  "Khoi cung 9 (g) ca dung B hai goc phang: vach xuyen tuong hanh lang, hanh lang mot vung 93,06, hai phong 48,51 / 48,02 (co: $($vg[2..5] -join ' | '))"
Kiem ($kkg -and ($vg[6..8] -join ' | ') -eq '134.45@60100,100,79900,9900 | 134.45@60100,100,79900,9900 | 57.42@60100,100,70000,5900') `
  "Khoi cung 9 (g) ca dung C goc chu L o goc ho: khong cau ngang hanh lang, tren + phai mot vung, phong duoi trai rieng (co: $($vg[6..8] -join ' | '))"
Kiem ($kkg -and ($vg[9..12] -join ' | ') -eq '135.46@90100,100,109900,9900 | 135.46@90100,100,109900,9900 | 135.46@90100,100,109900,9900 | 55.44@90100,100,100000,5700') `
  "Khoi cung 9 (g) ca dung D goc chu L nhanh kia chi co net: khong cau ngang hanh lang, tren + phai mot vung, phong duoi trai rieng (co: $($vg[9..12] -join ' | '))"
foreach ($cg in @(
  @('E o mo 2,0 m hai goc L 200 x 100 (28/12): mot vung', 13, '103.26@120100,100,139900,9900 | 103.26@120100,100,139900,9900'),
  @('F o mo 3,9 m hai goc L (28/12): mot vung', 15, '112.95@150100,100,169900,9900 | 112.95@150100,100,169900,9900'),
  @('G goc L doi cot o goc phong, ho 2,0 m (28/12): mot vung', 17, '103.77@180100,100,199900,9900 | 103.77@180100,100,199900,9900'),
  @('H vach kinh noi tiep goc L', 19, '79.2@210100,5800,229900,9900 | 55.86@220100,100,229900,5800'),
  @('I mep bac noi tiep goc L', 21, '3.6@247000,6000,250000,7200 | 69.13@250000,100,259900,7200'),
  @('J hai hop ky thuat (nhanh chi co net) doi nhau, ho 2,0 m (28/12): mot vung', 23, '88.76@270100,100,289900,9900 | 88.76@270100,100,289900,9900'),
  @('K hai goc L 200 x 200 (lat guong), ho 2,0 m (28/12): mot vung', 25, '103.26@300100,100,319900,9900 | 103.26@300100,100,319900,9900'),
  @('L hai goc L 100 x 200 (nhanh thang hang mong hon), ho 2,0 m (28/12): mot vung', 27, '105.04@330100,100,349900,9900 | 105.04@330100,100,349900,9900'),
  @('M goc L nhin sang nap HAI GOC PHANG (vach xuyen tuong hanh lang): khong bac cau', 29, '86.01@360100,100,373900,8000 | 86.01@360100,100,373900,8000'),
  @('N goc L nhin sang COT nam trong tuong hanh lang chay suot hai ben: khong bac cau', 31, '86.01@390100,100,403900,8000 | 86.01@390100,100,403900,8000'))) {
  Kiem ($kkg -and $kkg.ok -eq $true -and ($vg[$cg[1]..($cg[1] + 1)] -join ' | ') -eq $cg[2]) "Khoi cung 9 (g) luat 4 truoc, ca $($cg[0]): $($cg[2]) (co: $($vg[$cg[1]..($cg[1] + 1)] -join ' | '))"
}
# 22/12 khoi cung 9 (g) goc chu L, O..AX (dap an tinh tu hinh hoc va luat, khong lay tu may). TACH = khep o mieng: co ma (O, S, AD, AE, AI, AM), co vat ve san trong o
# (R, U, V, AG, AJ, AK), mieng hanh lang dai 7,4 lan be rong (Y, AH). GOP = goc chu L nhin sang mat tuong, giua trong (W, X, AB, AC, AF, AL, AN). Moi nha hai diem bam, m2 trong khoang
# [phan long - 0,05 ; phan long + dai be day tuong o mieng + goc tuong + 0,05] vi luat 5 cho dai thuoc ben nao cung duoc.
# Cua cua V: ve hai net tam, cat bang `cua`, xoa mau thua (canh + cung that, goc L va mat tuong kia con nguyen).
# AB 7,8 x 5,8 - 2,1 x 2,5 = 39,99; AC 7,8 x 5,8 - 0,9 x 0,8 = 44,52 (nhan toi 45,24: buoc lam gon ke
# thang khac duoi 1 m, phu ca hop); AD trai 0,8 x 5,0 = 4,0, phai 6,9 x 5,8 = 40,02, dai 0,1 x 5,0; AE trai 2,8 x 2,4 = 6,72,
# phai 6,8 x 8,8 - 0,51 x 3,4 = 58,11, dai 0,2 x 2,4 (nhu hop PCCC Hoang Gia T5: do ma 0,5 m thi mat vung).
# AF 13,2 x 8,0 - 4,2 x 6,5 = 78,3: khe dai 2,8 lan chua toi 3 lan nen khong phai hanh lang (do du 6 cho; lay 5 / 6 thi tach nham); AG phai 2,6 x 1,2 = 3,12,
# trai 6,2 x 4,0 = 24,8, dai 0,2 x 1,2, goc 0,2 x 0,2: nap day dung bang nhanh kia, lom hay khong tuy huong ve (DauVui 3), o huong nay tung gop nham.
# AH = nha Y them cot 400 dung giua sanh, tren truc vach hanh lang, cach goc 3,0 m: phong nhu Y (cot dung rieng khong tru m2). Cau doc vach toi cot tung chiem o goc cua mieng
# hanh lang, hanh lang nhap vao sanh. AI tuong ben kia o mo het o mot cot 400 nho 100: la ma, khong phai goc phong; tren trai 6,2 x 3,0 = 18,6, con lai 8,0 x 4,8 + 6,6 x 3,2
# - cot 0,16 = 59,36, dai 0,2 x 1,2. AJ cua xep zic zac 1,5 m ve bang mot polyline hai dau cham tuong: la vat; duoi 1,5 x 3,0 = 4,5, tren 8,0 x 2,8 = 22,4, dai 0,2 x 1,5.
# AK nhu V, nhung canh va cung la hai polyline roi (cung 8 day, khong phai ARC): cua khong nam trong dai cau nen phai nhan ra tu cung (CungCanh). AL gian chu L 9,0 x 4,0
# - 2,8 x 2,8 = 28,16: cua o tuong ben kia rong hon dai cau 1,4 m nen bac sau, van la tuong chay tiep (oCua). AM trong 2,6 x 1,2 = 3,12, ngoai 6,2 x 4,0 = 24,8, dai
# 0,2 x 1,2, goc 0,2 x 0,2: tuong het dung 0,60 m khong phai mat tuong chay qua (do 13 buoc 0,047 = 0,611 m); buoc 0,05 thi huong nay gop nham.
# AN dang truong hoc y 105722 (chua hoi nguoi dung): nap lom, mot net mep san; ben kia tuong het o mep dai, cot 400 x 200 phang mat, hop 140 nho 50 mm: khong bac cau (bac thi
# truong hoc ra vung gia 59,32). 11,8 x 7,8 - 4,9 x 3,9 - 0,2 x 3,9 - 0,4 x 0,2 - 0,14 x 0,14 = 72,05, cong toi da cot va hop 0,1.
# 28/12 AE doi tu TACH sang GOP: goc doi goc, cho ho 2,4 m, giua trong (nguoi dung "Mot vung thoi"): 6,72 + 58,11 + 0,2 x 2,4 = 65,31. S (goc doi dien bo tron R300, ho 2,0 m) van tach: may chua doc goc bo la goc phong.
# 22/12 AO..AX: moi ca giu mot manh cua KhoiCung.cs, bo manh do (hoac chay ban cuoi6 ghi kem) thi ca do.
# Can tren cua AP, AV, AX la phong chu nhat du: buoc lam gon ke thang khac duoi 1 m, phu hop va cot nhu AC.
# AO 9,8 x 1,8 + 1,8 x 7,0 - cot 0,1 x 0,4 = 30,20: HanhLang do canh cot, khong do xuyen cot sang phong ben canh. Do o cuoi6.
# AP 6,0 x 5,0 - hop 0,71 x 0,51 - cot 0,2 x 0,2 = 29,60: oCua nhan o cua giua dau tuong va cot (toiCot). Do o cuoi6.
# AQ trai 8,89 x 1,8 = 16,00, sanh 7,0 x 7,0 = 49,00 (cot dung rieng khong tru), dai 0,11 x 1,8, o cua 0,2 x 0,9: oTrongVach bo khoi chu T day qua 0,4 m. Do o cuoi6.
# AR hanh lang 16,5 x 1,5 - 0,04 = 24,71, phong 9,0 x 4,8 - 0,04 = 43,16, dai o mo 2,0 x 0,2: giu oTrongVach.
# AS hanh lang 11,5 x 1,5 = 17,25, phong 4,0 x 4,3 = 17,20, dai 4,0 x 0,2 hai ben kinh: giu vatSuot.
# AT hanh lang 10,9 x 1,5 + hoc 1,2 x 0,6 = 17,07, sanh 6,7 x 8,8 = 58,96, dai 0,2 x 1,5: HanhLang bo qua mot cho rong kep giua hai cho hep.
# AU 9,8 x 1,8 + 1,5 x 7,0 - 0,1 x 0,4 = 28,10: HanhLang do be rong sat sau cot nho (nho).
# AV 6,0 x 5,0 - 0,71 x 0,51 - 0,1 x 0,1 = 29,63: MatChayQua gap tuong chan truoc cot nho la goc phong.
# AW nhu W, 7,8 x 6,8 - 6,6 x 2,8 = 34,56: DaiTrong bo qua net goc ve vuot toi 0,12 m.
# AX 5,0 x 4,5 - 0,71 x 0,71 = 22,00, ve lat guong: HopBocCot do 0,095 / 0,19 / 0,285; do 0,1 / 0,2 / 0,3 thi diem 0,3 cham dung goc cot.
# 23/12 AD doi tu TACH sang GOP: H3 bo ngoai le hop boc cot; ben kia la mat tuong chay suot, giua trong => mot vung nhu AC (7,8 x 5,8 = 45,24, tru hop 0,9 x 0,8).
# NO CU, sai o moi ban nen khong dat ca: P goc L doi cot o goc phong; Q tru 400 giua hai o mo; T hai goc L polyline kin doi nhau; Z cua cach goc 100; AA tuong day 350.
('{"ops":[' +
 '{"op":"tuong","p":[[0,0],[8000,0],[8000,8500],[0,8500]],"kin":true},{"op":"net","l":"TUONG","p":[[100,4200],[5000,4200],[5000,100]]},{"op":"net","l":"TUONG","p":[[100,4000],[4900,4000],[4900,100]]},{"op":"net","l":"TUONG","p":[[7900,4200],[7700,4200],[7700,4000],[7900,4000]]},{"op":"vung_tu_dong","p":[[6400,2000],[4000,6300]],"cach":"khoi","hop":[-500,-500,8500,9000]},' +
 '{"op":"tuong","p":[[90000,0],[98000,0],[98000,7000],[90000,7000]],"kin":true},{"op":"net","l":"TUONG","p":[[90100,3200],[96900,3200],[96900,100]]},{"op":"net","l":"TUONG","p":[[90100,3000],[96800,3000],[96800,100]]},{"op":"net","l":"KHUNG_BAO","kin":true,"p":[[96900,2980],[96950,2980],[96950,3220],[96900,3220]]},{"op":"net","l":"KHUNG_BAO","kin":true,"p":[[97850,2980],[97900,2980],[97900,3220],[97850,3220]]},{"op":"vung_tu_dong","p":[[97400,1500],[94000,5000]],"cach":"khoi","hop":[89500,-500,98500,7500]},' +
 '{"op":"tuong","p":[[120000,0],[132000,0],[132000,9000],[120000,9000]],"kin":true},{"op":"net","l":"TUONG","p":[[120100,4200],[125000,4200],[125000,100]]},{"op":"net","l":"TUONG","p":[[120100,4000],[124900,4000],[124900,100]]},{"op":"net","l":"TUONG","p":[[127000,100],[127000,3900],[127010.2,3977.6],[127040.2,4050],[127087.9,4112.1],[127150,4159.8],[127222.4,4189.8],[127300,4200],[131900,4200]]},{"op":"net","l":"TUONG","p":[[127200,100],[127200,4000],[131900,4000]]},{"op":"vung_tu_dong","p":[[126000,2000],[126000,6500]],"cach":"khoi","hop":[119500,-500,132500,9500]},' +
 '{"op":"tuong","p":[[180000,0],[188000,0],[188000,8500],[180000,8500]],"kin":true},{"op":"net","l":"TUONG","p":[[180100,4200],[185000,4200],[185000,100]]},{"op":"net","l":"TUONG","p":[[180100,4000],[184900,4000],[184900,100]]},{"op":"net","l":"VACH_KINH","kin":true,"p":[[185010,4070],[187890,4070],[187890,4120],[185010,4120]]},{"op":"vung_tu_dong","p":[[186400,2000],[184000,6300]],"cach":"khoi","hop":[179500,-500,188500,9000]},' +
 '{"op":"tuong","p":[[210000,0],[218000,0],[218000,7000],[210000,7000]],"kin":true},{"op":"net","l":"TUONG","p":[[210100,2900],[216700,2900],[216700,100]]},{"op":"net","l":"TUONG","p":[[210100,2700],[216600,2700],[216600,100]]},{"op":"net","l":"TUONG","p":[[216650,2700],[217950,2700]]},{"op":"net","l":"TUONG","p":[[216650,2900],[217950,2900]]},{"op":"cua","p":[217300,2800],"w":1200,"ve":[217300,5000]},{"op":"xoa","l":"TUONG","hop":[216640,2690,216701,2910]},{"op":"xoa","l":"TUONG","hop":[217899,2690,217960,2910]},{"op":"vung_tu_dong","p":[[217300,1300],[213000,5000]],"cach":"khoi","hop":[209500,-500,218500,7500]},' +
 '{"op":"tuong","p":[[240000,0],[248000,0],[248000,7000],[240000,7000]],"kin":true},{"op":"net","l":"TUONG","p":[[240100,2900],[246700,2900],[246700,100]]},{"op":"net","l":"TUONG","p":[[240100,2700],[246600,2700],[246600,100]]},{"op":"vung_tu_dong","p":[[247300,1300],[243000,5000]],"cach":"khoi","hop":[239500,-500,248500,7500]},' +
 '{"op":"tuong","p":[[270000,0],[278000,0],[278000,6000],[270000,6000]],"kin":true},{"op":"net","l":"TUONG","p":[[270100,2600],[272200,2600],[272200,100]]},{"op":"net","l":"TUONG","p":[[270100,2500],[272100,2500],[272100,100]]},{"op":"vung_tu_dong","p":[[271000,4500],[276000,1200]],"cach":"khoi","hop":[269500,-500,278500,6500]},' +
 '{"op":"tuong","p":[[300000,0],[318000,0],[318000,9000],[300000,9000]],"kin":true},{"op":"net","l":"TUONG","p":[[300100,7400],[311200,7400],[311200,100]]},{"op":"net","l":"TUONG","p":[[300100,7200],[311000,7200],[311000,100]]},{"op":"vung_tu_dong","p":[[305000,8200],[314500,4000]],"cach":"khoi","hop":[299500,-500,318500,9500]},' +
 '{"op":"tuong","p":[[390000,0],[398000,0],[398000,6000],[390000,6000]],"kin":true},{"op":"net","l":"TUONG","p":[[390100,2600],[392150,2600],[392200,2550],[392200,100]]},{"op":"net","l":"TUONG","p":[[390100,2500],[392100,2500],[392100,100]]},{"op":"vung_tu_dong","p":[[391000,4500],[396000,1200]],"cach":"khoi","hop":[389500,-500,398500,6500]},' +
 '{"op":"tuong","p":[[420000,0],[428000,0],[428000,6000],[420000,6000]],"kin":true},{"op":"net","l":"TUONG","p":[[420100,900],[421000,900],[421000,100]]},{"op":"net","l":"TUONG","p":[[420100,800],[420900,800],[420900,100]]},{"op":"vung_tu_dong","p":[[420500,3500],[425000,1000]],"cach":"khoi","hop":[419500,-500,428500,6500]},' +
 '{"op":"tuong","p":[[450000,0],[458000,0],[458000,6000],[450000,6000]],"kin":true},{"op":"net","l":"TUONG","p":[[450100,900],[451000,900],[451000,100]]},{"op":"net","l":"TUONG","p":[[450100,800],[450900,800],[450900,100]]},{"op":"net","l":"COT","kin":true,"p":[[450400,300],[450800,300],[450800,700],[450400,700]]},{"op":"vung_tu_dong","p":[[450500,3500],[455000,1000]],"cach":"khoi","hop":[449500,-500,458500,6500]},' +
 '{"op":"tuong","p":[[480000,0],[490000,0],[490000,9000],[480000,9000]],"kin":true},{"op":"net","l":"TUONG","p":[[480100,3100],[483100,3100],[483100,100]]},{"op":"net","l":"TUONG","p":[[480100,2900],[482900,2900],[482900,100]]},{"op":"net","l":"TUONG","p":[[480100,5500],[483210,5500]]},{"op":"net","l":"TUONG","p":[[480100,5700],[483210,5700]]},{"op":"net","l":"COT","kin":true,"p":[[483210,5500],[483610,5500],[483610,5900],[483210,5900]]},{"op":"net","l":"TUONG","p":[[483310,5900],[483310,8900]]},{"op":"net","l":"TUONG","p":[[483610,5900],[483610,8900]]},{"op":"vung_tu_dong","p":[[481500,4300],[486500,2000]],"cach":"khoi","hop":[479500,-500,490500,9500]},' +
 '{"op":"tuong","p":[[510000,0],[523400,0],[523400,8200],[510000,8200]],"kin":true},{"op":"net","l":"TUONG","p":[[514100,100],[514100,6600],[518300,6600],[518300,100]]},{"op":"net","l":"TUONG","p":[[514300,100],[514300,6400],[518100,6400],[518100,100]]},{"op":"vung_tu_dong","p":[[512100,2100],[520800,2100]],"cach":"khoi","hop":[509500,-500,523900,8700]},' +
 '{"op":"tuong","p":[[540000,0],[549200,0],[549200,4200],[540000,4200]],"kin":true},{"op":"net","l":"TUONG","p":[[549100,1300],[546300,1300],[546300,4100]]},{"op":"net","l":"TUONG","p":[[549100,1500],[546500,1500],[546500,4100]]},{"op":"net","l":"VACH_KINH","p":[[546300,1300],[546300,100]]},{"op":"vung_tu_dong","p":[[547800,670],[543170,2700]],"cach":"khoi","hop":[539500,-500,549700,4700]},' +
 '{"op":"tuong","p":[[570000,0],[588000,0],[588000,9000],[570000,9000]],"kin":true},{"op":"net","l":"TUONG","p":[[570100,7400],[581200,7400],[581200,100]]},{"op":"net","l":"TUONG","p":[[570100,7200],[581000,7200],[581000,100]]},{"op":"net","l":"COT","kin":true,"p":[[584200,7100],[584600,7100],[584600,7500],[584200,7500]]},{"op":"vung_tu_dong","p":[[575000,8200],[584500,4000]],"cach":"khoi","hop":[569500,-500,588500,9500]},' +
 '{"op":"tuong","p":[[600000,0],[613200,0],[613200,8200],[600000,8200]],"kin":true},{"op":"net","l":"TUONG","p":[[600100,5100],[605100,5100],[605100,100]]},{"op":"net","l":"TUONG","p":[[600100,4900],[604900,4900],[604900,100]]},{"op":"net","l":"TUONG","p":[[606300,8100],[606300,4900],[606500,4900],[606500,8100]]},{"op":"net","l":"COT","kin":true,"p":[[606200,4500],[606600,4500],[606600,4900],[606200,4900]]},{"op":"vung_tu_dong","p":[[603100,6600],[605700,1600]],"cach":"khoi","hop":[599500,-500,613700,8700]},' +
 '{"op":"tuong","p":[[630000,0],[638200,0],[638200,6200],[630000,6200]],"kin":true},{"op":"net","l":"TUONG","p":[[630100,3300],[636600,3300],[636600,100]]},{"op":"net","l":"TUONG","p":[[630100,3100],[636400,3100],[636400,100]]},{"op":"net","l":"CUA_XEP","p":[[636600,3140],[636750,3260],[636900,3140],[637050,3260],[637200,3140],[637350,3260],[637500,3140],[637650,3260],[637800,3140],[637950,3260],[638100,3140]]},{"op":"vung_tu_dong","p":[[637300,1600],[633100,4700]],"cach":"khoi","hop":[629500,-500,638700,6700]},' +
 '{"op":"tuong","p":[[30000,0],[38000,0],[38000,7000],[30000,7000]],"kin":true},{"op":"net","l":"TUONG","p":[[30100,2900],[36700,2900],[36700,100]]},{"op":"net","l":"TUONG","p":[[30100,2700],[36600,2700],[36600,100]]},{"op":"net","l":"CUA","kin":true,"p":[[36700,2900],[36740,2900],[36740,4100],[36700,4100]]},{"op":"net","l":"CUA","p":[[36700,4100],[36934.1,4076.9],[37159.2,4008.7],[37366.7,3897.8],[37548.5,3748.5],[37697.8,3566.7],[37808.7,3359.2],[37876.9,3134.1],[37900,2900]]},{"op":"vung_tu_dong","p":[[37300,1300],[33000,5000]],"cach":"khoi","hop":[29500,-500,38500,7500]},' +
 '{"op":"tuong","p":[[60000,0],[69200,0],[69200,7400],[60000,7400]],"kin":true},{"op":"net","l":"TUONG","p":[[60100,2900],[62900,2900],[62900,100]]},{"op":"net","l":"TUONG","p":[[60100,2700],[62700,2700],[62700,100]]},{"op":"net","l":"TUONG","p":[[60100,4100],[63050,4100],[63050,4300],[60100,4300]]},{"op":"net","l":"TUONG","p":[[69100,4100],[64650,4100],[64650,4300],[69100,4300]]},{"op":"vung_tu_dong","p":[[61400,3530],[66030,1500]],"cach":"khoi","hop":[59500,-500,69700,7900]},' +
 '{"op":"tuong","p":[[339200,0],[330000,0],[330000,7400],[339200,7400]],"kin":true},{"op":"net","l":"TUONG","p":[[339100,2900],[336300,2900],[336300,100]]},{"op":"net","l":"TUONG","p":[[339100,2700],[336500,2700],[336500,100]]},{"op":"net","l":"TUONG","p":[[339100,4100],[335700,4100],[335700,4300],[339100,4300]]},{"op":"net","l":"TUONG","p":[[330100,4100],[332100,4100],[332100,4300],[330100,4300]]},{"op":"vung_tu_dong","p":[[337800,3530],[333170,1500]],"cach":"khoi","hop":[329500,-500,339700,7900]},' +
 '{"op":"tuong","p":[[360000,0],[372000,0],[372000,8000],[360000,8000]],"kin":true},{"op":"net","l":"TUONG","p":[[360100,4000],[365000,4000],[365000,100]]},{"op":"net","l":"TUONG","p":[[360100,3900],[364800,3900],[364800,100]]},{"op":"net","l":"TUONG","p":[[367600,100],[367600,4000],[367800,4000],[367800,100]]},{"op":"net","l":"COT","kin":true,"p":[[367600,4000],[368000,4000],[368000,4200],[367600,4200]]},{"op":"net","l":"COT","kin":true,"p":[[367550,4200],[367690,4200],[367690,4340],[367550,4340]]},{"op":"net","l":"SAN","p":[[365000,4000],[367600,4000]]},{"op":"vung_tu_dong","p":[[366300,2000],[363000,6000]],"cach":"khoi","hop":[359500,-500,372500,8500]},' +
 '{"op":"tuong","p":[[660000,0],[670000,0],[670000,9000],[660000,9000]],"kin":true},{"op":"net","l":"TUONG","p":[[660100,7100],[668100,7100],[668100,100]]},{"op":"net","l":"TUONG","p":[[660100,7000],[668000,7000],[668000,100]]},{"op":"net","l":"COT","kin":true,"p":[[669800,6850],[670200,6850],[670200,7250],[669800,7250]]},{"op":"vung_tu_dong","p":[[664000,8000],[669000,3000]],"cach":"khoi","hop":[659500,-500,670700,9500]},' +
 '{"op":"net","l":"TUONG","p":[[690000,-200],[696400,-200],[696400,4800]]},{"op":"net","l":"TUONG","p":[[690200,4600],[690200,0],[696200,0],[696200,4800]]},{"op":"net","l":"TUONG","p":[[690000,-200],[690000,5200],[695100,5200],[695100,5000],[690200,5000],[690200,4600]]},{"op":"net","l":"COT","kin":true,"p":[[696000,4800],[696400,4800],[696400,5200],[696000,5200]]},{"op":"net","l":"TUONG","p":[[690200,4490],[690910,4490],[690910,5000]]},{"op":"net","l":"TUONG","p":[[690200,4600],[690800,4600],[690800,5000]]},{"op":"vung_tu_dong","p":[[694200,4800],[693200,2000]],"cach":"khoi","hop":[689500,-700,696900,5700]},' +
 '{"op":"tuong","p":[[720000,-5300],[740200,-5300],[740200,1900],[720000,1900]],"kin":true},{"op":"net","l":"TUONG","p":[[720100,0],[729100,0],[729100,-5200]]},{"op":"net","l":"TUONG","p":[[720100,-110],[728990,-110],[728990,-5200]]},{"op":"net","l":"COT","kin":true,"p":[[732400,-255],[732800,-255],[732800,145],[732400,145]]},{"op":"net","l":"TUONG","kin":true,"p":[[736100,-5200],[736300,-5200],[736300,-110],[740100,-110],[740100,0],[736300,0],[736300,80],[736100,80]]},{"op":"net","l":"TUONG","kin":true,"p":[[736100,980],[736300,980],[736300,1800],[736100,1800]]},{"op":"vung_tu_dong","p":[[720500,900],[732900,-1200]],"cach":"khoi","hop":[719500,-5800,740700,2400]},' +
 '{"op":"tuong","p":[[750000,-5100],[766700,-5100],[766700,1600],[750000,1600]],"kin":true},{"op":"net","l":"TUONG","p":[[750100,0],[757600,0],[757600,-5000]]},{"op":"net","l":"TUONG","p":[[750100,-200],[757400,-200],[757400,-5000]]},{"op":"net","l":"COT","kin":true,"p":[[759600,-300],[760000,-300],[760000,100],[759600,100]]},{"op":"net","l":"TUONG","p":[[760000,0],[766600,0]]},{"op":"net","l":"TUONG","p":[[760000,-200],[766600,-200]]},{"op":"vung_tu_dong","p":[[750500,750],[758600,-2500]],"cach":"khoi","hop":[749500,-5600,767200,2100]},' +
 '{"op":"tuong","p":[[780000,-4600],[791700,-4600],[791700,1600],[780000,1600]],"kin":true},{"op":"net","l":"TUONG","p":[[780100,0],[787600,0],[787600,-4500]]},{"op":"net","l":"TUONG","p":[[780100,-200],[787400,-200],[787400,-4500]]},{"op":"net","l":"VACH_KINH","p":[[787600,-100],[791600,-100]]},{"op":"vung_tu_dong","p":[[780400,750],[789600,-2000]],"cach":"khoi","hop":[779500,-5100,792200,2100]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[810000,8900],[817400,8900],[817400,9500],[818600,9500],[818600,8900],[828000,8900],[828000,9100],[818800,9100],[818800,9700],[817200,9700],[817200,9100],[810000,9100]]},{"op":"net","l":"TUONG","kin":true,"p":[[810000,0],[810100,0],[810100,8900],[810000,8900]]},{"op":"net","l":"TUONG","kin":true,"p":[[827900,0],[828000,0],[828000,8900],[827900,8900]]},{"op":"net","l":"TUONG","kin":true,"p":[[810100,0],[827900,0],[827900,100],[810100,100]]},{"op":"net","l":"TUONG","p":[[810100,7400],[821200,7400],[821200,100]]},{"op":"net","l":"TUONG","p":[[810100,7200],[821000,7200],[821000,100]]},{"op":"vung_tu_dong","p":[[815000,8200],[824500,4000]],"cach":"khoi","hop":[809500,-500,828500,10200]},' +
 '{"op":"tuong","p":[[840000,0],[850000,0],[850000,9000],[840000,9000]],"kin":true},{"op":"net","l":"TUONG","p":[[840100,7100],[848400,7100],[848400,100]]},{"op":"net","l":"TUONG","p":[[840100,7000],[848290,7000],[848290,100]]},{"op":"net","l":"COT","kin":true,"p":[[849800,6850],[850200,6850],[850200,7250],[849800,7250]]},{"op":"vung_tu_dong","p":[[844000,8000],[849150,3000]],"cach":"khoi","hop":[839500,-500,850700,9500]},' +
 '{"op":"tuong","p":[[870000,0],[876200,0],[876200,5200],[870000,5200]],"kin":true},{"op":"net","l":"TUONG","p":[[870100,4590],[870810,4590],[870810,5100]]},{"op":"net","l":"TUONG","p":[[870100,4700],[870700,4700],[870700,5100]]},{"op":"net","l":"COT","kin":true,"p":[[876000,5000],[876300,5000],[876300,5300],[876000,5300]]},{"op":"vung_tu_dong","p":[[874100,4900],[873100,2100]],"cach":"khoi","hop":[869500,-500,876800,5800]},' +
 '{"op":"tuong","p":[[900000,0],[908000,0],[908000,7000],[900000,7000]],"kin":true},{"op":"net","l":"TUONG","p":[[900100,2900],[906800,2900]]},{"op":"net","l":"TUONG","p":[[906700,3000],[906700,100]]},{"op":"net","l":"TUONG","p":[[900100,2700],[906600,2700],[906600,100]]},{"op":"vung_tu_dong","p":[[907300,1300],[903000,5000]],"cach":"khoi","hop":[899500,-500,908500,7500]},' +
 '{"op":"tuong","p":[[930400,650],[935600,650],[935600,5350],[930400,5350]],"kin":true},{"op":"net","l":"TUONG","p":[[935500,4540],[934790,4540],[934790,5250]]},{"op":"net","l":"TUONG","p":[[935500,4650],[934900,4650],[934900,5250]]},{"op":"net","l":"COT","kin":true,"p":[[935500,4950],[935200,4950],[935200,5250],[935500,5250]]},{"op":"vung_tu_dong","p":[[931000,4850],[935200,1250]],"cach":"khoi","hop":[929900,150,936100,5850]}]}') | Set-Content -Encoding ascii "$T\kcgm.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kcgm.dwg`"", 'PCCC_SPEC', "$T\kcgm.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkcgm.scr"
$pkgm = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkcgm.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkcgm.out.txt"
if (-not $pkgm.WaitForExit(180000)) { Stop-Process -Id $pkgm.Id -Force; throw "accoreconsole qua 3 phut (khoi cung goc chu L O..AX): $T\kbkcgm.out.txt" }
$kkgm = DocKq 'kcgm'
Kiem ($kkgm -and $kkgm.ok -eq $true) "Khoi cung goc chu L O..AX: goi spec chay sach (loi: $(@($kkgm.loi | Where-Object { $_ } | ForEach-Object { "$($_.i) $($_.op)" }) -join ', '))"
foreach ($cg in @(
  @('O TACH: goc L doi mau tuong ngan 200, o 2,7 m', 0, 11.26, 11.96, 32.71, 33.41),
  @('R TACH: khung bao 50 x 240 hai ma, khong canh, ben kia mat tuong', 90000, 2.85, 3.18, 28.81, 29.14),
  @('S TACH: goc L doi ma bo tron R300', 120000, 7.75, 8.33, 55.41, 55.99),
  @('U TACH: vach kinh 50 ho 10 mm hai dau, ben kia mat tuong', 180000, 11.26, 11.98, 32.71, 33.43),
  @('V TACH: cua di 1,2 m co canh, ben kia mat tuong chay suot', 210000, 3.07, 3.45, 31.15, 31.53),
  @('W GOP: dung nha V bo cua: hoc 1,2 x 2,8 m trong han', 240000, 34.51, 34.61, 34.51, 34.61),
  @('X GOP: phong chu L quanh phong ve sinh 2,0 x 2,4, trong han', 270000, 39.94, 40.04, 39.94, 40.04),
  @('Y TACH: hanh lang 1,5 m dai 11,1 m (7,4 lan) mo ra sanh', 300000, 16.3, 16.75, 58.91, 59.36),
  @('AB GOP: goc chu L vat 50 mm, ben kia mat tuong, trong han', 390000, 39.94, 40.04, 39.94, 40.04),
  @('AC GOP: hop ky thuat 0,9 x 0,8 o goc phong, khong cot ben trong', 420000, 44.47, 45.29, 44.47, 45.29),
  @('AD GOP: hop 0,9 x 0,8 boc cot 400, ben kia mat tuong, trong han', 450000, 44.47, 45.29, 44.47, 45.29),
  @('AE GOP: hai goc lech, cot goc doi dien, ho 2,4 m (28/12)', 480000, 65.26, 65.36, 65.26, 65.36),
  @('AF GOP: khe 1,5 m canh ban dao, doc 4,2 m (2,8 lan), hai ben deu rong', 510000, 78.25, 78.35, 78.25, 78.35),
  @('AG TACH: goc L hai nhanh day bang nhau, vach kinh mot net trong o, ve quay 180 do', 540000, 3.07, 3.45, 24.75, 25.13),
  @('AH TACH: nha Y them cot 400 giua sanh, thang truc vach hanh lang', 570000, 16.3, 16.75, 58.91, 59.36),
  @('AI TACH: goc L doi tuong het o cot 400 nho 100, sat dai', 600000, 18.55, 18.93, 59.31, 59.69),
  @('AJ TACH: cua xep zic zac 1,5 m canh goc L, ben kia mat tuong chay suot', 630000, 4.45, 4.89, 22.35, 22.79),
  @('AK TACH: nha V, canh + cung cua ve bang hai polyline roi', 30000, 3.07, 3.45, 31.15, 31.53),
  @('AL GOP: tuong ben kia co cua 1,6 m cach dai 150, giua trong', 60000, 28.11, 28.21, 28.11, 28.21),
  @('AM TACH: tuong ben kia ho 3,6 m, het cach dai dung 600', 330000, 3.07, 3.45, 24.75, 25.13),
  @('AN GOP: mep san hanh lang noi goc L 100 / 200, ben kia cot phang roi hop nho 50', 360000, 72.0, 72.2, 72.0, 72.2),
  @('AO GOP: hanh lang 1,8 m be goc, cot 400 trong tuong doi dien', 660000, 30.15, 30.25, 30.15, 30.25),
  @('AP GOP: hop gen 600 x 400 o goc, cua 900 sat cot 400 o goc ben canh', 690000, 29.55, 30.05, 29.55, 30.05),
  @('AQ TACH: hanh lang ra sanh co cot tren truc, tuong cuoi sanh lien vach thanh chu T', 720000, 15.95, 16.25, 48.95, 49.43),
  @('AR TACH: o mo 2,0 m trong vach hanh lang, ma ben kia la cot', 750000, 24.66, 25.16, 43.11, 43.61),
  @('AS TACH: vach kinh mot net chay doc hanh lang toi tuong cuoi', 780000, 17.2, 18.1, 17.15, 18.05),
  @('AT TACH: nha Y them hoc tuong 1200 x 600 trong hanh lang', 810000, 17.02, 17.42, 58.91, 59.36),
  @('AU GOP: hanh lang 1,8 m be goc sang 1,5 m, cot nho ngay mieng', 840000, 28.05, 28.15, 28.05, 28.15),
  @('AV GOP: hop gen 600 x 400, goc ben canh co cot 300 nho, sau cot la tuong', 870000, 29.58, 30.05, 29.58, 30.05),
  @('AW GOP: nha W, hai net ngoai goc L ve vuot nhau 100', 900000, 34.51, 34.61, 34.51, 34.61),
  @('AX GOP: hop gen 600 x 600 o goc phong, cot 300 trong hop', 930000, 21.95, 22.55, 21.95, 22.55))) {
  $vgm = @(if ($kkgm) { @($kkgm.vung_tu_dong) | Where-Object { $_ -and $_.hop[0] -ge ($cg[1] - 500) -and $_.hop[0] -lt ($cg[1] + 29500) } })
  Kiem ($vgm.Count -eq 2 -and $vgm[0].m2 -ge $cg[2] -and $vgm[0].m2 -le $cg[3] -and $vgm[1].m2 -ge $cg[4] -and $vgm[1].m2 -le $cg[5]) `
    "Khoi cung goc chu L, ca $($cg[0]): $($cg[2])..$($cg[3]) | $($cg[4])..$($cg[5]) m2 (co: $(@($vgm | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" }) -join ' | '))"
}
# 23/12 moc B: ca MOI chay voi MAC DINH (khoi cung, cai_dat khong co cach_vung). Dap an tinh tay, sai so ghi sau dap an; vung dem trong hop cua tung ca.
# KHO 2,2 x 1,4 = 3,08; phong 4,0 x 4,0 = 16; phong ngu canh WC 3,6 x 3,6 = 12,96. Hop chua chay: 6 x 4 - 0,8 x 0,5 = 23,60 | 6 x 1,5 = 9; tu am 24 - 1,4 x 0,6 = 23,16 | 9 + 1,2 x 0,6 = 9,72.
# Hop ky thuat 24 - 0,9 x 0,5 = 23,55; gen 24 - 0,9 x 0,9 = 23,19. Hanh lang L 11,8 x 1,8 + 8,0 x 1,8 = 35,64; T 15,8 x 1,8 + 7,0 x 1,8 = 41,04; chu thap 2 x 28,44 - 1,8 x 1,8 = 53,64;
# T co cua: 28,44 | 6,8 x 1,8 = 12,24 (+ o cua 0,9 x 0,2 = 12,42; + ca mieng 1,8 x 0,2 = 12,60). Sanh 6 x 8 = 48, hanh lang 7,8 x 2 = 15,6 (toi mat ngoai cot 16,0), hai phong 7,8 x 2,8 = 21,84.
# Lech 0,30: 6,2 x 5,0 - 0,15 x 1,2 = 30,82 | 6,2 x 5,1 - 0,15 x 1,2 = 31,44; lech 0,40: 6,2 x 5,0 + 6,2 x 5,4 - 1,2 x 0,4 = 64,00;
# hai phong kin sau goc L: 4,8 x 4,8 = 23,04 va 4,8 x 4,7 = 22,56 (lech 0,40: 4,8 x 4,4 = 21,12).
$cdMd = [IO.File]::ReadAllText("$T\cai_dat.json")
'{}' | Set-Content -Encoding ascii "$T\cai_dat.json"
$dsMd = @(
  @('KHO tran o: chu can giua ngay vach, o 2,2 x 1,4 van la kho', 960000, 6400, 4100, @(3.08, 16), 0.05, '{"op":"tuong","p":[[960000,0],[964100,0],[964100,4100],[960000,4100]],"kin":true,"d":100},{"op":"tuong","p":[[964100,0],[966400,0],[966400,1500],[964100,1500]],"kin":true,"d":100},{"op":"chu","l":"CHU","p":[964100,700],"t":"KHO (S = 3m2)","cao":250,"can":"giua"}'),
  @('cung hinh, khong chu: o 3,08 hep khong ten khong vung', 972000, 6400, 4100, @(16), 0.05, '{"op":"tuong","p":[[972000,0],[976100,0],[976100,4100],[972000,4100]],"kin":true,"d":100},{"op":"tuong","p":[[976100,0],[978400,0],[978400,1500],[976100,1500]],"kin":true,"d":100}'),
  @('chu WC chen 10 mm qua vach: bo WC, giu phong 16', 984000, 6400, 4100, @(16), 0.05, '{"op":"tuong","p":[[984000,0],[988100,0],[988100,4100],[984000,4100]],"kin":true,"d":100},{"op":"tuong","p":[[988100,0],[990400,0],[990400,1500],[988100,1500]],"kin":true,"d":100},{"op":"chu","l":"CHU","p":[988040,700],"t":"WC","cao":400}'),
  @('chu NHA VE SINH cao 300 trong WC hep, phong ngu canh ben giu', 996000, 5300, 4000, @(12.96), 0.3, '{"op":"net","l":"TUONG","p":[[996000,0],[1001300,0],[1001300,200],[996000,200]],"kin":true},{"op":"net","l":"TUONG","p":[[996000,3800],[1001300,3800],[1001300,4000],[996000,4000]],"kin":true},{"op":"net","l":"TUONG","p":[[996000,200],[996200,200],[996200,3800],[996000,3800]],"kin":true},{"op":"net","l":"TUONG","p":[[1001100,200],[1001300,200],[1001300,3800],[1001100,3800]],"kin":true},{"op":"net","l":"TUONG","p":[[997400,200],[997500,200],[997500,1200],[997400,1200]],"kin":true},{"op":"net","l":"TUONG","p":[[997400,2000],[997500,2000],[997500,3800],[997400,3800]],"kin":true},{"op":"chu","l":"CHU","p":[996300,2900],"t":"NHA VE SINH","cao":300,"can":"trai"},{"op":"chu","l":"CHU","p":[999300,1400],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"net","l":"CUA","kin":true,"p":[[997450,1200],[998250,1200],[998250,1240],[997450,1240]]},{"op":"net","l":"CUA","p":[[998250,1200],[998235,1356],[998189,1506],[998115,1644],[998016,1766],[997894,1865],[997756,1939],[997606,1985],[997450,2000]]}'),
  @('hop chua chay 0,6 x 0,5 mo ra hanh lang: khong vung, hanh lang di thang', 1007000, 6200, 5800, @(9, 23.6), 0.05, '{"op":"net","l":"TUONG","p":[[1007100,1700],[1009000,1700],[1009000,2200],[1009800,2200],[1009800,1700],[1013100,1700],[1013100,5700],[1007100,5700]],"kin":true},{"op":"net","l":"TUONG","p":[[1007100,1600],[1009100,1600],[1009100,2100],[1009700,2100],[1009700,1600],[1013100,1600],[1013100,100],[1007100,100]],"kin":true},{"op":"net","l":"TUONG","p":[[1007000,0],[1013200,0],[1013200,5800],[1007000,5800]],"kin":true},{"op":"chu","l":"CHU","p":[1010100,4500],"t":"PHONG NGU","cao":200,"can":"giua"},{"op":"chu","l":"CHU","p":[1010100,800],"t":"HANH LANG","cao":200,"can":"giua"}'),
  @('tu am 1,2 x 0,6: khong phai hop, long thuoc hanh lang', 1019000, 6200, 5800, @(9.72, 23.16), 0.05, '{"op":"net","l":"TUONG","p":[[1019100,1700],[1021000,1700],[1021000,2300],[1022400,2300],[1022400,1700],[1025100,1700],[1025100,5700],[1019100,5700]],"kin":true},{"op":"net","l":"TUONG","p":[[1019100,1600],[1021100,1600],[1021100,2200],[1022300,2200],[1022300,1600],[1025100,1600],[1025100,100],[1019100,100]],"kin":true},{"op":"net","l":"TUONG","p":[[1019000,0],[1025200,0],[1025200,5800],[1019000,5800]],"kin":true},{"op":"chu","l":"CHU","p":[1022100,4500],"t":"PHONG NGU","cao":200,"can":"giua"},{"op":"chu","l":"CHU","p":[1022100,800],"t":"HANH LANG","cao":200,"can":"giua"}'),
  @('hop ky thuat 0,8 x 0,4 o goc phong co dau X', 1031000, 6200, 4200, @(23.55), 0.05, '{"op":"net","l":"TUONG","p":[[1032000,100],[1037100,100],[1037100,4100],[1031100,4100],[1031100,600],[1032000,600]],"kin":true},{"op":"net","l":"TUONG","p":[[1031100,100],[1031900,100]]},{"op":"net","l":"TUONG","p":[[1031900,100],[1031900,500]]},{"op":"net","l":"TUONG","p":[[1031900,500],[1031100,500]]},{"op":"net","l":"TUONG","p":[[1031100,500],[1031100,100]]},{"op":"net","l":"TUONG","p":[[1031000,0],[1037200,0],[1037200,4200],[1031000,4200]],"kin":true},{"op":"chu","l":"CHU","p":[1034100,2600],"t":"PHONG NGU","cao":200,"can":"giua"},{"op":"net","l":"TUONG","p":[[1031100,100],[1031900,500]]},{"op":"net","l":"TUONG","p":[[1031100,500],[1031900,100]]}'),
  @('buong gen 0,8 x 0,8 o goc phong', 1043000, 6200, 4200, @(23.19), 0.05, '{"op":"net","l":"TUONG","p":[[1044000,100],[1049100,100],[1049100,4100],[1043100,4100],[1043100,1000],[1044000,1000]],"kin":true},{"op":"net","l":"TUONG","p":[[1043100,100],[1043900,100]]},{"op":"net","l":"TUONG","p":[[1043900,100],[1043900,900]]},{"op":"net","l":"TUONG","p":[[1043900,900],[1043100,900]]},{"op":"net","l":"TUONG","p":[[1043100,900],[1043100,100]]},{"op":"net","l":"TUONG","p":[[1043000,0],[1049200,0],[1049200,4200],[1043000,4200]],"kin":true},{"op":"chu","l":"CHU","p":[1046100,2600],"t":"PHONG NGU","cao":200,"can":"giua"}'),
  @('hai tu 1,2 x 0,6 sat tuong cach nhau 0,6: khong phai hop', 1055000, 5100, 4100, @(20), 0.05, '{"op":"tuong","p":[[1055000,0],[1060100,0],[1060100,4100],[1055000,4100]],"d":100,"kin":true},{"op":"chu","l":"CHU","p":[1057550,1450],"t":"PHONG NGU","cao":200,"can":"giua"},{"op":"net","l":"TB","p":[[1055650,3450],[1056850,3450],[1056850,4050],[1055650,4050]],"kin":true},{"op":"net","l":"TB","p":[[1055700,3500],[1056800,3500],[1056800,4000],[1055700,4000]],"kin":true},{"op":"net","l":"TB","p":[[1057450,3450],[1058650,3450],[1058650,4050],[1057450,4050]],"kin":true},{"op":"net","l":"TB","p":[[1057500,3500],[1058600,3500],[1058600,4000],[1057500,4000]],"kin":true}'),
  @('hanh lang L khong cua: mot vung', 1066000, 12000, 10000, @(35.64), 0.1, '{"op":"tuong","p":[[1066000,0],[1078000,0],[1078000,10000],[1076000,10000],[1076000,2000],[1066000,2000]],"d":200,"kin":true}'),
  @('hanh lang T khong cua: mot vung', 1084000, 16000, 9000, @(41.04), 0.1, '{"op":"tuong","p":[[1084000,0],[1100000,0],[1100000,2000],[1093000,2000],[1093000,9000],[1091000,9000],[1091000,2000],[1084000,2000]],"d":200,"kin":true}'),
  @('hanh lang chu thap khong cua: mot vung', 1106000, 16000, 16000, @(53.64), 0.1, '{"op":"tuong","p":[[1106000,7000],[1113000,7000],[1113000,0],[1115000,0],[1115000,7000],[1122000,7000],[1122000,9000],[1115000,9000],[1115000,16000],[1113000,16000],[1113000,9000],[1106000,9000]],"d":200,"kin":true}'),
  @('hanh lang T, vach + cua di 900 o mieng: van tach', 1128000, 16000, 9000, @(12.33, 28.44), 0.12, '{"op":"tuong","p":[[1128000,0],[1144000,0],[1144000,2000],[1137000,2000],[1137000,9000],[1135000,9000],[1135000,2000],[1128000,2000]],"d":200,"kin":true},{"op":"tuong","p":[[1135000,2000],[1137000,2000]],"d":200},{"op":"cua","p":[1136000,2000],"w":900,"ve":[1136000,3000],"mo":"trai"}'),
  @('hanh lang T, cua truot o mieng: van tach', 1150000, 16000, 9000, @(12.42, 28.44), 0.2, '{"op":"tuong","p":[[1150000,0],[1166000,0],[1166000,2000],[1159000,2000],[1159000,9000],[1157000,9000],[1157000,2000],[1150000,2000]],"d":200,"kin":true},{"op":"net","l":"CUA","p":[[1157100,1880],[1158100,1880],[1158100,1920],[1157100,1920]],"kin":true},{"op":"net","l":"CUA","p":[[1157900,1920],[1158900,1920],[1158900,1960],[1157900,1960]],"kin":true}'),
  @('bac lech 0,30 (goc L doi goc L, loi 1,2 m): tach', 1192000, 11400, 10200, @(22.56, 23.04, 30.82, 31.44), 0.35, '{"op":"tuong","p":[[1192000,0],[1203400,0],[1203400,10200],[1192000,10200]],"kin":true},{"op":"net","l":"TUONG","p":[[1192100,5300],[1196900,5300],[1196900,10100]]},{"op":"net","l":"TUONG","p":[[1192100,5100],[1197100,5100],[1197100,10100]]},{"op":"net","l":"TUONG","p":[[1203300,4800],[1198500,4800],[1198500,100]]},{"op":"net","l":"TUONG","p":[[1203300,5000],[1198300,5000],[1198300,100]]}'),
  @('bac lech 0,40: qua 0,35 la mot vung', 1209000, 11600, 10400, @(21.12, 23.04, 64), 0.1, '{"op":"net","l":"TUONG","p":[[1209000,0],[1220600,0]]},{"op":"net","l":"TUONG","p":[[1209200,200],[1220400,200]]},{"op":"net","l":"TUONG","p":[[1209200,10200],[1220400,10200]]},{"op":"net","l":"TUONG","p":[[1209000,10400],[1220600,10400]]},{"op":"net","l":"TUONG","p":[[1209000,0],[1209000,10400]]},{"op":"net","l":"TUONG","p":[[1209200,200],[1209200,10200]]},{"op":"net","l":"TUONG","p":[[1220400,200],[1220400,10200]]},{"op":"net","l":"TUONG","p":[[1220600,0],[1220600,10400]]},{"op":"net","l":"TUONG","p":[[1209200,5200],[1214200,5200]]},{"op":"net","l":"TUONG","p":[[1209200,5400],[1214000,5400]]},{"op":"net","l":"TUONG","p":[[1214000,5400],[1214000,10200]]},{"op":"net","l":"TUONG","p":[[1214200,5200],[1214200,10200]]},{"op":"net","l":"TUONG","p":[[1215600,4600],[1220400,4600]]},{"op":"net","l":"TUONG","p":[[1215400,4800],[1220400,4800]]},{"op":"net","l":"TUONG","p":[[1215400,200],[1215400,4800]]},{"op":"net","l":"TUONG","p":[[1215600,200],[1215600,4600]]}'),
  # 23/12 chot (phong 8 x 6 = 48): tru hop ke ca thanh 100: goc 0,9 x 0,9 -> 47,19; 1,1 x 0,7 -> 47,23; giua tuong 1,0 x 0,9 -> 47,10; 1,2 x 0,7 -> 47,16; 0,8 x 0,4 -> 47,68.
  @('hop dau X long 800 x 800 o goc, thanh 100', 1400000, 8200, 6200, @(47.19), 0.03, '{"op":"tuong","p":[[1400000,0],[1408200,0],[1408200,6200],[1400000,6200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1402500,2200],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"net","l":"TUONG","p":[[1400100,5200],[1401000,5200]]},{"op":"net","l":"TUONG","p":[[1401000,5200],[1401000,6100]]},{"op":"net","l":"TUONG","p":[[1400100,5300],[1400900,5300]]},{"op":"net","l":"TUONG","p":[[1400900,5300],[1400900,6100]]},{"op":"net","l":"NET MANH","p":[[1400100,5300],[1400900,6100]]},{"op":"net","l":"NET MANH","p":[[1400100,6100],[1400900,5300]]}'),
  @('hop dau X long 1000 x 600 o goc, thanh 100', 1414000, 8200, 6200, @(47.23), 0.03, '{"op":"tuong","p":[[1414000,0],[1422200,0],[1422200,6200],[1414000,6200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1416500,2200],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"net","l":"TUONG","p":[[1414100,5400],[1415200,5400]]},{"op":"net","l":"TUONG","p":[[1415200,5400],[1415200,6100]]},{"op":"net","l":"TUONG","p":[[1414100,5500],[1415100,5500]]},{"op":"net","l":"TUONG","p":[[1415100,5500],[1415100,6100]]},{"op":"net","l":"NET MANH","p":[[1414100,5500],[1415100,6100]]},{"op":"net","l":"NET MANH","p":[[1414100,6100],[1415100,5500]]}'),
  @('hop dau X long 800 x 800 giua tuong', 1428000, 8200, 6200, @(47.1), 0.03, '{"op":"tuong","p":[[1428000,0],[1436200,0],[1436200,6200],[1428000,6200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1430500,2200],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"net","l":"TUONG","p":[[1431000,6100],[1431000,5200],[1432000,5200],[1432000,6100]]},{"op":"net","l":"TUONG","p":[[1431100,6100],[1431100,5300],[1431900,5300],[1431900,6100]]},{"op":"net","l":"NET MANH","p":[[1431100,5300],[1431900,6100]]},{"op":"net","l":"NET MANH","p":[[1431100,6100],[1431900,5300]]}'),
  @('hop dau X long 1000 x 600 giua tuong', 1442000, 8200, 6200, @(47.16), 0.03, '{"op":"tuong","p":[[1442000,0],[1450200,0],[1450200,6200],[1442000,6200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1444500,2200],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"net","l":"TUONG","p":[[1445000,6100],[1445000,5400],[1446200,5400],[1446200,6100]]},{"op":"net","l":"TUONG","p":[[1445100,6100],[1445100,5500],[1446100,5500],[1446100,6100]]},{"op":"net","l":"NET MANH","p":[[1445100,5500],[1446100,6100]]},{"op":"net","l":"NET MANH","p":[[1445100,6100],[1446100,5500]]}'),
  @('hop gen nong 600 x 300 giua tuong', 1456000, 8200, 6200, @(47.68), 0.03, '{"op":"tuong","p":[[1456000,0],[1464200,0],[1464200,6200],[1456000,6200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1458500,2200],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"net","l":"TUONG","p":[[1459000,6100],[1459000,5700],[1459800,5700],[1459800,6100]]},{"op":"net","l":"TUONG","p":[[1459100,6100],[1459100,5800],[1459700,5800],[1459700,6100]]},{"op":"net","l":"NET MANH","p":[[1459100,5800],[1459700,6100]]},{"op":"net","l":"NET MANH","p":[[1459100,6100],[1459700,5800]]}'),
  @('cot dac 400 loi vao phong: ranh ke thang', 1470000, 8200, 6200, @(48), 0.03, '{"op":"tuong","p":[[1470000,0],[1478200,0],[1478200,6200],[1470000,6200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1472500,2200],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"net","l":"COT","p":[[1473100,5700],[1473500,5700],[1473500,6100],[1473100,6100]],"kin":true}'),
  @('hai tu 1000 x 600 hai net vien 50 cach nhau 600: khong khoet', 1484000, 8200, 6200, @(48), 0.03, '{"op":"tuong","p":[[1484000,0],[1492200,0],[1492200,6200],[1484000,6200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1486500,2200],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"net","l":"TB","p":[[1485100,5500],[1486100,5500],[1486100,6100],[1485100,6100]],"kin":true},{"op":"net","l":"TB","p":[[1485150,5550],[1486050,5550],[1486050,6050],[1485150,6050]],"kin":true},{"op":"net","l":"TB","p":[[1486700,5500],[1487700,5500],[1487700,6100],[1486700,6100]],"kin":true},{"op":"net","l":"TB","p":[[1486750,5550],[1487650,5550],[1487650,6050],[1486750,6050]],"kin":true}'),
  @('hai tu 1200 x 600 hai net vien 50 cach nhau 600: khong khoet', 1498000, 8200, 6200, @(48), 0.03, '{"op":"tuong","p":[[1498000,0],[1506200,0],[1506200,6200],[1498000,6200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1500500,2200],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"net","l":"TB","p":[[1499100,5500],[1500300,5500],[1500300,6100],[1499100,6100]],"kin":true},{"op":"net","l":"TB","p":[[1499150,5550],[1500250,5550],[1500250,6050],[1499150,6050]],"kin":true},{"op":"net","l":"TB","p":[[1500900,5500],[1502100,5500],[1502100,6100],[1500900,6100]],"kin":true},{"op":"net","l":"TB","p":[[1500950,5550],[1502050,5550],[1502050,6050],[1500950,6050]],"kin":true}'),
  @('KHO 1,0 x 2,0 co ten: co vung rieng', 1512000, 9400, 6200, @(2, 48), 0.03, '{"op":"tuong","p":[[1512000,0],[1520200,0],[1520200,6200],[1512000,6200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1514500,2200],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"tuong","p":[[1520200,0],[1521400,0],[1521400,2200],[1520200,2200]],"d":200,"kin":true},{"op":"chu","l":"TEXT","p":[1520800,1100],"t":"KHO","cao":250,"can":"giua"}'),
  @('ten_khong_vung: P.KHACH dung ngoai moi vung', 1226000, 6500, 4100, @(16), 0.05, '{"op":"tuong","p":[[1226000,0],[1230100,0],[1230100,4100],[1226000,4100]],"d":100,"kin":true},{"op":"chu","l":"CHU","p":[1232500,2000],"t":"P.KHACH","cao":250,"can":"giua"}')
)
# Ca bac lech 0,30 ep "cach":"khoi": kiem luat tach cua khoi cung; tu chon lay cach cu (3 vung, luat e it vung hon).
$opMd = $dsMd | ForEach-Object { $hMd = "[$($_[1] - 1500),-1500,$($_[1] + $_[2] + 1500),$($_[3] + 1500)]"
  "$($_[6]),{`"op`":`"rai_phong`",$(if ($_[0] -like 'bac lech 0,30*') { '"cach":"khoi",' })`"ma`":`"BC_NHIET`",`"hop`":$hMd,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$hMd}" }
# Goc kinh bo cong R1,25 / 1,35 (ARC, spec khong co cung): 6 x 5 - (1 - pi / 4) x 1,25^2 = 29,66. Hang dau thang giua hanh lang: L 19,8 x 1,8 + 2,7 x 5,4 = 50,22 (3 + 1 dau),
# chu thap 20 x 2 + 2 x 2 x 5 = 60 (3 + 1 + 1), nga ba bac 0,1 mm 14,85 x 1,2 + 1,2 x 11,1 = 31,14 (3 + 2).
$raiMd = @(@('L', 1300000, '[0,0],[19800,0],[19800,1800],[2700,1800],[2700,7200],[0,7200]', 50.22, 4, 900, @(3300, 9900, 16500)),
  @('chu thap', 1330000, '[0,5000],[9000,5000],[9000,0],[11000,0],[11000,5000],[20000,5000],[20000,7000],[11000,7000],[11000,12000],[9000,12000],[9000,7000],[0,7000]', 60, 5, 6000, @(3350, 10000, 16650)),
  @('T, hai mep lech 0,1 mm', 1360000, '[0,0],[14850,0],[14850,1200.1],[13450,1200.1],[13450,12300],[12250,12300],[12250,1200],[0,1200]', 31.14, 5, 600, @(2475, 7425, 12375)))
$opRai = $raiMd | ForEach-Object { $xr = $_[1]; $pr = [regex]::Replace($_[2], '\[([\d.]+),', { param($m) "[$($xr + [double]$m.Groups[1].Value)," })
  "{`"op`":`"rai`",`"ma`":`"BC_NHIET`",`"vung`":[$pr]},{`"op`":`"doc`",`"gi`":`"dt`",`"l`":`"PCCC_BC`",`"hop`":[$($xr - 1000),-1000,$($xr + 25000),15000]}" }
"{`"ops`":[$(@($opMd) -join ',')]}" | Set-Content -Encoding ascii "$T\kcmd.json"
('{"ops":[{"op":"net","l":"TUONG","p":[[1261250,0],[1266000,0],[1266000,5000],[1260000,5000],[1260000,1250]]},{"op":"net","l":"TUONG","p":[[1261250,-100],[1266100,-100],[1266100,5100],[1259900,5100],[1259900,1250]]},' +
 '{"op":"vung_tu_dong","p":[[1263000,2500]],"hop":[1258000,-2000,1268000,7000]},' + (@($opRai) -join ',') + ']}') | Set-Content -Encoding ascii "$T\kcmd2.json"
# Bam diem tinh dien tich khong "hop", khong "cach": phong 6 x 4 = 24,00 co cua (L1) / cua so 1,5 m (L4) ra ngoai, mot hop 3 x 3 m cach 300 m. Moi ca xoa sach ban ve truoc.
('{"ops":[{"op":"xoa","l":"*"},{"op":"tuong","p":[[-100,-100],[6100,-100],[6100,4100],[-100,4100]],"d":200,"kin":true},{"op":"cua","p":[3000,-100],"w":900,"ve":[3000,1000],"mo":"trai"},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[306000,0],[309000,0],[309000,3000],[306000,3000]]},{"op":"vung_tu_dong","p":[[3000,2000]]}]}') | Set-Content -Encoding ascii "$T\kcmdL1.json"
('{"ops":[{"op":"xoa","l":"*"},' + ((@('-200,-200', '2000,0'), @('3500,-200', '6200,0'), @('-200,0', '0,4000'), @('6000,0', '6200,4000'), @('-200,4000', '6200,4200'), @('306000,0', '309000,3000') | ForEach-Object {
  $a, $b = ($_[0] -split ','), ($_[1] -split ','); "{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":[[$($a[0]),$($a[1])],[$($b[0]),$($a[1])],[$($b[0]),$($b[1])],[$($a[0]),$($b[1])]]}" }) -join ',') + ',' +
  ((-200, -120, -80, 0 | ForEach-Object { "{`"op`":`"net`",`"l`":`"CUA`",`"p`":[[2000,$_],[3500,$_]]}" }) -join ',') + ',{"op":"vung_tu_dong","p":[[3000,2000]]}]}') | Set-Content -Encoding ascii "$T\kcmdL4.json"
# E67b: 9,8 x 6,8 - 0,1 x 2,9 = 66,35, vach lung 100 ho 3,9 m: vung rai (vung_tu_dong) tach hai theo luat 4: 5,85 x 6,8 = 39,78 va 3,85 x 6,8 = 26,18,
# dai o mo 3,9 x 0,1 = 0,39 nhap vao mot trong hai (luat 5), tong 66,35; lenh PCCC_DIENTICH khong tach: 66,35.
'{"ops":[{"op":"xoa","l":"*"},{"op":"tuong","p":[[0,0],[10000,0],[10000,7000],[0,7000]],"d":200,"kin":true},{"op":"tuong","p":[[6000,0],[6000,3000]],"d":100,"vach":true},{"op":"cua","p":[3000,0],"w":900,"ve":[3000,1500],"mo":"trai"},{"op":"vung_tu_dong","p":[[2000,3000]]},{"op":"vung_tu_dong","p":[[8000,3000]]}]}' | Set-Content -Encoding ascii "$T\kcmdE.json"
# Doi cach_vung trong cung mot phien AutoCAD: khong khoa => tu chon, bam diem lay khoi cung truoc ("cach":"khoi"); "cu" => cach cu, khong ghi "cach".
'{"ops":[{"op":"xoa","l":"*"},{"op":"tuong","p":[[0,0],[4100,0],[4100,4100],[0,4100]],"d":100,"kin":true},{"op":"vung_tu_dong","p":[[2000,2000]],"hop":[-1000,-1000,5100,5100]}]}' | Set-Content -Encoding ascii "$T\kcmdM.json"
Copy-Item "$T\kcmdM.json" "$T\kcmdC.json"
$cungMd = '(progn (foreach r (quote (1250.0 1350.0)) (entmake (list (quote (0 . "ARC")) (quote (8 . "09.CUA")) (quote (10 1261250.0 1250.0 0.0)) (cons 40 r) (cons 50 pi) (cons 51 (* 1.5 pi))))) (princ))'
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kcmd.dwg`"", 'PCCC_SPEC', "$T\kcmd.json", $cungMd, 'PCCC_SPEC', "$T\kcmd2.json",
  'PCCC_SPEC', "$T\kcmdL1.json", 'PCCC_SPEC', "$T\kcmdL4.json", 'PCCC_SPEC', "$T\kcmdE.json", 'PCCC_DIENTICH', '2000,3000', '', 'PCCC_DIENTICH', '8000,3000', '', 'PCCC_SPEC', "$T\kcmdM.json", (DatCach 'cu'), 'PCCC_SPEC', "$T\kcmdC.json", (DatCach ''), '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkcmd.scr"
$pmd = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkcmd.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkcmd.out.txt"
$xongMd = $pmd.WaitForExit(180000); if (-not $xongMd) { Stop-Process -Id $pmd.Id -Force; $pmd.WaitForExit() }
[IO.File]::WriteAllText("$T\cai_dat.json", $cdMd)
if (-not $xongMd) { throw "accoreconsole qua 3 phut (ca mac dinh khoi cung): $T\kbkcmd.out.txt" }
$kmd = DocKq 'kcmd'; $kmd2 = DocKq 'kcmd2'
Kiem ($kmd -and $kmd.ok -eq $true -and $kmd2 -and $kmd2.ok -eq $true) "Mac dinh khoi cung: hai goi spec chay sach (loi: $(@(@($kmd.loi) + @($kmd2.loi) | Where-Object { $_ } | ForEach-Object { "$($_.i) $($_.op)" }) -join ', '))"
for ($i = 0; $i -lt $dsMd.Count; $i++) { $c = $dsMd[$i]
  $m2 = @(if ($kmd) { @($kmd.doc[$i].ds) | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object })
  $dung = $m2.Count -eq $c[4].Count; for ($j = 0; $dung -and $j -lt $m2.Count; $j++) { $dung = [Math]::Abs($m2[$j] - $c[4][$j]) -le $c[5] }
  Kiem $dung "Mac dinh khoi cung, $($c[0]): $($c[4] -join ' | ') +- $($c[5]) m2 (co: $($m2 -join ' | '))" }
$tkv = @(if ($kmd) { @($kmd.rai)[-1].ten_khong_vung })
Kiem ($tkv.Count -eq 1 -and $tkv[0] -match '^P\.KHACH@') "Mac dinh khoi cung: ten_khong_vung bao dung mot chu P.KHACH, kem toa do (co: $($tkv -join '; '))"
$gk = @(if ($kmd2) { $kmd2.vung_tu_dong })
Kiem ($gk.Count -eq 1 -and [Math]::Abs($gk[0].m2 - 29.66) -le 0.03) "Mac dinh khoi cung, goc kinh bo cong R1,25 / 1,35: 29,66 m2 (co: $($gk.m2 -join ' | '))"
for ($i = 0; $i -lt $raiMd.Count; $i++) { $c = $raiMd[$i]
  $r = if ($kmd2) { @($kmd2.rai)[$i] }; $dMd = @(if ($kmd2) { @($kmd2.doc)[$i].ds | Where-Object { $_.p } })
  $thieu = @($c[6] | Where-Object { $x = $_ + $c[1]; -not @($dMd | Where-Object { [Math]::Abs($_.p[0] - $x) -le 60 -and [Math]::Abs($_.p[1] - $c[5]) -le 60 }).Count })
  Kiem ($r -and $dMd.Count -eq $c[4] -and $thieu.Count -eq 0) "Rai hanh lang $($c[0]) $($c[3]) m2: $($c[4]) dau, ba dau doan dai mot hang y $($c[5]) (co $($dMd.Count) dau; thieu x $($thieu -join ','))" }
foreach ($c in @(@('kcmdL1', 'cua ra ngoai'), @('kcmdL4', 'cua so 1,5 m ra ngoai'))) { $k = DocKq $c[0]
  Kiem ($k -and $k.ok -eq $true -and [Math]::Abs(@($k.vung_tu_dong)[0].m2 - 24) -le 0.05) "Mac dinh khoi cung, bam diem phong co $($c[1]), vat cach 300 m: 24,00 m2 (co: $(@($k.vung_tu_dong)[0].m2); loi: $(@($k.loi | ForEach-Object { $_.ly_do }) -join '; '))" }
$k = DocKq 'kcmdE'
$mE = @(if ($k) { @($k.vung_tu_dong | ForEach-Object { [double]$_.m2 }) | Sort-Object })
Kiem ($k -and $k.ok -eq $true -and $mE.Count -eq 2 -and $mE[0] -ge 26.13 -and $mE[0] -le 26.62 -and $mE[1] -ge 39.73 -and $mE[1] -le 40.22 -and [Math]::Abs($mE[0] + $mE[1] - 66.35) -le 0.05) `
  "Mac dinh khoi cung, vach lung ho 3,9 m: vung rai tach hai 26,18 | 39,78 + dai o mo 0,39 (co: $($mE -join ' | '); loi: $(@($k.loi | ForEach-Object { $_.ly_do }) -join '; '))"
$dtE = @([regex]::Matches((DocRa 'kbkcmd'), 'PCCC_DIENTICH phong=1 m2=(\S+)') | ForEach-Object { $_.Groups[1].Value })
Kiem ($dtE.Count -eq 2 -and $dtE[0] -eq '66.35' -and $dtE[1] -eq '66.35') "Mac dinh khoi cung, PCCC_DIENTICH hai ben vach lung ho 3,9 m: mot phong 66,35 m2 (co: $($dtE -join ' | '))"
$kM = DocKq 'kcmdM'; $kC = DocKq 'kcmdC'
Kiem ($kM -and $kC -and @($kM.vung_tu_dong)[0].cach -eq 'khoi' -and -not @($kC.vung_tu_dong)[0].cach -and @($kM.vung_tu_dong)[0].m2 -eq 16 -and @($kC.vung_tu_dong)[0].m2 -eq 16) `
  "cai_dat khong co cach_vung = tu chon (bam diem: khoi cung truoc); cach_vung cu quay lai cach cu, doi ngay trong phien (cach: $(@($kM.vung_tu_dong)[0].cach) / $(@($kC.vung_tu_dong)[0].cach); m2 $(@($kM.vung_tu_dong)[0].m2) / $(@($kC.vung_tu_dong)[0].m2))"
# 23/12 TU CHON CACH NHAN VUNG (cach_vung = tu, mac dinh): moi luat a-e mot ca nho. Phong mot net layer 0 chi cach cu thay; phong hai net ca hai cach thay.
function Hcn($l, $x0, $y0, $x1, $y1) { "{`"op`":`"net`",`"l`":`"$l`",`"kin`":true,`"p`":[[$x0,$y0],[$x1,$y0],[$x1,$y1],[$x0,$y1]]}" }
function PhongTc($x, $w, $h) { "$(Hcn '0' ($x - 200) -200 ($x + $w + 200) ($h + 200)),$(Hcn '0' $x 0 ($x + $w) $h)" }
$luoiTc = (1..5 | ForEach-Object { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$(100000 + 2000 * $_),0],[$(100000 + 2000 * $_),12000]]},{`"op`":`"net`",`"l`":`"0`",`"p`":[[100000,$(2000 * $_)],[112000,$(2000 * $_)]]}" }) -join ','
$vachTc = '{"op":"tuong","p":[[400000,0],[410000,0],[410000,7000],[400000,7000]],"d":200,"kin":true},{"op":"tuong","p":[[406000,0],[406000,3000]],"d":100,"vach":true},{"op":"cua","p":[403000,0],"w":900,"ve":[403000,1500],"mo":"trai"}'
# Phong 16 x 12 = 192 tuong to hatch ($hatTc), ban cong 1,5 x 8 m ben phai: lan can hai net cach 100, lan can duoi ho 0,7 m chi cach cu khep.
function BanCongTc($x) { "$(PhongTc $x 16000 12000),$(Hcn '0' ($x + 16200) 8000 ($x + 17900) 8200),$(Hcn '0' ($x + 17700) -200 ($x + 17800) 8000),$(Hcn '0' ($x + 16900) -1500 ($x + 17000) 0),$(Hcn '0' ($x + 17000) -200 ($x + 17700) -100)" }
function HatTc($x1, $y1, $x2, $y2) { '-HATCH', 'P', 'SOLID', 'W', 'N', "$x1,$y1", "$x2,$y1", "$x2,$y2", "$x1,$y2", 'C', '', '' }
$hatTc = @(foreach ($x in 1100000, 1200000) { foreach ($q in @(-200, -200, 16200, 0), @(-200, 12000, 16200, 12200), @(-200, 0, 0, 12000), @(16000, 0, 16200, 12000), @(16200, 8000, 17900, 8200)) {
  HatTc ($x + $q[0]) $q[1] ($x + $q[2]) $q[3] } })
# Hinh V6 cua nguoi soat 23/12: phong 31,06 co dai 1,5 x 6,8 giap tuong 110 hai net khong hatch, khoi cung mat dai do; them vach lung (khoi cung chia 2) va ban cong (chi cach cu) cho bang so vung.
function DaiTc($x) { "$(PhongTc $x 16000 12000),$(DaiRoiTc $x)" }
function DaiRoiTc($x) { ((@(16200, 6800, 20910, 7000), @(16200, -200, 19300, 0), @(19200, 0, 19300, 2900), @(20800, -200, 20910, 6800), @(20000, -1500, 20100, 0), @(20100, -200, 20800, -90) | ForEach-Object { Hcn '0' ($x + $_[0]) $_[1] ($x + $_[2]) $_[3] }) -join ',') + ",{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$($x + 17700),3400],`"t`":`"PHONG KHACH`",`"cao`":200,`"can`":`"giua`"}" }
function V6Tc($x) { "$(DaiTc $x),$(PhongTc ($x + 50000) 16000 12000),$(PhongTc ($x + 100000) 16000 12000),$(PhongTc ($x + 150000) 9800 6800),$(Hcn '0' ($x + 155850) 0 ($x + 155950) 2900),$(BanCongTc ($x + 215000))" }
function HatPhongTc($x, $w, $h) { (HatTc ($x - 200) -200 ($x + $w + 200) 0) + (HatTc ($x - 200) $h ($x + $w + 200) ($h + 200)) + (HatTc ($x - 200) 0 $x $h) + (HatTc ($x + $w) 0 ($x + $w + 200) $h) }
$hatTc += (HatPhongTc 1300000 16000 12000) + (HatPhongTc 1350000 16000 12000) + (HatPhongTc 1400000 16000 12000) + (HatPhongTc 1450000 9800 6800) + (HatPhongTc 1515000 16000 12000) + (HatTc 1531200 8000 1532900 8200) + (HatTc 1316200 6800 1320910 7000) + (HatTc 1316200 -200 1319300 0)
$hatTc += (HatPhongTc 1600000 32000 6000) + (HatPhongTc 1650000 9800 6800)
$hatTc += (HatTc 1576000 -200 1576200 7000) + (HatTc 1576200 6800 1580910 7000) + (HatTc 1576200 -200 1579300 0) + (HatPhongTc 1594000 3400 4000)
$hatTc += (HatPhongTc 1225000 16000 12000) + (HatTc 1241200 6800 1245910 7000) + (HatTc 1241200 -200 1244300 0) + (HatPhongTc 1275000 16000 12000)
$dsTc = @(  # ten, x0, cach dung, so vung, tong m2, cach_vi, so can_soat, mau can_soat, hinh, be rong khung (bo = 20000)
  @('a, chi cach cu ra vung', 0, 'cu', 1, 16, 'kh\S+ng ra v\S+ng n\S+o$', 0, '', (Hcn '0' 0 0 4000 4000)),
  @('b, cach cu xe vun theo net gach', 100000, 'khoi', 5, 144, 'v\S+n \(s\S+ v\S+ng g\S+p h\S+n 3 l\S+n, trung b\S+nh m\S+t v\S+ng nh\S+ h\S+n 1/3: c\S+ch c\S+ [\d.]+ m\S+, kh\S+i c\S+ng 28\.8 m\S+\)$', 5, '^5@116250,1000 ch\S+ c\S+ch c\S+ c\S+ v\S+ng$', "$(PhongTc 100000 12000 12000),$luoiTc,$(Hcn '0' 115000 0 117500 2000)"),
  @('c, phong co ten chi cach cu co', 200000, 'cu', 2, 68, 't\S+n ph\S+ng n\S+m ngo\S+i v\S+ng h\S+n$', 0, '', "$(PhongTc 200000 8000 8000),$(Hcn '0' 210000 0 212000 2000),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[211000,1000],`"t`":`"PHONG A`",`"cao`":200,`"can`":`"giua`"}"),
  # 27/12: lay cach cu cung vay, moi phong khong ten, khong cua ma khoi cung khong co vung la mot dong can_soat (so vung, m2 khong doi).
  @('d, phong khong ten, tong m2 hon 10 %', 300000, 'cu', 2, 52, 'tr\S+n 10 %$', 1, '', "$(PhongTc 300000 6000 6000),$(Hcn '0' 310000 0 314000 4000)"),
  @('e, cach cu it vung hon', 400000, 'cu', 1, 66.35, '^\S+ .*\S+t \S+i\S+m h\S+n \(.*: c\S+ch c\S+ 1 \+ 2 x 0 = 1, kh\S+i c\S+ng 2 \+ 2 x 0 = 2\)$', 1, '^66\.4@404995\.6,3508\.5 c\S+ch c\S+ g\S+p 2 v\S+ng', $vachTc),
  @('e1, bang so vung, khong khac cho nao: khoi cung', 500000, 'khoi', 1, 16, 'b\S+ng nhau \(1\), kh\S+ng kh\S+c ch\S+ n\S+o: kh\S+i c\S+ng$', 0, '', '{"op":"tuong","p":[[500000,0],[504100,0],[504100,4100],[500000,4100]],"d":100,"kin":true}'),
  @('b, it vung khong phai la xe vun: mot o nho hai net, bon phong mot net', 700000, 'cu', 5, 85, 'tr\S+n 10 %$', 4, '', "$(PhongTc 700000 2000 2500),$(Hcn '0' 703000 0 707000 5000),$(Hcn '0' 708000 0 712000 5000),$(Hcn '0' 713000 0 717000 5000),$(Hcn '0' 703000 6000 707000 11000)"),
  @('e2, bang so vung, khoi cung de trong mot phong: cach cu (24/12: so diem, khong con "co cho khac thi giu cach cu")', 800000, 'cu', 2, 71.35, ': c\S+ch c\S+ 2 \+ 2 x 0 = 2, kh\S+i c\S+ng 2 \+ 2 x 1 = 4\)$', 2, '^66\.4@80\d+[\d.,]* c\S+ch c\S+ g\S+p 2 v\S+ng', "$(PhongTc 800000 9800 6800),$(Hcn '0' 805850 0 805950 2900),$(Hcn '0' 811800 0 813800 2500)"),
  @('e2, it vung vi de trong phong: khong thang', 900000, 'cu', 2, 69, ': c\S+ch c\S+ 2 \+ 2 x 0 = 2, kh\S+i c\S+ng 1 \+ 2 x 1 = 3\)$', 1, '', "$(PhongTc 900000 8000 8000),$(Hcn '0' 910000 0 912000 2500)"),
  # Bo may khoanh xong hai tang da duyet tu doi sang cach cu (nguoi soat 23/12). Hoang Anh 2 T2: hai cach chia / gop khac nhau ma khong ai de trong phong. Karaoke L1: khoi cung chi thieu ban cong.
  # 29/12: 2 thanh 3 dau, vung khong doi: phong 47,6 m2 kin, khong ten, khong cua, khong o mo nay co dau soat rieng (mai don, bon cay o truong hoc cung dang do).
  @('e1, bang so vung, chi khac cho chia / gop, khong cach nao de trong phong: khoi cung', 1000000, 'khoi', 3, 113.95, 'b\S+ng nhau \(3\), kh\S+ng c\S+ch n\S+o \S+ tr\S+ng ph\S+ng: kh\S+i c\S+ng$', 3, '^47\.6@\S+ kh\S+i c\S+ng g\S+p 2 v\S+ng', "$(PhongTc 1000000 9800 6800),$(Hcn '0' 1005850 0 1005950 2900),$(PhongTc 1010000 7000 6800),{`"op`":`"net`",`"l`":`"0`",`"p`":[[1014000,0],[1014000,6800]]}"),
  @('e2, chi thieu ban cong ngoai lan can (khong phai phong de trong): khoi cung', 1100000, 'khoi', 1, 192, ': c\S+ch c\S+ 2 \+ 2 x 0 = 2, kh\S+i c\S+ng 1 \+ 2 x 0 = 1\)$', 1, '^12\.2@\S+ ch\S+ c\S+ch c\S+ c\S+ v\S+ng$', (BanCongTc 1100000)),
  @('e2, dai do nhung ngoai net doi con phong: ca hai la phong de trong, cach cu (24/12: dai do giu vung, in mot dong nghi la ban cong)', 1200000, 'cu', 3, 210.45, ': c\S+ch c\S+ 3 \+ 2 x 0 = 3, kh\S+i c\S+ng 1 \+ 2 x 2 = 5\)$', 3, '^12\.2@\S+ nghi l\S+ ban c\S+ng', "$(BanCongTc 1200000),$(PhongTc 1218200 1400 4500)"),
  # 24/12, hai tang that chon sai. Nha pho T1: bang so vung, cach cu de trong mot phong (day: phong ho 3,5 m chi khoi cung khep). Karaoke T2: khoi cung it hon mot vung (day: vach mot net) nhung bo trong mot mang cua phong khac.
  # 27/12: them dong can_soat cua phong 25 m2 khong ten, khong cua ma cach cu khong co vung.
  @('e2, bang so vung, cach cu de trong mot phong: khoi cung', 1900000, 'khoi', 2, 313, ': c\S+ch c\S+ 2 \+ 2 x 1 = 4, kh\S+i c\S+ng 2 \+ 2 x 0 = 2\)$', 2, '^288@\S+ kh\S+i c\S+ng g\S+p 2 v\S+ng', "$(PhongTc 1900000 24000 12000),{`"op`":`"net`",`"l`":`"0`",`"p`":[[1912000,0],[1912000,12000]]},{`"op`":`"net`",`"l`":`"0`",`"kin`":true,`"p`":[[1931000,750],[1931000,0],[1926000,0],[1926000,5000],[1931000,5000],[1931000,4250],[1931200,4250],[1931200,5200],[1925800,5200],[1925800,-200],[1931200,-200],[1931200,750]]}", 36000),
  @('e2, khoi cung it hon mot vung nhung bo trong mot mang cua phong khac: cach cu', 1225000, 'cu', 4, 415.06, ' 2 x s\S+ m\S+ng b\S+ tr\S+ng c\S+a ph\S+ng kh\S+c: c\S+ch c\S+ 4 \+ 2 x 0 \+ 2 x 0 = 4, kh\S+i c\S+ng 3 \+ 2 x 0 \+ 2 x 1 = 5\)$', 1, '^192@\S+ c\S+ch c\S+ chia 2 v\S+ng', "$(DaiTc 1225000),$(PhongTc 1275000 16000 12000),{`"op`":`"net`",`"l`":`"0`",`"p`":[[1283000,0],[1283000,12000]]}", 68000),
  # Nguoi soat 23/12: phong bi khoi cung bo mat mot dai (cach thang van phu tren 20 %) thi can_soat phai bao; hai cach chi lech be day tuong thi khong.
  @('V6, khoi cung bo mot mang 4,8 m2 cua phong 31,1 (truoc 24/12 mat ca dai 10,3): phai bao', 1300000, 'khoi', 7, 860.6, 'kh\S+ng c\S+ch n\S+o \S+ tr\S+ng ph\S+ng: kh\S+i c\S+ng$', 3, '^4\.[78]@\S+ kh\S+i c\S+ng b\S+ tr\S+ng m\S+t ph\S+n \(c\S+ch c\S+ c\S+ v\S+ng 31\.1\)$', (V6Tc 1300000), 240000),
  @('doi chung, lop op 30 quanh phong 32 x 6 m, hai cach chi lech be day tuong (2,3 m2): khong bao bo trong', 1600000, 'cu', 2, 256.07, '\S+t \S+i\S+m h\S+n \(.*$', 1, '^66\.4@\S+ c\S+ch c\S+ g\S+p 2 v\S+ng', "$(PhongTc 1600000 32000 6000),$(Hcn '0' 1600030 30 1631970 5970),$(PhongTc 1650000 9800 6800),$(Hcn '0' 1655850 0 1655950 2900)", 61000),
  # Nguoi dung: hanh lang mo ra sanh la hai vung (24/12, Hoang Yen tang 1). Hinh nhu ca e tren (khong chu: van cach cu); chu SANH + HANH LANG o hai phia thi gop la mat ranh, hai chu HANH LANG thi khong ("SAN HANH LANG" khong phai chu SANH).
  @('e2, cach cu gop SANH voi HANH LANG: mat 1 ranh, khoi cung', 1700000, 'khoi', 2, 66.35, 'h\S+n \(.*: c\S+ch c\S+ 1 \+ 2 x 0 \+ 2 x 1 = 3, kh\S+i c\S+ng 2 \+ 2 x 0 \+ 2 x 0 = 2\)$', 1, '', "$($vachTc -replace '\[4', '[17'),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[1703000,1500],`"t`":`"S\u1EA2NH CH\u00CDNH`",`"cao`":200,`"can`":`"giua`"},{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[1708000,1500],`"t`":`"HANH LANG`",`"cao`":200,`"can`":`"giua`"}"),
  @('e2, chu SAN HANH LANG + HANH LANG, khong SANH: van cach cu', 1800000, 'cu', 1, 66.35, ': c\S+ch c\S+ 1 \+ 2 x 0 = 1, kh\S+i c\S+ng 2 \+ 2 x 0 = 2\)$', 1, '', "$($vachTc -replace '\[4', '[18'),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[1803000,1500],`"t`":`"S\u00C0N H\u00C0NH LANG`",`"cao`":200,`"can`":`"giua`"},{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[1808000,1500],`"t`":`"HANH LANG`",`"cao`":200,`"can`":`"giua`"}"))
# 27/12 moc 25: truong hoc tang 2, nhan them duoc WC thi tong m2 khoi cung tut duoi moc 10 %, cach cu (co mang tran ngoai nha) thang. O day: phong 192 (cach cu chia 2 vi mot net), phong mot net 21 chi cach cu co, WC 20 chi khoi cung dung duoc (layer LUOI TRUC):
#   213 / 192 hon 10 %, cong WC 213 / 212 thi khong. Doi chung: khong co WC, hoac WC ca hai cach cung bo (nguoi soat 27/12: 233 / 212 lam mat phong 21), thi van cach cu.
$wcTc = { param($x, $wc) "$(PhongTc $x 16000 12000),{`"op`":`"net`",`"l`":`"0`",`"p`":[[$($x + 8000),0],[$($x + 8000),12000]]},$(Hcn '0' ($x + 17000) 0 ($x + 20500) 6000)" + $(if ($wc) { ",$(if ($wc -eq 'hai') { PhongTc ($x + 22000) 4000 5000 } else { "$(Hcn 'LUOI TRUC' ($x + 21800) -200 ($x + 26200) 5200),$(Hcn 'LUOI TRUC' ($x + 22000) 0 ($x + 26000) 5000)" }),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$($x + 24000),2500],`"t`":`"WC`",`"cao`":200,`"can`":`"giua`"}" }) }
$dsTc += , @('d, WC nhan ra roi bo van tinh la phong tim duoc: khoi cung', 2100000, 'khoi', 1, 192, 'c\S+ch c\S+ 3 \+ 2 x 0 = 3, kh\S+i c\S+ng 1 \+ 2 x 1 = 3\) \(so t\S+ng m\S+ .*: c\S+ch c\S+ 0, kh\S+i c\S+ng 20\)$', 2, '^21@\S+ ch\S+ c\S+ch c\S+ c\S+ v\S+ng$', (& $wcTc 2100000 'mot'), 28000)
$dsTc += , @('doi chung, cung hinh khong co WC: tong m2 hon 10 %, cach cu', 2150000, 'cu', 3, 213, 'tr\S+n 10 %$', 2, '', (& $wcTc 2150000 ''), 28000)
$dsTc += , @('doi chung, WC ca hai cach cung bo: khong tinh, cach cu', 2250000, 'cu', 3, 213, 'tr\S+n 10 %$', 2, '', (& $wcTc 2250000 'hai'), 28000)
# Nguoi soat 27/12: WC 20 chi khoi cung dung duoc (layer LUOI TRUC) khong duoc bien 80 / 87 thanh 100 / 87 roi thang: phong mot net 7 chi cach cu co se mat.
$dsTc += , @('d, WC khong tu tao tran thang: cach cu', 2200000, 'cu', 3, 87.02, ': c\S+ch c\S+ 3 \+ 2 x 0 = 3, kh\S+i c\S+ng 2 \+ 2 x 1 = 4\)$', 1, '^7@', "$(PhongTc 2200000 8000 5000),$(PhongTc 2209000 8000 5000),$(Hcn '0' 2218000 0 2220700 2600),$(Hcn 'LUOI TRUC' 2221800 -200 2227200 4200),$(Hcn 'LUOI TRUC' 2222000 0 2227000 4000),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[2224500,2000],`"t`":`"WC`",`"cao`":200,`"can`":`"giua`"}", 30000)
# Nguoi soat 27/12: WC 6,6 chi khoi cung dung duoc chi go tran thua vi it m2 (44,66 / 39,9), khong duoc cho khoi cung thang bang luat "bang so vung": phong 31,06 cua no con thieu mot mang 4,8 m2.
$dsTc += , @('d, WC go tran thua, bang so vung ma khoi cung bo trong mot mang: cach cu', 1560000, 'cu', 2, 44.66, ': c\S+ch c\S+ 2 \+ 2 x 0 \+ 2 x 0 = 2, kh\S+i c\S+ng 2 \+ 2 x 0 \+ 2 x 1 = 4\) \(so t\S+ng m\S+ ', 0, '', "$(Hcn '0' 1576000 -200 1576200 7000),$(DaiRoiTc 1560000),$(PhongTc 1594000 3400 4000),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[1595700,2000],`"t`":`"PHONG KHO`",`"cao`":200,`"can`":`"giua`"},$(Hcn 'LUOI TRUC' 1583800 -200 1586400 3200),$(Hcn 'LUOI TRUC' 1584000 0 1586200 3000),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[1585100,1500],`"t`":`"WC`",`"cao`":200,`"can`":`"giua`"}", 38000)
$opTc = $dsTc | ForEach-Object { $h = "[$($_[1] - 1000),-1000,$($_[1] + $(if ($_[9]) { $_[9] } else { 20000 })),14000]"
  "$($_[8]),{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h}" }
"{`"ops`":[$(@($opTc) -join ',')]}" | Set-Content -Encoding ascii "$T\tc.json"
'{"ops":[{"op":"doc","gi":"layer"},{"op":"vung_tu_dong","p":[[3000,2000],[203000,2000]],"hop":[-1000,-1000,220000,14000],"l":"V2"},{"op":"xoa","l":"V2"},{"op":"xoa","l":"PCCC_VUNG"},{"op":"doc","gi":"layer"}]}' | Set-Content -Encoding ascii "$T\tc1.json"
# Bam ba diem phong 26,32 / tien phong / buong 2,10 thong nhau qua o mo (ca G2 cua nguoi soat 23/12): tien phong nhap ca hai ben, truoc day diem buong bi gom roi mat vung, khong bao. Xuoi va nguoc thu tu bam deu ra dung 2 vung.
'{"ops":[{"op":"net","l":"TUONG","p":[[600000,0],[607600,0],[607600,4000],[600000,4000]],"kin":true},{"op":"net","l":"TUONG","p":[[599800,-200],[607800,-200],[607800,4200],[599800,4200]],"kin":true},{"op":"net","l":"TUONG","p":[[606000,0],[606100,0],[606100,400],[606000,400]],"kin":true},{"op":"net","l":"TUONG","p":[[606000,1100],[606100,1100],[606100,4000],[606000,4000]],"kin":true},{"op":"net","l":"TUONG","p":[[606100,1500],[606500,1500],[606500,1600],[606100,1600]],"kin":true},{"op":"net","l":"TUONG","p":[[607200,1500],[607600,1500],[607600,1600],[607200,1600]],"kin":true},{"op":"net","l":"TUONG","p":[[606100,3000],[607600,3000],[607600,3100],[606100,3100]],"kin":true},{"op":"chu","l":"TEXT","p":[603000,2000],"t":"PHONG NGU","cao":250,"can":"giua"},{"op":"vung_tu_dong","p":[[603000,1000],[606800,1000],[606800,2600]],"hop":[598800,-1200,608800,5200],"l":"V3"},{"op":"vung_tu_dong","p":[[606800,2600],[606800,1000],[603000,1000]],"hop":[598800,-1200,608800,5200],"l":"V3"}]}' | Set-Content -Encoding ascii "$T\tc2.json"
# Go tay o ca vach lung (tu chon va cach cu mot vung 66,35; khoi cung hai vung): Doicach xoay tu chon -> khoi cung -> cach cu; moi lan chay mot buoc Undo tra dung so doi tuong truoc.
$demTc = '(progn (princ (strcat "\nDEM_TC=" (itoa (sslength (ssget "_X"))) " VUNG=" (itoa (if (setq sTc (ssget "_X" (list (cons 8 "PCCC_VUNG")))) (sslength sTc) 0)))) (princ))'
$raiTc = @('PCCC_RAI', 'BC_KHOI', '', '', 'C', '399000,-1000', '411000,8000', '', '')
$kbTc = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\tc.dwg`"", 'OSMODE', '0', '_.ZOOM', 'W', '1099000,-2000', '1665000,14000') + $hatTc + @('PCCC_SPEC', "$T\tc.json", 'PCCC_SPEC', "$T\tc1.json", 'PCCC_SPEC', "$T\tc2.json", '-LAYER', 'S', '0', '', '_.ZOOM', '_E',
  '_.RECTANG', '650000,0', '654000,4000', '_.RECTANG', '649800,-200', '654200,4200', '-HATCH', 'P', 'SOLID', 'S', 'W', '649000,-1000', '655000,5000', '', '', $demTc, # phong 16 m2 tuong 200 to hatch (ca TC8)
  '(princ "\n==TC1==")') + $raiTc + @('', $demTc, '_.U', $demTc, '(princ "\n==TC2==")') + $raiTc + @('Doicach', '', $demTc, '_.U', $demTc,
  '(princ "\n==TC3==")') + $raiTc + @('Doicach', 'Doicach', '', $demTc, '_.U', $demTc,
  '(princ "\n==TC4==")', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '-1000,-1000', '5000,5000', '', '', '2000,2000', '', $demTc, '_.U', $demTc,
  '(princ "\n==TC6==")', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '199000,-1000', '213000,9000', '', '', '211000,1000', '', $demTc, '_.U', $demTc,
  '(princ "\n==TC7==")', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '499000,-1000', '506000,6000', '', '', '505500,5500', '', $demTc, '_.U', $demTc,
  '(princ "\n==TC8==")', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '649000,-1000', '656000,6000', '', '', '655500,5500', '', $demTc, '_.U', $demTc,
  '(princ "\n==TC5==")', 'PCCC_DIENTICH', 'Vung', '2000,2000', '', $demTc, '(princ "\n==TCHET==")', '_.QUIT', '_Y')
$kbTc -join "`r`n" | Set-Content -Encoding ascii "$T\kbtc.scr"
$motTc = $env:TKPCCC_RAI_MOT_BUOC; Remove-Item Env:TKPCCC_RAI_MOT_BUOC -ErrorAction SilentlyContinue
$ptc = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbtc.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbtc.out.txt"
$env:TKPCCC_RAI_MOT_BUOC = $motTc
if (-not $ptc.WaitForExit(120000)) { Stop-Process -Id $ptc.Id -Force; $ptc.WaitForExit() }
$otc = DocRa 'kbtc'
$ktc = DocKq 'tc'; $ktc1 = DocKq 'tc1'
for ($i = 0; $i -lt $dsTc.Count; $i++) { $c = $dsTc[$i]; $r = if ($ktc) { @($ktc.rai)[$i] }; $m = @(if ($ktc) { @($ktc.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } }); $cs = @(if ($r) { $r.can_soat | Where-Object { $_ } })
  Kiem ($r -and $r.cach -eq $c[2] -and $m.Count -eq $c[3] -and [Math]::Abs(($m | Measure-Object -Sum).Sum - $c[4]) -le 0.05 -and $r.cach_vi -match $c[5] -and $cs.Count -eq $c[6] -and (-not $c[7] -or @($cs | Where-Object { $_ -match $c[7] }).Count -eq 1)) `
    "Tu chon cach, luat $($c[0]): $($c[2]), $($c[3]) vung $($c[4]) m2, $($c[6]) cho can soat (co: $($r.cach); $($m -join ' | '); $($r.cach_vi); $($cs -join '; '))" }
$l0 = @(if ($ktc1) { @($ktc1.doc)[0].ds | ForEach-Object { "$($_.l)=$($_.n)" } | Sort-Object }); $l1 = @(if ($ktc1) { @($ktc1.doc)[1].ds | ForEach-Object { "$($_.l)=$($_.n)" } | Sort-Object })
Kiem ($l0 -contains 'PCCC_VUNG=58' -and (@($l0 | Where-Object { $_ -ne 'PCCC_VUNG=58' }) -join ',') -eq ($l1 -join ',')) "Tu chon cach: chi vung cua cach thang trong ban ve (58), khong doi tuong nao khac duoc them (truoc / sau xoa vung: $($l0 -join ',') / $($l1 -join ','))"
$vtc = @(if ($ktc1) { $ktc1.vung_tu_dong })
Kiem ($vtc.Count -eq 2 -and $vtc[0].cach -eq 'cu' -and $vtc[0].m2 -eq 16 -and $vtc[0].cach_vi -and $vtc[1].cach -eq 'khoi' -and $vtc[1].m2 -eq 64 -and -not $vtc[1].cach_vi) `
  "Tu chon cach, vung_tu_dong: diem khoi cung khong ra vung thi lui ve cach cu, diem khac van khoi cung (co: $(($vtc | ForEach-Object { "$($_.cach) $($_.m2)" }) -join ' | '))"
$ktc2 = DocKq 'tc2'; $v2tc = @(if ($ktc2) { $ktc2.vung_tu_dong | ForEach-Object { $_.m2 } })
Kiem ((($v2tc | Sort-Object) -join ' | ') -eq '2.1 | 2.1 | 26.32 | 26.32') "vung_tu_dong bam ba diem hai phong thong tien phong: moi diem thuoc dung mot vung, 26,32 + 2,1, xuoi nguoc nhu nhau (co: $($v2tc -join ' | '))"
function CaTc($n) { $i = $otc.LastIndexOf("==$n=="); if ($i -lt 0) { return '' }; $j = $otc.IndexOf('==TC', $i + 6); if ($j -lt 0) { $j = $otc.Length }; $otc.Substring($i, $j - $i) }
function DemTc($c) { @([regex]::Matches($c, 'DEM_TC=(\d+) VUNG=(\d+)') | ForEach-Object { "$($_.Groups[1].Value)/$($_.Groups[2].Value)" }) }
$gocTc = @([regex]::Matches($otc, 'DEM_TC=(\d+) VUNG=0') | ForEach-Object { [int]$_.Groups[1].Value })[0]
foreach ($c in @(@('TC1', 1, 'cach_vung=cu \(t\S+ ch\S+n', 'tu chon'), @('TC2', 2, 'cach_vung=khoi ', 'Doicach mot lan = khoi cung'), @('TC3', 1, 'cach_vung=cu\)', 'Doicach hai lan = cach cu'), @('TC4', 1, 'kh\S+i c\S+ng kh\S+ng d\S+ng \S+ ph\S+ng k\S+n n\S+o .*: d\S+ng c\S+ch c\S+', 'ca vung chon khong co phong khoi cung: lui ve cach cu'),
    @('TC6', 1, 'diem_cach_cu @211000,1000: ', 'bam diem phong mot net canh phong hai net: rieng diem do lui ve cach cu'),
    @('TC7', 1, 'cach_vung=khoi \(t\S+ ch\S+n, s\S+ v\S+ng', 'bam truot roi Enter: chay lai moi phong, khong bo oan khoi cung'), @('TC8', 1, 'cach_vung=khoi \(t\S+ ch\S+n, s\S+ v\S+ng', 'bam truot roi Enter, phong tuong to hatch'))) {
  $o = CaTc $c[0]; $d = DemTc $o
  Kiem ($gocTc -gt 0 -and $d.Count -eq 2 -and $d[0] -match "/$($c[1])$" -and $d[1] -eq "$gocTc/0" -and $o -match $c[2]) "PCCC_RAI go tay, $($c[3]): $($c[1]) vung, mot buoc Undo tra ve $gocTc doi tuong (co: $($d -join ' ; '))" }
$o = CaTc 'TC5'
Kiem (@(DemTc $o).Count -eq 1 -and @(DemTc $o)[0] -match '/1$' -and $o -match 'c\S+ch c\S+') "PCCC_DIENTICH Vung bam phong mot net: khoi cung khong ra, lui ve cach cu va bao mot dong (co: $((DemTc $o) -join ' ; '))"
# 24/12 DAU SOAT (layer PCCC_SOAT) va tu khoa Them. Mat bang DsMb: phong vach lung 66,35 (can_soat 1 cho: cach cu gop 2 vung) + chu PHONG B ngoai troi (ten khong vung) = 2 dau;
#   phong chu WC 9 m2: "moi phong" bo, chi Them moi ve. Dau khong doi vung, khong doi so dau bao; vung cu giu nguyen handle.
function ChuDs($x, $y, $t, $c = 200) { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$x,$y],`"t`":`"$t`",`"cao`":$c,`"can`":`"giua`"}" }
function DsMb($x, $k = 1) { # k = 1: mm; 0.001: met
  $n = { param($a, $b) "[$($x + $a * $k),$($b * $k)]" }
  "{`"op`":`"tuong`",`"p`":[$(& $n 0 0),$(& $n 10000 0),$(& $n 10000 7000),$(& $n 0 7000)],`"d`":$(200 * $k),`"kin`":true},{`"op`":`"tuong`",`"p`":[$(& $n 6000 0),$(& $n 6000 3000)],`"d`":$(100 * $k),`"vach`":true},{`"op`":`"cua`",`"p`":$(& $n 3000 0),`"w`":$(900 * $k),`"ve`":$(& $n 3000 1500),`"mo`":`"trai`"}," +
  "{`"op`":`"tuong`",`"p`":[$(& $n 11000 0),$(& $n 14200 0),$(& $n 14200 3200),$(& $n 11000 3200)],`"d`":$(200 * $k),`"kin`":true},$(ChuDs ($x + 12600 * $k) (1600 * $k) 'WC' (200 * $k)),$(ChuDs ($x + 17000 * $k) (5000 * $k) 'PHONG B' (200 * $k))" }
function DsRai($x, $them = '', $k = 1) { "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":[$($x - 500 * $k),$(-500 * $k),$($x + 19000 * $k),$(8000 * $k)]$them}" }
$lispDs = '(defun DsD (/ s i e d) (princ "\nDS") (foreach f (list "CIRCLE" "MTEXT") (princ (strcat " " f "=" (itoa (if (setq s (ssget "_X" (list (cons 0 f) (cons 8 "PCCC_SOAT") (cons 62 256)))) (sslength s) 0))))) (princ (strcat " TB=" (itoa (if (setq s (ssget "_X" (list (cons 0 "INSERT") (cons 8 "PCCC_BC")))) (sslength s) 0)) " V=")) (if (setq s (ssget "_X" (list (cons 8 "PCCC_VUNG")))) (repeat (setq i (sslength s)) (setq e (entget (ssname s (setq i (1- i))))) (princ (strcat (cdr (assoc 5 e)) ":")) (foreach d e (if (= 10 (car d)) (princ (strcat (rtos (cadr d) 2 1) "," (rtos (caddr d) 2 1) "/")))) (princ ";"))) (princ "$") (princ))',
  '(defun DsXoa (l / s) (if (setq s (ssget "_X" (list (cons 8 l)))) (repeat (setq i (sslength s)) (entdel (ssname s (setq i (1- i)))))) (princ))',
  '(defun DsLop (/ e) (princ (strcat "\nLOP=" (if (setq e (tblobjname "LAYER" "PCCC_SOAT")) (strcat "co in=" (itoa (cdr (assoc 290 (entget e))))) "khong"))) (princ))'
"{`"ops`":[$(PhongTc 300000 4000 4000),$(DsRai 300000)]}" | Set-Content -Encoding ascii "$T\ds0.json"
"{`"ops`":[$(DsMb 400000),$(DsRai 400000),{`"op`":`"dem`"}]}" | Set-Content -Encoding ascii "$T\ds1.json"
"{`"ops`":[$(DsRai 400000)]}" | Set-Content -Encoding ascii "$T\ds2.json"
"{`"ops`":[$(DsRai 400000 ',"xem":true')]}" | Set-Content -Encoding ascii "$T\ds3.json"
# 500000: buoc 1 co dau roi rai (hai chu ten cach 0,7 m = mot dau); 600000: y vay nhung xoa dau truoc khi rai
"{`"ops`":[$(DsMb 500000),$(ChuDs 517000 4300 'PHONG C'),$(DsRai 500000)]}" | Set-Content -Encoding ascii "$T\ds4.json"
"{`"ops`":[$(DsRai 500000)]}" | Set-Content -Encoding ascii "$T\ds5.json"
"{`"ops`":[$(DsMb 600000),$(DsRai 600000),{`"op`":`"xoa`",`"l`":`"PCCC_SOAT`"},$(DsRai 600000)]}" | Set-Content -Encoding ascii "$T\ds6.json"
"{`"ops`":[$(DsMb 1000 0.001),$(DsRai 1000 '' 0.001),{`"op`":`"doc`",`"gi`":`"dt`",`"l`":`"PCCC_SOAT`"}]}" | Set-Content -Encoding ascii "$T\ds7.json"
$raiDs = @('PCCC_RAI', 'BC_KHOI', '', '', 'C', '399500,-500', '419000,8000', '')
$kbDs = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\ds.dwg`"", 'OSMODE', '0') + $lispDs + @('PCCC_SPEC', "$T\ds0.json", '(DsLop)', '(DsXoa "PCCC_VUNG")',
  'CECOLOR', '1', '(princ "\n==DS1==")', 'PCCC_SPEC', "$T\ds1.json", '(DsD)', '(DsLop)', '(DsXoa "PCCC_VUNG")', '_.ZOOM', 'W', '399000,-1000', '420000,9000',
  '(princ "\n==DS2==")', 'PCCC_SPEC', "$T\ds2.json", '(DsD)',
  '(princ "\n==DS3==")') + $raiDs + @('Them', '412600,1000', '402000,2000', '', '(DsD)',
  '(princ "\n==DS4==")') + $raiDs + @('Them', '412600,1000', '', '(DsD)',
  '(princ "\n==DS5==")') + $raiDs + @('NhanLai', '', '', '(DsD)', '_.U', '(DsD)',
  '(princ "\n==DS6==")', 'PCCC_SPEC', "$T\ds3.json", '(DsD)', '(DsXoa "PCCC_VUNG")',
  '(princ "\n==DS7==")', 'PCCC_SPEC', "$T\ds4.json", '(DsD)', 'PCCC_SPEC', "$T\ds5.json", '(DsD)', 'PCCC_SPEC', "$T\ds6.json", '(DsD)', '(princ "\n==DSHET==")', '_.QUIT', '_Y')
$kbDm = @('INSUNITS', '6', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\dsm.dwg`"", 'OSMODE', '0') + $lispDs + @('(princ "\n==DS8==")', 'PCCC_SPEC', "$T\ds7.json", '(DsD)', '(princ "\n==DSHET==")', '_.QUIT', '_Y') # ban ve met: tep rieng
# 700000: rieng cua nguoi dung tren layer dau (vong, hai net, chu), 730000: dau cua tang khac ngoai khung; 760000: phong WC moi co vung o nua trai; 800000: dam giua phong; 830000: mai keo
function DsnDam($x) { "{`"op`":`"tuong`",`"p`":[[$x,0],[$($x+12000),0],[$($x+12000),6000],[$x,6000]],`"d`":200,`"kin`":true},{`"op`":`"tuong`",`"p`":[[$($x+13000),0],[$($x+17000),0],[$($x+17000),3000],[$($x+13000),3000]],`"d`":200,`"kin`":true},{`"op`":`"dam`",`"bxh`":`"400x600`",`"p`":[[$($x+6000),0],[$($x+6000),6000]]},{`"op`":`"dam`",`"bxh`":`"300x500`",`"p`":[[$($x+15000),0],[$($x+15000),3000]]},$(ChuDs ($x + 14200) 1500 'WC')" }
$hopN = '"hop":[699500,-500,719000,8000]'
"{`"ops`":[$(DsMb 700000),$(DsRai 700000),$(DsMb 730000),$(DsRai 730000),{`"op`":`"tron`",`"l`":`"PCCC_SOAT`",`"c`":[703000,5000],`"r`":800},{`"op`":`"net`",`"l`":`"PCCC_SOAT`",`"p`":[[707000,4000],[709000,4000],[709000,6000],[707000,6000]],`"kin`":true},{`"op`":`"net`",`"l`":`"PCCC_SOAT`",`"p`":[[701000,1000],[702000,2000]]},{`"op`":`"chu`",`"l`":`"PCCC_SOAT`",`"p`":[701500,6000],`"t`":`"GHI CHU CUA TOI`",`"cao`":200}," +
  "$(DsMb 760000),{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"p`":[[771100,100],[772600,100],[772600,3100],[771100,3100]],`"kin`":true},$(DsnDam 800000),$(DsMb 830000)]}" | Set-Content -Encoding ascii "$T\dsn1.json"
"{`"ops`":[{`"op`":`"doc`",`"gi`":`"chu`",$hopN},{`"op`":`"doc`",`"gi`":`"chu`",`"l`":`"PCCC_SOAT`",$hopN},{`"op`":`"anh`",`"hop`":[714000,2000,720000,7000],`"rong`":800}]}" | Set-Content -Encoding ascii "$T\dsn2.json"
"{`"ops`":[{`"op`":`"anh`",`"hop`":[714000,2000,714000,2000]}]}" | Set-Content -Encoding ascii "$T\dsn3.json" # hop rong: in loi
# DN: dau (co XData TKPCCC) o x < 725000 / o tang khac, va so doi tuong khac tren layer dau; trang thai layer
$lispDn = '(defun DnD (/ s i e a b r) (setq a 0 b 0 r 0) (if (setq s (ssget "_X" (list (cons 8 "PCCC_SOAT")))) (repeat (setq i (sslength s)) (setq e (entget (ssname s (setq i (1- i))) (list "TKPCCC"))) (cond ((not (assoc -3 e)) (setq r (1+ r))) ((< (cadr (assoc 10 e)) 725000) (setq a (1+ a))) (T (setq b (1+ b)))))) (setq e (entget (tblobjname "LAYER" "PCCC_SOAT"))) (princ (strcat "\nDN=" (itoa a) "/" (itoa b) "/" (itoa r) " LOP=" (itoa (cdr (assoc 62 e))) "/" (itoa (cdr (assoc 70 e))) "/" (itoa (cdr (assoc 290 e))) "$")) (princ))'
# DnS: vong / chu cua dau o mat bang 730000, chu nao la ghi chu nguoi dung da sua. DnSua: sua chu mot dau o do
$lispDn += '(defun DnDs (/ s i e l) (setq s (ssget "_X" (list (cons 8 "PCCC_SOAT")))) (repeat (setq i (if s (sslength s) 0)) (setq e (entget (ssname s (setq i (1- i))))) (if (< 729000 (cadr (assoc 10 e)) 750000) (setq l (cons e l)))) l)',
  '(defun DnS (/ c m g e) (setq c 0 m 0 g 0) (foreach e (DnDs) (if (= (cdr (assoc 0 e)) "CIRCLE") (setq c (1+ c)) (setq m (1+ m))) (if (= (cdr (assoc 1 e)) "HOI LAI CHU NHA") (setq g (1+ g)))) (princ (strcat "\nSUA=" (itoa c) "/" (itoa m) "/" (itoa g) "$")) (princ))',
  '(defun DnSua (/ e) (setq e (car (vl-remove-if-not (function (lambda (x) (= (cdr (assoc 0 x)) "MTEXT"))) (DnDs)))) (entmod (subst (cons 1 "HOI LAI CHU NHA") (assoc 1 e) e)) (princ))'
function RaiDn($x, $tran) { @('PCCC_RAI', 'BC_KHOI') + $(if ($tran) { 'LoaiTran', $tran, '3.5', '' } else { '', '' }) + @('C', "$($x - 500),-500", "$($x + 19000),8000", '') }
$kbDn = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\dsn.dwg`"", 'OSMODE', '0') + $lispDs + $lispDn + @('PCCC_SPEC', "$T\dsn1.json", '_.ZOOM', '_E',
  '(princ "\n==DSN1==")', '(DnD)', 'PCCC_SPEC', "$T\dsn2.json", '(DnD)', 'PCCC_SPEC', "$T\dsn3.json", '(DnD)', '-LAYER', 'LO', 'PCCC_SOAT', '',
  '(princ "\n==DSN2==")') + (RaiDn 700000) + @('NhanLai', '', '', '(DnD)', '-LAYER', 'U', 'PCCC_SOAT', 'OFF', 'PCCC_SOAT', 'F', 'PCCC_SOAT', '',
  '(princ "\n==DSN3==")') + (RaiDn 700000) + @('NhanLai', '', '', '(DnD)', '-LAYER', 'LO', 'PCCC_SOAT', '',
  '(princ "\n==DSN4==")') + (RaiDn 700000) + @('', '(DnD)', '(DsD)', '-LAYER', 'U', 'PCCC_SOAT', '',
  '(princ "\n==DSN5==")') + (RaiDn 760000) + @('Them', '773500,1000', '', '(DsD)',
  '(princ "\n==DSN6==")') + (RaiDn 760000 'HonHop') + @('', '', '(DsD)',
  '(princ "\n==DSN7==")') + (RaiDn 800000 'KhongTran') + @('', '', '(DsD)') + (RaiDn 800000 'KhongTran') + @('Them', '814000,2500', '802000,2000', '', '(DsD)',
  '(princ "\n==DSN8==")') + (RaiDn 830000 'MaiKeo') + @('', '', '(DsD)') + (RaiDn 830000 'MaiKeo') + @('Them', '842600,1000', '', '(DsD)',
  '(princ "\n==DSN9==")', '(DnSua)', '(DnS)') + (RaiDn 730000) + @('', '(DnS)',
  '(princ "\n==DSN10==")', '-LAYER', 'LO', 'PCCC_VUNG', '') + (RaiDn 730000) + @('NhanLai', '', '', '(DnS)', '(princ "\n==DSHET==")', '_.QUIT', '_Y')
# 24/12 PHONG BO (layer PCCC_VUNG_BO), mau vung nghi, danh sach cho can soat cua palette. 870000: DsMb + phong 9 m2 chung tuong phia tren + phong 9 m2 dung rieng ben phai: vung 66,35 (co can_soat) mau 30,
#   phong tren ByLayer; phong WC va phong dung rieng (cum nho) ve ranh + chu; dv2 nhan lai khi layer do dang co (khong nhan doi, bam diem khong doc); dv3 rai. 910000: y vay, xoa PCCC_VUNG_BO truoc khi rai.
function DvMb($x) { "$(DsMb $x),{`"op`":`"tuong`",`"p`":[[$x,7000],[$($x + 3200),7000],[$($x + 3200),10200],[$x,10200]],`"d`":200,`"kin`":true},{`"op`":`"tuong`",`"p`":[[$($x + 15000),0],[$($x + 18200),0],[$($x + 18200),3200],[$($x + 15000),3200]],`"d`":200,`"kin`":true}" }
function DvRai($x) { (DsRai $x).Replace(',8000]', ',11000]') }
$bamDv = { param($x) "{`"op`":`"vung_tu_dong`",`"p`":[[$($x + 12000),600]],`"hop`":[$($x - 500),-500,$($x + 19000),8000],`"l`":`"V2`",`"cach`":`"khoi`"},{`"op`":`"vung_tu_dong`",`"p`":[[$($x + 12000),600]],`"hop`":[$($x - 500),-500,$($x + 19000),8000],`"l`":`"V2`",`"cach`":`"cu`"},{`"op`":`"xoa`",`"l`":`"V2`"}" }
$docDv = '{"op":"doc","gi":"dt","l":"PCCC_VUNG"},{"op":"doc","gi":"dt","l":"PCCC_VUNG_BO"}'
"{`"ops`":[$(DvMb 870000),$(DvRai 870000),$docDv,{`"op`":`"doc`",`"gi`":`"layer`"},{`"op`":`"doc`",`"gi`":`"chu`"},{`"op`":`"dem`"}]}" | Set-Content -Encoding ascii "$T\dv1.json"
"{`"ops`":[{`"op`":`"xoa`",`"l`":`"PCCC_VUNG`"},$(DvRai 870000),$docDv,$(& $bamDv 870000)]}" | Set-Content -Encoding ascii "$T\dv2.json"
"{`"ops`":[$(DvRai 870000),$docDv]}" | Set-Content -Encoding ascii "$T\dv3.json"
"{`"ops`":[$(DvMb 910000),$(DvRai 910000),{`"op`":`"xoa`",`"l`":`"PCCC_VUNG_BO`"},$docDv,$(& $bamDv 910000),$(DvRai 910000)]}" | Set-Content -Encoding ascii "$T\dv4.json"
$kbDv = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'NETLOAD', "`"$T\ThuBlockDong.dll`"", '_.SAVEAS', '2018', "`"$T\dsv.dwg`"", 'CECOLOR', '1', '(princ "\n==DSV1==")', 'PCCC_SPEC', "$T\dv1.json", 'THU_SOAT',
  '(progn (princ (strcat "\nLOPBO=" (itoa (cdr (assoc 290 (entget (tblobjname "LAYER" "PCCC_VUNG_BO"))))) "$")) (princ))', 'PCCC_SPEC', "$T\dv2.json", '(princ "\n==DSV2==")', 'PCCC_SPEC', "$T\dv3.json", 'THU_SOAT', 'PCCC_SPEC', "$T\dv4.json", '(princ "\n==DSHET==")', '_.QUIT', '_Y')
$kbDv -join "`r`n" | Set-Content -Encoding ascii "$T\kbdv.scr"
$kbDn -join "`r`n" | Set-Content -Encoding ascii "$T\kbdn.scr"
$kbDs -join "`r`n" | Set-Content -Encoding ascii "$T\kbds.scr"; $kbDm -join "`r`n" | Set-Content -Encoding ascii "$T\kbdm.scr"
$motDs = $env:TKPCCC_RAI_MOT_BUOC; Remove-Item Env:TKPCCC_RAI_MOT_BUOC -ErrorAction SilentlyContinue
$ods = ''
foreach ($f in 'kbds', 'kbdm', 'kbdn', 'kbdv') {
  $pds = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\$f.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\$f.out.txt"
  if (-not $pds.WaitForExit(60000)) { Stop-Process -Id $pds.Id -Force; $pds.WaitForExit(); 'QUA GIO dau soat' }
  $ods += DocRa $f
}
$env:TKPCCC_RAI_MOT_BUOC = $motDs
# DsD chi dem dau mau ByLayer (kich ban dat CECOLOR do). Dong DsD co the bi be dong o 80 cot: bo xuong dong truoc khi doc. Tra tung lan DsD cua ca: "tron/chu/thiet bi" va danh sach vung "handle:dinh"
function CaDs($n) { $i = $ods.LastIndexOf("==$n=="); if ($i -lt 0) { return '' }; $j = $ods.IndexOf('==DS', $i + 6); if ($j -lt 0) { $j = $ods.Length }; $ods.Substring($i, $j - $i) }
function DumDs($n) { @([regex]::Matches(((CaDs $n) -replace '[\r\n]', ''), 'DS CIRCLE=(\d+) MTEXT=(\d+) TB=(\d+) V=([^$]*)\$') | ForEach-Object { [pscustomobject]@{ D = "$($_.Groups[1].Value)/$($_.Groups[2].Value)/$($_.Groups[3].Value)"; V = @($_.Groups[4].Value.Split(';') | Where-Object { $_ }) } }) }
$kds = @{}; 0..7 | ForEach-Object { $kds[$_] = DocKq "ds$_" }
$d1 = @(DumDs 'DS1')[0]; $d2 = @(DumDs 'DS2')[0]; $d3 = @(DumDs 'DS3')[0]; $d4 = @(DumDs 'DS4')[0]; $d5 = @(DumDs 'DS5'); $d6 = @(DumDs 'DS6')[0]; $d7 = @(DumDs 'DS7'); $d8 = @(DumDs 'DS8')[0]
function RaiDs($i, $j = 0) { if ($kds[$i]) { @($kds[$i].rai)[$j] } }
$r0 = RaiDs 0; $r1 = RaiDs 1; $r2 = RaiDs 2; $dinhDs = { param($d) (@($d.V | ForEach-Object { $_ -replace '^\w+:', '' }) | Sort-Object) -join ' ' }
$lop0 = $ods.IndexOf('LOP=khong'); $lop1 = $ods.IndexOf('LOP=co in=0')
Kiem ($r0 -and $r0.buoc -eq 1 -and $r0.vung -eq 1 -and $r0.dau_soat -eq 0 -and $lop0 -gt 0 -and $lop0 -lt $ods.IndexOf('==DS1==')) "Dau soat: phong khong co cho nghi: 0 dau, khong tao layer PCCC_SOAT (co: $($r0.dau_soat))"
Kiem ($r1 -and $r1.vung -eq 1 -and @($r1.can_soat).Count -eq 1 -and @($r1.ten_khong_vung).Count -eq 1 -and $r1.dau_soat -eq 2 -and $d1.D -eq '2/2/0' -and $lop1 -gt 0 -and $r1.ket_qua -match '2 ch\S+ c\S+n so\S+t' -and -not @($kds[1].dem.PSObject.Properties).Count) `
  "Dau soat: 1 can_soat + 1 ten khong vung = 2 vong tron, 2 chu, layer khong in, palette bao 2 cho, dem khong dem dau (co: $($r1.dau_soat); $($d1.D); $($r1.ket_qua))"
Kiem ($r2 -and $r2.dau_soat -eq 2 -and $d2.D -eq '2/2/0' -and $d1.V.Count -eq 1 -and (& $dinhDs $d1) -eq (& $dinhDs $d2) -and "$($r1.can_soat) $($r1.ten_khong_vung) $($r1.cach_vi)" -eq "$($r2.can_soat) $($r2.ten_khong_vung) $($r2.cach_vi)") `
  "Dau soat: nhan lai vung tren ban da co dau: vung, can_soat y het lan dau, dau van 2 (co: $($d2.D); $(& $dinhDs $d2))"
Kiem ($d3 -and $d3.V.Count -eq 2 -and @($d3.V | Where-Object { $d2.V -contains $_ }).Count -eq 1 -and @($d3.V | Where-Object { $_ -match ':411100\.0,|/411100\.0,' }).Count -eq 1 -and $d3.D -eq '2/2/0' -and (CaDs 'DS3') -match '\S+ c\S+ v\S+ng PCCC_VUNG: b\S+ qua' -and (CaDs 'DS3') -match 'v\S+ th\S+m 1 v\S+ng PCCC_VUNG') `
  "PCCC_RAI Them: bam phong WC them dung 1 vung, bam phong da co vung thi bo qua, vung cu nguyen handle, khong rai, dau giu nguyen (co: $($d3.D); $($d3.V -join ' ; '))"
Kiem ($d4 -and ($d4.V -join ';') -eq ($d3.V -join ';') -and $d4.D -eq '2/2/0' -and (CaDs 'DS4') -match 'v\S+ th\S+m 0 v\S+ng') "PCCC_RAI Them vao phong da co vung: khong them (co: $($d4.V.Count) vung)"
Kiem ($d5.Count -eq 2 -and $d5[0].V.Count -eq 1 -and $d5[0].D -eq '2/2/0' -and (& $dinhDs $d5[0]) -eq (& $dinhDs $d1) -and ($d5[1].V -join ';') -eq ($d4.V -join ';') -and $d5[1].D -eq '2/2/0' -and (CaDs 'DS5') -match 'dau_soat=2: c\S+ 2 ch\S+ c\S+n so\S+t') `
  "PCCC_RAI NhanLai: con 1 vung nhu lan dau, dau ve lai van 2, in cau 2 cho can soat; mot buoc Undo tra du 2 vung va dau cu (co: $(($d5 | ForEach-Object { "$($_.V.Count) $($_.D)" }) -join ' | '))"
Kiem ($d6 -and $d6.D -eq '0/0/0' -and ($d6.V -join ';') -eq ($d4.V -join ';') -and (RaiDs 3).dau_soat -eq 0 -and (RaiDs 3).n -gt 0) "Dau soat: xem truoc buoc 2 xoa dau, vung giu nguyen, chua chen thiet bi (co: $($d6.D))"
$n5 = (RaiDs 5).n; $n6 = (RaiDs 6 1).n
Kiem (@((RaiDs 4).ten_khong_vung).Count -eq 2 -and (RaiDs 4).dau_soat -eq 2 -and $d7.Count -eq 3 -and $d7[0].D -eq '2/2/0' -and $n5 -gt 0 -and $n5 -eq $n6 -and $d7[1].D -eq "0/0/$n5" -and (RaiDs 5).dau_soat -eq 0) `
  "Dau soat: hai ten cach 0,7 m mot dau; buoc 2 rai xong het dau, so dau bao nhu ban khong co dau (co: $n5 / $n6; $(($d7 | ForEach-Object { $_.D }) -join ' | '))"
$dt8 = @(if ($kds[7]) { @($kds[7].doc)[0].ds | Where-Object { $_.r } | ForEach-Object { $_.r } })
Kiem ((RaiDs 7).dau_soat -eq 2 -and $d8.D -match '^2/2/' -and $dt8.Count -eq 2 -and $dt8[0] -eq 0.6 -and "$((RaiDs 7).m2)" -eq '66.35') "Dau soat: ban ve don vi met, 2 vong ban kinh 0,6 (co: $($d8.D); r=$($dt8 -join ','); m2=$((RaiDs 7).m2))"
$dn = @{}; 1..4 | ForEach-Object { $dn[$_] = @([regex]::Matches(((CaDs "DSN$_") -replace '[\r\n]', ''), 'DN=(\S+) LOP=([^$]*)\$') | ForEach-Object { "$($_.Groups[1].Value) $($_.Groups[2].Value)" }) }
$kn2 = DocKq 'dsn2'; $kn3 = DocKq 'dsn3'; $cam = 0
if ($kn2 -and @($kn2.anh).Count -and (Test-Path $kn2.anh[0])) { $bmp = New-Object Drawing.Bitmap $kn2.anh[0]; for ($i = 0; $i -lt $bmp.Width; $i += 2) { for ($j = 0; $j -lt $bmp.Height; $j++) { $px = $bmp.GetPixel($i, $j); if ($px.R -gt 200 -and $px.G -gt 90 -and $px.G -lt 170 -and $px.B -lt 90) { $cam++ } } }; $bmp.Dispose() }
Kiem ($cam -gt 50 -and $dn[1].Count -eq 3 -and @($dn[1] | Where-Object { $_ -ne '4/4/4 30/0/0' }).Count -eq 0 -and $kn3 -and @($kn3.loi).Count -eq 1) "Dau soat: anh hien dau mau cam, in xong va in loi thi layer van khong in (co: $cam diem cam; $($dn[1] -join ' | '); loi: $(@($kn3.loi)[0].ly_do))"
$chuN = @(if ($kn2) { $kn2.doc | ForEach-Object { ,@($_.ds | ForEach-Object { $_.t }) } })
Kiem ($chuN.Count -eq 2 -and $chuN[0] -contains 'GHI CHU CUA TOI' -and $chuN[0] -contains 'WC' -and $chuN[0].Count -eq 3 -and $chuN[1].Count -eq 3 -and "$($chuN[1])" -match 'PHONG B: ') "Dau soat: doc chu bo qua chu cua dau, ghi ro layer thi doc ra (co: $($chuN[0] -join ', ') | $($chuN[1] -join ', '))"
Kiem ("$($dn[2])" -eq '4/4/4 30/4/0' -and "$($dn[3])" -eq '4/4/4 30/0/0' -and "$($dn[4])" -eq '0/4/4 30/4/0' -and @(DumDs 'DSN4')[0].D -match '/[1-9]\d*$') "Dau soat: layer khoa, NhanLai va Rai van chay; layer tat + dong bang duoc bat lai; dau tang khac va doi tuong nguoi dung ve con nguyen (co: $($dn[2]) | $($dn[3]) | $($dn[4]))"
$n5s = CaDs 'DSN5'; $n6s = CaDs 'DSN6'
Kiem ($n5s -match 'them_da_co=1 @' -and $n5s -notmatch 'theo_vung_co_san' -and $n5s -match 'v\S+ th\S+m 0 v\S+ng' -and $n6s -match '\[Rai/NhanLai\]' -and $n6s -notmatch 'Them') 'PCCC_RAI Them: phong da co vung o mot phan thi them 0 vung va dan keo dinh / ve tay; tran HonHop khong moi Them'
$s9 = "$([regex]::Matches((CaDs 'DSN9'), 'SUA=([\d/]+)\$') | ForEach-Object { $_.Groups[1].Value })"; $n10 = CaDs 'DSN10'
Kiem ($s9 -eq '2/2/1 0/1/1') "Dau soat: chu nguoi dung da sua thi rai xong van con, dau khac xoa (co: $s9)"
Kiem ($n10 -match 'xo\S+ 1 v\S+ng PCCC_VUNG' -and $n10 -notmatch 'eOnLockedLayer' -and $n10 -match 'SUA=2/3/1\$') "PCCC_RAI NhanLai: layer PCCC_VUNG khoa van xoa va nhan lai vung (co: $([regex]::Match($n10, 'eOnLockedLayer|SUA=[\d/]+').Value))"
foreach ($c in @('DSN7', 'tran co dam'), @('DSN8', 'mai keo')) {
  $a = @(DumDs $c[0])
  Kiem ($a.Count -eq 2 -and $a[1].V.Count -eq $a[0].V.Count + 1 -and @($a[0].V | Where-Object { $a[1].V -notcontains $_ }).Count -eq 0 -and $a[1].D -eq $a[0].D) "PCCC_RAI Them, $($c[1]): them dung 1 vung, vung cu nguyen handle va dinh (co: $(($a | ForEach-Object { "$($_.V.Count) $($_.D)" }) -join ' | '))"
}
$kdv = @{}; 1..4 | ForEach-Object { $kdv[$_] = DocKq "dv$_" }
function DtDv($i, $j) { @(if ($kdv[$i]) { @($kdv[$i].doc)[$j].ds | Where-Object { $_ } }) }
function BoDv($i) { "$(@(DtDv $i 1 | Where-Object { $_.t } | ForEach-Object { $_.t }) -join ',')/$(@(DtDv $i 1 | Where-Object { $_.kin }).Count)" } # chu ly do / so ranh kin
$mauDv = @(DtDv 1 0 | ForEach-Object { "$([int]$_.hop[0]),$([int]$_.hop[1]):$($_.mau)" } | Sort-Object) -join ' '; $v1 = CaDs 'DSV1'; $v2 = CaDs 'DSV2'
Kiem ($mauDv -eq '870100,100:30 870100,7100:') "Vung nghi: vung co can_soat mau 30, vung khac ByLayer (co: $mauDv)"
$rv1 = if ($kdv[1]) { @($kdv[1].rai)[0] }; $boHop = @(DtDv 1 1 | Where-Object { $_.kin })[0].hop
Kiem ($rv1 -and $rv1.vung_bo -eq 2 -and (BoDv 1) -match '^WC,c.+/2$' -and "$boHop" -eq '881100 100 884100 3100' -and $v1 -match 'LOPBO=0\$') "Phong bo: phong WC, cum nho ve ranh dung cho + chu ly do tren PCCC_VUNG_BO, layer khong in (co: $($rv1.vung_bo); $(BoDv 1); $boHop)"
Kiem ($kdv[1] -and @(@($kdv[1].doc)[2].ds | Where-Object { $_.l -eq 'PCCC_VUNG_BO' }).Count -eq 0 -and @(@($kdv[1].doc)[3].ds | Where-Object { $_.t -eq 'WC' }).Count -eq 1 -and -not @($kdv[1].dem.PSObject.Properties).Count) 'Phong bo: doc mac dinh, dem khong ke PCCC_VUNG_BO'
$hinhDv = { param($i) @(DtDv $i 0 | ForEach-Object { "$($_.hop)" } | Sort-Object) -join ' | ' }; $bamV = { param($i) @(if ($kdv[$i]) { $kdv[$i].vung_tu_dong | ForEach-Object { "$($_.m2)" } }) -join ' | ' }
Kiem ($kdv[2] -and @($kdv[2].rai)[0].vung_bo -eq 2 -and (BoDv 2) -eq (BoDv 1) -and (& $hinhDv 2) -eq (& $hinhDv 1) -and (& $bamV 2) -eq '9 | 9' -and (& $bamV 4) -eq (& $bamV 2)) "Phong bo: nhan lai khong nhan doi, vung y het, bam diem trong phong bo ra vung nhu khi khong co layer (co: $(BoDv 2); $(& $bamV 2) / $(& $bamV 4))"
$nDv = @(if ($kdv[3]) { @($kdv[3].rai)[0].n }; if ($kdv[4]) { @($kdv[4].rai)[1].n }) -join '/'
Kiem ($nDv -match '^([1-9]\d*)/\1$' -and (BoDv 3) -eq '/0' -and (BoDv 4) -eq '/0') "Phong bo: rai xong tu xoa, so dau bao nhu khi khong co layer, xoa theo ten layer duoc (co: $nDv; $(BoDv 3))"
$sDv = @([regex]::Matches(($v1 -replace '[\r\n]', ''), 'SOAT=(\d+)@(-?\d+,-?\d+) nhin=(\S+) cao=(\d+) ([^$]+)\$') | ForEach-Object { ,@($_.Groups[1..5].Value) })
Kiem ($sDv.Count -eq 2 -and $sDv[0][0] -eq '1' -and $sDv[1][0] -eq '2' -and $sDv[1][1] -eq '887000,5000' -and $sDv[1][4] -match '^PHONG B: ' -and @($sDv | Where-Object { $_[1] -ne $_[2] -or $_[3] -ne '10000' }).Count -eq 0 -and $v2 -match 'SOAT_HET' -and $v2 -notmatch 'SOAT=\d') `
  "Danh sach cho can soat: doc 2 dau dung so, cho, ly do; phong toi khung cao 10 m; rai xong thi rong (co: $(($sDv | ForEach-Object { $_ -join ' ' }) -join ' | '))"
# 23/12 MAY KHOANH sua doi (MayKhoanh, NetHinh.cs): Hoang Anh 2 T1, hai REVCLOUD ve tren layer tuong bi doc thanh tuong, hanh lang 33 m2 mat vung, sanh bi cat cheo. Dap an tinh tay.
#   Hanh lang 20 x 1,8 = 36 m2 giua hai day bon phong 4,85 x 4 = 19.4; may 12 x 3,8 m trum ngang hanh lang (cach cu xe vun) + may hep 0,2 x 2,4 m bac ngang (khoi cung nhan la vach): ve roi, trong block lat guong.
#   Phong tron R 4 m tuong ghep tu 8 cung lien tiep tuyen: khong phai may, van la tuong (16 pi = 50.27).
$lispMk = '(defun TkMk (p q n / i r) (setq i 0) (repeat n (setq r (cons (list (+ (car p) (/ (* i (- (car q) (car p))) n)) (+ (cadr p) (/ (* i (- (cadr q) (cadr p))) n))) r) i (1+ i))) (reverse r))',
  '(defun PlMk (ds b) (entmake (append (list (quote (0 . "LWPOLYLINE")) (quote (100 . "AcDbEntity")) (quote (8 . "TUONG")) (quote (62 . 6)) (quote (100 . "AcDbPolyline")) (cons 90 (length ds)) (quote (70 . 1))) (apply (quote append) (mapcar (quote (lambda (p) (list (list 10 (car p) (cadr p)) (cons 42 (if (caddr p) (caddr p) b))))) ds)))))',
  '(defun HcMk (a b c d) (PlMk (append (TkMk (list a b) (list c b) (max 2 (fix (/ (- c a) 470)))) (TkMk (list c b) (list c d) (max 2 (fix (/ (- d b) 470)))) (TkMk (list c d) (list a d) (max 2 (fix (/ (- c a) 470)))) (TkMk (list a d) (list a b) (max 2 (fix (/ (- d b) 470))))) 0.5206))',
  '(defun MayMk () (HcMk 3000.0 -900.0 15000.0 2900.0) (HcMk 17400.0 -300.0 17600.0 2100.0))',
  '(defun TronMk (x r / i ds) (setq i 0) (repeat 8 (setq ds (cons (list (+ x (* r (cos (* i (/ pi 4))))) (+ 4000 (* r (sin (* i (/ pi 4)))))) ds) i (1+ i))) (PlMk (reverse ds) 0.19891237))',
  '(MayMk)', '(entmake (quote ((0 . "BLOCK") (2 . "MAYTK") (70 . 0) (10 0.0 0.0 0.0))))', '(MayMk)', '(entmake (quote ((0 . "ENDBLK"))))',
  '(entmake (quote ((0 . "INSERT") (2 . "MAYTK") (8 . "TUONG") (10 120000.0 0.0 0.0) (41 . -1.0) (42 . 1.0) (43 . 1.0))))', '(TronMk 204000.0 4000.0)', '(TronMk 204000.0 4200.0)',
  '(foreach y (list 0.0 -100.0) (PlMk (append (mapcar (quote (lambda (p) (list (+ 300000.0 (car p)) y))) (TkMk (list 0.0 0.0) (list 20000.0 0.0) 10)) (list (list 320000.0 y 0.0))) 0.3))',
  '(PlMk (append (TkMk (list 400000.0 5000.0) (list 406000.0 5000.0) 15) (list (list 406000.0 5000.0 0.0) (list 406000.0 5400.0 0.0) (list 400000.0 5400.0 0.0))) -0.5)',
  '(princ)'
$phMk = (@('19.4') * 8 + '36') -join ' | '
$dsMk = @(@('hai may khoanh ve roi trum ngang hanh lang', 0, $phMk, 2), @('hai may khoanh trong block lat guong trum ngang hanh lang', 100000, $phMk, 2), @('phong tron R 4 m tuong ghep 8 cung lien tiep tuyen: tuong giu nguyen', 200000, '50.2', 0),
  @('hanh lang 20 x 2 m, lan can vo so 10 bung day 2 m bulge 0,3', 300000, '40', 0), @('phong 6 x 5 m, tuong hoc vom 15 cung day 0,4 m trong mot polyline kin', 400000, '30.4', 0))
$opMk = foreach ($c in $dsMk) { foreach ($cach in 'cu', 'khoi', 'tu') { $h = "[$($c[1] - 1000),-5000,$($c[1] + 21000),9000]"; "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true,`"cach`":`"$cach`"},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_VUNG*`"}" } }
"{`"ops`":[$((0, 100000 | ForEach-Object { $x = $_; "$(Hcn 'TUONG' ($x - 200) -4400 ($x + 20200) 6200),$(Hcn 'TUONG' $x 0 ($x + 20000) 1800)"; 0, 5050, 10100, 15150 | ForEach-Object { "$(Hcn 'TUONG' ($x + $_) 2000 ($x + $_ + 4850) 6000),$(Hcn 'TUONG' ($x + $_) -4200 ($x + $_ + 4850) -200)" } }) -join ','),$(Hcn 'TUONG' 299800 2000 320200 2200),$(Hcn 'TUONG' 299800 -900 300000 2000),$(Hcn 'TUONG' 320000 -900 320200 2000),$(Hcn 'TUONG' 399800 -200 406200 0),$(Hcn 'TUONG' 399800 0 400000 5400),$(Hcn 'TUONG' 406000 0 406200 5400),$(@($opMk) -join ',')]}" | Set-Content -Encoding ascii "$T\mk.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\mk.dwg`"", 'OSMODE', '0', '-LAYER', 'M', 'TUONG', '') + $lispMk + @('PCCC_SPEC', "$T\mk.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbmk.scr"
$pmk = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbmk.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbmk.out.txt"
if (-not $pmk.WaitForExit(60000)) { Stop-Process -Id $pmk.Id -Force; $pmk.WaitForExit() }
$kmk = DocKq 'mk'
for ($i = 0; $i -lt 3 * $dsMk.Count; $i++) { $c = $dsMk[[Math]::Floor($i / 3)]; $r = if ($kmk) { @($kmk.rai)[$i] }; $m = @(if ($kmk) { @($kmk.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object | ForEach-Object { if ($c[3]) { $_ } else { [Math]::Round($_, 1) } } }) -join ' | '; $sm = [regex]::Match("$(if ($r) { $r.dong })", ' may=(\d+)').Groups[1].Value
  Kiem ($r -and $m -eq $c[2] -and $sm -eq "$($c[3])") "May khoanh, cach $(('cu', 'khoi', 'tu')[$i % 3]), $($c[0]): vung $($c[2]), may=$($c[3]) (co: $m; may=$sm)" }
# 24/12 NGOAI NHA + HATCH MOT PHAN (MatKhongRai, BoNgoaiNha; doi chieu ban ve da tham duyet Tan Tuong Khang, Hoang Van Thu), ca hai cach, dap an tinh tay.
#   0 xuong 20 x 16 co dai hatch ANSI31 rong 2,5 qua tam (duong thoat nan): van mot vung; 1 hatch phu het phong 8 x 6: khong vung; 2 mai che 5,8 x 1,8 ap ngoai tuong phong 9,8 x 7,8, khong cua: khong vung;
#   3 nhu 2 nhung co cua mo vao: buong that, giu; 4 hien 1,4 x 5 truoc 8 net bac cua sanh 8 x 5, cong o phia duong: khong vung; 5 sanh 2,4 x 3,5 trong nha truoc thang bo, canh phong co cua: giu.
#   Cot 5, 6 = dap an rieng cua cach cu: cach cu lay bien hatch lam net nen dai hatch chia xuong thanh 135 | 135; khoi cung khong tach o net bac nen hien con chung vung voi sanh (11,29 x 5, no da ghi).
function TuongNn($p, $kin) { "{`"op`":`"tuong`",`"p`":[$p],`"d`":200,`"kin`":$kin}" }
$phuNn = { param($x) "$(TuongNn "[$x,0],[$($x + 10000),0],[$($x + 10000),8000],[$x,8000]" 'true'),$(TuongNn "[$($x + 2000),8100],[$($x + 2000),10000],[$($x + 8000),10000],[$($x + 8000),8100]" 'false')" }
$dsNn = @(@('dai hatch qua tam xuong', 0, '320', '', '135 | 135', ''), @('hatch phu het phong', 40000, '', ''), @('mai che ngoai tuong khong cua', 80000, '76.44', '10\.4 @'), @('buong ngoai tuong co cua', 120000, '10.44 | 76.44', ''),
  @('hien truoc bac tam cap', 160000, '56.45', '', '40', '^7 @'), @('sanh trong nha truoc thang bo', 200000, 'sanh', ''))
$hinhNn = @((PhongTc 0 20000 16000), (PhongTc 40000 8000 6000), (& $phuNn 80000), (& $phuNn 120000), '{"op":"cua","p":[125000,8000],"w":900,"ve":[125000,9000],"mo":"trai"}',
  (TuongNn '[159900,-100],[171390,-100],[171390,5100],[159900,5100]' 'true'), '{"op":"cua","p":[171390,2500],"w":1500,"ve":[172000,2500],"mo":"trai"}',
  (TuongNn '[199900,-100],[202500,-100],[202500,6700],[199900,6700]' 'true'), (TuongNn '[199800,-100],[194900,-100],[194900,6700],[199800,6700]' 'false'), '{"op":"cua","p":[199900,1500],"w":900,"ve":[198000,1500],"mo":"trai"}') +
  (0..7 | ForEach-Object { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$(168000 + 270 * $_),0],[$(168000 + 270 * $_),5000]]},{`"op`":`"net`",`"l`":`"0`",`"p`":[[200000,$(3500 + 270 * $_)],[202400,$(3500 + 270 * $_)]]}" })
$opNn = foreach ($c in $dsNn) { foreach ($cach in 'khoi', 'cu') { $h = "[$($c[1] - 6000),-1000,$($c[1] + 22000),17000]"; "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true,`"cach`":`"$cach`"},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_VUNG*`"}" } }
"{`"ops`":[$($hinhNn -join ','),$($opNn -join ',')]}" | Set-Content -Encoding ascii "$T\nn.json"
function HatNn($x1, $y1, $x2, $y2) { '-HATCH', 'P', 'ANSI31', '100', '0', 'W', 'N', "$x1,$y1", "$x2,$y1", "$x2,$y2", "$x1,$y2", 'C', '', '' }
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\nn.dwg`"", 'OSMODE', '0', '_.ZOOM', 'W', '-2000,-2000', '60000,20000') + (HatNn 0 6750 20000 9250) + (HatNn 40000 0 48000 6000) + @('PCCC_SPEC', "$T\nn.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbnn.scr"
$pnn = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbnn.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbnn.out.txt"
if (-not $pnn.WaitForExit(60000)) { Stop-Process -Id $pnn.Id -Force; $pnn.WaitForExit() }
$knn = DocKq 'nn'
for ($i = 0; $i -lt 2 * $dsNn.Count; $i++) { $c = $dsNn[[Math]::Floor($i / 2)]; if ($i % 2 -and $c.Count -gt 4) { $c = $c[0, 1, 4, 5] }; $r = if ($knn) { @($knn.rai)[$i] }; $ds = @(if ($knn) { @($knn.doc)[$i].ds | Where-Object { $_ } }); $m = @($ds | ForEach-Object { [double]$_.m2 } | Sort-Object) -join ' | '
  $bo = [regex]::Match("$(if ($r) { $r.dong })", 'bo_ngoai_nha=\d+ m2=([\d.,]+ @[-\d.,]+)').Groups[1].Value
  $dung = if ($c[2] -eq 'sanh') { @($ds | Where-Object { $_.hop[0] -ge 199900 -and $_.hop[0] -le 200100 -and $_.hop[1] -le 100 -and $_.m2 -ge 8 }).Count -eq 1 } else { $m -eq $c[2] }
  $mai = [regex]::Match("$(if ($r) { $r.can_soat })", '([\d.]+)@\S+ coi l\S+ m\S+i che').Groups[1].Value # 24/12: mai co hai lop net o phan lon phia ngoai van bo nhung phai bao
  Kiem ($r -and $dung -and $mai -eq $(if ($c[0] -like 'mai che*') { '10.4' } else { '' }) -and $(if ($c[3]) { $bo -match $c[3] } else { -not $bo })) "Ngoai nha / hatch, cach $(('khoi', 'cu')[$i % 2]), $($c[0]): vung $($c[2]) (co: $m; bo_ngoai_nha $bo; can_soat mai che $mai)" }
# 24/12 SANH THANG MAY, L6, NET KHONG IN (doi chieu ban ve da duyet Hoang Van Thu + Hoang Gia); dap an tinh tay. Phan $dsSm: ten, x0, cach, vung, mau dong bao, hinh.
#   Gieng 2 x 2,1 m (dau X, tuong 200), cua thang may 1,0 m, sanh 2,2 x 1,3 = 2,86 truoc cua; cua co canh 0,9 m sang phong 8 x 5,8 = 46,4 (vung sanh) hoac sang hanh lang 25 x 1,3 = 32,5 (buong dem L6: khong vung).
function NetOx($x0, $y0, $x1, $y1) { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$x0,$y0],[$x1,$y1]]}" }
function GiengSm($x, $sanh) { "{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":[$((@(-200, 1300), @(500, 1300), @(500, 1500), @(0, 1500), @(0, 3600), @(2000, 3600), @(2000, 1500), @(1500, 1500), @(1500, 1300), @(2200, 1300), @(2200, 3800), @(-200, 3800) | ForEach-Object { "[$($x + $_[0]),$($_[1])]" }) -join ',')]},$(NetOx $x 1500 ($x + 2000) 3600),$(NetOx $x 3600 ($x + 2000) 1500)$(if ($sanh) { ",$(Hcn 'TUONG' ($x - 200) -100 ($x - 100) 1300),$(Hcn 'TUONG' ($x - 100) -100 ($x + 2100) 0)" })".Replace('"l":"0"', '"l":"TUONG"') }
function PhongSm($x) { "$(Hcn 'TUONG' ($x + 2200) -2100 ($x + 10200) -2000),$(Hcn 'TUONG' ($x + 10200) -2100 ($x + 10300) 3900),$(Hcn 'TUONG' ($x + 2200) 3800 ($x + 10200) 3900)" }
$cotSm = { param($x) "$(Hcn 'TUONG' ($x + 2100) -2100 ($x + 2200) 200),$(Hcn 'TUONG' ($x + 2100) 1100 ($x + 2200) 1300)" }
$bac = (0..7 | ForEach-Object { NetOx 510200 (1800 + 280 * $_) 512200 (1800 + 280 * $_) }) -join ','
$l6Sm = (@("$(NetOx 500000 0 512200 0),$(NetOx 500000 0 500000 1200),$(NetOx 500000 1200 510500 1200),$(NetOx 511400 1200 512200 1200),$(NetOx 512200 0 512200 4200),$(NetOx 510000 1200 510000 4200),$(NetOx 510000 4200 512200 4200),$(NetOx 510000 0 510000 150),$(NetOx 510000 1050 510000 1200)", $bac) -join ',')
$dsSm = foreach ($cach in 'cu', 'khoi') {
  , @("sanh truoc thang may co cua sang phong: vung rieng, gieng khong vung", 0, $cach, '2.9 | 46.4', 'sanh_thang_may=1 m2=[23][.\d]* @')
  , @("gieng thang may khong co sanh, canh phong: chi phong", 100000, $cach, '46.4', '')
  , @("sanh thang may chi co cua tu hanh lang: buong dem, khong vung", 200000, $cach, '32.5', '') }
$dsSm += , @("hanh lang, mep tuong lech 1,5 mm giua canh dai: khong mat vung", 300000, 'khoi', '20', '')
$dsSm += , @("duong cheo layer khong in khong cat phong; cua di khong lam vung tran ra", 400000, 'cu', '40', '')
$dsSm += , @("vach cheo that (layer in duoc) van chia phong", 450000, 'cu', '20 | 20', '')
$dsSm += , @("sanh truoc thang bo sau cua co canh tu hanh lang (L6): khong vung, khong gop", 500000, 'cu', '12', 'bo_sanh_thang_bo=1 m2=2\.6 @')
$dsSm += , @("nhu tren, chu SANH THANG roi co diem chen tren cung canh cua: van la ten sanh", 600000, 'cu', '2.6 | 12', ' sanh_thang_bo=1 ')
# 27/12: hanh lang 2,4 x 1,2 = 2,88 (duoi nguong PhongThat va loi_di_hep) co cua tu hai phong 2,4 x 3 = 7,2; $doi: doi x voi y (xoay + lat). Hinh nguoc: mot cua (buong dem); cua phong ke sat goc khong phai cua cua no.
function O27($x, $doi, $a) { if ($doi) { Hcn 'TUONG' ($x + 3400 + $a[1]) $a[0] ($x + 3400 + $a[3]) $a[2] } else { Hcn 'TUONG' ($x + $a[0]) $a[1] ($x + $a[2]) $a[3] } }
function HlNho($x, $doi, $kieu) { $o = @(@(-200, -200, 500, 0), @(1400, -200, 2600, 0), @(-200, -3400, -0, -200), @(2400, -3400, 2600, -200), @(-200, -3400, 2600, -3200), @(-200, 0, 0, 1200), @(2400, 0, 2600, 1200))
  if ($kieu -eq 'goc') { $o += @(-200, 1200, 2700, 1400), @(3600, 1200, 6800, 1400), @(-200, 1400, 0, 4600), @(6600, -3400, 6800, 4600), @(0, 4400, 6600, 4600), @(2600, -3400, 6600, -3200) }
  else { $o += @(-200, 1400, 0, 4600), @(2400, 1400, 2600, 4600), @(0, 4400, 2400, 4600); if ($kieu -eq 'hai') { $o += @(-200, 1200, 1300, 1400), @(2200, 1200, 2600, 1400) } else { $o += , @(-200, 1200, 2600, 1400) } }
  ($o | ForEach-Object { O27 $x $doi $_ }) -join ',' }
$dsSm += , @("hanh lang nho hep co cua tu hai phong: vung rieng", 700000, 'tu', '2.9 | 7.2 | 7.2', 'hanh_lang_nho=1 m2=2\.9 @')
$dsSm += , @("nhu tren, xoay va lat", 750000, 'tu', '2.9 | 7.2 | 7.2', 'hanh_lang_nho=1 m2=2\.9 @')
$dsSm += , @("hinh nguoc: hanh lang nho chi mot cua phong: buong dem, khong vung", 800000, 'tu', '7.2 | 7.2', '^(?!.*hanh_lang_nho=)')
$dsSm += , @("hinh nguoc: cua phong ke sat goc khong dem cho buong dem", 850000, 'tu', '7.2 | 17.6 | 19.8', '^(?!.*hanh_lang_nho=)')
#   Hanh lang 6,1 x 1,65 + 3,3 x 1,65 + 6,1 x 1,86 = 26,856, bon hop ky thuat 0,7 x 0,54 ngan boi tuong 100, net ngang mieng hop: dau tuong bac cau ngang hanh lang. Hop dau day thanh khoi tuong (HopDac), ba hop sau 1,134 nam trong vung: 27,99. Hai phong 4 x 3,2 = 12,8, khoang kin giua hai phong 7,1 x 3,2 = 22,7.
$hkt = (@(@(-200, -200, 2000, 0), @(2900, -200, 12000, 0), @(12900, -200, 15700, 0), @(-200, -3500, 4200, -3400), @(11300, -3500, 15700, -3400), @(-200, -3400, 0, -200), @(4000, -3400, 4200, -200), @(11300, -3400, 11500, -200), @(15500, -3400, 15700, -200), @(-200, 0, 0, 1650), @(15500, 0, 15700, 1860), @(-200, 1650, 6200, 1850), @(6100, 1850, 6200, 2390), @(9400, 1860, 15700, 2060), @(9400, 2060, 9500, 2390), @(6200, 2190, 9400, 2390)) + @(1..4 | ForEach-Object { , @((6100 + 800 * $_), 1650, (6200 + 800 * $_), 2190) }) | ForEach-Object { O27 900000 $false $_ }) + (NetOx 906200 1650 909300 1650) + (901000, 914000 | ForEach-Object { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$_,-1700],`"t`":`"KHO`",`"cao`":200}" }) -join ','
$dsSm += , @("dau tuong hop ky thuat cat hanh lang: noi lai mot vung", 900000, 'tu', '12.8 | 12.8 | 22.7 | 28', 'hanh_lang_nho=1 ')
#   Phong 3 x 3 = 9 canh WC, cua co canh tu phong khach 6 x 4 = 24: phong that. Hinh nguoc: co cua sang WC = khu rua tay.
function NguWc($x, $sangWc) { $o = @(@(-1200, -200, 8400, 0), @(-1200, 0, -1000, 4200), @(-1000, 4000, 5000, 4200), @(5000, 0, 5200, 1000), @(5000, 1900, 5200, 5200), @(8200, 0, 8400, 5200), @(5200, 5000, 8200, 5200)); if ($sangWc) { $o += @(5200, 3000, 6000, 3200), @(6900, 3000, 8200, 3200) } else { $o += , @(5200, 3000, 8200, 3200) }
  (@($o | ForEach-Object { O27 $x $false $_ }) + "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$($x + 6700),4300],`"t`":`"WC`",`"cao`":200}") -join ',' }
$dsSm += , @("phong ngu canh WC co cua rieng: phong, khong phai khu rua tay", 950000, 'khoi', '9 | 24', '')
$dsSm += , @("hinh nguoc: khu rua tay co cua sang WC: khong vung", 1000000, 'khoi', '24', 'bo_mat_con_wc=1 m2=9 @')
#   Phong 10 x 4 ho tron mot dau (mat dung kinh khong dung duoc): khong vung nhung phai co dau soat. Hinh nguoc: chu ngoai nha canh tuong thi khong.
#   27/12 (chung cu): cung hinh, khuc giua 2,0 x 1,65 + hoc 2,0 x 0,54 giap tuong WC tung bi bo nhu khu rua tay ("khu WC") nen ca doan truoc thang may mat vung.
#   Cua 0,9 o tuong tren hanh lang (y 2500..3400) la block co hop bao to gap doi cua (net thua keo toi y 600, block dong that cung vay) nen cham ngang hanh lang: khong phai cua chan hanh lang.
#   Khoang 7,1 x 3,2 = 22,7 ben phai (chi khoi cung khep duoc) de khoi cung thang.
#   $dau: khong co cua do; phong 6,1 canh WC co cua ra hanh lang, dau vach 100 cua no bac cau ngang hanh lang nen khuc giua van bi bo: hai dau thong ra hanh lang thi noi lai.
function HlWc27($x, $lat, $dau, $phong) {
  $w = @(@(-200, -200, 2000, 0), @(2900, -200, 12000, 0), @(12900, -200, 27000, 0), @(6100, 2390, 6200, 2500), @(6100, 3400, 6200, 4000), @(-200, -3500, 15700, -3400), @(22800, -3500, 27000, -3400), @(-200, -3400, 0, -200), @(4000, -3400, 4200, -200), @(11300, -3400, 11500, -200), @(15500, -3400, 15700, -200), @(22800, -3400, 23000, -200), @(26800, -3400, 27000, -200),
    @(-200, 0, 0, 1650), @(15500, 0, 15700, 1860), @(-200, 1650, 6200, 1850), @(6100, 1850, 6200, 2390), @(9400, 1860, 15700, 2060), @(9400, 2060, 9500, 2390), @(6200, 2190, 9400, 2390), @(8200, 1650, 8300, 2190), @(9300, 1650, 9400, 2190))
  if ($dau) { $w = @($w | Where-Object { $_[0] -ne 2900 -and ($_[0] -ne 6100 -or $_[1] -eq 1850) }) + @(@(2900, -200, 5200, 0), @(6100, -3400, 6200, 0), @(6200, -200, 12000, 0)) }
  if ($phong) { $w = @($w | Where-Object { $_[1] -ne 1860 -and $_[3] -ne 1860 -and $_[1] -ne 2060 }) + @(@(15500, 0, 15700, 5860), @(9400, 5860, 15700, 6060), @(9400, 1860, 9500, 5860)) } # doan ben phai la phong 6 x 5,9: khuc giua khong thong hai hanh lang
  if ($dau -or $phong) { $w += @(6100, 1450, 6200, 1650), @(8200, 1450, 8300, 1650) } # hai dau tuong nho them 200: loi 1,45 m. De 1,65 m thi khuc giua thanh mot vung voi hanh lang (28/12, qua 1,5 m), het qua buoc thu o day
  $c = @(@(1000, 'KHO'), @(8750, 'WC'), @(14500, 'KHO'), @(24900, 'KHO')); $k = 6200, 9300
  if ($lat) { $w = @($w | ForEach-Object { , @((26800 - $_[2]), $_[1], (26800 - $_[0]), $_[3]) }); $c = @($c | ForEach-Object { , @((26800 - $_[0]), $_[1]) }); $k = 17500, 20600 }
  $o = @($w | ForEach-Object { O27 $x $false $_ }) + (NetOx ($x + $k[0]) 1650 ($x + $k[1]) 1650) + @($c | ForEach-Object { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$($x + $_[0]),-1700],`"t`":`"$($_[1])`",`"cao`":200}" }); $o -join ',' }
$dsSm += , @("hanh lang duoi cua co hop bao qua to, khuc giua giap tuong WC: mot vung", 3700000, 'tu', '12.2 | 12.8 | 12.8 | 22.7 | 28.5', '^(?!.*bo_mat_con_wc=)')
$dsSm += , @("nhu tren, lat", 3750000, 'tu', '12.2 | 12.8 | 12.8 | 22.7 | 28.5', '^(?!.*bo_mat_con_wc=)')
# hai hanh lang 1,8 x 8,8 song song, phia ngoai moi hanh lang la kho 3 x 8,8, giua la khu rua tay 6,2, WC, khu rua tay 6,2; khu nao cung thong ca hai hanh lang: khu dau noi thanh mot vung, khu sau khong thanh vung rieng
function HlWc7($x) { $w = @(@(-200, -3100, 13400, -2900), @(-200, 5900, 13400, 6100), @(-200, -2900, 0, 5900), @(13200, -2900, 13400, 5900), @(3000, -2900, 3200, 5900), @(10000, -2900, 10200, 5900), @(5200, -700, 8000, -500), @(5200, 3500, 8000, 3700)) + @(foreach ($a in 5000, 8000) { , @($a, -2900, ($a + 200), -2400); , @($a, -1200, ($a + 200), 4200); , @($a, 5400, ($a + 200), 5900) })
  (@($w | ForEach-Object { Hcn 'TUONG' ($x + $_[0]) $_[1] ($x + $_[2]) $_[3] }) + @(@(1500, 'KHO'), @(6600, 'WC'), @(11700, 'KHO') | ForEach-Object { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$($x + $_[0]),1500],`"t`":`"$($_[1])`",`"cao`":200}" })) -join ',' }
$dsSm += , @("nhu ca noi khuc giua, mot dau la phong: khong noi", 4000000, 'tu', '10.1 | 12.2 | 12.8 | 12.8 | 22.7 | 37.9', '^(?!.*hanh_lang_nho=).*bo_mat_con_wc=2 ')
$dsSm += , @("hai khu rua tay cung thong hai hanh lang: khu sau khong thanh vung rieng", 4050000, 'tu', '26.4 | 26.4 | 38.3', 'hanh_lang_nho=1 ')
# 27/12 (chung cu tang tret): buong thang hai ve ve NET KHUAT (phan tren mat cat), moi bac hai net cach 20 mm, duong di giua ve: truoc sua con nguyen vung. Hinh nguoc: ke 2 net cach 50 mm khong phai bac.
function ThangNk($x) { @(PhongTc $x 1900 4800) + @(foreach ($a in 80, 1060) { foreach ($i in 0..9) { foreach ($d in 0, 20) { "{`"op`":`"net`",`"l`":`"NETKHUAT`",`"p`":[[$($x + $a),$(1550 + 220 * $i + $d)],[$($x + $a + 780),$(1550 + 220 * $i + $d)]]}" } }; "{`"op`":`"net`",`"l`":`"NETKHUAT`",`"p`":[[$($x + $a + 390),1400],[$($x + $a + 390),3800]]}" }) -join ',' }
function KeTc($x) { @(PhongTc $x 4000 3000) + @(foreach ($i in 0..7) { foreach ($d in 0, 50) { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$($x + 1200),$(500 + 250 * $i + $d)],[$($x + 2400),$(500 + 250 * $i + $d)]]}" } }) -join ',' }
$dsSm += , @("buong thang hai ve net khuat, mui bac hai net: bo ca buong; ke hai net cach 50 mm: giu nguyen phong", 4150000, 'tu', '12 | 20', 'bo_buong_thang=1 m2=9.1')
# 27/12: thang chan het be ngang loi di: moi dau mot vung; dau ngan khong cua, giap dau ve la chieu nghi: bo theo thang; giap ben hong ve la phan nha sau thang: van la vung.
function BacDoc($x0, $n, $y0, $y1) { @(foreach ($i in 0..($n - 1)) { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$($x0 + 300 * $i),$y0],[$($x0 + 300 * $i),$y1]]}" }) -join ',' }
function BacNgang($x0, $x1, $n, $y0) { @(foreach ($i in 0..($n - 1)) { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$x0,$($y0 + 300 * $i)],[$x1,$($y0 + 300 * $i)]]}" }) -join ',' }
function HaiNet($x0, $y0, $x1, $y1, $dx) { @(foreach ($d in 0, $dx) { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$($x0 + $d),$y0],[$($x1 + $d),$y1]]}" }) -join ',' }
$dsSm += , @("thang chan ngang loi di: hai dau la hai vung", 4200000, 'tu', '10.3 | 12', 'khoet_thang=1 ')
$dsSm += , @("thang don chan ngang nha: phan sau thang van la vung", 4500000, 'tu', '11.9 | 18', '^(?!.*bo_buong_thang=).*khoet_thang=1 m2=3.6')
$dsSm += , @("chu PHONG TAM HOI, MASSAGE (con dau): khong phai WC", 4550000, 'tu', '48', '^(?!.*bo_khu_khong_bao=)')
# 27/12 (luot soat): bac ve net khuat chi la thang khi co duong di; phong co ten duoi gam thang van la phong; lam tran net khuat khong phai thang.
function TuongSm($d) { "{`"op`":`"tuong`",`"d`":200,`"p`":[$(@($d | ForEach-Object { "[$($_[0]),$($_[1])]" }) -join ',')]}" }
function CuaSm($x, $y, $w, $vx, $vy) { "{`"op`":`"cua`",`"p`":[$x,$y],`"w`":$w,`"ve`":[$vx,$vy]}" }
function KhuatSm($x0, $y0, $x1, $y1) { "{`"op`":`"net`",`"l`":`"NETKHUAT`",`"p`":[[$x0,$y0],[$x1,$y1]]}" }
function GamSm($x, $chu) {
  $o = @((TuongSm @(@($x, -2600), @(($x + 10000), -2600), @(($x + 10000), 5200), @($x, 5200), @($x, -2600))), (TuongSm @(@($x, 0), @(($x + 10000), 0))), (TuongSm @(@(($x + 3600), 0), @(($x + 3600), 5200))), (CuaSm ($x + 1800) 0 900 ($x + 1800) 1000), (CuaSm ($x + 5000) 0 900 ($x + 5000) 1000), (CuaSm $x -1300 1200 ($x - 1000) -1300))
  foreach ($a in 150, 1850) { $o += @(foreach ($i in 0..10) { KhuatSm ($x + $a) (200 + 300 * $i) ($x + $a + 1600) (200 + 300 * $i) }) + (KhuatSm ($x + $a + 800) 100 ($x + $a + 800) 3400) }
  if ($chu) { $o += "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$($x + 800),4100],`"t`":`"$chu`",`"cao`":200}" }
  $o -join ',' }
function LamSm($x) { (@((TuongSm @(@($x, -2200), @(($x + 6800), -2200), @(($x + 6800), 4200), @($x, 4200), @($x, -2200))), (TuongSm @(@($x, 0), @(($x + 6800), 0))), (TuongSm @(@(($x + 3400), 0), @(($x + 3400), 4200))), (CuaSm ($x + 1500) 0 900 ($x + 1500) 1000), (CuaSm ($x + 5000) 0 900 ($x + 5000) 1000), (CuaSm $x -1100 1200 ($x - 1000) -1100)) + @(foreach ($i in 0..21) { KhuatSm ($x + 250 + 300 * $i) -2080 ($x + 250 + 300 * $i) -120 })) -join ',' }
$dsSm += , @("phong co ten duoi thang ve net khuat co duong di: giu", 4700000, 'tu', '17 | 23.5 | 31', '^(?!.*bo_buong_thang)')
$dsSm += , @("nhu tren, khong ten: bo, phai co dau soat", 4800000, 'tu', '23.5 | 31', 'bo_buong_thang=1 m2=17 .*thang v. n.t khu.t')
$dsSm += , @("hanh lang lam tran net khuat cach 300: giu", 4750000, 'tu', '12.8 | 12.8 | 13.2', '^(?!.*bo_buong_thang)')
$dsSm += , @("thang chan ngang, dau ngan la chieu nghi: bo theo thang, co dau soat", 4250000, 'tu', '12', 'bo_buong_thang=1 m2=3.6 .*3.6@427\d+[^;]*chi.u ngh.')
$dsSm += , @("thang la block co net chi dan tho ra, canh thang con loi di: chi tru bac, khong tach, co dau soat", 4400000, 'tu', '25.2', 'khoet_thang=1 m2=3.6 .*v.ng ph. b.c thang')
$dsSm += , @("hanh lang lam khuat 12 net; ke net khuat hai net cach 50 mm co thanh giua: giu nguyen", 4350000, 'tu', '16.2 | 20', '^(?!.*(khoet|buong)_thang=)')
$dsSm += , @("chu P. TAM, TAM NAM (con dau) la phong tam: khong vung; KHO TAM la kho tam: giu", 4100000, 'tu', '13.5', '^(?=.*20@410\d+[^;]*b. v. ch. WC)(?=.*12@411\d+[^;]*b. v. ch. WC).*bo_khu_khong_bao=2 ')
$dsSm += , @("dau vach 100 bac cau ngang hanh lang, khuc giua giap tuong WC: noi lai mot vung", 3800000, 'tu', '6.1 | 12.2 | 12.8 | 12.8 | 22.7 | 28.5', 'bo_mat_con_wc=1 m2=4\.\d @.*hanh_lang_nho=1 ')
$dsSm += , @("phong ho mot dau ten PHONG BOM (trong nha chinh la phong phai rai): dau soat", 1050000, 'tu', '20', 'can_soat=[^"]*0@1055\d\d\d')
$dsSm += , @("hinh nguoc: ten ghi ngoai nha canh tuong: khong dau soat", 1100000, 'tu', '20', '^(?!.*0@)')
# 27/12 vong 2 (nguoi bac bo). H27: hinh = cac hinh chu nhat tuong + chu; $doi xoay va lat nhu O27. HaiDau27: hai phong cao 3 o duoi, o tren khuc hep 1,2 x $h (x 0..1200), moi phong mot cua 0,9 vao khuc hep.
function H27($x, $doi, $tuong, $chu = @()) { (@($tuong | ForEach-Object { O27 $x $doi $_ }) + @($chu | ForEach-Object { $c = if ($doi) { "$($x + 3400 + $_[1]),$($_[0])" } else { "$($x + $_[0]),$($_[1])" }; "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$c],`"t`":`"$($_[2])`",`"cao`":200}" })) -join ',' }
function HaiDau27([int]$x0, [int]$x1, [int]$h) { @($x0, -3400, $x1, -3200), @($x0, -3200, ($x0 + 200), -200), @(($x1 - 200), -3200, $x1, -200), @($x0, -200, 150, 0), @(1050, -200, $x1, 0), @($x0, $h, 150, ($h + 200)), @(1050, $h, $x1, ($h + 200)), @($x0, ($h + 200), ($x0 + 200), ($h + 3200)), @(($x1 - 200), ($h + 200), $x1, ($h + 3200)), @($x0, ($h + 3200), $x1, ($h + 3400)) }
function HaiPhong27($l, $x) { (@(-200, -200, 8400, 0), @(-200, 5000, 8400, 5200), @(-200, 0, 0, 5000), @(8200, 0, 8400, 5000), @(4000, 0, 4200, 5000) | ForEach-Object { Hcn $l ($x + $_[0]) $_[1] ($x + $_[2]) $_[3] }) -join ',' } # hai phong 4 x 5
#   San sau 5 x 1 cua hai phong 2,4 x 3: mot ben dai la ngoai nha, hai cua cung mot phia: chi co dau soat; co chu SAN thi khong noi gi.
$san27 = @(-200, -3400, 5200, -3200), @(-200, -3200, 0, 1200), @(5000, -3200, 5200, 1200), @(2400, -3200, 2600, -200), @(0, 1000, 5000, 1200), @(0, -200, 500, 0), @(1400, -200, 3100, 0), @(4000, -200, 5000, 0)
$soatHep = 'can_soat=[^"]*kh.c h.p c. nhi.u c.a'
$dsSm += , @("san sau hep co cua tu hai phong: khong vung, co dau soat", 1150000, 'tu', '7.2 | 7.2', "^(?!.*hanh_lang_nho=).*$soatHep")
$dsSm += , @("nhu tren, xoay va lat", 1200000, 'tu', '7.2 | 7.2', "^(?!.*hanh_lang_nho=).*$soatHep")
$dsSm += , @("san sau hep co chu SAN: khong vung, khong dau soat", 1250000, 'tu', '7.2 | 7.2', '^(?!.*(hanh_lang_nho=|kh.c h.p))')
#   Hanh lang 1,2 x 2,4 = 2,88 noi hai phong o hai dau, hai ben dai la ngoai nha: van la hanh lang. Co chu HOP KT thi chi dau soat.
$dsSm += , @("hanh lang nho giua hai phong o hai dau, hai ben ngoai nha: vung", 1300000, 'tu', '2.9 | 6.6 | 6.6', 'hanh_lang_nho=1 m2=2\.9 @')
$dsSm += , @("nhu tren, xoay va lat, chu HOP KT: khong vung, co dau soat", 1350000, 'tu', '6.6 | 6.6', "^(?!.*hanh_lang_nho=).*$soatHep")
#   Them WC 2 x 2,4 canh hanh lang, hai phong 3,4 x 3 = 10,2 ke WC. 2,88: hanh lang chua la vung ma hai phong van co cua rieng. 1,2 x 2,6 = 3,12 kep giua WC va KHO 3 x 2,6: loi di hep, tung bi ghi la khu WC.
$dsSm += , @("hai phong ngu, WC quanh hanh lang 2,88: ca ba la vung", 1400000, 'tu', '2.9 | 10.2 | 10.2', 'hanh_lang_nho=1 m2=2\.9 @')
$dsSm += , @("nhu tren, xoay va lat, hanh lang 3,12 canh kho", 1450000, 'tu', '3.1 | 7.8 | 10.2 | 10.2', 'hanh_lang_nho=1 m2=3\.1 @')
#   Khuc hep 1,2 x 3,6 = 4,32: cua vao mot phong va mot tu tuong 0,9 x 1,6: khong du hai phong, chi dau soat.
$dsSm += , @("khuc hep 4,32 hai cua nhung mot phong: chi dau soat", 1500000, 'tu', '6.6', "^(?!.*hanh_lang_nho=).*$soatHep")
#   NguWc: vao bang o cua 0,9 khong canh tu phong khach. Sanh WC canh phong 4 x 4: cua canh, cua lua sang buong xi 1,1 x 1,8 (duoi nguong PhongThat), WC du co o ben duoi.
$dsSm += , @("phong canh WC vao bang mot o cua khong canh tu phong khach: phong", 1550000, 'khoi', '9 | 24.2', '')
$dsSm += , @("sanh WC co cua sang buong xi nho: khong vung", 1600000, 'khoi', '16', 'bo_mat_con_wc=1 m2=9 @')
$dsSm += , @("nhu tren, xoay va lat, cua lua", 1650000, 'khoi', '16', 'bo_mat_con_wc=1 m2=9 @')
$sanhWc = @(-2200, -200, 5400, 0), @(-2200, 0, -2000, 4200), @(-2000, 4000, 2000, 4200), @(2000, 0, 2200, 1000), @(2000, 1900, 2200, 5200), @(5200, 0, 5400, 5200), @(2200, 5000, 5200, 5200), @(2200, 3000, 3000, 3200), @(3900, 3000, 5200, 3200), @(2800, 3200, 2900, 5000), @(4000, 3200, 4100, 5000), @(2000, -2400, 2200, -200), @(5200, -2400, 5400, -200), @(2200, -2400, 5200, -2200)
$luaWc = (3060, 3090, 3110, 3140 | ForEach-Object { NetOx (1653400 + $_) 3000 (1653400 + $_) 3900 }) -join ','
# 27/12 vong 3 (ba nguoi soat ban ghep). Hai phong tro 3,6 x 4,2 = 15,12, moi phong mot WC 3,6 x 1,6 sau lung, hanh lang 7,4 x 1,8 = 13,32. Chu so phong (201) la phong, khong can dau soat; khong chu, cua canh (block) sang dung mot WC thi van la phong, co dau soat.
#   WC chi ghi P.WC, F.WC (moi nhan 27/12) thi khong keo phong canh no theo, ke ca cua ve cung roi. WC ghi WC, cung roi: khong biet la phong hay khu rua tay thi bo nhu cu nhung phai co dau soat. Cua ra thang ngoai troi cung la cua cua phong.
#   Mat 16,8 co so phong va chu P.WC (khong vach WC) la phong nuot WC: giu; mat 12,6 khong so ma co hai cua: bo, co dau soat. WC danh so (107 / WC NAM) va khu rua tay mang ma hoan thien P1 khong phai phong.
#   Hinh nguoc: khu rua tay 4 x 3 = 12 co cua canh tu KHO 4 x 4 va sang hai WC. Buong thang 2,6 x 5 = 13, mot ve 1,2 m (bac phu 23 %), canh WC: khong vung, khong dau soat.
$dsSm += , @("day phong, moi phong mot WC rieng: phong ghi so khong dau soat, phong khong chu co dau soat", 1700000, 'khoi', '13.3 | 15.1 | 15.1', '^(?!.*bo_mat_con_wc=)(?!.*@170[0-3]\d\d\d,\d+ ph.ng c.nh WC).*15\.1@170[4-7]\d\d\d,\d+ ph.ng c.nh WC')
$dsSm += , @("hinh nguoc: khu rua tay 12 m2 co cua sang hai WC: khong vung", 1750000, 'khoi', '16', 'bo_mat_con_wc=1 m2=12 @')
$dsSm += , @("buong thang mot ve canh WC: khong vung, khong dau soat", 1800000, 'khoi', '16', '^(?!.*c.nh WC:)')
$dsSm += , @("phong khong chu canh P.WC, F.WC, cua ve cung roi: giu, co dau soat", 1850000, 'khoi', '13.3 | 15.1 | 15.1', '^(?!.*bo_mat_con_wc=).*15\.1@185[0-3]\d\d\d,\d+ ph.ng c.nh WC.*15\.1@185[4-7]\d\d\d,\d+ ph.ng c.nh WC')
$dsSm += , @("nhu tren, cach cu", 1850000, 'cu', '13.3 | 15.1 | 15.1', '^(?!.*bo_mat_con_wc=).*15\.1@185[0-3]\d\d\d,\d+ ph.ng c.nh WC.*15\.1@185[4-7]\d\d\d,\d+ ph.ng c.nh WC')
$dsSm += , @("nhu tren, ghi WC: bo, nhung co dau soat", 1900000, 'khoi', '13.3', 'bo_mat_con_wc=2 .*15\.1@190[0-3]\d\d\d,\d+ b. v. c.nh WC.*15\.1@190[4-7]\d\d\d,\d+ b. v. c.nh WC')
$dsSm += , @("phong tro cua ra thang ngoai troi, WC rieng cua canh: phong, co dau soat", 1950000, 'khoi', '15.1 | 15.1', '^(?!.*bo_mat_con_wc=).*15\.1@195[0-3]\d\d\d,\d+ ph.ng c.nh WC.*15\.1@195[4-7]\d\d\d,\d+ ph.ng c.nh WC')
$dsSm += , @("chu P.WC trong phong khong vach WC: co so phong thi giu, khong so thi bo va co dau soat", 2000000, 'khoi', '16.8', 'giu_mat_nuot_wc=1 .*12\.6@200[4-7]\d\d\d,\d+ b. v. ch. WC.*16\.8@200[0-3]\d\d\d,\d+ c. ch. WC v. s. ph.ng')
$dsSm += , @("nhu tren, phong khong so chi co mot cua: bo, van co dau soat", 2150000, 'khoi', '16.8', '12\.6@215[4-7]\d\d\d,\d+ b. v. ch. WC')
$dsSm += , @("107 + M.WC, bon cau nhan theo hinh: phong nuot WC hay WC cong cong danh so khong biet, giu va co dau soat", 2200000, 'khoi', '12.6 | 16.8', '16\.8@220[0-3]\d\d\d,\d+ c. ch. WC v. s. ph.ng')
$dsSm += , @("san sau 5 x 3 mot cua block (vao danh sach cua hai lan): bo, khong dau soat", 2250000, 'khoi', '15', '^(?!.*b. v. ch. s.n).*bo_khu_ten=1')
# 27/12 moc 25: so phong ghi P.107 cung phai co dau; M.WC mot cua, chung mat voi ten phong ngu: bo nhung co dau; dau vung bi bo dung truoc. Mat 16 x 6 = 96 chi co chu F.WC: bo (chu WC toi 150 m2, nguoi dung 23/11) nhung co dau; co so phong thi giu, ke ca khi thay bon cau (nguoi soat 27/12).
$dsSm += , @("P.107 + M.WC giu, M.WC + MASTER BEDROOM bo: ca hai co dau soat, vung bi bo dung truoc", 2300000, 'khoi', '16.8', '12\.6@230[4-7]\d\d\d,\d+ b. v. ch. WC.*16\.8@230[0-3]\d\d\d,\d+ c. ch. WC v. s. ph.ng')
$dsSm += , @("mat 96 m2 co chu F.WC, bon cau, khong vach WC: bo, co dau soat", 2350000, 'khoi', '', '96@23[56]\d\d\d\d,\d+ b. v. ch. WC')
$dsSm += , @("cung hinh, so phong 107 + M.WC + bon cau: giu ca mat, co dau soat", 3050000, 'khoi', '96', '96@30[56]\d\d\d\d,\d+ c. ch. WC v. s. ph.ng')
$dsSm += , @("mat 96 m2 ghi F.WC, them WC 3 x 3 vach hai net layer thuong, bon cau: chi bo WC", 2400000, 'khoi', '87', '')
$dsSm += , @("nhu tren, cach cu phai thu tach", 2400000, 'cu', '87', 'tach_vach_hai_net=1 ')
$dsSm += , @("cho ho mot dau chi co chu SAN SAU: khong dau soat", 2450000, 'tu', '20', '^(?!.*0@)')
#   Tuong, bon cau tren layer 'KIEN TRUC' (chua chuoi TRUC): la tuong, la thiet bi WC; layer 'TRUC' that thi khong phai tuong.
$dsSm += , @("tuong tren layer KIEN TRUC, cach cu: hai phong", 2500000, 'cu', '20 | 20', '')
$dsSm += , @("hinh nguoc: cung hinh tren layer LUOI TRUC: khong phai tuong", 2550000, 'cu', '', '')
$dsSm += , @("bon cau tren layer KIEN TRUC: phong do la WC", 2600000, 'khoi', '20', 'bo_wc_hinh=1 ')
# 27/12 BON CAU BE THUON goc bo nho (truong hoc th1): than hinh thang, ket o dau rong. $veThuon: x, y (lung ket), goc quay, kieu.
#   Hinh nguoc: ghe hai vong thuon, tam tua 0,16 o dau HEP; loa mot vong thuon ap tu o dau rong.
$dsSm += , @("bon cau be thuon, LINE + ARC, ket lien be: WC", 2650000, 'khoi', '20', 'bo_wc_hinh=1 .*tb=bon_cau:1.*20@265\d\d\d\d,\d+ b. v. h.nh gi.ng thi.t b. WC')
$dsSm += , @("WC 12 m2 khong chu, ba bon cau: bo, khong dau soat", 3100000, 'khoi', '16', '^(?!.*gi.ng thi.t b. WC).*bo_wc_hinh=1 .*tb=bon_cau:3')
$dsSm += , @("nhu tren, quay 90 do", 2700000, 'khoi', '20', 'bo_wc_hinh=1 .*tb=bon_cau:1')
$dsSm += , @("bon cau be thuon, LWPOLYLINE, lat: WC", 2750000, 'khoi', '20', 'bo_wc_hinh=1 .*tb=bon_cau:1')
$dsSm += , @("nhu tren, quay 90 do", 2800000, 'khoi', '20', 'bo_wc_hinh=1 .*tb=bon_cau:1')
$dsSm += , @("hinh nguoc: ghe hai vong thuon tua o dau hep, loa mot vong: hai phong", 2850000, 'khoi', '20 | 20', '^(?!.*bo_wc_hinh=)')
$dsSm += , @("nhu tren, quay 90 do, LINE + ARC", 2900000, 'khoi', '20 | 20', '^(?!.*bo_wc_hinh=)')
#   Nguoi soat 27/12: ghe hai net tua o dau RONG (o to, hoi truong): vong trong lui deu bon phia, khong phai bon cau, ke ca khi co vong tron nho giua dem (den, tru ghe).
$dsSm += , @("hinh nguoc: ghe hai vong thuon, tua o dau rong, net lien va net roi co vong tron 50 giua dem, ghe ngan lung chong len dem, vong trong lui nhieu o dau rong: hai phong", 2950000, 'khoi', '20 | 20', '^(?!.*bo_wc_hinh=)')
#   Cung nguoi soat: ghe duc lien lung ve mot net (570 / 480 = 1,19 lan be rong) va man hinh cu kem ban phim (vat ke roi) cung co vong trong lui nhieu o dau rong: khong phai bon cau. Ket ve thanh hinh roi thi chua nhan.
$dsSm += , @("hinh nguoc: ghe duc lien lung, man hinh cu kem ban phim: hai phong", 3000000, 'khoi', '20 | 20', '^(?!.*bo_wc_hinh=)')
#   Mat vung chi vi hinh ma phong co ten, hay tren 5 m2 moi thiet bi, thi phai co dau soat.
$dsSm += , @("phong 12 m2 co ten, ba bon cau: bo, co dau soat", 3150000, 'khoi', '16', '12@315[4-8]\d\d\d,\d+ b. v. h.nh gi.ng thi.t b. WC')
$dsSm += , @("phong 12 m2 khong chu, mot bon cau: bo, co dau soat", 3200000, 'khoi', '16', '12@320[4-8]\d\d\d,\d+ b. v. h.nh gi.ng thi.t b. WC')
#   Phong 3 x 4 sat hop gen 1,0 x 0,8 co dau X, moi net tren layer KIEN TRUC: may bo nhu sanh thang may (chua phan biet duoc), khong co chu THANG thi phai co dau soat.
$dsSm += , @("phong 12 m2 sat hop gen co dau X: bo nhu sanh thang may, co dau soat", 3250000, 'khoi', '', 'bo_sanh_thang=1 .*12@325[0-3]\d\d\d,\d+ b. nh. s.nh thang m.y: ')
# 27/12 GIENG THANG MAY VE CABIN BANG NET, khong dau X, khong chu (chung cu ct1, sau tang moi tang mot vung thua trong gieng). Gieng 1,8 x 2,39 mieng 0,77 mo ra hanh lang rong 1,6, dai w + 6 m: chi hanh lang la vung.
#   Hinh = cac da giac @(layer, x, y, x, y...); $goc xoay (do), $lat lat qua truc y. Hinh nguoc: phong cung co, mieng 0,8..0,9, vat hai net ben trong: phai giu vung phong.
function GcHop($l, $x0, $y0, $x1, $y1) { , @($l, $x0, $y0, $x1, $y0, $x1, $y1, $x0, $y1) }
function GcPhong($w, $h, $mg) { $c = ($w - $mg) / 2; , @('TUONG', -200, -200, $c, -200, $c, 0, 0, 0, 0, $h, $w, $h, $w, 0, ($c + $mg), 0, ($c + $mg), -200, ($w + 200), -200, ($w + 200), ($h + 200), -200, ($h + 200))
  GcHop 'TUONG' -3000 -200 -200 0; GcHop 'TUONG' ($w + 200) -200 ($w + 3000) 0; GcHop 'TUONG' -3000 -2000 ($w + 3000) -1800; GcHop 'TUONG' -3200 -2000 -3000 0; GcHop 'TUONG' ($w + 3000) -2000 ($w + 3200) 0 }
function GcVong($x0, $y0, $x1, $y1, $d) { GcHop '0' $x0 $y0 $x1 $y1; GcHop '0' ($x0 + $d) ($y0 + $d) ($x1 - $d) ($y1 - $d) }
function GcDiem($x, [double]$goc, $lat, $q) { $c = [Math]::Cos($goc * [Math]::PI / 180); $s = [Math]::Sin($goc * [Math]::PI / 180); for ($i = 1; $i -lt $q.Count; $i += 2) { $a = [double]$q[$i]; $b = [double]$q[$i + 1]; if ($lat) { $a = -$a }; , @([Math]::Round($x + $a * $c - $b * $s, 2), [Math]::Round($a * $s + $b * $c, 2)) } } # ep kieu: tham so am khong kieu (-200) la chu
function GcNet($x, $goc, $lat, $ds) { ($ds | ForEach-Object { "{`"op`":`"net`",`"l`":`"$($_[0])`",`"kin`":true,`"p`":[$((GcDiem $x $goc $lat $_ | ForEach-Object { "[$($_[0]),$($_[1])]" }) -join ',')]}" }) -join ',' }
$gcCabin = @(GcHop '0' 170 256 1630 1637) + @(GcHop '0' 200 256 1600 1607) # canh cua hai vong trung nhau nhu ban ve that
$gcDoiTrong = @(GcHop '0' 475 1786 1325 1976) + @(GcHop '0' 700 1838 1100 1923)
$gcRay = @(GcHop '0' 15 669 65 869) + @(GcHop '0' 1735 669 1785 869)
$gcGieng = GcPhong 1800 2390 770
$dsSm += , @("gieng cabin hai vong, doi trong, ray: khong vung", 3300000, 'tu', '12.5', 'bo_gieng_cabin=1 m2=[34]\.\d @')
$dsSm += , @("nhu tren, xoay 90 do, lat, LINE roi, khong ray: moi hai dau nen giu vung, co dau soat", 3350000, 'khoi', '4.3 | 12.5', '^(?!.*bo_gieng_cabin=).*4\.3@335\d\d\d\d,-?\d+ c. n.t gi.ng cabin')
$dsSm += , @("gieng doi hai cabin chi co hai vong: giu vung, co dau soat", 3400000, 'khoi', '7.6 | 15.7', '^(?!.*bo_gieng_cabin=).*c. n.t gi.ng cabin')
$dsSm += , @("hinh nguoc: may 1,4 tren be trong phong 2,2 x 2,2 co cua canh: giu", 3450000, 'cu', '4.8 | 13.1', '^(?!.*bo_gieng_cabin=)')
$dsSm += , @("hinh nguoc: kho 2 x 2,4 ke chu U hai net: giu", 3500000, 'khoi', '4.8 | 12.8', '^(?!.*bo_gieng_cabin=)')
$dsSm += , @("hinh nguoc: phong ngu 2,4 x 3 giuong hai net sat tuong: giu", 3550000, 'khoi', '7.2 | 13.4', '^(?!.*bo_gieng_cabin=)')
$dsSm += , @("hinh nguoc: tran giat cap hai vong trong phong co ten: giu", 3600000, 'khoi', '5.5 | 13.3', '^(?!.*bo_gieng_cabin=)')
$dsSm += , @("hinh nguoc: mot vong khong kem dau nao: giu", 3650000, 'khoi', '4.3 | 12.5', '^(?!.*bo_gieng_cabin=)')
$dsSm += , @("hinh nguoc: tran giat cap hai vong, mieng gio khe, den am tran cach tuong 120 (khong phai ray): giu, co dau soat", 3850000, 'tu', '5.7 | 13.1', '^(?!.*bo_gieng_cabin=).*c. n.t gi.ng cabin')
$dsSm += , @("hinh nguoc: cabin du ba dau nhung nam tren layer dong bang: giu, khong dau soat", 3900000, 'tu', '4.3 | 12.5', '^(?!.*bo_gieng_cabin=)(?!.*gi.ng cabin)')
$veThuon = @(2650020, 2500, 0, 'lien'), @(2702000, 20, 90, 'lien'), @(2753980, 2500, 180, 'pl'), @(2802000, 4980, 270, 'pl'), @(2852000, 2500, 0, 'ghe'), @(2856000, 2500, 180, 'loa'), @(2902000, 2500, 90, 'ghe_no'), @(2906000, 2500, 270, 'loa_no'), @(2952000, 2500, 0, 'xe'), @(2956000, 2500, 90, 'xe_no'), @(3062000, 2500, 0, 'lien'), @(2362000, 2500, 0, 'lien'), @(3105000, 20, 90, 'lien'), @(3106200, 20, 90, 'lien'), @(3107400, 20, 90, 'lien'), @(3155000, 20, 90, 'lien'), @(3156200, 20, 90, 'lien'), @(3157400, 20, 90, 'lien'), @(3206200, 20, 90, 'lien')
$phongTro = @(-200, -2200, 7600, -2000), @(-200, -2000, 0, -1600), @(-200, -700, 0, 6000), @(7400, -2000, 7600, 6000), @(3600, 0, 3800, 6000), @(-200, 6000, 7600, 6200) + @(-200, 4200 | ForEach-Object { , @(0, $_, 1300, ($_ + 200)); , @(2200, $_, 5100, ($_ + 200)); , @(6000, $_, 7400, ($_ + 200)) })
$dsSm += , @("WC 16,8 m2 danh so 107: khong vung", 2050000, 'khoi', '12.6', '^(?!.*giu_mat_nuot_wc)')
$dsSm += , @("khu rua tay mang ma hoan thien P1: khong vung", 2100000, 'khoi', '16', 'bo_mat_con_wc=1 m2=12 @')
$phongNuot = @(-200, -200, 1300, 0), @(2300, -200, 5500, 0), @(6500, -200, 7400, 0), @(-200, 4200, 7400, 4400), @(-200, 0, 0, 4200), @(4000, 0, 4200, 4200), @(7200, 0, 7400, 4200)
$ruaTay = @(-200, -200, 8400, 0), @(-200, 0, 0, 4200), @(0, 4000, 4000, 4200), @(4000, 0, 4200, 1000), @(4000, 1900, 4200, 5200), @(8200, 0, 8400, 5200), @(4000, 5200, 8400, 5400), @(4200, 3000, 4700, 3200), @(5600, 3000, 6800, 3200), @(7700, 3000, 8200, 3200), @(6100, 3200, 6300, 5200)
$thangWc = @(-200, -200, 9200, 0), @(-200, 0, 0, 4200), @(0, 4000, 4000, 4200), @(4000, 0, 4200, 1000), @(4000, 1900, 4200, 5200), @(6800, 0, 7000, 5200), @(4200, 5000, 6800, 5200), @(7000, 2000, 9000, 2200), @(9000, 0, 9200, 2200)
$opSm = $dsSm | ForEach-Object { $h = "[$($_[1] - 1500),-3500,$($_[1] + 28500),6500]"; "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true,`"cach`":`"$($_[2])`"},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_VUNG*`"}" }
$cungSm = foreach ($p in @(2200, 200), @(202200, 200), @(400000, 2000), @(510000, 150), @(510500, 1200), @(610000, 150), @(610500, 1200),
  @(700500, 0), @(701300, 1400), @(753400, 500), @(754800, 1300), @(800500, 0), @(850500, 0), @(852700, 1400), @(955200, 1000), @(1005200, 1000), @(902000, 0), @(912000, 0), @(1006000, 3200),
  @(1150500, 0), @(1153100, 0), @(1250500, 0), @(1253100, 0), @(1203400, 500), @(1203400, 3100), @(1300150, 0), @(1300150, 2600), @(1353400, 150), @(1356000, 150),
  @(1402150, 0), @(1402150, 2600), @(1402000, 750), @(1453400, 150), @(1456200, 150), @(1454150, 0), @(1500150, 0), @(1501400, 1000), @(1604200, 1000), @(1605000, 3200), @(1654400, 2200)) { '_.ARC', 'C', "$($p[0]),$($p[1])", "$($p[0] + 900),$($p[1])", 'A', '90' } # cung canh cua 0,9 m
# cua cac ca duoi day la block co cung + canh: so WC ben kia cua chi dem qua block cua (NenKhoi.DuongCua), cung ve roi khong tinh
$cungSm += foreach ($x in 1850000, 1900000) { foreach ($p in @(1300, 0), @(5100, 0), @(1300, 4400), @(5100, 4400), @(-200, -1600)) { '_.ARC', 'C', "$($x + $p[0]),$($p[1])", "$($x + $p[0] + 900),$($p[1])", 'A', '90' } }
$cungSm += foreach ($p in '2001350,0', '2005550,0', '2006000,2600', '2051350,0', '2055550,0', '2151350,0', '2155550,0', '2201350,0', '2205550,0', '2301350,0', '2305550,0', '2351350,0', '2401350,0', '3051350,0') { '_.ARC', 'C', $p, "@900,0", 'A', '90' }
$cungSm += '_.ARC', 'C', '3455650,-200', '@900,0', 'A', '90'
$cungSm += '(entmake (quote ((0 . "LAYER") (100 . "AcDbSymbolTableRecord") (100 . "AcDbLayerTableRecord") (2 . "TRAN_AN") (70 . 1) (62 . 7) (6 . "Continuous"))))'
$cungSm += foreach ($q in $gcCabin + $gcDoiTrong + $gcRay) { "(entmake (list (quote (0 . `"LWPOLYLINE`")) (quote (100 . `"AcDbEntity`")) (quote (8 . `"TRAN_AN`")) (quote (100 . `"AcDbPolyline`")) (quote (90 . 4)) (quote (70 . 1)) " + ((GcDiem 3905000 0 $false $q | ForEach-Object { "(list 10 $($_[0]) $($_[1]))" }) -join ' ') + "))" }
$cungSm += foreach ($q in $gcCabin + $gcDoiTrong) { $p = @(GcDiem 3355000 -90 $true $q); foreach ($i in 0..3) { $a = $p[$i]; $b = $p[($i + 1) % 4]; "(entmake (list (cons 0 `"LINE`") (cons 8 `"0`") (list 10 $($a[0]) $($a[1]) 0.0) (list 11 $($b[0]) $($b[1]) 0.0)))" } }
$cungSm += '_.ELLIPSE', 'C', '2200600,3500', '2200600,3780', '190', '_.ELLIPSE', 'C', '2200600,3480', '2200600,3700', '130' # bon cau net roi (dang ca E55)
$cungSm += foreach ($e in @(2600600, 4000, 280, 0.679, 'KIEN TRUC'), @(2600600, 3980, 220, 0.591, 'KIEN TRUC'), @(2413600, 5350, 280, 0.679, '0'), @(2413600, 5330, 220, 0.591, '0')) { "(entmake (quote ((0 . `"ELLIPSE`") (100 . `"AcDbEntity`") (8 . `"$($e[4])`") (100 . `"AcDbEllipse`") (10 $($e[0]).0 $($e[1]).0 0.0) (11 0.0 $($e[2]).0 0.0) (40 . $($e[3])) (41 . 0.0) (42 . 6.283185307))))" } # nhu bon cau tren
$cungSm += '(defun VeSm (x y g no ds) (setq g (* pi (/ g 180.0)))', '(entmake (append (list (cons 0 "LWPOLYLINE") (cons 100 "AcDbEntity") (cons 8 "0") (cons 100 "AcDbPolyline") (cons 90 (length ds)) (cons 70 1))',
  '(apply (quote append) (mapcar (quote (lambda (q) (list (list 10 (+ x (- (* (car q) (cos g)) (* (cadr q) (sin g)))) (+ y (* (car q) (sin g)) (* (cadr q) (cos g)))) (cons 42 (caddr q))))) ds))))', '(if no (command "_.EXPLODE" (entlast))))',
  '(setq be0 (quote ((620.0 -150.0 0.37) (654.0 -115.0 0.0) (654.0 115.0 0.37) (620.0 150.0 0.0) (162.0 222.0 0.0))))', '(setq long0 (quote ((299.0 -173.0 0.0) (600.0 -125.0 0.37) (625.0 -100.0 0.0) (625.0 100.0 0.37) (600.0 125.0 0.0) (299.0 173.0 0.37) (275.0 150.0 0.0) (275.0 -150.0 0.37))))',
  '(setq deu0 (quote ((222.0 -177.0 0.0) (600.0 -118.0 0.37) (619.0 -98.0 0.0) (619.0 98.0 0.37) (600.0 118.0 0.0) (222.0 177.0 0.37) (197.0 152.0 0.0) (197.0 -152.0 0.37))))',
  '_.CIRCLE', '2956000,2908', '25',
  '(defun HopSm (a b) (list (list a -222.0 0.0) (list b -222.0 0.0) (list b 222.0 0.0) (list a 222.0 0.0)))'
$cungSm += foreach ($v in $veThuon) { $d = "(VeSm $($v[0]).0 $($v[1]).0 $($v[2]).0 $(if ($v[3] -match 'lien|_no') { 'T' } else { 'nil' })"
  if ($v[3] -match 'lien|pl') { "$d (append (quote ((0.0 222.0 0.0) (0.0 -222.0 0.0) (162.0 -222.0 0.0))) be0))" } else { "$d (cons (list 162.0 -222.0 0.0) be0))"; "$d (HopSm $(if ($v[3] -match 'ghe') { '660.0 820.0' } else { '0.0 160.0' })))" }
  if ($v[3] -notmatch 'loa') { "$d $(if ($v[3] -match 'xe') { 'deu0' } else { 'long0' }))" } }
$cungSm += '(entmake (quote ((0 . "BLOCK") (2 . "CUASM") (70 . 0) (10 0.0 0.0 0.0))))', '(entmake (quote ((0 . "ARC") (8 . "0") (10 0.0 0.0 0.0) (40 . 900.0) (50 . 0.0) (51 . 1.5707963268))))',
  '(entmake (quote ((0 . "LWPOLYLINE") (100 . "AcDbEntity") (8 . "0") (100 . "AcDbPolyline") (90 . 4) (70 . 1) (10 0.0 0.0) (10 35.0 0.0) (10 35.0 900.0) (10 0.0 900.0))))', '(entmake (quote ((0 . "ENDBLK"))))'
$cungSm += '(entmake (quote ((0 . "BLOCK") (2 . "THANGTHO") (70 . 0) (10 0.0 0.0 0.0))))' # ve 1,2 x 3, net chi dan tho sang ben 1,1 m: hop block 2,3 x 3
$cungSm += foreach ($i in 0..10) { "(entmake (quote ((0 . `"LINE`") (8 . `"0`") (10 $(300 * $i).0 0.0 0.0) (11 $(300 * $i).0 1200.0 0.0))))" }
$cungSm += '(entmake (quote ((0 . "LINE") (8 . "0") (10 0.0 600.0 0.0) (11 3000.0 600.0 0.0))))', '(entmake (quote ((0 . "LINE") (8 . "0") (10 1500.0 1200.0 0.0) (11 1500.0 2300.0 0.0))))', '(entmake (quote ((0 . "ENDBLK"))))', '(entmake (quote ((0 . "INSERT") (2 . "THANGTHO") (8 . "0") (10 4405000.0 0.0 0.0))))'
$cungSm += '(entmake (quote ((0 . "BLOCK") (2 . "CUALON") (70 . 0) (10 0.0 0.0 0.0))))', '(entmake (quote ((0 . "ARC") (8 . "0") (10 0.0 0.0 0.0) (40 . 900.0) (50 . 0.0) (51 . 1.5707963268))))',
  '(entmake (quote ((0 . "LWPOLYLINE") (100 . "AcDbEntity") (8 . "0") (100 . "AcDbPolyline") (90 . 4) (70 . 1) (10 0.0 0.0) (10 35.0 0.0) (10 35.0 900.0) (10 0.0 900.0))))', '(entmake (quote ((0 . "LINE") (8 . "0") (10 -1900.0 0.0 0.0) (11 -1900.0 100.0 0.0))))', '(entmake (quote ((0 . "ENDBLK"))))',
  '(entmake (quote ((0 . "INSERT") (2 . "CUALON") (8 . "CUADI") (10 3706150.0 2500.0 0.0) (50 . 1.5707963268))))', '(entmake (quote ((0 . "INSERT") (2 . "CUALON") (8 . "CUADI") (10 3770650.0 2500.0 0.0) (50 . 1.5707963268))))'
$cungSm += foreach ($p in @(1701300, 0, 0), @(1705100, 0, 0), @(1701300, 4400, 0), @(1705100, 4400, 0), @(1699800, -1600, 1), @(1754000, 1000, 1), @(1754700, 3200, 0), @(1756800, 3200, 0), @(1804000, 1000, 1), @(1951300, 0, 0), @(1955100, 0, 0), @(1951300, 4400, 0), @(1955100, 4400, 0), @(2104000, 1000, 1), @(2104700, 3200, 0), @(2106800, 3200, 0), @(2251300, 0, 0), @(2256500, 0, 0), @(3805200, 0, 0)) { "(entmake (quote ((0 . `"INSERT`") (2 . `"CUASM`") (8 . `"CUADI`") (10 $($p[0]).0 $($p[1]).0 0.0) (50 . $(@('0.0', '1.5707963268')[$p[2]])))))" }
$wcBa = @(-200, -200, 8400, 0), @(-200, 0, 0, 4200), @(0, 4000, 4000, 4200), @(4000, 0, 4200, 4200), @(8200, 0, 8400, 3200), @(4200, 3000, 8200, 3200) # kho 4 x 4 + phong 4 x 3
$hinhSm = @((GiengSm 0 $true), (PhongSm 0), (& $cotSm 0), (GiengSm 100000 $false), (PhongSm 100000), (Hcn 'TUONG' 102100 -2100 102200 1300),
  (GiengSm 200000 $true), (Hcn 'TUONG' 202100 -100 202200 200), (Hcn 'TUONG' 202100 1100 202200 1300), (Hcn 'TUONG' 202200 -100 227300 0), (Hcn 'TUONG' 202200 1300 227300 1400), (Hcn 'TUONG' 227200 0 227300 1300),
  (Hcn 'TUONG' 300000 -100 304000 0), (Hcn 'TUONG' 304000 -100 306000 1.5), (Hcn 'TUONG' 306000 -100 310000 0), (Hcn 'TUONG' 300000 2000 310000 2100), (Hcn 'TUONG' 299900 -100 300000 2100), (Hcn 'TUONG' 310000 -100 310100 2100),
  (PhongTc 400000 8000 5000), '{"op":"net","l":"KHUNGIN","p":[[395000,-3125],[415000,9375]]}', (PhongTc 450000 8000 5000), (NetOx 450000 0 458000 5000),
  $l6Sm, $l6Sm.Replace('[5', '[6'), '{"op":"chu","l":"CHU","p":[610450,520],"t":"SANH THANG","cao":200}',
  (HlNho 700000 $false 'hai'), (HlNho 750000 $true 'hai'), (HlNho 800000 $false 'mot'), (HlNho 850000 $false 'goc'), $hkt, (HlWc27 3700000 $false), (HlWc27 3750000 $true), (HlWc27 3800000 $false $true), (HlWc27 4000000 $false $true $true), (HlWc7 4050000),
    (PhongTc 4500000 9400 3600), (BacNgang 4505000 4506100 12 150), (HaiNet 4505000 150 4505000 3450 1100),
    (PhongTc 4550000 8000 6000), '{"op":"chu","l":"CHU","p":[4552500,3000],"t":"PH\u00d2NG T\u1eaeM H\u01a0I, MASSAGE","cao":200}',
    (GamSm 4700000 'P. K\u1ef8 THU\u1eacT \u0110I\u1ec6N'), (GamSm 4800000 ''), (LamSm 4750000),
    (PhongTc 4215500 12000 2400), (BacDoc 4220500 10 0 2400),
    (PhongTc 4265000 9200 2400), (BacDoc 4270000 10 0 2400), (PhongTc 4400000 12000 2400),
    (PhongTc 4350000 9000 1800), ((0..11 | ForEach-Object { KhuatSm (4352000 + 300 * $_) 0 (4352000 + 300 * $_) 1800 }) -join ','),
    (PhongTc 4365000 4000 5000), ((0..7 | ForEach-Object { foreach ($d in 0, 50) { KhuatSm 4367800 (1000 + 300 * $_ + $d) 4369000 (1000 + 300 * $_ + $d) } }) -join ','), (KhuatSm 4368400 1000 4368400 3150), (PhongTc 4150000 5000 4000), (ThangNk 4158000), (KeTc 4163000), (PhongTc 4100000 5000 4000), '{"op":"chu","l":"CHU","p":[4102000,2000],"t":"P. T\u1eaeM","cao":200}', (PhongTc 4106000 4500 3000), '{"op":"chu","l":"CHU","p":[4108000,1500],"t":"KHO T\u1ea0M","cao":200}', (PhongTc 4112000 4000 3000), '{"op":"chu","l":"CHU","p":[4113500,1500],"t":"T\u1eaeM NAM","cao":200}', (NguWc 950000 $false), (NguWc 1000000 $true),
  (PhongTc 1060200 5000 4000), (Hcn 'TUONG' 1050000 -200 1060200 0), (Hcn 'TUONG' 1050000 4000 1060200 4200), (Hcn 'TUONG' 1060000 0 1060200 4000), '{"op":"chu","l":"CHU","p":[1055000,2000],"t":"PH\u00d2NG B\u01a0M","cao":200}',
  (PhongTc 1100000 5000 4000), '{"op":"chu","l":"CHU","p":[1108000,2000],"t":"KHO","cao":200}',
  (H27 1150000 $false $san27), (H27 1200000 $true $san27), (H27 1250000 $false $san27 @(, @(2500, 500, 'S\u00c2N PH\u01a0I'))),
  (H27 1300000 $false ((HaiDau27 -200 2400 2400) + @(-200, 0, 0, 2400), @(1200, 0, 1400, 2400))), (H27 1350000 $true ((HaiDau27 -200 2400 2400) + @(-200, 0, 0, 2400), @(1200, 0, 1400, 2400)) @(, @(600, 1500, 'HOP KT'))),
  (H27 1402000 $false ((HaiDau27 -2400 1400 2400) + @(-2400, 0, -2200, 2400), @(-200, 0, 0, 750), @(-200, 1650, 0, 2400), @(1200, 0, 1400, 2400)) @(, @(-1200, 1200, 'WC'))),
  (H27 1450000 $true ((HaiDau27 -2400 1400 2600) + @(-2400, 0, -2200, 2600), @(-200, 0, 0, 750), @(-200, 1650, 0, 2600), @(1200, 0, 1400, 2600), @(1400, -200, 4600, 0), @(1400, 2600, 4600, 2800), @(4400, 0, 4600, 2600)) @(@(-1200, 1300, 'WC'), @(2900, 1300, 'KHO'))),
  (H27 1500000 $false (@(-200, -3400, 2400, -3200), @(-200, -3200, 0, -200), @(2200, -3200, 2400, -200), @(-200, -200, 150, 0), @(1050, -200, 2400, 0), @(-200, 0, 0, 3800), @(1200, 0, 1400, 1000), @(1200, 1900, 1400, 3800), @(0, 3600, 1200, 3800), @(1400, 650, 2500, 850), @(1400, 2250, 2500, 2450), @(2300, 850, 2500, 2250))),
  (NguWc 1550000 $false), (H27 1602000 $false $sanhWc @(@(3000, 4300, 'WC'), @(3700, -1200, 'WC'))), (H27 1650000 $true $sanhWc @(@(3000, 4300, 'WC'), @(3700, -1200, 'WC'))), $luaWc,
  (H27 1700000 $false $phongTro @(@(1500, 2000, '201'), @(1500, 5000, 'P.WC'), @(5300, 5000, 'WC'))), (H27 1750000 $false $ruaTay @(@(1500, 2000, 'KHO'), @(4500, 4300, 'WC NAM'), @(6600, 4300, "WC N\u1eee"))),
  (H27 1850000 $false $phongTro @(@(1500, 5000, 'P.WC'), @(5300, 5000, 'F.WC'))), (H27 1900000 $false $phongTro @(@(1500, 5000, 'WC'), @(5300, 5000, 'WC'))),
  (H27 1950000 $false @($phongTro | Where-Object { $_[3] -ge 0 } | ForEach-Object { , @($_[0], [Math]::Max($_[1], -200), $_[2], $_[3]) }) @(@(1500, 5000, 'WC'), @(5300, 5000, 'WC'))), (H27 2000000 $false $phongNuot @(@(1000, 2000, '201'), @(3000, 3600, 'P.WC'), @(5700, 3600, 'P.WC'))),
  (H27 2050000 $false $phongNuot @(@(1000, 2000, '107'), @(3000, 3600, 'WC NAM'), @(5700, 2000, 'KHO'))), (H27 2100000 $false $ruaTay @(@(1500, 2000, 'KHO'), @(6000, 1500, 'P1'), @(4500, 4300, 'WC NAM'), @(6600, 4300, "WC N\u1eee"))),
  (H27 2150000 $false $phongNuot @(@(1000, 2000, 'P201'), @(3000, 3600, 'P.WC'), @(5700, 3600, 'P.WC'))), (H27 2200000 $false $phongNuot @(@(1000, 2000, '107'), @(3000, 3600, 'M.WC'), @(5700, 2000, 'KHO'))), (Hcn '0' 2200350 3800 2200850 4000),
  (H27 2250000 $false @(@(-200, -200, 1300, 0), @(2200, -200, 6500, 0), @(7400, -200, 10400, 0), @(-200, 0, 0, 3000), @(5000, 0, 5200, 3000), @(10200, 0, 10400, 3000), @(-200, 3000, 10400, 3200)) @(@(2500, 1500, 'S\u00C2N SAU'), @(7700, 1500, 'KHO'))),
  (H27 2300000 $false $phongNuot @(@(1000, 2000, 'P.107'), @(3000, 3600, 'M.WC'), @(5700, 3600, 'M.WC'), @(4600, 2000, 'MASTER BEDROOM'))),
  (H27 2350000 $false @(@(-200, -200, 1300, 0), @(2300, -200, 16200, 0), @(-200, 0, 0, 6200), @(16000, 0, 16200, 6200), @(0, 6000, 16000, 6200)) @(, @(14000, 4500, 'F.WC'))),
  (H27 2400000 $false @(@(-200, -200, 1300, 0), @(2300, -200, 16200, 0), @(-200, 0, 0, 6200), @(16000, 0, 16200, 6200), @(0, 6000, 16000, 6200)) @(, @(14000, 4500, 'F.WC'))), (NetOx 2413000 6000 2413000 3000), (NetOx 2413050 6000 2413050 3050), (NetOx 2413000 3000 2414200 3000), (NetOx 2413050 3050 2414200 3050), (NetOx 2414200 3000 2414200 3050), (NetOx 2415100 3000 2416000 3000), (NetOx 2415100 3050 2416000 3050), (NetOx 2415100 3000 2415100 3050), (Hcn '0' 2413350 5650 2413850 5850),
  (PhongTc 2460200 5000 4000), (Hcn 'TUONG' 2450000 -200 2460200 0), (Hcn 'TUONG' 2450000 4000 2460200 4200), (Hcn 'TUONG' 2460000 0 2460200 4000), '{"op":"chu","l":"CHU","p":[2455000,2000],"t":"S\u00C2N SAU","cao":200}',
  (HaiPhong27 'KIEN TRUC' 2500000), (HaiPhong27 'LUOI TRUC' 2550000), (HaiPhong27 'TUONG' 2600000), (Hcn 'KIEN TRUC' 2600350 4300 2600850 4500),
  (H27 3050000 $false @(@(-200, -200, 1300, 0), @(2300, -200, 16200, 0), @(-200, 0, 0, 6200), @(16000, 0, 16200, 6200), @(0, 6000, 16000, 6200)) @(@(2500, 2500, '107'), @(14000, 4500, 'M.WC'))),
  (H27 3100000 $false $wcBa @(, @(1500, 2000, 'KHO'))), (H27 3150000 $false $wcBa @(@(1500, 2000, 'KHO'), @(5000, 2200, 'PHONG BAO VE'))), (H27 3200000 $false $wcBa @(, @(1500, 2000, 'KHO'))),
  ((@(3249800, -200, 3254400, 0), @(3249800, 0, 3250000, 4000), @(3249800, 4000, 3253200, 4200), @(3253000, 0, 3253200, 4000), @(3253200, 800, 3254400, 1000), @(3254200, 0, 3254400, 800) | ForEach-Object { Hcn 'KIEN TRUC' $_[0] $_[1] $_[2] $_[3] }) -join ','),
  '{"op":"net","l":"KIEN TRUC","p":[[3253200,0],[3254200,800]]},{"op":"net","l":"KIEN TRUC","p":[[3253200,800],[3254200,0]]},{"op":"chu","l":"CHU","p":[3250900,2000],"t":"NGU 1","cao":200}',
  ((2650000, 2700000, 2750000, 2800000, 2850000, 2900000, 2950000, 3000000 | ForEach-Object { HaiPhong27 'TUONG' $_ }) -join ','),
  ((@(2951000, 760, 2951460, 790, 2951460, 1210, 2951000, 1240), @(2951065, 794.3, 2951435, 818.4, 2951435, 1181.6, 2951065, 1205.7), @(2950910, 760, 2951040, 760, 2951040, 1240, 2950910, 1240), # ghe ngan, lung chong len dem 40
    @(3001870, 2260, 3002000, 2260, 3002440, 2290, 3002440, 2710, 3002000, 2740, 3001870, 2740), @(3002060, 2294.2, 3002415, 2318.4, 3002415, 2681.6, 3002060, 2705.8), # ghe duc lien lung: lung 130 + dem 440, vong trong lui 60 / 25
    @(3005995, 2300, 3006405, 2300, 3006350, 2720, 3006050, 2720), @(3006033, 2360, 3006367, 2360, 3006323, 2695, 3006077, 2695), @(3005980, 2125, 3006420, 2125, 3006420, 2280, 3005980, 2280) | ForEach-Object { # man hinh 410 / 300 x 420, ban phim 155 cach 20
    $q = $_; "{`"op`":`"net`",`"l`":`"NOI THAT`",`"kin`":true,`"p`":[$((0..($q.Count / 2 - 1) | ForEach-Object { "[$($q[2 * $_]),$($q[2 * $_ + 1])]" }) -join ',')]}" }) -join ','),
  (GcNet 3305000 0 $false ($gcGieng + $gcCabin + $gcDoiTrong + $gcRay)), (GcNet 3355000 -90 $true $gcGieng), (GcNet 3405000 0 $false ((GcPhong 3800 2000 770) + (GcVong 170 300 1630 1700 30) + (GcVong 2170 300 3630 1700 30))),
  (GcNet 3455000 0 $false ((GcPhong 2200 2200 900) + (GcVong 400 400 1800 1800 50))), (GcNet 3505000 0 $false ((GcPhong 2000 2400 800) + , @('0', 0, 2400, 0, 300, 400, 300, 400, 2000, 1600, 2000, 1600, 300, 2000, 300, 2000, 2400) + , @('0', 20, 2380, 20, 320, 380, 320, 380, 2020, 1620, 2020, 1620, 320, 1980, 320, 1980, 2380))),
  (GcNet 3555000 0 $false ((GcPhong 2400 3000 800) + (GcVong 20 980 1220 2980 40))), (GcNet 3605000 0 $false ((GcPhong 2300 2400 900) + (GcVong 350 350 1950 2050 50))), '{"op":"chu","l":"CHU","p":[3606150,1200],"t":"KHO","cao":150,"can":"giua"}',
  (GcNet 3655000 0 $false ($gcGieng + @(GcHop '0' 170 256 1630 1637))), (GcNet 3905000 0 $false $gcGieng),
  (GcNet 3855000 0 $false ((GcPhong 2200 2600 800) + (GcVong 350 350 1850 2250 100) + (GcHop '0' 500 2330 1700 2480) + (GcHop '0' 120 1245 230 1355) + (GcHop '0' 1970 1245 2080 1355))),
  (H27 1800000 $false $thangWc @(@(1500, 2000, 'KHO'), @(7800, 1000, 'WC'))), ((0..9 | ForEach-Object { NetOx 1805600 (1000 + 280 * $_) 1806800 (1000 + 280 * $_) }) -join ',')) -join ','
$khongOrd = @(Get-ChildItem "$GOC\07_CAD\07_KIEN_TRUC\cad\*.cs", "$GOC\07_CAD\09_PCCC\01_RAI_THIET_BI\cad\*.cs" | Select-String -Pattern '\.StartsWith\("(?!\[TKPCCC\]|GO_SAN|truc")[^"]*"\)') # ba chu do la chu cua may
Kiem ($khongOrd.Count -eq 0) "StartsWith so chu ban ve phai co StringComparison.Ordinal (Windows tieng Viet coi CH, NH, TH la mot chu cai): $($khongOrd.Count) cho thieu $(@($khongOrd | Select-Object -First 3 | ForEach-Object { $_.Filename + ':' + $_.LineNumber }) -join ' ')"
"{`"ops`":[$hinhSm,$(@($opSm) -join ',')]}" | Set-Content -Encoding ascii "$T\sm.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\sm.dwg`"", 'OSMODE', '0', '-LAYER', 'M', 'KHUNGIN', 'P', 'N', 'KHUNGIN', 'M', 'NETKHUAT', 'L', 'HIDDEN', '', 'S', '0', '') + $cungSm + @('PCCC_SPEC', "$T\sm.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbsm.scr"
$psm = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbsm.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbsm.out.txt"
if (-not $psm.WaitForExit(60000)) { Stop-Process -Id $psm.Id -Force; $psm.WaitForExit() }
$ksm = DocKq 'sm'
for ($i = 0; $i -lt $dsSm.Count; $i++) { $c = $dsSm[$i]; $r = if ($ksm) { @($ksm.rai)[$i] }; $m = @(if ($ksm) { @($ksm.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object }) -join ' | '
  Kiem ($r -and $m -eq $c[3] -and "$($r.dong)" -match $c[4]) "Sanh thang / net khong in, cach $($c[2]), $($c[0]): $($c[3]) (co: $m)" }
# 24/12 GIU PHONG THAT (soat A, K, L): moi luat bo vung / bo cau moi trong ngay deu co mot phong that no tung lam mat; dap an tinh tay. Phan $dsGk: ten, x0, cach, vung, mau dong bao, hinh.
function GkCua($x0, $x1, [int]$y) { (0, 80, 120, 200 | ForEach-Object { NetOx $x0 ($y + $_) $x1 ($y + $_) }) -join ',' } # khung cua truot bon net trong be day tuong 200
function GkHcn($l, $x) { (@(-200, -200, 8400, 0), @(-200, 5000, 8400, 5200), @(-200, 0, 0, 5000), @(8200, 0, 8400, 5000), @(4000, 0, 4200, 5000) | ForEach-Object { Hcn $l ($x + $_[0]) $_[1] ($x + $_[2]) $_[3] }) -join ',' } # hai phong 4 x 5
function GkChu($x, $y, $t) { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$x,$y],`"t`":`"$t`",`"cao`":200,`"can`":`"giua`"}" }
function GkBac($x, $n, $y0, $y1, $ngang) { (0..($n - 1) | ForEach-Object { $k = 280 * $_; if ($ngang) { NetOx $x ($y0 + $k) ($x + 4000) ($y0 + $k) } else { NetOx ($x + $k) $y0 ($x + $k) $y1 } }) -join ',' }
$dsGk = @(
  @('cot cach mat tuong 3 mm giua canh dai (MatTrongKhoi)', 0, 'khoi', '40', '', "$(Hcn 'TUONG' -200 -200 8200 0),$(Hcn 'TUONG' -200 5000 8200 5200),$(Hcn 'TUONG' -200 0 0 5000),$(Hcn 'TUONG' 8000 0 8200 5000),$(Hcn 'COT' 3850 3 4150 303),$(Hcn 'COT' 3850 4697 4150 4997)"),
  @('go cuoi tuong mat tien de trong, hang rao truoc 2,5 m: phong khong an ra san (goTrong)', 100000, 'khoi', '47.2', '', "{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":[[99800,0],[100400,0],[100400,200],[100000,200],[100000,12000],[99800,12000]]},$(Hcn 'TUONG' 104000 -2500 104200 12000),$(Hcn 'TUONG' 99800 12000 104200 12200),$(Hcn 'TUONG' 96000 -2700 104200 -2500)"),
  @('go cuoi tuong la cho duy nhat ngan hai phong co ten', 200000, 'khoi', '10.6 | 10.9 | 12.7', '', "{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":[[199800,0],[200000,0],[200000,4800],[200400,4800],[200400,5000],[199800,5000]]},$(Hcn 'TUONG' 199800 5900 200000 9800),$(Hcn 'TUONG' 202200 0 202400 9800),$(Hcn 'TUONG' 199800 -200 202400 0),$(Hcn 'TUONG' 199800 9800 202400 10000),$(Hcn 'TUONG' 198300 -200 198500 10000),$(Hcn 'TUONG' 198500 -200 199800 0),$(Hcn 'TUONG' 198500 9800 199800 10000),$(GkChu 201100 2400 'PH\u00d2NG NG\u1ee6 1'),$(GkChu 201100 7400 'PH\u00d2NG NG\u1ee6 2')"),
  @('block chen tren layer tat in, tuong ben trong layer in duoc', 300000, 'cu', '20 | 20', '', ''),
  @('moi tuong tren layer tat in: khong vung, noi ro layer', 400000, 'cu', '', 'lop_tat_in=KTNET \(5 ', (GkHcn 'KTNET' 400000)),
  @('nha pho 4 x 5 + 4 x 6 cua truot (LaMaiChe)', 500000, 'khoi', '20 | 24', '', "$(Hcn 'TUONG' 499800 -200 500000 11400),$(Hcn 'TUONG' 504000 -200 504200 11400),$(Hcn 'TUONG' 500000 11200 504000 11400),$(Hcn 'TUONG' 500000 -200 500300 0),$(Hcn 'TUONG' 503700 -200 504000 0),$(GkCua 500300 503700 -200),$(Hcn 'TUONG' 500000 5000 501000 5200),$(Hcn 'TUONG' 503000 5000 504000 5200),$(GkCua 501000 503000 5000)"),
  @('phong khach lech tang 5 bac, cua ra duong (LaHienTamCap)', 600000, 'cu', '20 | 24', '', "{`"op`":`"tuong`",`"p`":[[599900,-100],[604100,-100],[604100,12500],[599900,12500]],`"d`":200,`"kin`":true},{`"op`":`"cua`",`"p`":[602000,-100],`"w`":1600,`"ve`":[602000,1500],`"mo`":`"trai`"},$(GkBac 600000 6 6000 0 $true)"),
  @('hien truoc bac co chu SANH DON (LaHienTamCap)', 700000, 'cu', '16.6 | 40', '', "{`"op`":`"tuong`",`"p`":[[699900,-100],[713100,-100],[713100,5100],[699900,5100]],`"d`":200,`"kin`":true},{`"op`":`"cua`",`"p`":[713100,2500],`"w`":1500,`"ve`":[714000,2500],`"mo`":`"trai`"},$(GkBac 708000 7 0 5000 $false),$(GkChu 711300 2500 'S\u1ea2NH \u0110\u00d3N')"),
  @('kho 20 x 16 co bon o xep hang hatch phu 56 %: giu vung, ghi can_soat (MatKhongRai)', 800000, 'khoi', '320', 'can_soat=1: 320@', "{`"op`":`"tuong`",`"p`":[[799900,-100],[820100,-100],[820100,16100],[799900,16100]],`"d`":200,`"kin`":true}"),
  @('sanh 18 x 12 nuot WC 3 x 2,5 co chu, vach 50 mm hai net tren layer co chu DIM: khoet WC, sanh con mot vung (chiTachWc)', 900000, 'cu', '208.2', 'bo_khu_khong_bao=1 m2=7.5 ', "{`"op`":`"tuong`",`"p`":[[899900,-100],[918100,-100],[918100,12100],[899900,12100]],`"d`":200,`"kin`":true},$((NetOx 903000 0 903000 2500), (NetOx 903050 0 903050 2550), (NetOx 900000 2500 901500 2500), (NetOx 900000 2550 901500 2550), (NetOx 901500 2500 901500 2550), (NetOx 902400 2500 903000 2500), (NetOx 902400 2550 903050 2550), (NetOx 902400 2500 902400 2550) -join ',' -replace '`"l`":`"0`"', '`"l`":`"YQ_DIM`"'),$(GkChu 901500 1200 'WC')"))
$opGk = $dsGk | ForEach-Object { $h = "[$($_[1] - 6000),-9000,$($_[1] + 26000),17000]"; "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true,`"cach`":`"$($_[2])`"},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_VUNG*`"}" }
"{`"ops`":[$((@($dsGk | ForEach-Object { $_[5] } | Where-Object { $_ }) + @($opGk)) -join ',')]}" | Set-Content -Encoding ascii "$T\gk.json"
$blkGk = @('(entmake (quote ((0 . "BLOCK") (2 . "NENGK") (70 . 0) (10 0.0 0.0 0.0))))') + (@(-200, -200, 8400, 0), @(-200, 5000, 8400, 5200), @(-200, 0, 0, 5000), @(8200, 0, 8400, 5000), @(4000, 0, 4200, 5000) | ForEach-Object {
  "(entmake (quote ((0 . `"LWPOLYLINE`") (100 . `"AcDbEntity`") (8 . `"NETCAT`") (100 . `"AcDbPolyline`") (90 . 4) (70 . 1) (10 $($_[0]).0 $($_[1]).0) (10 $($_[2]).0 $($_[1]).0) (10 $($_[2]).0 $($_[3]).0) (10 $($_[0]).0 $($_[3]).0))))" }) +
  @('(entmake (quote ((0 . "ENDBLK"))))', '(entmake (quote ((0 . "INSERT") (2 . "NENGK") (8 . "KTNET") (10 300000.0 0.0 0.0))))')
$hatGk = foreach ($i in 0, 9600) { foreach ($j in 0, 7600) { HatNn (800900 + $i) (1200 + $j) (809500 + $i) (6400 + $j) } }
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\gk.dwg`"", 'OSMODE', '0', '-LAYER', 'M', 'KTNET', 'P', 'N', 'KTNET', 'M', 'NETCAT', 'S', '0', '') + $blkGk + @('_.ARC', 'C', '200000,5000', '200900,5000', 'A', '90', '_.ARC', 'C', '901500,2550', '902400,2550', 'A', '90', '_.ZOOM', 'W', '798000,-2000', '824000,20000') + $hatGk + @('PCCC_SPEC', "$T\gk.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbgk.scr"
$pgk = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbgk.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbgk.out.txt"
if (-not $pgk.WaitForExit(60000)) { Stop-Process -Id $pgk.Id -Force; $pgk.WaitForExit() }
$kgk = DocKq 'gk'
for ($i = 0; $i -lt $dsGk.Count; $i++) { $c = $dsGk[$i]; $r = if ($kgk) { @($kgk.rai)[$i] }; $m = @(if ($kgk) { @($kgk.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object }) -join ' | '
  Kiem ($r -and $m -eq $c[3] -and "$($r.dong)" -match $c[4]) "Giu phong that, cach $($c[2]), $($c[0]): $($c[3]) (co: $m)" }
# 23/12 GHEP THEO CUM (GhepCum, Rai.cs): sau khi tu chon, tung cum vung chong nhau lay theo cach thua khi chu "S = .. m2" / ten khong vung keo ve; dap an tinh tay.
#   Phong 16 x 12 = 192, net don chia 144 + 48: khoi cung thay mot, cach cu thay hai (them chu WC o phan 48: cach cu bo, con 144 = 75 %). Phong vach lung 66,35: cach cu mot, khoi cung 39,78 + 26,57.
function ChuTc($x, $y, $t) { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$x,$y],`"t`":`"$t`",`"cao`":200,`"can`":`"giua`"}" }
function ChiaTc($x) { "$(PhongTc $x 16000 12000),{`"op`":`"net`",`"l`":`"0`",`"p`":[[$($x + 12000),0],[$($x + 12000),12000]]}" }
function NetOx($x0, $y0, $x1, $y1) { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$x0,$y0],[$x1,$y1]]}" }
function XKhuat($x) { "$(NetOx $x 0 ($x + 4000) 5000),$(NetOx $x 5000 ($x + 3000) 0)" -replace '"l":"0"', '"l":"NETKHUAT"' }
$dsGc = @(  # ten, x0, cach, cac vung, so cum ghep, mau ghep_cum, mau can_soat (rong = khong co cho nao), so ten khong vung, hinh, so can_soat (bo = 1)
  @('thang khoi, chu S keo ve cach cu', 0, 'khoi', '48 | 144', 1, '^192 => 144\+48@\S+ v\S+ S=144$', '', 0, "$(ChiaTc 0),$(ChuTc 6000 6000 'S = 144,00 m2')"),
  @('thang cu, chu S keo ve khoi cung', 400000, 'cu', '26.57 | 39.78', 1, '^66\.4 => 39\.8\+26\.6@\S+ v\S+ S=39\.8$', '', 0, "$vachTc,$(ChuTc 402000 5000 'S: 39,8 m2')"),
  @('ten khong vung (SANH 6,25 m2) keo ve cach cu', 200000, 'khoi', '6.25 | 192', 1, '^0 => 6\.\d@\S+ v\S+ t\S+n S\S+NH@218250,1250$', '^192@\S+ kh\S+i c\S+ng g\S+p 2 v\S+ng', 0, "$(ChiaTc 200000),$(Hcn '0' 217000 0 219500 2500),$(ChuTc 218250 1250 'SANH')"),
  @('chan: cach thua con 144 / 192 < 85 %', 100000, 'khoi', '192', 0, '', '^192@\S+ ch\S+ S = 144 m\S+, v\S+ng th\S+a 48; 192 => 144@\S+ v\S+ S=144: ch\S+a \S+i, t\S+ng m\S+ c\S+n d\S+i 85 %$', 0, "$(ChiaTc 100000),$(ChuTc 106000 6000 'S=144.0M2'),$(ChuTc 114000 6000 'WC')", 2),
  @('phieu bang nhau: giu', 500000, 'cu', '66.35', 0, '', '^66\.4@\S+ c\S+ch c\S+ g\S+p 2 v\S+ng', 0, "$($vachTc -replace '\[40', '[50' -replace '\[41', '[51'),$(ChuTc 502000 5000 'S = 39,8 m2'),$(ChuTc 508000 5000 'S = 66.4 m2')"),
  @('khong chu S, khong ten: y nhu truoc (S = 3.6 m khong phai m2)', 600000, 'khoi', '192', 0, '', '^192@\S+ kh\S+i c\S+ng g\S+p 2 v\S+ng', 0, "$(ChiaTc 600000),$(ChuTc 606000 6000 'S = 3.6 m')"),
  # 24/12: them net rao ngoai tuong trai, khong thi nua trai 2 x 5 m ba phia ngoai troi, khong cua, giong het mai che that (BoNgoaiNha bo).
  # O X lon khong thang chi mot cach nhan ra (BoOXChung): dau X net khuat ve lech nhan theo mat kin, net don chia mat 4 x 5 lam cach cu / khoi cung khong thay cung mot mat.
  @('o X chi khoi cung nhan ra: cach cu thang van bo hai vung 10 + 10 trong o', 700000, 'cu', '12 | 48', 0, '', '^(10@\S+ \S+ d\S+u X l\S+n kh\S+ng thang, ch\S+ kh\S+i c\S+ng nh\S+n ra: \S+ b\S+(; |$)){2}$', 0, "$(PhongTc 700000 4000 5000),$(NetOx 702000 0 702000 5000),$(XKhuat 700000),$(NetOx 699100 0 699100 5000),$(PhongTc 708000 8000 6000),$(Hcn '0' 716500 0 719500 4000),$(ChuTc 718000 2000 'PHONG A')", 2),
  @('o X chi cach cu nhan ra, vung khoi cung 70 chi chong 20 m2: giu, bao can_soat', 800000, 'khoi', '70', 0, '', '^70@\S+ c\S+ 20 m\S+ n\S+m trong \S+ d\S+u X l\S+n kh\S+ng thang, ch\S+ c\S+ch c\S+ nh\S+n ra: ch\S+a tr\S+$', 0, "$(PhongTc 800000 14000 5000),$(NetOx 804000 0 804000 5000),$(XKhuat 800000)"),
  # Nguoi soat 23/12: doi cum khong duoc gop phong ma im lang (chu S / ten cua ca khu), phan het vung vi doi cum phai vao can_soat.
  @('chan: chu S ca khu 192 nam trong phan 144', 900000, 'cu', '12 | 48 | 144', 0, '', '^144@\S+ ch\S+ S = 192 m\S+, v\S+ng thi\S+u 48; 144\+48 => 192@\S+ v\S+ S=192: ch\S+a \S+i, g\S+p nhi\S+u v\S+ng', 0, "$(ChiaTc 900000),$(ChuTc 906000 6000 'S = 192 m2'),$(Hcn '0' 916500 0 919500 4000),$(ChuTc 918000 2000 'PHONG A')", 3),
  @('chan: ten SANH o dai 1,0 m keo gop hai phong 90 + 90', 1000000, 'cu', '12 | 90 | 90', 0, '', '^90\+90 => 192@\S+ v\S+ t\S+n S\S+NH@\S+ ch\S+a \S+i, g\S+p nhi\S+u v\S+ng', 1, "$(PhongTc 1000000 16000 12000),$(NetOx 1007500 0 1007500 12000),$(NetOx 1015000 0 1015000 12000),$(ChuTc 1015500 6000 'SANH'),$(Hcn '0' 1016500 0 1019500 4000),$(ChuTc 1018000 2000 'PHONG A')", 3),
  @('S = 164 dung, hanh lang 1,0 x 16 m het vung: doi va bao', 1100000, 'khoi', '164', 1, '^180 => 164@\S+ v\S+ S=164$', '^16@\S+ h\S+t v\S+ng v\S+ \S+i c\S+m 180 => 164@', 0, "$(PhongTc 1100000 16000 11250),$(NetOx 1100000 10250 1116000 10250),$(ChuTc 1108000 5000 'S = 164 m2')"),
  @('kho 1,1 x 6 het vung, dinh dai 0,4 m doc tuong: van bao rieng kho', 1200000, 'khoi', '72.8', 1, '^84\.6 => 72\.8@\S+ v\S+ S=72\.8$', '^6\.6@\S+ h\S+t v\S+ng v\S+ \S+i c\S+m 84\.6 => 72\.8@', 0, "$(PhongTc 1200000 14100 6000),$(NetOx 1213000 0 1213000 6000),$(NetOx 1200000 5600 1213000 5600),$(ChuTc 1206000 2500 'S = 72.8 m2')"))
$opGc = $dsGc | ForEach-Object { $h = "[$($_[1] - 1000),-1000,$($_[1] + 20000),14000]"; "$($_[8]),{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h}" }
"{`"ops`":[$(@($opGc) -join ',')]}" | Set-Content -Encoding ascii "$T\gc.json"
@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\gc.dwg`"", 'OSMODE', '0', '-LAYER', 'M', 'NETKHUAT', 'L', 'HIDDEN', '', '', 'PCCC_SPEC', "$T\gc.json", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kbgc.scr"
$pgc = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbgc.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbgc.out.txt"
if (-not $pgc.WaitForExit(60000)) { Stop-Process -Id $pgc.Id -Force; $pgc.WaitForExit() }
$kgc = DocKq 'gc'
for ($i = 0; $i -lt $dsGc.Count; $i++) { $c = $dsGc[$i]; $r = if ($kgc) { @($kgc.rai)[$i] }; $m = @(if ($kgc) { @($kgc.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object }) -join ' | '
  $gh = @(if ($r) { $r.ghep_cum | Where-Object { $_ } }); $cs = @(if ($r) { $r.can_soat | Where-Object { $_ } }); $tn = @(if ($r) { $r.ten_khong_vung | Where-Object { $_ } })
  Kiem ($r -and $r.cach -eq $c[2] -and $m -eq $c[3] -and $gh.Count -eq $c[4] -and ($gh -join '; ') -match $c[5] -and ($(if ($c[6]) { $cs.Count -eq $(if ($c[9]) { $c[9] } else { 1 }) -and ($cs -join '; ') -match $c[6] } else { $cs.Count -eq 0 })) -and $tn.Count -eq $c[7]) `
    "Ghep theo cum, $($c[0]): $($c[2]), vung $($c[3]) (co: $($r.cach); $m; ghep: $($gh -join '; '); soat: $($cs -join '; '); ten khong vung: $($tn -join '; '))" }
# 24/12 CHON CACH THEO TUNG TANG (HopTang, khoiThang trong Rai.cs): quet hai tang mot luot (hai khung, hoac mot khung lon) phai bang hai luot quet rieng. Tang 1: phong 5 x 5 chi cach cu thay (luat d; tu 20 % cum lon nhat de CumChinh khong bo); tang 2: khoi cung (e1);
#   ca hai tang cong lai cach cu hon tren 10 % nen truoc day tang 2 bi keo theo. Tang 3, 4: cung khoi cung, nhat ky khong co cach_tang. KhongTran: khoang dam cua tang lay theo cach kia khong duoc mat.
#   Phong 5 x 5 o x 16500 thuoc tang 1, tho ra ngoai khung 1,5 m, chi cach cu thay: hai khung cung phai con (DocTt lay ca vung giao hop).
$h12 = '[-1000,-5000,20000,14000]', '[59000,-5000,80000,14000]', '[299000,-5000,320000,14000]', '[359000,-5000,380000,14000]'
function RaiTt($h, $them = '') { "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true,`"hop_tren`":false$them}" }
function DocTt($h, $l = 'PCCC_VUNG') { "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"$l`",`"cat`":true,`"hop`":$h}" }
$xoaTt = '{"op":"xoa","l":"PCCC_VUNG*"},{"op":"xoa","l":"PCCC_KHOANG_M2"}'; $khongTt = ',"loai_tran":"KhongTran","h":3'
$haiTt = '{"op":"tuong","p":[[300000,0],[304100,0],[304100,4100],[300000,4100]],"d":100,"kin":true}'
$opTt = @("$(PhongTc 0 6000 6000),$(Hcn '0' 10000 0 15000 5000),$(Hcn '0' 16500 0 21500 5000),$(ChuTc 3000 -3000 'MAT BANG TANG 1')", "$(PhongTc 60000 9800 6800),$(Hcn '0' 65850 0 65950 2900),$(PhongTc 70000 7000 6800),$(NetOx 74000 0 74000 6800),$(ChuTc 66000 -3000 'MAT BANG TANG 2')",
  "$haiTt,$($haiTt -replace '\[30', '[36'),$(ChuTc 302000 -3000 'MAT BANG TANG 3'),$(ChuTc 362000 -3000 'MAT BANG TANG 4')",
  (RaiTt $h12[0]), (DocTt $h12[0]), $xoaTt, (RaiTt $h12[1]), (DocTt $h12[1]), $xoaTt,
  (RaiTt "[$($h12[0]),$($h12[1])]"), (DocTt $h12[0]), (DocTt $h12[1]), $xoaTt, (RaiTt '[-1000,-5000,80000,14000]'), (DocTt $h12[0]), (DocTt $h12[1]), $xoaTt,
  (RaiTt "[$($h12[2]),$($h12[3])]"), (DocTt $h12[2]), (DocTt $h12[3]), $xoaTt, '{"op":"dam","bxh":"300x600","p":[[3000,0],[3000,6000]]}',
  (RaiTt $h12[0] $khongTt), (DocTt $h12[0] 'PCCC_KHOANG_M2'), $xoaTt, (RaiTt "[$($h12[0]),$($h12[1])]" $khongTt), (DocTt $h12[0] 'PCCC_KHOANG_M2')) -join ','
"{`"ops`":[$opTt]}" | Set-Content -Encoding ascii "$T\cachtang.json"
@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\cachtang.dwg`"", 'OSMODE', '0', 'PCCC_SPEC', "$T\cachtang.json", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kbcachtang.scr"
$ptt = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbcachtang.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbcachtang.out.txt"
if (-not $ptt.WaitForExit(60000)) { Stop-Process -Id $ptt.Id -Force; $ptt.WaitForExit() }
$ktt = DocKq 'cachtang'; $rTt = @(if ($ktt) { $ktt.rai })
$vTt = @(for ($i = 0; $i -lt 10; $i++) { @(if ($ktt) { @($ktt.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { "$($_.m2)@$(@($_.hop) -join ',')" } | Sort-Object }) -join ' | ' })
$csTt = @($rTt | ForEach-Object { (@($_.can_soat | Where-Object { $_ }) | Sort-Object) -join '; ' })
Kiem ($rTt.Count -eq 7 -and $rTt[0].cach -eq 'cu' -and $rTt[1].cach -eq 'khoi' -and $vTt[0] -match '@16500,' -and $vTt[1]) "Cach theo tung tang, quet rieng: tang 1 cach cu, tang 2 khoi cung (co: $($rTt[0].cach_vi) / $($rTt[1].cach_vi))"
# 27/12: hai phong khong ten, khong cua, chi cach cu thay (lay cach cu) nay co dau soat "ngoai nha thi xoa". So theo tap dong. Khung lon om tron phong 5 x 5 o x 16500 nen them dung mot dau cua phong do;
#   quet khung 1 thi phong nay tho ra ngoai khung, khong bao.
$tapTt = { param($s) @($s -split '; ' | Where-Object { $_ } | Sort-Object) -join '; ' }
foreach ($c in @(@(2, 2, 'hai khung', 0), @(3, 4, 'mot khung lon', 1))) { $r = $rTt[$c[0]]; $duTt = @($csTt[$c[0]] -split '; ' | Where-Object { $_ -match '^25@19000,2500 kh\S+ng t\S+n, ' })
  Kiem ($r -and $vTt[0] -and $vTt[$c[1]] -eq $vTt[0] -and $vTt[$c[1] + 1] -eq $vTt[1] -and $duTt.Count -eq $c[3] -and (& $tapTt (@($csTt[$c[0]] -split '; ' | Where-Object { $duTt -notcontains $_ }) -join '; ')) -eq (& $tapTt "$($csTt[0]); $($csTt[1])") -and $r.cach -eq 'khoi' -and @($r.cach_tang).Count -eq 2 -and
    $r.cach_tang[0] -match '^t\S+ng 1: c\S+ch c\S+ \(.* 10 %\)$' -and $r.cach_tang[1] -match '^t\S+ng 2: kh\S+i c\S+ng \(' -and ($r.dong -join "`n") -match 'cach_tang=' -and ($r.dong -join "`n") -match 'nhat_ky_cach_kia') `
    "Cach theo tung tang, quet hai tang bang $($c[2]) = hai luot quet rieng, ca vung lan can_soat (co: $($vTt[$c[1]]) // $($vTt[$c[1] + 1]); $($r.cach_vi); $($r.cach_tang -join '; '); soat: $($csTt[$c[0]]))" }
Kiem ($rTt.Count -eq 7 -and $rTt[4].cach -eq 'khoi' -and $vTt[6] -and $vTt[7] -and -not $rTt[4].cach_tang -and ($rTt[4].dong -join "`n") -notmatch 'cach_tang|nhat_ky_cach_kia') "Cach theo tung tang, hai tang cung khoi cung: nhu truoc, khong in cach_tang (co: $($vTt[6]) // $($vTt[7]); $($rTt[4].cach_vi))"
Kiem ($rTt.Count -eq 7 -and $vTt[8] -match ' \| ' -and $vTt[9] -eq $vTt[8] -and $rTt[6].cach_tang) "Cach theo tung tang, KhongTran: khoang dam tang 1 (cach kia) y nhu quet rieng (co: $($vTt[9]) / rieng: $($vTt[8]))"
# Hai tang that: dwg, khung quet, so vung, tong m2, mau ghep_cum. Karaoke SV T3 (24/12, hop canh cua khong con cat phong): khoi cung tu ra du 11 phong 20,0-20,2 va hanh lang 46,1, khong can ghep cum (truoc: 14 vung 274,5, VIP 16 chi 16,4), buong thang xoay 20,2 khong vung (ThangXoay.cs); Hoang Gia T1 (24/12): khoi cung tu ra KV. LE TAN 23,09 va phong ngu 14,57 (truoc 10,6 va 12,8, phai ghep cum), dung 18 dau bao ban duyet, khong can ghep: tong 150,5 (truoc 150,1).
foreach ($c in @(@('KTKC KARAOKE SV*.dwg', '[294599.94, -205253.68, 329999.94499999995, -192103.68]', 12, 258.9, '^$'), @('KIEN TRUC KS HO*GIA (3).dwg', '[-133087.05, 189715.08, -117593.79, 210965.08]', 7, 150.5, '^$'))) {
  $f = Get-ChildItem "$GOC_DL\07_CAD\04_KIEM_THU\file_cad_test" -Filter $c[0] -ErrorAction SilentlyContinue | Select-Object -First 1
  if (-not $f -or -not (Test-Path -LiteralPath $f.FullName)) { "BO    ghep theo cum, ban that $($c[0]) khong co"; continue }
  Copy-Item -LiteralPath $f.FullName "$T\gct.dwg" -Force; Remove-Item "$T\gct.kq.json" -ErrorAction SilentlyContinue
  "{`"ops`":[{`"op`":`"xoa`",`"l`":`"PCCC_*`"},{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$($c[1]),`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$($c[1])}]}" | Set-Content -Encoding ascii "$T\gct.json"
  @('NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\gct.json", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kbgct.scr"
  $pgc = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\gct.dwg`" /s `"$T\kbgct.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbgct.out.txt"
  if (-not $pgc.WaitForExit(180000)) { Stop-Process -Id $pgc.Id -Force; $pgc.WaitForExit() }
  $kgc = DocKq 'gct'; $r = if ($kgc) { @($kgc.rai)[0] }; $m = @(if ($kgc) { @($kgc.doc)[0].ds | ForEach-Object { $_.m2 } }); $s = [Math]::Round(($m | ForEach-Object { [double]$_ } | Measure-Object -Sum).Sum, 1); $gh = @($r.ghep_cum) -join '; '
  Kiem ($r -and $m.Count -eq $c[2] -and [Math]::Abs($s - $c[3]) -le 0.15 -and $gh -match $c[4]) "Ghep theo cum, tang that $($c[0]): $($c[2]) vung, $($c[3]) m2 (co: $($m.Count) / $s; $gh)" }
# 24/12 CHU S (SoChuS, Rai.cs): m2 vung so voi chu "S = .. m2" trong phong, chi them / go dong trong can_soat, khong doi vung. Phong 5 x 4 = 20 m2; moi ca chay ca ba cach, tru hai ca go nghi (chi tu chon co dong nghi) va phong 50 x 50 (cach cu khong ra vung).
#   LOP HOC 10 x 10 co chu WC cung o bi bo nham nhu WC: chu S sat no la chu LOP HOC nen phai bao. S = 144 cach phong 7,5 m (duoi can S = 12 m) phai bao; bang thong ke S = 50 cach 8,5 m thi khong.
#   Vach lung 66,35 m2: cach cu thang, dong nghi "gop 2 vung"; S = 66,4 trong do la bang chung vung dung thi go, S lech 10 % thi giu.
$vachCs = '{"op":"tuong","p":[[0,0],[10000,0],[10000,7000],[0,7000]],"d":200,"kin":true},{"op":"tuong","p":[[6000,0],[6000,3000]],"d":100,"vach":true},{"op":"cua","p":[3000,0],"w":900,"ve":[3000,1500],"mo":"trai"}'
$pCs = PhongTc 0 5000 4000
$dsCs = @(  # ten, hinh, m2 vung, chu_s khop lech ngoai gop bo_qua go_nghi, mau can_soat (rong = khong dong nao), chi cach tu
  @('khop', "$pCs,$(ChuTc 2500 2000 'S = 20,00 m2')", '20', '1 1 0 0 0 0 0', ''),
  @('phong khach san ghi S gom WC, lech 13 %: im', "$pCs,$(ChuTc 2500 2000 'S = 23 m2')", '20', '1 1 0 0 0 0 0', ''),
  @('lech 18 %, 4,5 m2: bao', "$pCs,$(ChuTc 2500 2000 'S = 24,5 m2')", '20', '1 0 1 0 0 0 0', '^20@\S+ ch\S+ S = 24\.5 m\S+, v\S+ng thi\S+u 4\.5$'),
  @('phong 2 x 2 lech 1 m2: im', "$(PhongTc 0 2000 2000),$(ChuTc 1000 1000 'S = 3 m2')", '4', '1 1 0 0 0 0 0', ''),
  @('hai chu S khop tong: dem rieng o gop', "$pCs,$(ChuTc 1500 2000 'S = 12 m2'),$(ChuTc 3500 1000 'S = 8,0 m2')", '20', '2 0 0 0 2 0 0', ''),
  @('chu S cua phong + chu S cua mot goc: im', "$pCs,$(ChuTc 1500 2000 'S = 20 m2'),$(ChuTc 3500 1000 'S = 4 m2')", '20', '2 2 0 0 0 0 0', ''),
  @('chu S ngoai moi vung', "$pCs,$(ChuTc 7000 2000 'S = 15 m2')", '20', '1 0 0 1 0 0 0', '^S = 15 m\S+ @\S+ kh\S+ng c\S+ v\S+ng$'),
  @('phong lon mat vung, chu S cach 7,5 m: bao', "$pCs,$(ChuTc 12500 2000 'S = 144 m2')", '20', '1 0 0 1 0 0 0', '^S = 144 m\S+ @\S+ kh\S+ng c\S+ v\S+ng$'),
  @('WC bo dung luat, bang thong ke cach 8 m: im', "$pCs,$(ChuTc 2500 3000 'PHONG A'),$(ChuTc 2500 2000 'S = 20 m2'),$(PhongTc 5200 2000 2000),$(ChuTc 6200 1300 'WC'),$(ChuTc 6200 800 'S = 9 m2'),$(ChuTc 2500 12500 'S = 50 m2')", '20', '3 1 0 0 0 2 0', ''),
  @('LOP HOC co chu WC cung o bi bo: bao', "$pCs,$(ChuTc 2500 3000 'PHONG A'),$(PhongTc 5200 10000 10000),$(ChuTc 7500 2500 'LOP HOC'),$(ChuTc 7500 2000 'S = 100 m2'),$(ChuTc 10500 2000 'WC')", '20', '1 0 0 1 0 0 0', '^S = 100 m\S+ @\S+ kh\S+ng c\S+ v\S+ng$'),
  @('S = 2.500 m2 la 2500', "$(PhongTc 0 50000 50000),$(ChuTc 25000 25000 'S = 2.500 m2')", '2500', '1 1 0 0 0 0 0', '', 1),
  @('dong nghi gop, S khop trong 5 %: go', "$vachCs,$(ChuTc 2000 5000 'S = 66,4 m2')", '66.35', '1 1 0 0 0 0 1', '', 1),
  @('dong nghi gop, S lech 10 %: giu', "$vachCs,$(ChuTc 2000 5000 'S = 60 m2')", '66.35', '1 1 0 0 0 0 0', '^66\.4@\S+ c\S+ch c\S+ g\S+p 2 v\S+ng', 1),
  @('chu S tren layer dong bang: bo', "$pCs,$(ChuTc 2500 2500 'S = 20 m2'),$((ChuTc 2500 1200 'S = 35 m2') -replace '"l":"CHU"', '"l":"CHU_AN"')", '20', '1 1 0 0 0 0 0', '')) # de cuoi: chu dong bang con lai trong ban ve
$cachCs = foreach ($c in $dsCs) { foreach ($cach in $(if ($c[5]) { , 'tu' } else { 'tu', 'khoi', 'cu' })) { , @($c, $cach) } }
$opCs = for ($i = 0; $i -lt $cachCs.Count; $i++) { $c, $cach = $cachCs[$i]; $h = '[-1000,-1000,52000,52000]'
  "{`"op`":`"xoa`",`"hop`":$h},$($c[1]),{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true,`"cach`":`"$cach`"},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h}" }
"{`"ops`":[$(@($opCs) -join ',')]}" | Set-Content -Encoding ascii "$T\cs.json"
@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\cs.dwg`"", 'OSMODE', '0', '-LAYER', 'N', 'CHU_AN', 'F', 'CHU_AN', '', 'PCCC_SPEC', "$T\cs.json", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kbcs.scr"
$pcs = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbcs.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbcs.out.txt"
if (-not $pcs.WaitForExit(60000)) { Stop-Process -Id $pcs.Id -Force; $pcs.WaitForExit() }
$kcs = DocKq 'cs'
for ($i = 0; $i -lt $cachCs.Count; $i++) { $c, $cach = $cachCs[$i]; $r = if ($kcs) { @($kcs.rai)[$i] }; $m = @(if ($kcs) { @($kcs.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } }) -join ' | '
  $cs = @(if ($r) { $r.can_soat | Where-Object { $_ } }); $tg = [regex]::Match("$(if ($r) { $r.dong })", 'chu_s=(\d+) khop=(\d+) lech=(\d+) ngoai=(\d+) gop=(\d+) bo_qua=(\d+) go_nghi=(\d+)'); $tg = @($tg.Groups | Select-Object -Skip 1 | ForEach-Object { $_.Value }) -join ' '
  Kiem ($r -and -not $kcs.loi -and $m -eq $c[2] -and $tg -eq $c[3] -and $(if ($c[4]) { $cs.Count -eq 1 -and $cs[0] -match $c[4] } else { $cs.Count -eq 0 })) "Chu S trong phong, cach $cach, $($c[0]): vung $($c[2]), dem $($c[3]) (co: $m; $tg; soat: $($cs -join '; '))" }
# 24/12 TUONG TUA COT (TuongTuaCot, KheCot, KhoiCung.cs; ban duyet truong Nguyen Hue T2): hai ma cua la khuc tuong 400 / 300 mm tua cot boc hoan thien (mot net vien
#   dung cach cot 200 / 100 mm), o 3,3 m co ve cua so 2,3 m: phong 8 x 6 = 48 phai kin. Am: o do de trong (khong net cua so) van la o mo, khong vung.
#   Khe 20 mm giua hai cot (khe lun) khong phai loi di. P. DUNG CU VE SINH la kho, co vung; VE SINH thi khong. Dap an tinh tay, sai so 0,2 m2.
function CotTc($x, $y0, $y1, $r) { Hcn '0' $x $y0 ($x + $r) $y1 }
function NetTc($x, $ds) { (@($ds) | ForEach-Object { $d = $_ -split ','; NetOx ($x + [int]$d[0]) $d[1] ($x + [int]$d[2]) $d[3] }) -join ',' }
function PhongCot($x, $cua) {
  $h = "$(Hcn '0' ($x - 200) -200 $x 6200),$(Hcn '0' $x -200 ($x + 8000) 0),$(Hcn '0' $x 6000 ($x + 8000) 6200),$(Hcn '0' ($x + 8000) 4550 ($x + 8200) 6200),$(CotTc ($x + 8000) -250 50 500),$(CotTc ($x + 8000) 4050 4550 300)," +
    (NetTc $x '8000,50,8000,450', '8000,450,8200,450', '8200,450,8200,250', '8200,250,8500,250', '8200,50,8200,150', '8200,150,8400,150', '8000,4050,8000,3750', '8000,3750,8200,3750', '8200,3750,8200,3950', '8200,3950,8400,3950')
  if ($cua) { $h += ',' + (NetTc $x '8000,1450,8000,3750', '8000,1450,8170,1450', '8170,1480,8170,3750', '8185,1480,8185,3750', '8200,1480,8200,3750') + "" }
  $h }
# Hanh lang chu U rong 2,4 m quanh san 21 x 10,9 (lan can 100 mm), day phong phia nam: do theo hop bao thi "rong" 13,4 m nen truoc 24/12 van co vung 115,2. Am: giua la hai phong co
#   cua => hanh lang trong nha, van co vung. $san: cac canh san (bo trong = lan can 100 mm); TuongCs = tuong 100 mm co cua so 4 net => hanh lang TRONG nha, van co vung.
#   $net: vi tri net trong be day; $khung = $true: khung RECTANG kin + cac net $net.
function TuongCs($x, $x0, $y0, $x1, $y1, $net = @(0, 40, 60, 100), $khung = $false) { $ng = ($x1 - $x0) -gt ($y1 - $y0); $a = $(if ($ng) { $x0 } else { $y0 }); $z = $(if ($ng) { $x1 } else { $y1 })
  (@(while ($a -lt $z) { $b = [Math]::Min($a + 2000, $z); $c = $b + 1600; if ($c -ge $z) { $b = $z; $c = $z }
    if ($ng) { Hcn 'TUONG' ($x + $a) $y0 ($x + $b) $y1 } else { Hcn 'TUONG' ($x + $x0) $a ($x + $x1) $b }
    if ($c -gt $b) { if ($khung) { if ($ng) { Hcn '0' ($x + $b) $y0 ($x + $c) $y1 } else { Hcn '0' ($x + $x0) $b ($x + $x1) $c } }; foreach ($k in $net) { if ($ng) { NetOx ($x + $b) ($y0 + $k) ($x + $c) ($y0 + $k) } else { NetOx ($x + $x0 + $k) $b ($x + $x0 + $k) $c } } }
    $a = $c }) -join ',') }
# Tuong 200 mm co cot 400 x 400 cach deu khoang 4 m, giua hai cot la cua so 2,8 m ba net, net layer CUA SO, mang tuong con lai hai ben cua so duoi 0,6 m.
function CotCs($x, $x0, $y0, $x1, $y1) { $ng = ($x1 - $x0) -gt ($y1 - $y0); $a = $(if ($ng) { $x0 } else { $y0 }); $dai = $(if ($ng) { $x1 } else { $y1 }) - $a - 400; $n = [Math]::Round($dai / 4000); $b = $dai / $n
  $o = { param($l, $p, $q, $r, $t) if ($ng) { Hcn $l ($x + $p) ($y0 + $r) ($x + $q) ($y0 + $t) } else { Hcn $l ($x + $x0 + $r) $p ($x + $x0 + $t) $q } }
  (@(0..$n | ForEach-Object { $c = $a + $_ * $b; & $o 'COT' $c ($c + 400) -100 300
    if ($_ -lt $n) { $g = $c + 200 + $b / 2; & $o 'TUONG' ($c + 400) ($g - 1400) 0 200; & $o 'TUONG' ($g + 1400) ($c + $b) 0 200
      foreach ($k in 0, 100, 200) { if ($ng) { NetOx ($x + $g - 1400) ($y0 + $k) ($x + $g + 1400) ($y0 + $k) } else { NetOx ($x + $x0 + $k) ($g - 1400) ($x + $x0 + $k) ($g + 1400) } } } }) -join ',') -replace '"l":"0"', '"l":"CUA SO"' }
function NhaU($x, $giua, $san = "$(Hcn 'TUONG' ($x + 2400) 7600 ($x + 2500) 18600),$(Hcn 'TUONG' ($x + 23500) 7600 ($x + 23600) 18600),$(Hcn 'TUONG' ($x + 2500) 7600 ($x + 23500) 7700)", $cao = 18600) { "$(Hcn 'TUONG' ($x - 200) -200 $x ($cao + 200)),$(Hcn 'TUONG' ($x + 26000) -200 ($x + 26200) ($cao + 200)),$(Hcn 'TUONG' $x -200 ($x + 26000) 0),$(Hcn 'TUONG' $x $cao ($x + 26000) ($cao + 200)),$(Hcn 'TUONG' $x 5000 ($x + 26000) 5200)," +
  "$(Hcn 'TUONG' ($x + 12900) 0 ($x + 13100) 5000),$san," +
  ((@(3000, 16000) | ForEach-Object { "{`"op`":`"cua`",`"p`":[$($x + $_),5100],`"w`":1000,`"ve`":[$($x + $_),4000],`"mo`":`"trai`"}" }) -join ',') + $giua }
# San lap lai o tang khac (SanTamCap.cs SanTrong): hai tang canh nhau, san 21 x 10,9 = 228,9 m2. Tang 2 ($t1 = 0) bon phia hanh lang; tang 1 ($t1 = 1) chi phia nam giap hanh lang (33 % chu vi),
#   ba phia kia tuong ngoai: truoc 24/12 van co vung 228,9. Am: tang 1 co chu HOI TRUONG => van vung, them SAN KHAU cung vay;
#   nhan SAN CHAO CO (ma VNI) kem chu bang dien tich van la san. 62,4 = hanh lang 26 x 2,4 cua tang 1: luat nay chi bo mat san, khong dong toi hanh lang cua tang do.
function NhaSan($x, $t1) { $y = if ($t1) { 7700 } else { 21300 }
  "$(Hcn 'TUONG' ($x - 200) -200 $x $y),$(Hcn 'TUONG' ($x + 26000) -200 ($x + 26200) $y),$(Hcn 'TUONG' $x -200 ($x + 26000) 0),$(Hcn 'TUONG' $x 5000 ($x + 26000) 5200),$(Hcn 'TUONG' ($x + 12900) 0 ($x + 13100) 5000)," +
  "$(Hcn 'TUONG' $x 7600 ($x + 26000) 7700),$(Hcn 'TUONG' ($x + 2400) 7700 ($x + 2500) 18700),$(Hcn 'TUONG' ($x + 23500) 7700 ($x + 23600) 18700),$(Hcn 'TUONG' ($x + 2500) 18600 ($x + 23500) 18700)," +
  $(if ($t1) { '' } else { "$(Hcn 'TUONG' $x 21100 ($x + 26000) 21300)," }) +
  ((@(3000, 16000) | ForEach-Object { "{`"op`":`"cua`",`"p`":[$($x + $_),5100],`"w`":1000,`"ve`":[$($x + $_),4000],`"mo`":`"trai`"}" }) -join ',') }
$dsCo = @(  # ten, x0, m2 (rong = khong vung, nhieu vung cach nhau dau phay, tang dan), hinh, cach (bo = khoi)
  @('hai ma tua cot, o 3,3 m co cua so 2,3 m', 0, '48', (PhongCot 0 $true)),
  @('am: o 3,3 m de trong', 100000, '', (PhongCot 100000 $false)),
  @('khe 20 mm giua hai cot o goc phong', 200000, '48', "$(Hcn '0' 199800 520 200000 6200),$(Hcn '0' 200200 -200 208000 0),$(Hcn '0' 200000 6000 208000 6200),$(Hcn '0' 208000 -200 208200 6200),$(CotTc 199800 -200 250 400),$(CotTc 199800 270 520 400)"),
  @('P. DUNG CU VE SINH la kho', 300000, '12', "$(PhongTc 300000 4000 3000),$(ChuTc 302000 1500 'P. DUNG CU VE SINH')"),
  @('am: VE SINH khong vung', 400000, '', "$(PhongTc 400000 4000 3000),$(ChuTc 402000 1500 'VE SINH')"),
  @('hanh lang ben chu U quanh san: chi hai phong', 500000, '64.5,64.5', (NhaU 500000 '')),
  @('am: cung hinh, giua la hai phong co cua', 600000, '64.5,64.5,113.9,113.9,115.2', (NhaU 600000 (",$(Hcn 'TUONG' 612950 7700 613050 18600)," + ((@(606000, 618000) | ForEach-Object { "{`"op`":`"cua`",`"p`":[$_,7650],`"w`":1000,`"ve`":[$_,9000],`"mo`":`"trai`"}" }) -join ',')))),
  @('hai tang canh nhau, san tang 1 mot phia mo: ca hai san khong vung', 700000, '62.4,64.5,64.5,64.5,64.5', "$(NhaSan 700000 0),$(NhaSan 730000 1)"),
  @('nhu tren, cach cu', 800000, '62.4,64.5,64.5,64.5,64.5', "$(NhaSan 800000 0),$(NhaSan 830000 1)", 'cu'),
  @('am: mat tang 1 co chu HOI TRUONG', 900000, '62.4,64.5,64.5,64.5,64.5,228.9', "$(NhaSan 900000 0),$(NhaSan 930000 1),$(ChuTc 943000 13000 'HOI TRUONG'),$(ChuTc 943000 16000 "S\u00C2N KH\u1EA4U")"),
  @('san tang 1 co nhan SAN CHAO CO ma VNI + DIEN TICH', 1000000, '62.4,64.5,64.5,64.5,64.5', "$(NhaSan 1000000 0),$(NhaSan 1030000 1),$(ChuTc 1043000 13000 "SA\u00C2N CHA\u00D8O C\u00D4\u00D8"),$(ChuTc 1043000 15000 'DIEN TICH')"),
  @('am: hanh lang chu U co tuong + cua so nhin ra san', 1100000, '64.5,64.5,115.2', (NhaU 1100000 '' "$(TuongCs 1100000 2400 7600 2500 18600),$(TuongCs 1100000 23500 7600 23600 18600),$(TuongCs 1100000 2500 7600 23500 7700)")),
  @('am: phong ten THU VIEN giap san, hai dau la hanh lang ben', 1200000, '50.4,64.5,64.5', (NhaU 1200000 ",$(Hcn 'TUONG' 1202400 5200 1202500 7600),$(Hcn 'TUONG' 1223500 5200 1223600 7600),$(ChuTc 1213000 6400 'THU VIEN')")),
  @('am: hanh lang chu U, cua so 3 net deu', 1400000, '64.5,64.5,115.2', (NhaU 1400000 '' "$(TuongCs 1400000 2400 7600 2600 18600 @(0, 100, 200)),$(TuongCs 1400000 23400 7600 23600 18600 @(0, 100, 200)),$(TuongCs 1400000 2600 7600 23400 7800 @(0, 100, 200))")),
  @('am: kho khong ten cung co san, dung canh san', 1700000, '64.5,64.5,228.9', "$(NhaSan 1700000 0),$(Hcn 'TUONG' 1732000 7500 1732200 18800),$(Hcn 'TUONG' 1753200 7500 1753400 18800),$(Hcn 'TUONG' 1732200 7500 1753200 7700),$(Hcn 'TUONG' 1732200 18600 1753200 18800)"))
$opCo = $dsCo | ForEach-Object { $h = "[$($_[1] - 1000),-1000,$($_[1] + 60000),22000]"; "$($_[3]),{`"op`":`"rai_phong`",`"cach`":`"$(if ($_[4]) { $_[4] } else { 'khoi' })`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h}" }
# Am, cach mac dinh "tu": hanh lang vong kin quanh gieng troi (tuong + cua so): co vung 143,2 hoac co loi bao can_soat, khong duoc mat lang.
$dsVong = @(@('4 net', 1300000, @(0, 80, 120, 200), $false), @('3 net deu', 1500000, @(0, 100, 200), $false), @('khung RECTANG + 1 net', 1600000, @(100), $true),
  @('2,8 m, 3 net, cot 400, mang tuong hep canh cot (cach cu gop san voi hanh lang mot vung)', 1800000, (NhaU 1800000 '' "$(CotCs 1800000 2000 7200 24000 7400),$(CotCs 1800000 2000 23000 24000 23200),$(CotCs 1800000 2000 7200 2200 23200),$(CotCs 1800000 23800 7200 24000 23200)" 25200)))
# San tang tren (khung hop_tren, chi doc dau X) cung co san tang quet: khong ghi can_soat, dau soat ve sang do khong ai don.
$opCo = @($opCo) + @("$(NhaSan 1900000 0),$(NhaSan 1930000 1),{`"op`":`"rai_phong`",`"cach`":`"khoi`",`"ma`":`"BC_KHOI`",`"hop`":[1899000,-1000,1927000,22000],`"hop_tren`":[1929000,-1000,1957000,22000],`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":[1899000,-1000,1957000,22000]}") + @($dsVong | ForEach-Object { $x = $_[1]; $n = $_[2]; $kh = $_[3]; $h = "[$($x - 1000),-1000,$($x + 30000),27000]"
  "$(if ($_.Count -eq 3) { $n } else { NhaU $x '' "$(TuongCs $x 2000 7200 2200 17000 $n $kh),$(TuongCs $x 23800 7200 24000 17000 $n $kh),$(TuongCs $x 2200 7200 23800 7400 $n $kh),$(TuongCs $x 2200 16800 23800 17000 $n $kh)" 19000 }),{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h}" })
"{`"ops`":[$(@($opCo) -join ',')]}" | Set-Content -Encoding ascii "$T\co.json"
@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\co.dwg`"", 'OSMODE', '0', 'PCCC_SPEC', "$T\co.json", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kbco.scr"
$pco = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbco.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbco.out.txt"
if (-not $pco.WaitForExit(90000)) { Stop-Process -Id $pco.Id -Force; $pco.WaitForExit() }
$kco = DocKq 'co'
for ($i = 0; $i -lt $dsCo.Count; $i++) { $c = $dsCo[$i]; $m = @(if ($kco) { @($kco.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object }); $mm = @("$($c[2])".Split(',') | Where-Object { $_ })
  Kiem ($kco -and $m.Count -eq $mm.Count -and -not (0..9 | Where-Object { $_ -lt $mm.Count -and [Math]::Abs($m[$_] - [double]$mm[$_]) -gt 0.2 })) "Tuong tua cot, $($c[0]): vung '$($c[2])' (co: $($m -join ' | '); loi: $(@($kco.loi | ForEach-Object { $_.ly_do }) -join '; '))" }
$csCo = "$(if ($kco) { @($kco.rai)[7].can_soat })"
Kiem ($csCo -match '^228\.9@\S+ c\S+ng c\S+ s\S+n trong') "Tuong tua cot, san tang 1 coi la san cua tang khac: van bo, co dong can_soat (co: $csCo)"
$rTr = $(if ($kco) { @($kco.rai)[$dsCo.Count] })
Kiem ($rTr -and "$($rTr.dong)" -match 'c\S+ng s\S+n \S+ t\S+ng kh\S+c' -and "$($rTr.can_soat)" -notmatch '228\.9@') "Tuong tua cot, san o khung hop_tren: bo, khong ghi can_soat (co: $($rTr.can_soat); m2 $($rTr.m2 -join ' | '))"
for ($i = 0; $i -lt $dsVong.Count; $i++) { $c = $i - $dsVong.Count; $mv = @(if ($kco) { @($kco.doc)[$c].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } }); $csv = $(if ($kco -and "$(@($kco.rai)[$c].dong)" -match 'can_soat=(\d+)') { [int]$Matches[1] } else { 0 })
  Kiem (@($mv | Where-Object { [Math]::Abs($_ - 143.2) -le 0.3 }).Count -eq 1 -or $csv -gt 0) "Tuong tua cot, am: hanh lang vong kin quanh gieng troi, cua so $($dsVong[$i][0]), cach tu: co vung 143,2 hoac can_soat (co: $($mv -join ' | '); can_soat=$csv)" }
# Nguoi dung 23/12 "Khong rai" (L5 (a), phong_vung.md): quet MOT tang, o dau X lon khong co thang = khong vung, ca hai cach, moi he; bam diem trong o van ra vung.
#   1 o X 6 x 5 (lan can layer 0) giua sanh 16 x 12: khoet o; 2 o X = ca mat 8 x 6 canh phong 24 m2; 3 nhu 2 co 4 bac 1,2 m cach 0,3 trong o: giu vung; 4 nhu 3 chi 3 bac: bo; (700000) 7 bac dung ngoai o, dau bac cach mep o 60 mm (Karaoke 123 tang 2): giu vung; (800000) bac song song mep o, chi bac dau nam tren mep (Hoang Gia tang 5): bo;
#   5 nhu 2 co chu PHONG HOP: net cheo khac, giu phong; 6 nhu 2 co chu SANH: bo; 7 phong 12 x 6 o X 8 x 6 sat mot dau (o = 2/3 phong, phong rong hon 1,3 lan o): khoet, con 24 m2.
#   (900000, 1000000: nguoi soat 23/12) hanh lang 10 x 1,5 sat o X 10 x 6, lan can mot net, mat chung <= 1,3 lan o: bo o, giu hanh lang 15 m2, co hay khong chu HANH LANG; (1100000) phong vuong 12 x 12 co hai net chia giua
#   (dau CONG, khong phai dau X): giu tron 144 m2; (1200000) chu HOI TRUONG khong thuoc loai ten phong: van bo o, chu in kem trong [ ]; cuoi: o X co tam ngoai khung quet thi khong in.
#   (1300000 tro di, vong soat cuoi 23/12) dau X lech mep 0,1 mm (Region tru hong): hanh lang 15, nha ong 19,2 + 21,6, chu PHONG KHACH ngoai o khong giu o; hanh lang rong 1,0 m; hai o X hai ben hanh lang; tuong TUONG + bac trung net / bac chu nhat kin / mui bac 30 mm = co thang
#   (24/12 L5 (b): cach khoi cung ra mot vung tron o, truoc tach o theo bac kin / mui bac); dau X ve hai lan trung khit: in mot lan.
function NetOx($x0, $y0, $x1, $y1) { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$x0,$y0],[$x1,$y1]]}" }
function OxCheo($x0, $y0, $x1, $y1) { "$(NetOx $x0 $y0 $x1 $y1),$(NetOx $x0 $y1 $x1 $y0)" }
function OxMat($x) { "$(PhongTc $x 8000 6000),$(OxCheo $x 0 ($x + 8000) 6000),$(PhongTc ($x + 9000) 4000 6000)" }
function OxHl($x, $r = 1500, $e = 0) { "$(Hcn 'TUONG' ($x - 200) -200 ($x + 10200) (6200 + $r)),$(Hcn 'TUONG' $x 0 ($x + 10000) (6000 + $r)),$(NetOx $x 6000 ($x + 10000) 6000),$(OxCheo ($x + $e) $e ($x + 10000 + $e) (6000 + $e)),$(Hcn 'TUONG' ($x + 10800) -200 ($x + 15200) 6200),$(Hcn 'TUONG' ($x + 11000) 0 ($x + 15000) 6000)" }
function OxOng($x) { "$(Hcn 'TUONG' ($x - 200) -200 ($x + 5000) 13900),$(Hcn 'TUONG' $x 0 ($x + 4800) 4000),$(Hcn 'TUONG' $x 4200 ($x + 4800) 13700),$(NetOx $x 9200 ($x + 4800) 9200),$(OxCheo ($x + 0.1) 4200.1 ($x + 4800.1) 9200.1)" }
function OxMatT($x) { "$(Hcn 'TUONG' ($x - 200) -200 ($x + 8200) 6200),$(Hcn 'TUONG' $x 0 ($x + 8000) 6000),$(OxCheo $x 0 ($x + 8000) 6000),$(Hcn 'TUONG' ($x + 8800) -200 ($x + 13200) 6200),$(Hcn 'TUONG' ($x + 9000) 0 ($x + 13000) 6000)" }
function OxBac($x, $n) { (0..($n - 1) | ForEach-Object { NetOx ($x + 600) (1500 + 300 * $_) ($x + 1800) (1500 + 300 * $_) }) -join ',' }
function OxChu($x, $t) { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$($x + 4000),4500],`"t`":`"$t`",`"cao`":200,`"can`":`"giua`"}" }
$dsOx = @(  # ten, x0, cac m2 (tang dan), bo_o_x_lon, hinh
  @('giua sanh, khoet khoi sanh', 0, '162', '30(6x5)@8000,5500', "$(Hcn 'TUONG' -200 -200 16200 12200),$(Hcn 'TUONG' 0 0 16000 12000),$(NetOx 5000 3000 11000 3000),$(NetOx 11000 3000 11000 8000),$(NetOx 11000 8000 5000 8000),$(NetOx 5000 8000 5000 3000),$(OxCheo 5000 3000 11000 8000)"),
  @('bang ca mat', 100000, '24', '48(8x6)@104000,3000', (OxMat 100000)),
  @('co 4 bac thang: giu vung', 200000, '24,48', '', "$(OxMat 200000),$(OxBac 200000 4)"),
  @('thang 7 bac ke o qua lan can 60 mm: giu vung', 700000, '24,48', '', "$(OxMat 700000),$((0..6 | ForEach-Object { NetOx (700600 + 250 * $_) 6060 (700600 + 250 * $_) 7500 }) -join ',')"),
  @('thang 10 bac chi cham mep o bang dau hep: bo', 800000, '24', '48(8x6)@804000,3000', "$(OxMat 800000),$((0..9 | ForEach-Object { NetOx 803000 (6000 + 280 * $_) 804200 (6000 + 280 * $_) }) -join ',')"),
  @('chi 3 bac: khong phai thang', 300000, '24', '48(8x6)@304000,3000', "$(OxMat 300000),$(OxBac 300000 3)"),
  @('phong co ten bi net cheo: giu phong', 400000, '24,48', '', "$(OxMat 400000),$(OxChu 400000 'PHONG HOP')"),
  @('chu SANH khong phai ten phong', 500000, '24', '48(8x6)@504000,3000', "$(OxMat 500000),$(OxChu 500000 'SANH')"),
  @('phong dai hon o: giu phan ngoai o', 600000, '24', '48(8x6)@604000,3000', "$(Hcn '0' 599800 -200 612200 6200),$(Hcn '0' 600000 0 612000 6000),$(OxCheo 600000 0 608000 6000)"),
  @('hanh lang hep dinh o qua lan can mot net: giu hanh lang', 900000, '15,24', '60(10x6)@905000,3000', (OxHl 900000)),
  @('nhu tren, co chu HANH LANG', 1000000, '15,24', '60(10x6)@1005000,3000', "$(OxHl 1000000),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[1005000,6750],`"t`":`"HANH LANG`",`"cao`":200,`"can`":`"giua`"}"),
  @('hai net chia giua phong vuong (dau cong): giu tron phong', 1100000, '18,18,18,18,72', '', "$(Hcn 'TUONG' 1099800 -200 1112200 12200),$(Hcn 'TUONG' 1100000 0 1112000 12000),$(NetOx 1106000 0 1106000 12000),$(NetOx 1100000 6000 1112000 6000)"),
  @('chu HOI TRUONG', 1200000, '24', '48(8x6)@1204000,3000', "$(OxMat 1200000),$(OxChu 1200000 'HOI TRUONG')"),
  @('hanh lang 10 x 1,5, dau X lech mep 0,1 mm', 1300000, '15,24', '60(10x6)@1305000,3000', (OxHl 1300000 1500 0.1)),
  @('nha ong 4,8 m, dau X lech 0,1 mm: giu sanh', 1400000, '19.2,21.6', '24(4.8x5)@1402400,6700', (OxOng 1400000)),
  @('nhu tren, chu PHONG KHACH ngoai o: van bo o', 1500000, '19.2,21.6', '24(4.8x5)@1502400,6700', "$(OxOng 1500000),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[1502400,11450],`"t`":`"PHONG KHACH`",`"cao`":200,`"can`":`"giua`"}"),
  @('hanh lang rong 1,0 m sat o', 1600000, '10,24', '60(10x6)@1605000,3000', (OxHl 1600000 1000)),
  @('hai o X hai ben hanh lang 10 x 1,5: chi con hanh lang', 1700000, '15', '60(10x6)@1705000,3000;60(10x6)@1705000,10500', "$(Hcn 'TUONG' 1699800 -200 1710200 13700),$(Hcn 'TUONG' 1700000 0 1710000 13500),$(NetOx 1700000 6000 1710000 6000),$(NetOx 1700000 7500 1710000 7500),$(OxCheo 1700000 0 1710000 6000),$(OxCheo 1700000 7500 1710000 13500)"),
  @('tuong TUONG, 7 bac ve trung khit: giu vung', 1800000, '24,48', '', "$(OxMatT 1800000),$(OxBac 1800000 7),$(OxBac 1800000 7)"),
  @('tuong TUONG, 10 bac chu nhat kin: giu vung', 1900000, '24,48', '', "$(OxMatT 1900000),$((0..9 | ForEach-Object { Hcn '0' 1900600 (1500 + 300 * $_) 1901800 (1800 + 300 * $_) }) -join ',')"),
  @('tuong TUONG, 10 bac mui bac hai net cach 30 mm: giu vung', 2000000, '24,48', '', "$(OxMatT 2000000),$((0..9 | ForEach-Object { NetOx 2000600 (1500 + 300 * $_) 2001800 (1500 + 300 * $_); NetOx 2000600 (1530 + 300 * $_) 2001800 (1530 + 300 * $_) }) -join ',')"),
  @('dau X ve hai lan trung khit: in mot lan', 2100000, '24', '48(8x6)@2104000,3000', "$(OxMat 2100000),$(OxCheo 2100000 0 2108000 6000)"))
$opOx = foreach ($c in $dsOx) { $c[4]; $h = "[$($c[1] - 1000),-1000,$($c[1] + 20000),14000]"
  foreach ($k in 'khoi', 'cu') { "{`"op`":`"rai_phong`",`"cach`":`"$k`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_*`",`"hop`":$h}" } }
$opOx += foreach ($k in 'khoi', 'cu') { "{`"op`":`"rai_phong`",`"cach`":`"$k`",`"ma`":`"SPR_DAU_DOWN`",`"s`":3.6,`"hop`":[99000,-1000,120000,14000],`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":[99000,-1000,120000,14000]},{`"op`":`"xoa`",`"l`":`"PCCC_*`"}" }
$opOx += foreach ($k in 'khoi', 'cu') { "{`"op`":`"rai_phong`",`"cach`":`"$k`",`"ma`":`"BC_KHOI`",`"hop`":[107000,-1000,120000,14000],`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":[107000,-1000,120000,14000]},{`"op`":`"xoa`",`"l`":`"PCCC_*`"}" }
$opOx += '{"op":"vung_tu_dong","cach":"khoi","p":[[104000,1000]],"hop":[99000,-1000,120000,14000],"l":"V_OX"},{"op":"xoa","l":"V_OX"}'
"{`"ops`":[$($opOx -join ',')]}" | Set-Content -Encoding ascii "$T\ox.json"
# 27/12 O DAU X, HOP BAO CUA BLOCK (can ho ct1; OXMat lon, HopBao). Chay chung lan mo tren, ban ve nam trong block nhu ho so that: block ngoai tren layer 0, tuong + dau X trong block con tren layer KIENTRUC
#   (truoc 27/12 may tuong la layer truc nen TachOX khong co net tuong; nay co, nhung X ve lech, nam tren layer DTRUC, nen van phai nhan theo mat). Tuong dac 200: o trai 5 x 4,6 = 23, phong phai 4 x 4,6 = 18,4. X lech = mot dau thap hon goc 0,9 m, ve polyline 2 dinh.
#   Block co con XLINE: GeometricExtents nem loi, truoc 27/12 ca block bi bo im lang. Block chi co XLINE: doc nhu giao khung, in khong_hop_bao.
function OxPl($l, $kin, $p) { "(entmake (quote ((0 . `"LWPOLYLINE`") (100 . `"AcDbEntity`") (8 . `"$l`") (100 . `"AcDbPolyline`") (90 . $($p.Count / 2)) (70 . $kin) $((0..($p.Count / 2 - 1) | ForEach-Object { "(10 $($p[2 * $_]).0 $($p[2 * $_ + 1]).0)" }) -join ' '))))" }
function OxTx($x, $y, $t) { "(entmake (quote ((0 . `"TEXT`") (8 . `"CHU`") (10 $x.0 $y.0 0.0) (40 . 250.0) (1 . `"$t`"))))" }
function OxHc($x0, $y0, $x1, $y1) { OxPl 'NCAT' 1 @($x0, $y0, $x1, $y0, $x1, $y1, $x0, $y1) }
function OxKhoi($ten, $net) { @("(entmake (quote ((0 . `"BLOCK`") (2 . `"$ten`") (70 . 0) (10 0.0 0.0 0.0))))") + $net + '(entmake (quote ((0 . "ENDBLK"))))' }
function OxChen($ten, $lop, $x, $sx, $do) { "(entmake (list (quote (0 . `"INSERT`")) (quote (2 . `"$ten`")) (quote (8 . `"$lop`")) (quote (10 $x.0 0.0 0.0)) (quote (41 . $sx.0)) (cons 50 (* pi (/ $do 180.0)))))" }
# MLINE hai net rong $w, net dau di tu (x0, y0) toi (x1, y1), net sau lech ve ben trai huong di; entmake can handle cua kieu STANDARD
function OxMl($l, [int]$w, [int]$x0, [int]$y0, [int]$x1, [int]$y1) {
  $d = [Math]::Sqrt([Math]::Pow($x1 - $x0, 2) + [Math]::Pow($y1 - $y0, 2)); $u = @((($x1 - $x0) / $d), (($y1 - $y0) / $d)) | ForEach-Object { $_.ToString('0.0#####', [Globalization.CultureInfo]::InvariantCulture) }; $n = @(((-($y1 - $y0)) / $d), (($x1 - $x0) / $d)) | ForEach-Object { $_.ToString('0.0#####', [Globalization.CultureInfo]::InvariantCulture) }
  $dinh = @(@($x0, $y0), @($x1, $y1)) | ForEach-Object { "'(11 $($_[0]).0 $($_[1]).0 0.0) '(12 $($u[0]) $($u[1]) 0.0) '(13 $($n[0]) $($n[1]) 0.0) '(74 . 2) '(41 . 0.0) '(41 . 0.0) '(75 . 0) '(74 . 2) '(41 . $w.0) '(41 . 0.0) '(75 . 0)" }
  "(entmake (list '(0 . `"MLINE`") '(100 . `"AcDbEntity`") '(8 . `"$l`") '(100 . `"AcDbMline`") '(2 . `"STANDARD`") (cons 340 (cdr (assoc -1 (dictsearch (cdr (assoc -1 (dictsearch (namedobjdict) `"ACAD_MLINESTYLE`"))) `"STANDARD`")))) '(40 . $w.0) '(70 . 1) '(71 . 1) '(72 . 2) '(73 . 2) '(10 $x0.0 $y0.0 0.0) '(210 0.0 0.0 1.0) $($dinh -join ' ')))" }
$oxTuong = @((OxHc 5000 0 5200 4600), (OxHc 9200 0 9400 4600), (OxHc -200 4600 9400 4800)); $oxDay = OxHc -200 -200 9400 0
$oxLech = @((OxPl 'DTRUC' 0 @(0, 0, 5000, 3700)), (OxPl 'DTRUC' 0 @(0, 4600, 5000, 0)))
$oxCua = @((OxHc -200 -200 2000 0), (OxHc 2900 -200 9400 0), '(entmake (quote ((0 . "ARC") (8 . "CUA") (10 2000.0 -100.0 0.0) (40 . 900.0) (50 . 0.0) (51 . 1.5707963))))', '(entmake (quote ((0 . "LINE") (8 . "CUA") (10 2000.0 -100.0 0.0) (11 2000.0 800.0 0.0))))')
$oxGiuong = @((OxPl 'DTRUC' 0 @(0, 0, 1800, 2000)), (OxPl 'DTRUC' 0 @(0, 2000, 1800, 0)))
$oxXl = '(entmake (quote ((0 . "XLINE") (100 . "AcDbEntity") (8 . "DEFPOINTS") (100 . "AcDbXline") (10 0.0 9000.0 0.0) (11 1.0 0.0 0.0))))'
$dsOb = @(  # ten, x0, block, lat, xoay, m2, khuon dong in, khuon can_soat, cach (bo trong = tu chon)
  @('X lech, polyline', 3000000, 'OXLECH', 1, 0, '18.4', 'bo_o_x_lon=1 ', '^23@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: '), @('X lech, xoay 30 do', 3040000, 'OXLECH', 1, 30, '18.4', 'bo_o_x_lon=1 ', '^23@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: '), @('X lech, lat, xoay 90 do', 3080000, 'OXLECH', -1, 90, '18.4', 'bo_o_x_lon=1 ', '^23@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: '),
  @('X lech ma co cua co canh: giu phong, ghi can_soat', 3120000, 'OXCUA', 1, 0, '18.4,23', '', '^23@\S+ c\S+ hai n\S+t ch\S+o v\S+ c\S+a: '), @('hai net cheo cua giuong: giu phong', 3160000, 'OXGIUONG', 1, 0, '18.4,23', '', '^$'),
  @('X cham du bon goc, moi net tren layer KIENTRUC, co cua co canh: bo, ghi can_soat', 3440000, 'OXDU', 1, 0, '18.4', 'bo_o_x_lon=1 ', '^23@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: '),
  @('block co con XLINE, xoay 30 do: van doc, block chi co XLINE thi in khong_hop_bao', 3200000, 'OXXL', 1, 30, '18.4,23', 'khong_hop_bao=1 ', '^$'),
  @('hanh lang 1,2 m sau lan can mot net, dau X thut 50 mm: chi bo o X', 3280000, 'OXDAI', 1, 0, '9.6,15', 'bo_o_x_lon=1 m2=56\(', '^56@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: ', 'khoi'), @('nhu tren, lat, xoay 90 do', 3320000, 'OXDAI', -1, 90, '9.6,15', 'bo_o_x_lon=1 m2=56\(', '^56@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: ', 'khoi'),
  @('gach lat cheo ve net, phong khong cua co canh: giu phong', 3360000, 'OXGACH', 1, 0, '12.6,19.6', '', '^(?!.*hai n)'), @('X lech canh thang, quet mot tang: gop theo luat 8d, ghi can_soat', 3400000, 'OXTHANG', 1, 0, '16.2,22.8,23.8', 'khu_x_8d=', ' X v\S+ thang: '),
  # 29/12: cach cu cung nhan o X theo mat (truoc day chi khoi cung: van phong tang lung o X hinh thang 23,8 m2 con vung, khong dau soat)
  @('X lech, polyline', 3480000, 'OXLECH', 1, 0, '18.4', 'bo_o_x_lon=1 ', '^23@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: ', 'cu'), @('X lech, lat, xoay 90 do', 3520000, 'OXLECH', -1, 90, '18.4', 'bo_o_x_lon=1 ', '^23@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: ', 'cu'),
  @('o X hinh thang (tuong xien mot ben)', 3560000, 'OXVAT', 1, 0, '18.4', 'bo_o_x_lon=1 ', '^17.5@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: ', 'cu'), @('o X hinh thang (tuong xien mot ben)', 3600000, 'OXVAT', 1, 0, '18.4', 'bo_o_x_lon=1 ', '^17.5@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: '),
  @('vach MLINE 100 (truong hoc 29/12; layer VACH NGAN 30/12) ngan o 5 x 4,6 lam hai; MLINE tren layer ong nuoc, MLINE net dut tren layer TUONG KHUAT thi khong', 3720000, 'OXML', 1, 0, '9.2,13.3,18.4', '', '^(?!.*hai n)', 'khoi'), @('vach MLINE', 3760000, 'OXML', 1, 30, '9.2,13.3,18.4', '', '^(?!.*hai n)', 'cu'),
  @('X lech ma co cua co canh: giu phong, ghi can_soat', 3640000, 'OXCUA', 1, 0, '18.4,23', '', '^23@\S+ c\S+ hai n\S+t ch\S+o v\S+ c\S+a: ', 'cu'), @('hai net cheo cua giuong: giu phong', 3680000, 'OXGIUONG', 1, 0, '18.4,23', '', '^$', 'cu'),
  @('hanh lang co hoc hop gen canh WC, tuong hoc gay khuc 2,5 m nam giua cua can ho va cua WC (chung cu 29/12): hanh lang la vung rieng', 3800000, 'OXHOC', 1, 0, '15.6,17.6,17.6', '', '^$', 'khoi'), @('hoc hop gen canh WC, lat, xoay 90 do', 3840000, 'OXHOC', -1, 90, '15.6,17.6,17.6', '', '^$', 'khoi'),
  @('canh cua hai net 50 mo vao phong, hai net nguong noi canh, dau kia cham cua thu hai (san thuong chung cu 29/12): khong phai tuong, phong du 16,07 m2', 3880000, 'OXLA', 1, 0, '4.2,7.6,16.1', '', '^$', 'khoi'), @('buong dem 1,7 x 5,2 truoc hai WC, quay ba lavabo ngoai mep vung (nha hat 29/12): giu vung, bao phong canh WC', 3920000, 'OXDEM', 1, 0, '8.8,32.2', '', '^8\.8@\S+ ph\S+ng c\S+nh WC[^;]*$', 'cu'),
  @('nhu tren, vach voi sanh ve hai net 100', 3960000, 'OXDEMK', -1, 90, '8.8,31.7', '', '^8\.8@\S+ ph\S+ng c\S+nh WC[^;]*$', 'khoi'), @('nhu tren, trong buong dem co chu HANH LANG: khong bao', 5720000, 'OXDEMH', 1, 0, '8.8,32.2', '', '^(?!.*nh WC)', 'cu'), @('nhu tren, trong buong dem co so phong 301: khong bao', 5760000, 'OXDEMS', 1, 0, '8.8,32.2', '', '^(?!.*nh WC)', 'cu'),
  @('phong hop hai cua o goc hanh lang, tuong hai net gay khuc 3 m giua hai cua, mot canh cua ve hai net 50: dau canh khong bac cau ngang phong (30/12)', 5640000, 'OXHOP', 1, 0, '19.4,30', '', '^$', 'khoi'),
  @('hanh lang 5,4 m giua bon can ho, canh cua hai net 50, goc tuong chi con mau 150 truoc khuon cua (chung cu 30/12): dau ban le khong bac cau, o co ban le ngay dau tuong la cua, hanh lang la vung rieng', 5800000, 'OXBLE', 1, 0, '8,9,11,13.3,19.3,26.1,26.1', '', '^8@\S+ h\S+nh lang nh\S+ nhi\S+u c\S+a ph\S+ng[^;]*$'), @('nhu tren, lat, xoay 90 do', 5840000, 'OXBLE', -1, 90, '8,9,11,13.3,19.3,26.1,26.1', '', '^8@\S+ h\S+nh lang nh\S+ nhi\S+u c\S+a ph\S+ng[^;]*$'),
  @('hanh lang can ho rong deu 1,6 m, bay phong hop vach mot net canh do: cach cu thang ma no bo hanh lang, khoi cung nhan: van thanh vung', 5880000, 'OXBLEC', 1, 0, '9.4,11,11,13.9,13.9,26.1,26.1,39,39,39,39,39,39,39', '', '^9\.4@\S+ h\S+nh lang nh\S+ nhi\S+u c\S+a ph\S+ng[^;]*$'), @('nhu tren, lat, xoay 90 do', 5920000, 'OXBLEC', -1, 90, '9.4,11,11,13.9,13.9,26.1,26.1,39,39,39,39,39,39,39', '', '^9\.4@\S+ h\S+nh lang nh\S+ nhi\S+u c\S+a ph\S+ng[^;]*$'),
  @('phong ngu canh WC, ma cua 100 mm nen khoi cung mat loi vao: noi lai theo mat cua cach cu (chung cu 30/12)', 6040000, 'OXLOI', 1, 0, '19.2,39,39,39,39,39,39,39', '', '^19\.2@\S+ ph\S+ng c\S+nh WC[^;]*$'), @('nhu tren, lat, xoay 90 do', 6080000, 'OXLOI', -1, 90, '19.2,39,39,39,39,39,39,39', '', '^19\.2@\S+ ph\S+ng c\S+nh WC[^;]*$'),
  @('hinh nguoc: vach 100 va cua canh ngan loi vao voi phong ngu: khong lay them', 6200000, 'OXLOIV', 1, 0, '16.6,39,39,39,39,39,39,39', '', '^16\.6@\S+ ph\S+ng c\S+nh WC[^;]*$'),
  @('dau vach cat hanh lang 1,2 m, khuc cuoi truoc cua phong ngu bi khoi cung gop vao phong: hanh lang toi sat cua (chung cu 30/12)', 6120000, 'OXCUOI', 1, 0, '5.6,14.7,14.7,20,39,39,39,39,39,39,39', '', '(^|; )5\.6@\S+ h\S+nh lang nh\S+ nhi\S+u c\S+a'), @('nhu tren, lat, xoay 90 do', 6160000, 'OXCUOI', -1, 90, '5.6,14.7,14.7,20,39,39,39,39,39,39,39', '', '(^|; )5\.6@\S+ h\S+nh lang nh\S+ nhi\S+u c\S+a'),
  @('hinh nguoc: lo gia 0,7 m sau vach co cua, cach cu khong thay vach: khong lay lo gia', 6280000, 'OXLOIG', 1, 0, '16.6,39,39,39,39,39,39,39', '', '^16\.6@\S+ ph\S+ng c\S+nh WC[^;]*$'), @('hinh nguoc: hop ky thuat dau X net khuat o goc phong: van khoet', 6360000, 'OXLOIX', 1, 0, '15.9,39,39,39,39,39,39,39', '', '^15\.9@\S+ ph\S+ng c\S+nh WC[^;]*$'),
  @('hinh nguoc: hop gen o dau kia hanh lang, cach cu khong thay vach hop: lay khuc cuoi, khong lay hop', 6440000, 'OXCUOIG', 1, 0, '5.2,14.7,14.7,20,39,39,39,39,39,39,39', '', '(^|; )5\.2@\S+ h\S+nh lang nh\S+ nhi\S+u c\S+a'),
  @('hinh nguoc: dau tuong hop ky thuat cat hanh lang 1,65 m, cua phong ben ban le cach dau tuong do 60, canh mo dung ngang hanh lang: khong phai cua cua mieng, khuc giua van noi lai', 5960000, 'OXMIENG', 1, 0, '12.8,12.8,22.7,28', '', '^28@\S+ kh\S+c h\S+nh lang b[^;]*$'), @('nhu tren, lat, xoay 90 do', 6000000, 'OXMIENG', -1, 90, '12.8,12.8,22.7,28', '', '^28@\S+ kh\S+c h\S+nh lang b[^;]*$'),
  @('X cham du bon goc, moi net tren layer KIENTRUC, co cua co canh: bo, ghi can_soat (30/12: cach cu bo im lang)', 5680000, 'OXDU', 1, 0, '18.4', 'bo_o_x_lon=1 ', '^23@\S+ c\S+ hai n\S+t ch\S+o, \S+ b\S+: ', 'cu'))
# canh 1,0 m, dong theo +y (dung) hay +x, mo ve phia con lai
function OxCanh([int]$x, [int]$y, $dung) { "(entmake (quote ((0 . `"ARC`") (8 . `"CUA`") (10 $x.0 $y.0 0.0) (40 . 1000.0) (50 . 0.0) (51 . 1.5707963))))"; "(entmake (quote ((0 . `"LINE`") (8 . `"CUA`") (10 $x.0 $y.0 0.0) $(if ($dung) { "(11 $($x + 1000).0 $y.0 0.0)" } else { "(11 $x.0 $($y + 1000).0 0.0)" }))))" }
# hai can ho 4,9 x 3,6, hai WC 1,45 x 2,46 o giua, hanh lang 13 x 1,2 phia tren; hoc hop gen rong 1,8 sau 0,83 mo ra hanh lang, tuong hoc ve bang net roi, doi xung qua x = 1500. Con hut 1,5 m2 long hoc: hoc co hai hoc con canh hop gen nen Hoc8b chua nhap vao hanh lang (dung luat la 17,1)
function OxCg([int]$x, [int]$y, [int]$r, $a0, $a1) { "(entmake (list (quote (0 . `"ARC`")) (quote (8 . `"CUA`")) (quote (10 $x.0 $y.0 0.0)) (quote (40 . $r.0)) (cons 50 (* pi $a0)) (cons 51 (* pi $a1))))" }
$oxHoc = @((OxHc -5200 4900 8200 5100), (OxHc -5200 -200 -5000 4900), (OxHc 8000 -200 8200 4900), (OxHc -5000 -200 8000 0), (OxHc -5000 3600 -1200 3700), (OxHc 4200 3600 8000 3700), (OxHc -100 0 0 1660), (OxHc 3000 0 3100 1660), (OxHc 1450 0 1550 2460)) +
  @(foreach ($s in 1, -1) { foreach ($d in @((-300, 3600, 500, 3600), (-300, 3700, 600, 3700), (-300, 3600, -300, 3700), (500, 2560, 500, 3600), (600, 2460, 600, 3700), (-100, 2560, 500, 2560), (-100, 2360, 0, 2360), (0, 2360, 0, 2460), (-100, 2360, -100, 2560), (0, 2460, 1450, 2460), (1000, 2460, 1000, 2820))) {
      $q = if ($s -eq 1) { $d } else { @((3000 - $d[0]), $d[1], (3000 - $d[2]), $d[3]) }; OxPl 'TUONG' 0 $q } }) +
  @((OxPl 'TUONG' 0 @(1000, 2820, 2000, 2820)), (OxPl 'TUONG' 1 @(1050, 2560, 1950, 2560, 1950, 2760, 1050, 2760)), (OxPl '0' 0 @(600, 2870, 2400, 2870))) +
  @((OxCg -300 3600 900 1.0 1.5), (OxPl 'CUA' 0 @(-300, 3600, -300, 2700)), (OxCg 3300 3600 900 1.5 2.0), (OxPl 'CUA' 0 @(3300, 3600, 3300, 2700)), (OxCg 0 2360 700 1.5 2.0), (OxPl 'CUA' 0 @(0, 2360, 700, 2360)), (OxCg 3000 2360 700 1.0 1.5), (OxPl 'CUA' 0 @(3000, 2360, 2300, 2360))) +
  @(foreach ($c in @(500, 'WC'), @(2100, 'WC'), @(-3500, 'PHONG NGU'), @(5000, 'PHONG NGU')) { "(entmake (quote ((0 . `"TEXT`") (8 . `"CHU`") (10 $($c[0]).0 1000.0 0.0) (40 . 250.0) (1 . `"$($c[1])`"))))" })
$oxLa = @((OxHc -3200 2518 4300 2718), (OxHc -3200 -1700 4300 -1500), (OxHc -3200 -1500 -3000 2518), (OxHc 4100 -1500 4300 2518), (OxHc 0 -1500 100 -20), (OxHc 0 970 100 2518), (OxHc -3000 -100 -900 0)) +
  @((OxCg -50 -100 850 1.0 1.5), (OxPl 'CUA' 0 @(-50, -100, -50, -950)), (OxCg 100 900 850 1.5 2.0), (OxPl 'CUA' 1 @(100, 850, 950, 850, 950, 900, 100, 900)), (OxPl 'CUA' 0 @(0, 50, 0, 900)), (OxPl 'CUA' 0 @(100, 50, 100, 900))) +
  @(foreach ($c in @(-2500, 1200, 'PHONG KHACH'), @(1500, 1500, 'PHONG NGU'), @(-2500, -900, 'KHO')) { "(entmake (quote ((0 . `"TEXT`") (8 . `"CHU`") (10 $($c[0]).0 $($c[1]).0 0.0) (40 . 250.0) (1 . `"$($c[2])`"))))" })
function OxEl([int]$x, [int]$y, [int]$r, $tl) { "(entmake (quote ((0 . `"ELLIPSE`") (100 . `"AcDbEntity`") (8 . `"0`") (100 . `"AcDbEllipse`") (10 $x.0 $y.0 0.0) (11 0.0 $r.0 0.0) (40 . $tl) (41 . 0.0) (42 . 6.2831853))))" }
$oxDem = @((OxHc -6400 5200 6200 5400), (OxHc -6400 -200 6200 0), (OxHc -6400 0 -6200 5200), (OxHc 6000 0 6200 5200), (OxPl 'TUONG' 0 @(0, 0, 0, 2000)), (OxPl 'TUONG' 0 @(0, 3500, 0, 5200)), (OxHc 1700 0 1800 200), (OxHc 1700 1000 1800 1450), (OxHc 1800 1350 2400 1450),
  (OxHc 2300 1450 2400 3850), (OxHc 1800 3850 2400 3950), (OxHc 1700 3850 1800 4200), (OxHc 1700 5000 1800 5200), (OxHc 2400 2600 6000 2700)) +
  @((OxPl '0' 1 @(1700, 1450, 2300, 1450, 2300, 3850, 1700, 3850)), (OxCg 1800 200 800 0.0 0.5), (OxPl 'CUA' 0 @(1800, 200, 2600, 200)), (OxCg 1800 5000 800 1.5 2.0), (OxPl 'CUA' 0 @(1800, 5000, 2600, 5000))) +
  @(foreach ($y in 1850, 2650, 3450) { (OxEl 2000 $y 250 0.8), (OxEl 2020 $y 180 0.72222); "(entmake (quote ((0 . `"CIRCLE`") (8 . `"0`") (10 2020.0 $y.0 0.0) (40 . 25.0))))" }) +
  @(foreach ($c in @(-4000, 2500, 'SANH'), @(3500, 1000, 'WC NAM'), @(3500, 4000, 'WC NU')) { "(entmake (quote ((0 . `"TEXT`") (8 . `"CHU`") (10 $($c[0]).0 $($c[1]).0 0.0) (40 . 250.0) (1 . `"$($c[2])`"))))" })
$oxHop = @((OxHc -200 -200 0 6900), (OxHc 0 -200 7900 0), (OxHc 7700 0 7900 6900), (OxHc 0 6700 7700 6900), (OxHc 0 5000 2600 5200), (OxHc 6000 0 6200 3600)) +
  @(foreach ($d in @((3500, 5000, 6000, 5000), (6000, 5000, 6000, 4500), (3500, 5200, 6200, 5200), (6200, 5200, 6200, 4500), (3500, 5000, 3500, 5200), (6000, 4500, 6200, 4500))) { OxPl 'TUONG' 0 $d }) +
  @((OxCg 3500 5000 900 1.0 1.5), (OxPl 'CUA' 1 @(3500, 5000, 3500, 4100, 3450, 4100, 3450, 5000)), (OxCg 6000 4500 900 1.0 1.5), (OxPl 'CUA' 0 @(6000, 4500, 5100, 4500))) +
  @(foreach ($c in @(1500, 2500, 'PHONG HOP'), @(2000, 5900, 'HANH LANG')) { "(entmake (quote ((0 . `"TEXT`") (8 . `"CHU`") (10 $($c[0]).0 $($c[1]).0 0.0) (40 . 250.0) (1 . `"$($c[2])`"))))" })
# hanh lang 5,4 m, trai rong 1,6, phai rong 1,2 (tuong 200 dung o khac), hai can ho o hai dau, hai can duoi: cua 0,85 giua khuon 50, canh hai net, ban le o phia tuong dai; ben kia cua goc tuong chi con mau 150 x 100.
# Can duoi hut 0,6 m2 o goc mo cua (canh hai net thanh khoi, cau 1,1 m chan goc do)
# OXBLE: tran hanh lang co khac, khoi cung cung bo vi hep. OXBLEC: khong khac, khoi cung nhan; bay phong 6,5 x 6 vach MOT net (khoi cung khong coi la tuong) de cach cu thang
function OxBle($tuong, [int]$tran) { $tuong + $oxBleHai[$tran] }
$oxBleTuong = @((OxHc -5200 4600 10800 4800), (OxHc -5200 -3200 -5000 4600), (OxHc 10600 -3200 10800 4600), (OxHc -5000 -3200 10600 -3000), (OxHc 2750 -3000 2850 900), (OxHc 1900 900 3700 1000), (OxHc 2000 2200 2200 4600), (OxHc 2200 2200 10600 2300), (OxHc -5000 2600 2000 2700))
$oxBleHai = @{}; foreach ($tran in 2200, 2600) { $oxBleHai[$tran] = @(foreach ($s in 1, -1) {
      foreach ($d in @((0, 2000, 100, $(if ($s -eq 1) { 2600 } else { $tran })), (0, 400, 100, 1150), (-5000, 300, 100, 400), (150, 500, 650, 900))) { if ($s -eq 1) { OxHc $d[0] $d[1] $d[2] $d[3] } else { OxHc (5600 - $d[2]) $d[1] (5600 - $d[0]) $d[3] } }
      foreach ($d in @((100, 400, 700, 400), (700, 400, 700, 1000), (700, 1000, 950, 1000), (100, 300, 800, 300), (800, 300, 800, 900), (800, 900, 950, 900), (950, 900, 950, 1000), (950, 900, 1000, 900), (1000, 900, 1000, 1000), (1000, 1000, 950, 1000), (1900, 900, 1850, 900), (1850, 900, 1850, 1000), (1850, 1000, 1900, 1000))) {
        OxPl 'TUONG' 0 $(if ($s -eq 1) { $d } else { @((5600 - $d[0]), $d[1], (5600 - $d[2]), $d[3]) }) }
      if ($s -eq 1) { OxCg 0 2000 850 1.0 1.5; OxPl 'CUA' 0 @(0, 2000, -850, 2000); OxCg 1850 900 850 1.0 1.5; OxPl 'CUA' 1 @(1850, 900, 1850, 50, 1800, 50, 1800, 900) }
      else { OxCg 5600 2000 850 1.5 2.0; OxPl 'CUA' 0 @(5600, 2000, 6450, 2000); OxCg 3750 900 850 1.5 2.0; OxPl 'CUA' 1 @(3750, 900, 3750, 50, 3800, 50, 3800, 900) } }) +
  @(foreach ($c in @(-3500, 1300, 'PHONG NGU'), @(7500, 1300, 'PHONG NGU'), @(-2500, -1500, 'PHONG KHACH'), @(6900, -1500, 'PHONG KHACH'), @(-2500, 3700, 'KHO'), @(6000, 3700, 'KHO')) { OxTx $c[0] $c[1] $c[2] }) }
$oxBle = OxBle $oxBleTuong 2200
$oxBleC = OxBle @((OxHc -5200 2600 10800 2800), (OxHc -5200 -3200 -5000 2600), (OxHc 10600 -3200 10800 2600), (OxHc -5000 -3200 10600 -3000), (OxHc 2750 -3000 2850 900), (OxHc 1900 900 3700 1000), (OxHc -5200 4600 10800 4800), (OxHc -5200 2800 -5000 4600), (OxHc 10600 2800 10800 4600), (OxHc 2700 2800 2900 4600)) 2600
$oxHopC = foreach ($x0 in 5880000, 5920000, 6040000, 6080000, 6120000, 6160000, 6200000, 6280000, 6360000, 6440000) { foreach ($c in @(-13000, 6500), @(-6500, 6500), @(0, 6500), @(6500, 6500), @(-13000, -12500), @(-6500, -12500), @(0, -12500)) { if ($x0 % 80000) { $x = $x0 + $c[0]; $y = $c[1] } else { $x = $x0 + $c[1]; $y = $c[0] }
    OxPl 'TUONG' 0 @($x, $y, ($x + 6500), $y, ($x + 6500), ($y + 6000), $x, ($y + 6000), $x, ($y + 2900)); OxPl 'TUONG' 0 @($x, ($y + 2000), $x, $y); OxCg $x ($y + 2000) 900 0.0 0.5; OxPl 'CUA' 0 @($x, ($y + 2000), ($x + 900), ($y + 2000)); OxTx ($x + 2500) ($y + 3500) 'PHONG HOP' } }
# OXLOI: phong ngu chu L, loi vao 1,05 x 2,0 m canh WC, ma cua 100 mm khong thanh khoi nen khoi cung mat loi vao; OXLOIV: vach 100 va cua ngan loi vao. OXCUOI: dau vach cat hanh lang 1,2 m, khuc cuoi truoc cua phong ngu bi gop vao phong
# Cach cu khong thay vach layer NCAT nen mat cua no lon hon phong: OXLOIG lo gia 0,7 m sau vach co cua, OXLOIX hop dau X net khuat 0,8 x 0,9 (cach cu chua khoet), OXCUOIG hop gen o dau kia hanh lang
$oxLoi = @(@(-702, -82, -602, -32), @(-702, -982, -602, -932), @(-502, 868, -452, 968), @(248, 868, 298, 968), @(-602, -932, 248, -882), @(248, 968, 198, 1668) | ForEach-Object { OxPl 'CUA' 1 @($_[0], $_[1], $_[2], $_[1], $_[2], $_[3], $_[0], $_[3]) }) +
  @((OxPl 'TUONG' 0 @(4048, 1000, 4148, 1000, 4148, -1832, -102, -1832, -102, -1232, -4100, -1232, -4100, 168, -1552, 168, -1552, 868, -1752, 868, -1752, 3028, 4148, 3028, 4148, 1900, 4048, 1900)), (OxPl 'TUONG' 0 @(-602, -982, -702, -982, -702, -1132, -4000, -1132, -4000, 68, -702, 68, -702, -32, -602, -32, -602, 168, -1202, 168, -1202, 868, -502, 868, -502, 968, -1552, 968, -1552, 2828, 348, 2828, 348, 968, 298, 968, 298, 868, 448, 868, 448, 2828, 4048, 2828, 4048, 1900)), (OxPl 'TUONG' 0 @(4048, 1000, 4048, -1732, -2, -1732, -2, -1132, -602, -1132, -602, -982)), (OxPl 'TUONG' 0 @(4148, -200, 5548, -200, 5548, 3028, 4148, 3028)), (OxPl 'TUONG' 0 @(4148, -100, 5448, -100, 5448, 2928, 4148, 2928)), (OxPl 'CUA' 0 @(4148, 1900, 5048, 1900)), (OxPl 'TUONG' 0 @(-3800, -1132, -3800, 68)), (OxPl 'TUONG' 0 @(-3550, -1132, -3550, 68)), (OxPl 'TUONG' 0 @(-3300, -1132, -3300, 68)), (OxPl 'TUONG' 0 @(-3050, -1132, -3050, 68)), (OxPl 'TUONG' 0 @(-2800, -1132, -2800, 68)), (OxPl 'TUONG' 0 @(-2550, -1132, -2550, 68)), (OxPl 'TUONG' 0 @(-2300, -1132, -2300, 68)), (OxPl 'TUONG' 0 @(-2050, -1132, -2050, 68)), (OxPl 'TUONG' 0 @(-1800, -1132, -1800, 68)), (OxPl 'TUONG' 0 @(-1550, -1132, -1550, 68)), (OxPl 'TUONG' 0 @(-1300, -1132, -1300, 68)), (OxCg 4148 1900 900 1.5 2.0), (OxTx 4350 300 'BAN CONG'), (OxCg -602 -932 850 0.0 0.5), (OxCg 248 968 700 0.5 1.0), (OxTx -900 1900 'WC'), (OxTx -3300 -500 'THANG BO'))
$oxLoiV = $oxLoi + @((OxPl 'TUONG' 0 @(348, 868, 348, -82, 448, -82, 448, 868)), (OxPl 'TUONG' 0 @(348, -1732, 348, -932, 448, -932, 448, -1732)), (OxPl 'CUA' 0 @(448, -932, 1298, -932)), (OxCg 448 -932 850 0.0 0.5))
$oxCuoi = @(@(-2935, -3382, -2885, -2532), @(-2985, -2532, -2935, -2432), @(-2085, -2532, -2035, -2432), @(-1952, -1132, -1902, -232), @(-2852, -1232, -2802, -1132), @(-1902, -1232, -1852, -1132), @(-702, -1382, -602, -1332), @(-702, -2282, -602, -2232), @(-602, -2232, 248, -2182) | ForEach-Object { OxPl 'CUA' 1 @($_[0], $_[1], $_[2], $_[1], $_[2], $_[3], $_[0], $_[3]) }) +
  @((OxPl 'TUONG' 1 @(-5600, -1232, -2852, -1232, -2852, -1082, -5600, -1082)), (OxPl 'TUONG' 1 @(-1852, -1232, -1752, -1232, -1752, -1082, -1852, -1082)), (OxPl 'TUONG' 1 @(-1752, -1232, -1552, -1232, -1552, 1728, -1752, 1728)), (OxPl 'TUONG' 1 @(-5000, -1082, -4850, -1082, -4850, 1728, -5000, 1728)), (OxPl 'TUONG' 1 @(-4850, 1528, -1752, 1528, -1752, 1728, -4850, 1728)), (OxPl 'TUONG' 1 @(-8200, -2532, -5300, -2532, -5300, -2432, -8200, -2432)), (OxPl 'TUONG' 1 @(-4450, -2532, -2985, -2532, -2985, -2432, -4450, -2432)), (OxPl 'TUONG' 1 @(-5600, -2432, -5400, -2432, -5400, -1232, -5600, -1232)), (OxPl 'TUONG' 1 @(-8200, -6500, -8000, -6500, -8000, -2532, -8200, -2532)), (OxPl 'TUONG' 1 @(-8000, -6500, 98, -6500, 98, -6300, -8000, -6300)), (OxPl 'TUONG' 1 @(-4100, -6300, -4000, -6300, -4000, -2532, -4100, -2532)), (OxPl 'TUONG' 1 @(-102, -6300, 98, -6300, 98, -2532, -102, -2532)), (OxPl 'TUONG' 1 @(-2035, -2532, 4148, -2532, 4148, -2432, -2035, -2432)), (OxPl 'TUONG' 1 @(4048, -2432, 4148, -2432, 4148, 1528, 4048, 1528)), (OxPl 'TUONG' 1 @(-1552, 1528, 4148, 1528, 4148, 1728, -1552, 1728)), (OxPl 'CUA' 0 @(-5300, -2532, -5300, -3382)), (OxPl 'TUONG' 0 @(-4700, -1082, -4700, 1528)), (OxPl 'TUONG' 0 @(-4450, -1082, -4450, 1528)), (OxPl 'TUONG' 0 @(-4200, -1082, -4200, 1528)), (OxPl 'TUONG' 0 @(-3950, -1082, -3950, 1528)), (OxPl 'TUONG' 0 @(-3700, -1082, -3700, 1528)), (OxPl 'TUONG' 0 @(-3450, -1082, -3450, 1528)), (OxPl 'TUONG' 0 @(-3200, -1082, -3200, 1528)), (OxPl 'TUONG' 0 @(-2950, -1082, -2950, 1528)), (OxPl 'TUONG' 0 @(-1552, -1232, -702, -1232, -702, -1332, -602, -1332, -602, -1132, -1202, -1132, -1202, 1528)), (OxPl 'TUONG' 0 @(-702, -2432, -702, -2282, -602, -2282, -602, -2432)), (OxCg -5300 -2532 850 1.5 2.0), (OxCg -2935 -2532 850 1.5 2.0), (OxCg -1902 -1132 900 0.5 1.0), (OxTx -4600 1000 'THANG BO'), (OxTx -7500 -4800 'PHONG KHACH'), (OxTx -3700 -4800 'PHONG KHACH'), (OxTx 1200 -300 'PHONG NGU'), (OxCg -602 -2232 850 0.0 0.5))
$oxLoiG = @($oxLoiV | Where-Object { $_ -notmatch '4148\.0 -1832|4048\.0 -1732' }) + @((OxPl 'TUONG' 0 @(4048, 1000, 4148, 1000, 4148, -2632, 900, -2632, 900, -1832, -102, -1832, -102, -1232, -4100, -1232, -4100, 168, -1552, 168, -1552, 868, -1752, 868, -1752, 3028, 4148, 3028, 4148, 1900, 4048, 1900)), (OxPl 'TUONG' 0 @(4048, 1000, 4048, -2532, 1000, -2532, 1000, -1732, -2, -1732, -2, -1132, -602, -1132, -602, -982)), (OxHc 1000 -1832 2100 -1732), (OxHc 3000 -1832 4048 -1732), (OxCg 2100 -1732 900 0.0 0.5), (OxPl 'CUA' 0 @(2100, -1732, 2100, -832)))
$oxLoiX = $oxLoiV + @((OxPl 'NETKHUAT' 1 @(3248, -1732, 4048, -1732, 4048, -832, 3248, -832)), (OxPl 'NETKHUAT' 0 @(3248, -1732, 4048, -832)), (OxPl 'NETKHUAT' 0 @(3248, -832, 4048, -1732)))
$oxCuoiG = $oxCuoi + @((OxHc -5400 -1732 -4500 -1632), (OxHc -4600 -1632 -4500 -1232), (OxTx -5300 -1550 'GEN'))
$oxMieng = @(@(-200, -200, 2000, 0), @(2900, -200, 9460, 0), @(10310, -200, 12000, 0), @(12900, -200, 15700, 0), @(-200, -3500, 4200, -3400), @(11300, -3500, 15700, -3400), @(-200, -3400, 0, -200), @(4000, -3400, 4200, -200), @(11300, -3400, 11500, -200), @(15500, -3400, 15700, -200), @(-200, 0, 0, 1650), @(15500, 0, 15700, 1860), @(-200, 1650, 6200, 1850), @(6100, 1850, 6200, 2390), @(9400, 1860, 15700, 2060), @(9400, 2060, 9500, 2390), @(6200, 2190, 9400, 2390), @(6900, 1650, 7000, 2190), @(7700, 1650, 7800, 2190), @(8500, 1650, 8600, 2190), @(9300, 1650, 9400, 2190) | ForEach-Object { OxHc ($_[0] - 7700) $_[1] ($_[2] - 7700) $_[3] }) +
  @((OxPl 'TUONG' 0 @(-1500, 1650, 1600, 1650)), (OxCg 1760 0 850 0.0 0.5), (OxPl 'CUA' 0 @(1760, 0, 1760, 850)), (OxTx -6700 -1700 'KHO'), (OxTx 6300 -1700 'KHO'))
$oxDai = @((OxHc -200 -200 0 7000), (OxHc 8000 -200 8200 8400), (OxHc 0 -200 8000 0), (OxHc -200 8200 8000 8400), (OxHc -2200 -200 -2000 2000), (OxHc -2200 3000 -2000 8400), (OxHc -2000 -200 -200 0), (OxHc -2000 8200 -200 8400)) + (OxCanh -2100 2000 $true) +
  (OxPl 'LANCAN' 0 @(0, 7000, 8000, 7000)) + (OxPl 'DTRUC' 0 @(50, 50, 7950, 6950)) + (OxPl 'DTRUC' 0 @(50, 6950, 7950, 50))
$oxGach = @((OxHc -200 -3200 0 4800), (OxHc 4200 -3200 4400 4800), (OxHc 0 4600 4200 4800), (OxHc 0 -200 1000 0), (OxHc 2200 -200 4200 0), (OxHc -200 -3400 1000 -3200), (OxHc 2000 -3400 4400 -3200)) + (OxCanh 1000 -3300) +
  @(for ($c = -4463; $c -lt 4200; $c += 600) { $a = @([Math]::Max(0, $c), [Math]::Max(0, -$c), [Math]::Min(4200, 4600 + $c), [Math]::Min(4600, 4200 - $c)); if ($a[2] - $a[0] -gt 50) { OxPl 'GACH' 0 $a } }) +
  @(for ($c = 400; $c -lt 8800; $c += 600) { $a = @([Math]::Max(0, $c - 4600), [Math]::Min(4600, $c), [Math]::Min(4200, $c), [Math]::Max(0, $c - 4200)); if ($a[2] - $a[0] -gt 50) { OxPl 'GACH' 0 $a } })
# hanh lang 9,2 x 1,8 co khac 0,2 m o dau trai (be day tuong buong thang), LamGon bo khac: 9,0 x 1,8 = 16,2
$oxThang = @((OxHc -200 5300 9200 5500), (OxHc -200 -200 0 5300), (OxHc 4500 -200 4700 5300), (OxHc 0 -200 3400 0), (OxHc 4400 -200 4500 0), (OxHc -200 -2200 9200 -2000), (OxHc -400 -2200 -200 -1600), (OxHc -400 -600 -200 -200), (OxHc 9000 -2000 9200 5300), (OxHc 4700 -200 6000 0), (OxHc 7000 -200 9000 0)) +
  (OxCanh 3400 -100) + (OxCanh 6000 -100) + (OxCanh -300 -1600 $true) + (OxPl 'LANCAN' 1 @(2100, 0, 2160, 0, 2160, 5300, 2100, 5300)) + (OxPl 'LANCAN' 1 @(3300, 1400, 3360, 1400, 3360, 4100, 3300, 4100)) + (OxPl 'THANG' 0 @(2700, 1500, 2700, 4300)) +
  @(0..9 | ForEach-Object { $y = 1500 + 280 * $_; OxPl 'THANG' 0 @(2160, $y, 3300, $y); OxPl 'THANG' 0 @(3360, $y, 4500, $y) }) + (OxPl 'DTRUC' 0 @(0, 0, 2070, 5000)) + (OxPl 'DTRUC' 0 @(20, 5290, 1870, 150))
$oxLop = '(entmake (quote ((0 . "LTYPE") (100 . "AcDbSymbolTableRecord") (100 . "AcDbLinetypeTableRecord") (2 . "OXKHUAT") (70 . 0) (3 . "Khuat") (72 . 65) (73 . 2) (40 . 300.0) (49 . 200.0) (74 . 0) (49 . -100.0) (74 . 0))))',
  '(entmake (quote ((0 . "LAYER") (100 . "AcDbSymbolTableRecord") (100 . "AcDbLayerTableRecord") (2 . "TUONG KHUAT") (70 . 0) (62 . 8) (6 . "OXKHUAT"))))',
  '(entmake (quote ((0 . "LAYER") (100 . "AcDbSymbolTableRecord") (100 . "AcDbLayerTableRecord") (2 . "NETKHUAT") (70 . 0) (62 . 8) (6 . "OXKHUAT"))))'
$lspOb = @($oxLop) + @(@('OXLECH', $oxLech), @('OXGIUONG', $oxGiuong) | ForEach-Object { (OxKhoi "$($_[0])R" ($oxTuong + $oxDay + $_[1])); (OxKhoi $_[0] @((OxHc -200 0 0 4600), (OxChen "$($_[0])R" 'KIENTRUC' 0 1 0))) }) +
  (OxKhoi 'OXCUAR' ($oxTuong + $oxCua + $oxLech)) + (OxKhoi 'OXCUA' @((OxHc -200 0 0 4600), (OxChen 'OXCUAR' 'KIENTRUC' 0 1 0))) + (OxKhoi 'OXDU' ($oxTuong + $oxCua + (OxHc -200 0 0 4600) + (OxPl 'KIENTRUC' 0 @(0, 0, 5000, 4600)) + (OxPl 'KIENTRUC' 0 @(0, 4600, 5000, 0)))) + (OxKhoi 'OXXL' ($oxTuong + $oxDay + (OxHc -200 0 0 4600) + $oxXl)) + (OxKhoi 'OXCHIXL' @($oxXl)) +
  (OxKhoi 'OXVAT' ($oxTuong + $oxDay + (OxPl 'NCAT' 1 @(2400, 0, 0, 4600, -220, 4600, 2180, 0)) + (OxPl 'DTRUC' 0 @(2400, 0, 5000, 4600)) + (OxPl 'DTRUC' 0 @(5000, 0, 0, 4600)))) +
  (OxKhoi 'OXML' ($oxTuong + $oxDay + (OxHc -200 0 0 4600) + (OxMl 'VACH NGAN' 100 2100 0 2100 4600) + (OxMl 'TUONG KHUAT' 100 8200 0 8200 4600) + '(entmake (quote ((0 . "TEXT") (8 . "CHU") (10 300.0 2300.0 0.0) (40 . 250.0) (1 . "KHO"))))' + (OxMl 'ONG NUOC' 100 7200 0 7200 4600))) +
  (OxKhoi 'OXHOC' $oxHoc) + (OxKhoi 'OXLA' $oxLa) + (OxKhoi 'OXDEM' $oxDem) + (OxKhoi 'OXDEMK' (@($oxDem | Where-Object { $_ -notmatch '"TUONG"' }) + (OxHc -100 0 0 2000) + (OxHc -100 3500 0 5200))) + (OxKhoi 'OXBLE' $oxBle) + (OxKhoi 'OXBLEC' $oxBleC) + @($oxHopC) + (OxKhoi 'OXLOI' $oxLoi) + (OxKhoi 'OXLOIV' $oxLoiV) + (OxKhoi 'OXCUOI' $oxCuoi) + (OxKhoi 'OXLOIG' $oxLoiG) + (OxKhoi 'OXLOIX' $oxLoiX) + (OxKhoi 'OXCUOIG' $oxCuoiG) + (OxKhoi 'OXMIENG' $oxMieng) + (OxKhoi 'OXHOP' $oxHop) + @(@('OXDEMH', 'HANH LANG', 100), @('OXDEMS', '301', 600) | ForEach-Object { OxKhoi $_[0] ($oxDem + "(entmake (quote ((0 . `"TEXT`") (8 . `"CHU`") (10 $($_[2]).0 2500.0 0.0) (40 . 250.0) (1 . `"$($_[1])`"))))") }) + (OxKhoi 'OXDAI' $oxDai) + (OxKhoi 'OXGACH' $oxGach) + (OxKhoi 'OXTHANG' $oxThang) +
  @($dsOb | ForEach-Object { OxChen $_[2] '0' $_[1] $_[3] $_[4] }) + (OxChen 'OXCHIXL' '0' 3240000 1 0)
$opOb = foreach ($c in $dsOb) { $h = "[$($c[1] - 14000),-14000,$($c[1] + 14000),14000]"; "{`"op`":`"rai_phong`",`"cach`":`"$(if ($c[8]) { $c[8] } else { 'tu' })`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"doc`",`"gi`":`"dt`",`"cat`":true,`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_*`",`"hop`":$h}" }
"{`"ops`":[$($opOb -join ',')]}" | Set-Content -Encoding ascii "$T\ob.json"
# 27/12 "Co rai": O DAU X LON DUOI MAI (gian xuong 425 m2, can goc chung cu 104 m2; ChuaRoMai trong SanTamCap.cs). Gian w x h, tuong dac 200, phong 4 m o cac phia (T P D B = trai phai duoi tren), cua so bon net trong tuong.
#   Co mai: vung ca gian theo tuong, dau soat "coi la co mai". San, gieng troi, chua ro: khong vung, dau soat "tren la mai thi bam vung". Ca ba cach phai cung ket qua.
function OmT($dung, [int]$v, [int]$a, [int]$b, $cs = @(), $mo = @()) {
  $p = @(@($a, $b) + $cs + $mo | Sort-Object)
  for ($i = 0; $i -lt $p.Count; $i += 2) { if ($dung) { OxHc $v $p[$i] ($v + 200) $p[$i + 1] } else { OxHc $p[$i] $v $p[$i + 1] ($v + 200) } }
  for ($i = 0; $i -lt $cs.Count; $i += 2) { foreach ($d in $omNet) { if ($dung) { OxPl 'CUA' 0 @(($v + $d), $cs[$i], ($v + $d), $cs[$i + 1]) } else { OxPl 'CUA' 0 @($cs[$i], ($v + $d), $cs[$i + 1], ($v + $d)) } } } }
function OmX([int]$w, [int]$h, [int]$lech = 0, $l = 'DTRUC', [int]$x = 0) { OxPl $l 0 @($x, 0, ($x + $w), ($h - $lech)); OxPl $l 0 @($x, $h, ($x + $w), 0) }
function OmGian([int]$w, [int]$h, $phong, $csT = @(), $csP = @(), $csD = @(), $csB = @(), $bo = '', $moT = @()) {
  if ($bo -notmatch 'T') { OmT $true -200 0 $h $csT $moT }; if ($bo -notmatch 'P') { OmT $true $w 0 $h $csP }; if ($bo -notmatch 'D') { OmT $false -200 -200 ($w + 200) $csD }; if ($bo -notmatch 'B') { OmT $false $h -200 ($w + 200) $csB }
  if ($phong -match 'T') { OmT $false -200 -4400 -200; OmT $false $h -4400 -200; OmT $true -4400 0 $h }
  if ($phong -match 'P') { OmT $false -200 ($w + 200) ($w + 4400); OmT $false $h ($w + 200) ($w + 4400); OmT $true ($w + 4200) 0 $h }
  if ($phong -match 'D') { OmT $true -200 -4200 -200; OmT $true $w -4200 -200; OmT $false -4400 -200 ($w + 200) }
  if ($phong -match 'B') { OmT $true -200 ($h + 200) ($h + 4200); OmT $true $w ($h + 200) ($h + 4200); OmT $false ($h + 4200) -200 ($w + 200) } }
$omNet = 0, 80, 120, 200 # cac net cua so trong tuong 200
function OmHanh($lan) { @(OmGian 12000 10400 'T' @() @(4400, 6400, 7400, 9400) @() @(2000, 5000)) + @($lan | ForEach-Object { OxPl 'LANCAN' 0 @(0, $_, 12000, $_) }) + (OxPl 'KIENTRUC' 0 @(0, 2400, 12000, 10400)) + (OxPl 'KIENTRUC' 0 @(0, 10400, 12000, 2400)) } # hanh lang 2,4 m chung mat voi o X 12 x 8
$omCs = @(@(2000, 4000, 5000, 7000), @(2000, 5000)) # cua so tuong phai, tuong tren
$omMai = OmGian 12000 8000 'T' @() $omCs[0] @() $omCs[1]
$omKep = OmGian 12000 8000 'TP'
$omX = OmX 12000 8000 0 'KIENTRUC'
$omNet = 0, 100, 200; $omSan3 = OmGian 12000 8000 'TP' @(2000, 4000) @(2000, 4000); $omNet = 0, 60, 140, 200; $omSan4 = OmGian 12000 8000 'TP' @(2000, 4000) @(2000, 4000)
$omNet = 0, 50, 100; $omCong = OmGian 12000 8000 'T' @() @(2000, 5000); $omNet = 0, 80, 120, 200
$omDe = $omKep + @(foreach ($v in -120, -80, 12080, 12120) { OxPl 'CUA' 0 @($v, 2000, $v, 4000) }) # cua so ve de len tuong lien
$omHoi = @(OmT $false -200 -7000 27000 @(2000, 5000, 8000, 11000, 14000, 17000)) + (OmGian 20000 12000 '' @() @() @() @() 'D') + (OmT $true -2800 0 14600) + (OmT $true 22600 0 14600) + (OmT $false 14600 -2800 22800) + (OmT $true -7000 0 14800) + (OmT $true 26800 0 14800) + (OmT $false 14600 -7000 -2800) + (OmT $false 14600 22800 27000) # hanh lang 2,4 m ba phia, phong hai ben
$dsOm = @(  # ten, x0, block, lat, xoay, m2, co mai (m2 vung / ''), dau soat, chu [x, y, chu] tinh tu x0, hinh; X lech, net ngoai tuong chi khoi cung nhan ra (OXMat, KhoiO): bo qua cach cu
  @('mot phia giap nha, cua so ra ngoai, X lech 7 %', 4000000, 'OMLECH', 1, 0, '32,96', '96', 'mai', $null, ($omMai + (OmX 12000 8000 600))),
  @('nhu tren, X du bon goc, cua co canh tu phong ben, lat, xoay 30 do', 4060000, 'OMMAI', -1, 30, '32,96', '96', 'mai', $null, (@(OmGian 12000 8000 'T' @() $omCs[0] @() $omCs[1] '' @(3000, 4000)) + (OxCanh (-100) 3000 $true) + $omX)),
  @('kep giua hai day phong, tuong ngoai khong cua so', 4120000, 'OMKEP', 1, 0, '32,32,96', '96', 'mai', $null, ($omKep + $omX)),
  @('xuong 384 m2, qua nguong 300 cu', 4180000, 'OMXUONG', 1, 90, '64,64,384', '384', 'mai', $null, (@(OmGian 24000 16000 'TP') + (OmX 24000 16000 0 'KIENTRUC'))),
  @('gian hai dau X, cot giua', 4240000, 'OMHAI', 1, 0, '32,128', '128', 'mai', $null, (@(OmGian 16000 8000 'T' @() @(2000, 6000) @() @(2000, 5000, 10000, 13000)) + (OxHc 7800 3800 8200 4200) + (OmX 8000 8000 0 'KIENTRUC') + (OmX 8000 8000 0 'KIENTRUC' 8000))),
  @('nguoc: san trong giua bon day phong co cua so', 4300000, 'OMSAN4', 1, 0, '32,32,48,48', '', 'bo', $null, (@(OmGian 12000 8000 'TPDB' @(2000, 4000) @(2000, 4000) @(2000, 4000, 7000, 9000) @(2000, 4000, 7000, 9000)) + $omX)),
  @('nguoc: san giua hai day phong, cua so nhin vao san', 4360000, 'OMSAN2', 1, 30, '32,32', '', 'bo', $null, (@(OmGian 12000 8000 'TP' @(2000, 4000) @(2000, 4000)) + $omX)),
  @('nguoc: san sau tuong rao ba phia', 4420000, 'OMSAU', 1, 0, '32', '', 'bo', $null, (@(OmGian 12000 8000 'T' @(5000, 7000)) + $omX)),
  @('nguoc: san sau lan can mot phia', 4480000, 'OMLAN', 1, 0, '32', '', 'bo', $null, (@(OmGian 12000 8000 'T' @() @() @() @(2000, 5000) 'P') + (OxPl 'LANCAN' 0 @(12000, 0, 12000, 8000)) + $omX)),
  @('nguoc: chu SAN trong o', 4540000, 'OMKEP', 1, 0, '32,32', '', 'bo', @(6000, 2500, 'SAN'), $null),
  @('nguoc: mat bang tang 1, khong co tang tret', 4600000, 'OMKEP', 1, 0, '32,32', '', 'bo', @(6000, -3000, 'MAT BANG TANG 1'), $null),
  @('quet hai tang, dau X o ca hai: vung o tang tren', 4660000, 'OMKEP', 1, 0, '32,32,32,32,96', '96', 'mai', @(6000, -3000, 'MAT BANG TANG 2', 46000, -3000, 'MAT BANG TANG 3'), $null),
  @('quet rieng tang duoi, tang tren tu tim con dau X: khong vung', 4780000, 'OMKEP', 1, 0, '32,32', '', 'khong', @(6000, -3000, 'MAT BANG TANG 5', 46000, -3000, 'MAT BANG TANG 6', 0), $null),
  # vong 2 (nguoi soat 27/12)
  @('nguoc: hanh lang chung mat sau lan can mot net: hanh lang giu vung', 4900000, 'OMHL1', 1, 0, '28.8,41.6', '', 'bo', $null, (OmHanh 2400)),
  @('nguoc: hanh lang sau lan can hai net 100 mm', 4960000, 'OMHL2', 1, 0, '27.6,41.6', '', 'bo', $null, (OmHanh 2400, 2300)),
  @('hoi truong 240 m2 tuong dac, hanh lang ba phia: khong phai san trong, hanh lang con', 5020000, 'OMHOI', 1, 0, '58.4,58.4,119,240', '240', 'mai', $null, (@($omHoi) + (OmX 20000 12000 0 'KIENTRUC'))),
  @('gieng thang co dau X rieng o goc gian: khong vung', 5080000, 'OMGIENG', 1, 0, '32,90.7', '90.7', 'mai', $null, (@($omMai) + (OxHc 2200 0 2300 2300) + (OxHc 0 2200 2200 2300) + $omX + (OmX 2200 2200 0 'KIENTRUC'))),
  @('nguoc: san giua hai day phong, cua so ba net 0/100/200 (cach cu dung ranh phong lech)', 5140000, 'OMSB', 1, 0, '32,32', '', 'bo', $null, (@($omSan3) + $omX)),
  @('nguoc: nhu tren, cua so 0/60/140/200 (cach cu dung ranh phong lech)', 5200000, 'OMSC', 1, 30, '32,32', '', 'bo', $null, (@($omSan4) + $omX)),
  @('nguoc: nhu tren, cua so ve de len tuong lien', 5260000, 'OMSD', 1, 0, '32,32', '', 'bo', $null, (@($omDe) + $omX)),
  @('nguoc: gieng kep, mot phia co cua so nhin vao', 5320000, 'OMSE', 1, 0, '32,32', '', 'bo', $null, (@(OmGian 12000 8000 'TP' @(5000, 6200)) + $omX)),
  @('nguoc: san sau co cong cuon', 5380000, 'OMCONG', 1, 0, '32', '', 'bo', $null, (@($omCong) + $omX)),
  @('nguoc: mat bang san thuong', 5440000, 'OMKEP', 1, 0, '32,32', '', 'bo', @(6000, -3000, 'MAT BANG SAN THUONG'), $null),
  @('nguoc: chu NGOAI TROI trong o', 5500000, 'OMKEP', 1, 0, '32,32', '', 'bo', @(6000, 2500, 'KHONG GIAN NGOAI TROI'), $null),
  @('net ngoai: he 0,8 m va lam ngoai tuong, van la tuong ngoai nha', 5560000, 'OMHE', 1, 0, '32,96', '96', 'mai', $null, (@($omMai) + (OxPl 'HE' 1 @(-5200, -1200, 13000, -1200, 13000, 9200, -5200, 9200)) + @(0..9 | ForEach-Object { OxPl 'HE' 0 @((12200), (400 + 800 * $_), 12700, (400 + 800 * $_)) }) + $omX)))
$opOm = foreach ($c in $dsOm) { $h = "[$($c[1] - 29000),-29000,$($c[1] + $(if (@($c[8]).Count -eq 6) { 59000 } else { 29000 })),29000]"; $chu = @(for ($i = 0; $i -lt @($c[8]).Count - 1; $i += 3) { ChuTc ($c[1] + $c[8][$i]) $c[8][$i + 1] $c[8][$i + 2] }); if ($chu) { $chu -join ',' }
  foreach ($k in 'khoi', 'cu', 'tu') { "{`"op`":`"rai_phong`",`"cach`":`"$k`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_*`",`"hop`":$h}" } }
"{`"ops`":[$($opOm -join ',')]}" | Set-Content -Encoding ascii "$T\om.json"
$lspOm = @($dsOm | Where-Object { $_[9] } | ForEach-Object { OxKhoi $_[2] $_[9] }) + @($dsOm | ForEach-Object { OxChen $_[2] '0' $_[1] $_[3] $_[4] }) + (OxChen 'OMKEP' '0' 4700000 1 0) + (OxChen 'OMKEP' '0' 4820000 1 0)
$raiOx = @('PCCC_RAI', 'BC_KHOI', '', '', 'C', '99000,-1000', '120000,14000', '', '')
$kbOx = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\ox.dwg`"", 'OSMODE', '0', 'PCCC_SPEC', "$T\ox.json", '-LAYER', 'S', '0', '', '_.ZOOM', '_E',
  '(princ "\n==OX1==")') + $raiOx + @('104000,1000', '', (DatCach 'cu'), '_.U', '(princ "\n==OX2==")') + $raiOx + @('104000,1000', '', (DatCach ''), '(princ "\n==OXHET==")') + $lspOb + $lspOm + @('PCCC_SPEC', "$T\ob.json", 'PCCC_SPEC', "$T\om.json", '_.QUIT', '_Y')
$kbOx -join "`r`n" | Set-Content -Encoding ascii "$T\kbox.scr"
$motOx = $env:TKPCCC_RAI_MOT_BUOC; Remove-Item Env:TKPCCC_RAI_MOT_BUOC -ErrorAction SilentlyContinue
$pox = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbox.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbox.out.txt"
$env:TKPCCC_RAI_MOT_BUOC = $motOx
if (-not $pox.WaitForExit(120000)) { Stop-Process -Id $pox.Id -Force; $pox.WaitForExit() }
$oox = DocRa 'kbox'
$kox = DocKq 'ox'
function M2Ox($i) { if ($kox) { (@(@($kox.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ',') } else { 'khong co kq' } }
function BoOx($i) { if ($kox) { [regex]::Match((@($kox.rai)[$i].dong -join ' '), 'bo_o_x_lon=\d+ m2=(\S+)').Groups[1].Value } }
for ($i = 0; $i -lt $dsOx.Count; $i++) { $c = $dsOx[$i]
  Kiem ((M2Ox (2 * $i)) -eq $c[2] -and (M2Ox (2 * $i + 1)) -eq $c[2] -and "$(BoOx (2 * $i))" -eq $c[3] -and "$(BoOx (2 * $i + 1))" -eq $c[3]) `
    "O X lon khong thang, quet mot tang: $($c[0]): ca hai cach ra $($c[2]) m2 (khoi $(M2Ox (2 * $i)); cu $(M2Ox (2 * $i + 1)); bo '$(BoOx (2 * $i))')" }
$i = 2 * $dsOx.Count
Kiem ((M2Ox $i) -eq '24' -and (M2Ox ($i + 1)) -eq '24' -and "$(BoOx $i)" -eq $dsOx[1][3]) "O X lon khong thang, quet mot tang: sprinkler cung khong vung (khoi $(M2Ox $i); cu $(M2Ox ($i + 1)))"
$iH = 2 * [array]::IndexOf(@($dsOx | ForEach-Object { $_[0] }), 'chu HOI TRUONG')
$chuX = @($iH, ($iH + 1) | ForEach-Object { if ($kox) { [regex]::Match((@($kox.rai)[$_].dong -join ' '), 'bo_o_x_lon=[^\[\x28]*\([^\)]*\)\S* \[([^\]]*)\]').Groups[1].Value } }) -join ' | '
$ngoaiX = @(($i + 2), ($i + 3) | ForEach-Object { if ($kox -and @($kox.rai).Count -gt $_) { "$(M2Ox $_) '$(BoOx $_)'" } }) -join ' | '
Kiem ($chuX -eq 'HOI TRUONG | HOI TRUONG' -and $ngoaiX -eq "24 '' | 24 ''") "O X lon khong thang: dong bo_o_x_lon in kem chu nam trong o ($chuX), khong in o ngoai khung quet ($ngoaiX)"
$vox = @(if ($kox) { $kox.vung_tu_dong | ForEach-Object { "$($_.cach) $($_.m2)" } }) -join ' | '
$box = @('OX1', 'OX2' | ForEach-Object { $j = $oox.LastIndexOf("==$_=="); $e = if ($j -ge 0) { $oox.IndexOf('==OX', $j + 6) }; if ($j -ge 0 -and $e -gt $j) { (DtVung $oox.Substring($j, $e - $j)) -join ',' } }) -join ' | '
Kiem ($vox -eq 'khoi 48' -and $box -eq '48 | 48') "O X lon khong thang: bam diem trong o van ra vung 48 m2, vung_tu_dong (khoi cung) va PCCC_RAI ca hai cach (vung_tu_dong $vox; PCCC_RAI $box)"
$kom = DocKq 'om'
function GanBang($a, $b) { $x = @("$a".Split(',') | Where-Object { $_ }); $y = @("$b".Split(',') | Where-Object { $_ }); $x.Count -eq $y.Count -and -not (0..9 | Where-Object { $_ -lt $x.Count -and [Math]::Abs([double]$x[$_] - [double]$y[$_]) -gt 0.7 }) } # cach cu dung mat o nha xoay lech 0,6 m2
$soatOm = @{ mai = '^[\d.]+@\S+ \S+ d\S+u X coi '; bo = 'X l\S+n kh\S+ng v|hai n\S+t ch'; khong = ' X ' }
for ($i = 0; $i -lt $dsOm.Count; $i++) { $c = $dsOm[$i]; $co = @(0..2 | Where-Object { $_ -ne 1 -or $c[0] -notmatch 'X lech|net ngoai|ranh phong lech' } | ForEach-Object { $r = $(if ($kom) { @($kom.rai)[3 * $i + $_] }); $m = $(if ($kom) { @(@($kom.doc)[3 * $i + $_].ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ',' })
    $mai = [regex]::Match("$($r.dong)", 'o_x_co_mai=1 m2=([\d.]+)').Groups[1].Value; $cs = @($r.can_soat | Where-Object { $_ -match $soatOm[$c[7]] })
    "$(if ($r -and (GanBang $m $c[5]) -and (GanBang $mai $c[6]) -and $cs.Count -eq [int]($c[7] -ne 'khong')) { 'dat' } else { 'sai' }) $m mai='$mai' soat=$($r.can_soat -join '; ')" })
  Kiem (@($co | Where-Object { $_ -notmatch '^dat' }).Count -eq 0) "O X lon duoi mai 27/12, $($c[0]): $($c[5]) m2, co mai '$($c[6])' (khoi, cu, tu: $($co -join ' | '))" }
$kob = DocKq 'ob'
for ($i = 0; $i -lt $dsOb.Count; $i++) { $c = $dsOb[$i]; $r = $(if ($kob) { @($kob.rai)[$i] }); $m = $(if ($kob) { @(@($kob.doc)[2 * $i].ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ',' })
  Kiem ($r -and $m -eq $c[5] -and "$($r.dong)" -match $c[6] -and "$($r.can_soat)" -match $c[7] -and ($c[6] -or "$($r.dong)" -notmatch 'bo_o_x_lon=') -and "$(@($kob.doc)[2 * $i + 1].ds | ForEach-Object { $_.ten })" -match $c[2]) `
    "Can ho 27/12, $(if ($c[8]) { $c[8] } else { 'tu chon' }), $($c[0]): $($c[5]) m2 (co: $m; can_soat: $($r.can_soat); $([regex]::Match("$($r.dong)", '(bo_o_x_lon|khong_hop_bao)=\S+ \S+').Value))" }
# 24/12 HOP / GO nho ngan (<= 0,65 m) khoi mat tuong canh cua khong phai dau tuong (karaoke SV: phong 20,18 ra 16,0; NhoNgan, goTrong trong KhoiCung.cs). Hop ve lien tuong nhu
#   hatch cua ban ve do (hinh chu nhat rieng 0,2 x 0,4 la cot). Phong 4,8 x 4,0 = 19,2; hop dac nho nhu vay ranh ke thang (nhu ca "cot dac 400"), khong tru; ghe trong dai van the.
#   Ban truoc 24/12: 14,8 (cat o mep hop, mat dai truoc cua), hai hop 9,6.
#   Doi chung: go 0,5 m co go doi dien van khep (2,35 x 4 = 9,4, dai o mo 0,3 vao mot ben); ma 0,2 m co cua truot 1,8 m toi mat tuong va vach lung 1,5 m van khep.
#   Go o giua buc tuong lien (khong o cuoi tuong canh cua) la ma o mo, van khep: mat tien, lo gia de trong khong mat phong; cot doi dien, vach kinh chua cho cua van hai phong.
function HcDa($p) { "{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":[$(($p | ForEach-Object { "[$($_[0]),$($_[1])]" }) -join ',')]}" }
function HcHop($x, $y, $doi, [int]$dau) { # tuong co o cua 3900..4800 sat goc phong, hop nho o dau tuong; $doi: doi x va y; $dau -1: lat y
  HcDa @(@(@(-200, -200), @(3900, -200), @(3900, 400), @(3700, 400), @(3700, 0), @(-200, 0)) | ForEach-Object { $q = $dau * $_[1]; if ($doi) { , @(($x + $q), ($y + $_[0])) } else { , @(($x + $_[0]), ($y + $q)) } }) }
function HcGo([int]$x, [int]$w, [int]$y0, [int]$yg, [int]$h) { # hai tuong ben tu y0 toi h, tuong tren; go 0,2 x 0,4 m lien tuong trai, mep duoi o yg; giua hai tuong $w
  "$(HcDa @(@(($x - 200), $y0), @($x, $y0), @($x, $yg), @(($x + 400), $yg), @(($x + 400), ($yg + 200)), @($x, ($yg + 200)), @($x, $h), @(($x - 200), $h))),$(Hcn 'TUONG' ($x + $w) $y0 ($x + $w + 200) $h),$(Hcn 'TUONG' ($x - 200) $h ($x + $w + 200) ($h + 200))" }
function HcVo($x) { "$(Hcn 'TUONG' ($x - 200) 0 $x 4000),$(Hcn 'TUONG' ($x + 4800) -300 ($x + 5000) 4000),$(Hcn 'TUONG' ($x - 200) 4000 ($x + 5000) 4200)" }
$dsHc = @(  # ten, x0, cac m2, sai so, hinh
  @('hop duoi, cua sat goc phong', 0, @(19.2), 0.05, "$(HcVo 0),$(HcHop 0 0 $false 1)"),
  @('hop tren', 10000, @(19.2), 0.05, "$(Hcn 'TUONG' 9800 0 10000 4000),$(Hcn 'TUONG' 14800 0 15000 4300),$(Hcn 'TUONG' 9800 -200 15000 0),$(HcHop 10000 4000 $false -1)"),
  @('xoay 90 do', 20000, @(19.2), 0.05, "$(Hcn 'TUONG' 20000 -200 24000 0),$(Hcn 'TUONG' 19700 4800 24000 5000),$(Hcn 'TUONG' 24000 -200 24200 5000),$(HcHop 20000 0 $true 1)"),
  @('hop hai ben cua', 30000, @(19.2), 0.05, "$(HcVo 30000),$(HcDa @(@(29800, -200), @(32600, -200), @(32600, 400), @(32400, 400), @(32400, 0), @(29800, 0))),$(HcDa @(@(33500, -200), @(35000, -200), @(35000, 0), @(33700, 0), @(33700, 400), @(33500, 400)))"),
  @('hop duoi, co net ghe trong dai', 40000, @(19.2), 0.05, "$(HcVo 40000),$(HcHop 40000 0 $false 1),{`"op`":`"net`",`"l`":`"NOI_THAT`",`"p`":[[43800,1500],[43800,2100]]}"),
  @('doi chung: go 0,5 m co go doi dien van khep', 50000, @(9.4, 9.4), 0.35, "$(HcVo 50000),$(Hcn 'TUONG' 49800 -200 53900 0),$(Hcn 'TUONG' 52350 0 52450 500),$(Hcn 'TUONG' 52350 3500 52450 4000)"),
  @('doi chung: ma cua 0,2 m, cua truot 1,8 m toi mat tuong van khep', 60000, @(9.8, 9.8), 0.4, "$(Hcn 'TUONG' 59800 -200 70200 0),$(Hcn 'TUONG' 59800 2000 70200 2200),$(Hcn 'TUONG' 59800 0 60000 2000),$(Hcn 'TUONG' 70000 0 70200 2000),$(Hcn 'TUONG' 64900 0 65100 200),$((64900, 64980, 65020, 65100 | ForEach-Object { NetOx $_ 200 $_ 2000 }) -join ',')"),
  @('doi chung: vach lung 1,5 m nhin sang mat tuong van khep', 80000, @(9.4, 9.4), 0.35, "$(HcVo 80000),$(Hcn 'TUONG' 79800 -200 83900 0),$(Hcn 'TUONG' 82350 0 82450 1500)"),
  @('mat tien de trong, tuong ben keo ra san: khong mat phong', 100000, @(19.2), 0.05, (HcGo 100000 4800 -1400 -200 4000)),
  @('mat tien kinh 12 mm, cho cua 1,0 m de trong', 120000, @(19.2), 0.05, "$(HcGo 120000 4800 -1400 -200 4000),$(NetOx 120400 -106 123800 -106),$(NetOx 120400 -94 123800 -94)"),
  @('mat tien de trong, hang rao roi quanh nha: phong khong dinh vao san', 160000, @(19.2), 0.05, "$(HcGo 160000 4800 -1400 -200 4000),$(Hcn 'TUONG' 151800 -8200 173200 -8000),$(Hcn 'TUONG' 151800 12000 173200 12200),$(Hcn 'TUONG' 151800 -8000 152000 12000),$(Hcn 'TUONG' 173000 -8000 173200 12000)"),
  @('go giua tuong, cot nhung tuong doi dien, o mo 2,7 m: hai phong', 200000, @(10.1, 10.2), 0.1, "$(HcGo 200000 3400 0 3000 6000),$(Hcn 'TUONG' 199800 -200 203600 0),$(Hcn 'COT' 203100 2950 203600 3250)"),
  @('go giua tuong, vach kinh 2,0 m chua cho cua 1,0 m: hai phong', 220000, @(10.1, 10.2), 0.1, "$(HcGo 220000 3400 0 3000 6000),$(Hcn 'TUONG' 219800 -200 223600 0),$(NetOx 220400 3094 222400 3094),$(NetOx 220400 3106 222400 3106)"),
  # hai phong ghi cung mot ten van la hai phong (haiTen); mat trong lan can ban cong khong phai dau tuong doi dien cua o cua ben hong (goTrong): 2,6 x 4,8 = 12,48 moi phong, ban cong khong duoc nhap vao phong
  @('hai phong cung ten, go canh o cua, o mo 1,8 m', 240000, @(6.52, 6.6), 0.05, "$(HcDa @(@(239800, 0), @(240000, 0), @(240000, 2800), @(240400, 2800), @(240400, 3000), @(239800, 3000))),$(Hcn 'TUONG' 239800 3900 240000 6000),$(Hcn 'TUONG' 242200 0 242400 6000),$(Hcn 'TUONG' 239800 -200 242400 0),$(Hcn 'TUONG' 239800 6000 242400 6200),{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[241100,1400],`"t`":`"PHONG NGU`",`"cao`":200,`"can`":`"giua`"},{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[241100,4500],`"t`":`"PHONG NGU`",`"cao`":200,`"can`":`"giua`"}"),
  @('ban cong chung sau 1,2 m, go 0,3 cuoi vach, o mo 2,3 m de trong', 260000, @(12.48, 12.48), 0.05, "$(Hcn 'TUONG' 260000 -1300 260200 5000),$(Hcn 'TUONG' 265600 -1300 265800 5000),$(Hcn 'TUONG' 260000 5000 265800 5200),$(Hcn 'TUONG' 260200 -1300 265600 -1200),$(HcDa @(@(262800, 0), @(263300, 0), @(263300, 200), @(263000, 200), @(263000, 5000), @(262800, 5000))),$(Hcn 'TUONG' 260200 0 261900 200)"))
$opHc = foreach ($c in $dsHc) { $h = "[$($c[1] - 1500),-1500,$($c[1] + $(if ($c[1] -eq 60000) { 12000 } else { 6500 })),6500]"; $c[4]; "{`"op`":`"rai_phong`",`"cach`":`"khoi`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}" }
"{`"ops`":[$($opHc -join ',')]}" | Set-Content -Encoding ascii "$T\hc.json"
@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\hc.dwg`"", 'PCCC_SPEC', "$T\hc.json", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kbhc.scr"
$phc = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbhc.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbhc.out.txt"
if (-not $phc.WaitForExit(120000)) { Stop-Process -Id $phc.Id -Force; $phc.WaitForExit() }
$khc = DocKq 'hc'
for ($i = 0; $i -lt $dsHc.Count; $i++) { $c = $dsHc[$i]
  $m2 = @(if ($khc) { @($khc.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object })
  $dung = $m2.Count -eq $c[2].Count; for ($j = 0; $dung -and $j -lt $m2.Count; $j++) { $dung = [Math]::Abs($m2[$j] - $c[2][$j]) -le $c[3] }
  Kiem $dung "Hop canh cua, $($c[0]): $($c[2] -join ' | ') +- $($c[3]) m2 (co: $($m2 -join ' | '); loi: $(@($khc.loi | Where-Object { $_ } | ForEach-Object { $_.ly_do }) -join '; '))" }

# 24/12 THANG XOAY (ThangXoay.cs): buong chi chua thang xoay (>= 8 bac huong tam quay >= 120 do), co so bac hoac chu LEN / XUONG, ngoai bac khong con o vuong 1,5 x 1,5 m => khong vung.
#   Thieu mot dieu kien thi giu nguyen vung, khong khoet. Buong theo karaoke SV: 4,9 x 4,12 m, long R 0,68, vanh ngoai R 1,86, 11 bac 16,3 do, moi ben 4 bac thang 0,25 m + mep chieu nghi.
function TxQuat($cx, $cy, $r0, $r1, $n, $b, $g0, $l, $so) { # so = 1: ghi so bac giua cac mat bac
  $d = { param($r, $g) "[$([Math]::Round($cx + $r * [Math]::Cos($g * [Math]::PI / 180), 1)),$([Math]::Round($cy + $r * [Math]::Sin($g * [Math]::PI / 180), 1))]" }
  (@(0..($n - 1) | ForEach-Object { $g = $g0 + $_ * $b; "{`"op`":`"net`",`"l`":`"$l`",`"p`":[$(& $d $r0 $g),$(& $d $r1 $g)]}" }) + @(if ($so) { 1..($n - 1) | ForEach-Object { "{`"op`":`"chu`",`"l`":`"0`",`"can`":`"giua`",`"cao`":100,`"t`":`"$_`",`"p`":$(& $d (($r0 + $r1) / 2) ($g0 + ($_ - 0.5) * $b))}" } })) -join ',' }
function TxNet($x0, $y0, $x1, $y1, $l) { "{`"op`":`"net`",`"l`":`"$l`",`"p`":[[$x0,$y0],[$x1,$y1]]}" }
function TxPhong($x, $w, $h) { "$(Hcn 'TUONG' ($x - 200) -200 ($x + $w + 200) ($h + 200)),$(Hcn 'TUONG' $x 0 ($x + $w) $h),$(Hcn 'TUONG' ($x + $w + 800) -200 ($x + $w + 5200) 6200),$(Hcn 'TUONG' ($x + $w + 1000) 0 ($x + $w + 5000) 6000)" }
function TxBuong($x, $l, $so) { "$(TxPhong $x 4900 4120),$(TxQuat ($x + 1870) 2190 680 1860 11 16.3 8.5 $l $so),$((0..3 | ForEach-Object { $y = 2120 - 250 * $_; TxNet ($x + 10) $y ($x + 1190) $y $l; TxNet ($x + 2550) $y ($x + 3730) $y $l }) -join ','),$(TxNet $x 1120 ($x + 3730) 1120 $l)" }
function TxHl($x) { # hanh lang 1,2 x 9 m noi thang vao cho thang xoay 2,6 x 2,6 o dau trai, khong tuong ngan
  $p = { param($ds) '[' + (($ds | ForEach-Object { "[$($x + $_[0]),$($_[1])]" }) -join ',') + ']' }
  "{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":$(& $p @(@(-200, -200), @(9200, -200), @(9200, 1400), @(2800, 1400), @(2800, 2800), @(-200, 2800)))},{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":$(& $p @(@(0, 0), @(9000, 0), @(9000, 1200), @(2600, 1200), @(2600, 2600), @(0, 2600)))},$(Hcn 'TUONG' ($x + 9800) -200 ($x + 14200) 6200),$(Hcn 'TUONG' ($x + 10000) 0 ($x + 14000) 6000),$(TxQuat ($x + 1300) 1300 150 1200 12 30 0 '0' 1)" }
function TxJ($x, $w, $h) { $ox = $x + $w - 1900; $oy = $h - 1900; "$(TxPhong $x $w $h),$(TxQuat $ox $oy 800 1900 13 15 0 '0' 1),$((1..9 | ForEach-Object { TxNet ($ox + 800) ($oy - 270 * $_) ($ox + 1900) ($oy - 270 * $_) '0' }) -join ',')" }
$dsTx = @( # ten, x0, m2 (khoi|cu), spec
  @('buong co so bac, bac layer NOI THAT: het vung', 0, '24', (TxBuong 0 'NOI THAT' 1)),
  @('buong co chu LEN canh bac, bac layer 0: het vung', 100000, '24', "$(TxBuong 100000 '0' 0),{`"op`":`"chu`",`"l`":`"0`",`"t`":`"LEN`",`"cao`":150,`"p`":[100300,800]}"),
  @('buong khong chu khong so: giu vung', 200000, '20.2,24', (TxBuong 200000 'NOI THAT' 0)),
  @('thang chu J co so bac trong phong khach 6 x 5: giu nguyen vung', 300000, '24,27.3', (TxJ 300000 6000 5000)),
  @('sofa cong 12 mui, phong 3,6 x 3,6: giu nguyen vung', 400000, '13,24', "$(TxPhong 400000 3600 3600),$(TxQuat 401800 1800 650 1300 13 22.5 (-45) 'NOI THAT' 0)"),
  @('thang xoan co chu LEN giua sanh 12 x 8: giu nguyen vung', 500000, '24,96', "$(TxPhong 500000 12000 8000),$(TxQuat 506000 4000 100 900 16 22.5 0 '0' 0),{`"op`":`"chu`",`"l`":`"0`",`"t`":`"LEN`",`"cao`":200,`"p`":[507100,4000]}"),
  @('hanh lang 1,2 m noi thang vao cho thang xoay: hanh lang giu vung', 600000, '14.4,24', (TxHl 600000)))
$opTx = foreach ($c in $dsTx) { $c[3]; $h = "[$($c[1] - 4000),-4000,$($c[1] + 20000),14000]"
  foreach ($k in 'khoi', 'cu') { "{`"op`":`"rai_phong`",`"cach`":`"$k`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_*`",`"hop`":$h}" } }
"{`"ops`":[$($opTx -join ',')]}" | Set-Content -Encoding ascii "$T\tx.json"
@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\tx.dwg`"", 'PCCC_SPEC', "$T\tx.json", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kbtx.scr"
$ptx = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbtx.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbtx.out.txt"
if (-not $ptx.WaitForExit(120000)) { Stop-Process -Id $ptx.Id -Force; $ptx.WaitForExit() }
$ktx = DocKq 'tx'
for ($i = 0; $i -lt $dsTx.Count; $i++) { $c = $dsTx[$i]; $mg = @($c[2] -split '\|')
  $m2 = foreach ($j in 0, 1) { if ($ktx) { @(@($ktx.doc)[2 * $i + $j].ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ',' } else { 'khong co kq' } }
  $bx = @(if ($ktx) { foreach ($j in 0, 1) { @(@($ktx.rai)[2 * $i + $j].dong | Where-Object { $_ -match 'bo_buong_thang_xoay=1 m2=20\.2 @' }).Count } }) -join ','
  Kiem ($m2[0] -eq $mg[0] -and $m2[1] -eq $mg[-1] -and $bx -eq $(if ($c[2] -eq '24') { '1,1' } else { '0,0' })) "Thang xoay, $($c[0]): $($c[2]) m2 (khoi $($m2[0]); cu $($m2[1]); dong bo_buong_thang_xoay $bx)" }
# 23/12 ho troi duoi dau X cua tang tren (phong_vung.md 8a (6), nguoi dung 07/12 + 23/12 "Khong rai"): o X lon khong thang o tang CAO NHAT da quet khong vung, van chieu xuong tang duoi;
#   phong co ten nam tron duoi dau X trum ca mat khac (san) = co mai rieng, giu vung; rai_phong "hop" nhieu khung, "hop_tren" chi doc dau X. Moi nha: 30 + 24 + 36 m2 o hang duoi, dai 10 x 7 m phia tren
#   (tang tren: o X 70 m2; tang duoi: san 7 x 7 + phong 2,8 x 7 = 19,6). Tang tren doi 60 m theo x; giua hai mat bang co phong 16 m2 khong duoc lay.
function HtNha($x, $y, $tren) { "$(Hcn 'TUONG' ($x - 200) ($y - 200) ($x + 15600) ($y + 6200)),$(Hcn 'TUONG' $x $y ($x + 5000) ($y + 6000)),$(Hcn 'TUONG' ($x + 5200) $y ($x + 9200) ($y + 6000)),$(Hcn 'TUONG' ($x + 9400) $y ($x + 15400) ($y + 6000)),$(Hcn 'TUONG' ($x - 200) ($y + 6200) ($x + 10200) ($y + 13600)),$tren" }
function HtChu($x, $y, $t) { "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$x,$y],`"t`":`"$t`",`"cao`":300,`"can`":`"giua`"}" }
function HtX($x, $y, $e = 0) { HtNha $x $y "$(Hcn 'TUONG' $x ($y + 6400) ($x + 10000) ($y + 13400)),$(OxCheo ($x + $e) ($y + 6400 + $e) ($x + 10000 + $e) ($y + 13400 + $e))" }
function HtSan($x, $y, $ten) { HtNha $x $y ("$(Hcn 'TUONG' $x ($y + 6400) ($x + 7000) ($y + 13400)),$(Hcn 'TUONG' ($x + 7200) ($y + 6400) ($x + 10000) ($y + 13400))" + $(if ($ten) { ",$(HtChu ($x + 8600) ($y + 9900) $ten)" })) }
function HtMot($x, $y, $ten) { HtNha $x $y ("$(Hcn 'TUONG' $x ($y + 6400) ($x + 10000) ($y + 13400))" + $(if ($ten) { ",$(HtChu ($x + 5000) ($y + 9000) $ten)" })) }
function HtTen($x, $y, $n) { HtChu ($x + 7000) ($y - 1500) "MAT BANG TANG $n" }
function HtK($x, $y) { "[$($x - 1000),$($y - 2500),$($x + 17000),$($y + 14500)]" }
function HtRai($h, $k, $y) { "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"chi_vung`":true,`"cach`":`"$k`",$h},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":[-20000,$($y - 9000),200000,$($y + 20000)],`"l`":`"PCCC_VUNG`"},{`"op`":`"xoa`",`"l`":`"PCCC_*`"}" }
$htBac = (0..3 | ForEach-Object { NetOx 60600 (307900 + 300 * $_) 61800 (307900 + 300 * $_) }) -join ','
function HtBaSan($x, $y) { (2500, 7200, 12400 | ForEach-Object { HtChu ($x + $_) ($y + 3000) 'SAN' }) -join ',' }
function HtTum($x, $y, $w) { "$(Hcn 'TUONG' ($x - 200) ($y + 6200) ($x + 10200) ($y + 13600)),$(Hcn 'TUONG' $x ($y + 6400) ($x + $w) ($y + 13400)),$(OxCheo $x ($y + 6400) ($x + $w) ($y + 13400))" }
$dsHt = @(  # ten, y, cac m2 (tang dan), mai_rieng (hoac phan bi cat khi khoet o X), hop, hinh
  @('hop_tren, khong co ten mat bang: chi ve tang duoi, P.KT giu', 0, '19.6,24,30,36', '19.6', "`"hop`":$(HtK 0 0),`"hop_tren`":$(HtK 60000 0)", "$(HtSan 0 0 'P.KT'),$(HtX 60000 0)"),
  @('hai khung, co ten mat bang, phong o giua khong lay', 100000, '19.6,24,24,30,30,36,36', '19.6', "`"hop`":[$(HtK 0 100000),$(HtK 60000 100000)]", "$(HtSan 0 100000 'KHO'),$(HtX 60000 100000),$(HtTen 0 100000 1),$(HtTen 60000 100000 2),$(Hcn 'TUONG' 29800 99800 34200 104200),$(Hcn 'TUONG' 30000 100000 34000 104000)"),
  @('phong nho khong ten: bo ca hai mat duoi dau X', 200000, '24,30,36', '', "`"hop`":$(HtK 0 200000),`"hop_tren`":$(HtK 60000 200000)", "$(HtSan 0 200000 ''),$(HtX 60000 200000)"),
  @('o X tang tren co 4 bac thang: giu vung 70, tang duoi van bo', 300000, '24,24,30,30,36,36,70', '', "`"hop`":[$(HtK 0 300000),$(HtK 60000 300000)]", "$(HtSan 0 300000 ''),$(HtX 60000 300000),$htBac,$(HtTen 0 300000 1),$(HtTen 60000 300000 2)"),
  @('dau X trung dung mot phong co ten (phong khach thong tang): bo nhu 30/11', 400000, '24,30,36', '', "`"hop`":$(HtK 0 400000),`"hop_tren`":$(HtK 60000 400000)", "$(HtMot 0 400000 'PHONG KHACH'),$(HtX 60000 400000)"),
  @('ba tang, tang 3 co san tren o X: o X tang 2 giu vung', 500000, '24,24,24,30,30,30,36,36,36,70,70', '', "`"hop`":[$(HtK 0 500000),$(HtK 60000 500000),$(HtK 120000 500000)]", "$(HtMot 0 500000 ''),$(HtX 60000 500000),$(HtMot 120000 500000 ''),$(HtTen 0 500000 1),$(HtTen 60000 500000 2),$(HtTen 120000 500000 3)"),
  @('dau X lech 0,1 mm: nhu ca dau', 600000, '19.6,24,30,36', '19.6', "`"hop`":$(HtK 0 600000),`"hop_tren`":$(HtK 60000 600000)", "$(HtSan 0 600000 'P.KT'),$(HtX 60000 600000 0.1)"),
  @('dau X lech 0,1 mm, trung dung mot phong co ten: bo', 700000, '24,30,36', '', "`"hop`":$(HtK 0 700000),`"hop_tren`":$(HtK 60000 700000)", "$(HtMot 0 700000 'PHONG KHACH'),$(HtX 60000 700000 0.1)"),
  @('"hop" mot khung nhu cu: P.KT + san giu', 800000, '19.6,24,30,36,49', '', "`"hop`":$(HtK 0 800000)", "$(HtSan 0 800000 'P.KT'),$(HtX 60000 800000)"),
  @('khoet o X: doan 0,9 m dinh doan 1,5 m: giu ca hai', 900000, '23.4', '', '"hop":[-1000,899000,7000,919000]', "$(Hcn 'TUONG' -200 899800 6200 917700),$(Hcn 'TUONG' 0 900000 6000 917500),$(NetOx 900 900000 900 916000),$(NetOx 900 916000 6000 916000),$(OxCheo 900 900000 6000 916000)"),
  @('nhu tren, dau X lech 0,1 mm', 1000000, '23.4', '', '"hop":[-1000,999000,7000,1019000]', "$(Hcn 'TUONG' -200 999800 6200 1017700),$(Hcn 'TUONG' 0 1000000 6000 1017500),$(NetOx 900 1000000 900 1016000),$(NetOx 900 1016000 6000 1016000),$(OxCheo 900.1 1000000.1 6000.1 1016000.1)"),
  @('khoet o X: doan 0,5 m dinh doan 1,5 m: cat va in ra', 1100000, '9', '8', '"hop":[-1000,1099000,7000,1119000]', "$(Hcn 'TUONG' -200 1099800 6200 1117700),$(Hcn 'TUONG' 0 1100000 6000 1117500),$(NetOx 500 1100000 500 1116000),$(NetOx 500 1116000 6000 1116000),$(OxCheo 500 1100000 6000 1116000)"),
  @('nhu tren, dau X lech 0,1 mm', 1200000, '9', '8', '"hop":[-1000,1199000,7000,1219000]', "$(Hcn 'TUONG' -200 1199800 6200 1217700),$(Hcn 'TUONG' 0 1200000 6000 1217500),$(NetOx 500 1200000 500 1216000),$(NetOx 500 1216000 6000 1216000),$(OxCheo 500.1 1200000.1 6000.1 1216000.1)"),
  # Nguoi soat 23/12: tang tren khong con vung nao ngoai o X van chieu xuong; o X ma tang tren khong phu toi = o o tang cao nhat.
  @('mot khung trum hai tang, tang tren chi co ba o SAN + o X: san tang duoi van bo', 1300000, '24,30,36', '', '"hop":[-1000,1297500,77000,1314500]', "$(HtSan 0 1300000 ''),$(HtX 60000 1300000),$(HtBaSan 60000 1300000),$(HtTen 0 1300000 1),$(HtTen 60000 1300000 2)"),
  @('hop_tren la tang tum chi co o X', 1400000, '24,30,36', '', "`"hop`":$(HtK 0 1400000),`"hop_tren`":$(HtK 60000 1400000)", "$(HtSan 0 1400000 ''),$(HtTum 60000 1400000 10000)"),
  @('o X tang duoi, hop_tren la tang nho hon khong phu toi: khong vung', 1500000, '24,30,36', '', "`"hop`":$(HtK 0 1500000),`"hop_tren`":$(HtK 60000 1500000)", "$(HtX 0 1500000),$(Hcn 'TUONG' 59800 1499800 75600 1506200),$(Hcn 'TUONG' 60000 1500000 65000 1506000),$(Hcn 'TUONG' 65200 1500000 69200 1506000),$(Hcn 'TUONG' 69400 1500000 75400 1506000)"),
  @('tang tren chi co o X hep hon 1,5 m + WC: phan 1,5 x 7 m tang duoi ngoai o giu', 1600000, '10.5,24,30,36', '', "`"hop`":$(HtK 0 1600000),`"hop_tren`":$(HtK 60000 1600000)", "$(HtMot 0 1600000 ''),$(HtNha 60000 1600000 (HtTum 60000 1600000 8500)),$(HtBaSan 60000 1600000),$(Hcn 'TUONG' 68700 1606400 70000 1613400),$(HtChu 69350 1610000 'WC')"),
  @('tang duoi chi mot phong nam tron duoi o X tang tum', 1700000, '', '', "`"hop`":$(HtK 0 1700000),`"hop_tren`":$(HtK 60000 1700000)", "$(Hcn 'TUONG' -200 1706200 10200 1713600),$(Hcn 'TUONG' 0 1706400 10000 1713400),$(HtTum 60000 1700000 10000)"),
  @('ba tang mot khung, tang 2 chi con o X (ba o SAN): o X tang 3 van chieu xuong tang 1', 1800000, '24,24,30,30,36,36', '', '"hop":[-1000,1797500,137000,1814500]', "$(HtSan 0 1800000 ''),$(HtX 60000 1800000),$(HtBaSan 60000 1800000),$(HtX 120000 1800000),$(HtTen 0 1800000 1),$(HtTen 60000 1800000 2),$(HtTen 120000 1800000 3)"),
  @('tam o X chieu trung tuong hai net cua tang tren: co san, giu vung 70', 1900000, '24,30,36,70', '', "`"hop`":$(HtK 0 1900000),`"hop_tren`":$(HtK 60000 1900000)", "$(HtX 0 1900000),$(HtNha 60000 1900000 (Hcn 'TUONG' 60000 1906400 64900 1913400)),$(Hcn 'TUONG' 65100 1906400 70000 1913400)"))
$opHt = foreach ($c in $dsHt) { $c[5]; foreach ($k in 'khoi', 'cu') { HtRai $c[4] $k $c[1] } }
# vung da co o tang tren (T2 lam truoc): hop_tren khong lay vung do, van la buoc 1 cua tang duoi
$opHt += "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"chi_vung`":true,`"cach`":`"khoi`",`"hop`":$(HtK 60000 0)},{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"cach`":`"khoi`",`"hop`":$(HtK 0 0),`"hop_tren`":$(HtK 60000 0)},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":[-9000,-9000,50000,20000],`"l`":`"PCCC_VUNG`"},{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"cach`":`"khoi`",`"hop`":$(HtK 0 0),`"hop_tren`":$(HtK 60000 0)}"
"{`"ops`":[$($opHt -join ',')]}" | Set-Content -Encoding ascii "$T\ht.json"
'{"ops":[{"op":"rai_phong","ma":"BC_KHOI","hop_tren":[0,0,1,1],"chon":["1F"]},{"op":"rai_phong","ma":"BC_KHOI","hop":[0,0,10,10],"hop_tren":[5,5,15,15]},{"op":"rai_phong","ma":"BC_KHOI","hop":[[0,0,10,10],[20,0,30,10]],"hop_tren":[21,1,22,2]},{"op":"rai_phong","ma":"BC_KHOI","hop":[0,0,10,10],"hop_tren":[10,0,20,10]}]}' | Set-Content -Encoding ascii "$T\ht2.json"
$kbHt = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'OSMODE', '0', 'PCCC_SPEC', "$T\ht.json", 'PCCC_SPEC', "$T\ht2.json", '_.QUIT', '_Y')
$kbHt -join "`r`n" | Set-Content -Encoding ascii "$T\kbht.scr"
$motHt = $env:TKPCCC_RAI_MOT_BUOC; Remove-Item Env:TKPCCC_RAI_MOT_BUOC -ErrorAction SilentlyContinue
$pht = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbht.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbht.out.txt"
$env:TKPCCC_RAI_MOT_BUOC = $motHt
if (-not $pht.WaitForExit(120000)) { Stop-Process -Id $pht.Id -Force; $pht.WaitForExit() }
$kht = DocKq 'ht'; $kht2 = DocKq 'ht2'
function M2Ht($i) { if ($kht) { (@(@($kht.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ',') } else { "khong co kq" } }
function MaiHt($i) { if ($kht) { [regex]::Match((@($kht.rai)[$i].dong -join ' '), '(?:mai_rieng=|->[\d.+]* bo )([\d.]+)@').Groups[1].Value } }
for ($i = 0; $i -lt $dsHt.Count; $i++) { $c = $dsHt[$i]
  Kiem ((M2Ht (2 * $i)) -eq $c[2] -and (M2Ht (2 * $i + 1)) -eq $c[2] -and "$(MaiHt (2 * $i))" -eq $c[3] -and "$(MaiHt (2 * $i + 1))" -eq $c[3]) `
    "ho troi duoi dau X tang tren: $($c[0]): ca hai cach ra $($c[2]) m2 (khoi $(M2Ht (2 * $i)); cu $(M2Ht (2 * $i + 1)); mai_rieng / cat '$(MaiHt (2 * $i))')" }
$i = 2 * $dsHt.Count; $rHt = if ($kht) { @($kht.rai) } else { @() }
Kiem ($rHt.Count -eq $i + 3 -and $rHt[$i + 1].buoc -eq 1 -and (M2Ht $i) -eq '19.6,24,30,36' -and $rHt[$i + 2].buoc -eq 2 -and $rHt[$i + 2].phong -eq 4) `
  "ho troi duoi dau X tang tren: tang tren da co PCCC_VUNG thi hop_tren van dung vung tang duoi (buoc $($rHt[$i + 1].buoc): $(M2Ht $i)), goi lai rai dung 4 vung tang duoi (buoc $($rHt[$i + 2].buoc), phong $($rHt[$i + 2].phong))"
$loiHt = @(if ($kht2) { $kht2.loi | ForEach-Object { "$($_.i) $($_.ly_do -match 'ch\S+ng l\S+n \S*hop')" } }) -join ','
Kiem ($loiHt -eq '0 False,1 True,2 True') "rai_phong hop_tren giao voi mot khung hop: bao loi chong len; hai khung chung canh thi khong bao chong ($loiHt)"
$loiHt = "$(@($kht2.loi)[0].ly_do)"
Kiem ($kht2 -and $loiHt -match 'hop_tren') "rai_phong hop_tren khong co hop: bao loi ($loiHt)"
# 24/12 TANG TREN TU TIM (Karaoke Hoang Anh 2 doi chieu ban duyet): ten mat bang nam NGOAI khung quet van doc duoc; quet mot tang thi tu tim mat bang tang ngay tren cung loai ten,
#   ghep phong dat moi dung. Cung hinh nha HtNha; khung GtK dung tren ten (y - 1000), ten o y - 1500. Can cac ham Ht* o khuc tren.
function GtK($x, $y) { "[$($x - 1000),$($y - 1000),$($x + 17000),$($y + 14500)]" }
function GtTen($x, $y, $t) { HtChu ($x + 7000) ($y - 1500) $t }
function GtChuV($x, $y) { "{`"op`":`"net`",`"l`":`"0`",`"p`":[[$($x - 500),$($y - 2750)],[$x,$y],[$($x - 500),$($y + 2750)]]}" }
function GtRam($x, $y, $n) { "$(HtMot $x $y ''),$((0..($n - 1) | ForEach-Object { GtChuV ($x + 10400 + 270 * $_) ($y + 3000) }) -join ',')" } # ram doc $n chu V trong phong 36
function GtKhac($x, $y) { "$(Hcn 'TUONG' ($x - 200) ($y - 200) ($x + 15600) ($y + 6200)),$(Hcn 'TUONG' $x $y ($x + 7000) ($y + 6000)),$(Hcn 'TUONG' ($x + 7200) $y ($x + 15400) ($y + 6000)),$(HtTum $x $y 10000)" }
function GtTuong($y, $l) { ($l | ForEach-Object { Hcn 'TUONG' $_[0] ($y + $_[1]) $_[2] ($y + $_[3]) }) -join ',' }
function GtBong($x, $y, $r, $t) { "{`"op`":`"tron`",`"l`":`"TRUC`",`"c`":[$x,$y],`"r`":$r},$(HtChu $x $y $t)" }
function Gt3Tang($y) { # ba tang khac bo tri, buoc 33 m, truc 1-4 o duoi, truc A-C o ca hai ben; tang 3 co o X 3,8 x 6,8
  $r = @(@(0, 0, 9000, 7500), @(9000, 0, 16000, 4000), @(9000, 4000, 16000, 7500)), @(@(0, 0, 5000, 6500), @(5000, 0, 9000, 6500), @(9000, 0, 14500, 6500)), @(@(0, 0, 5000, 7000), @(5000, 0, 9000, 7000), @(9000, 0, 13500, 7000)); $xm = 16000, 14500, 13500; $yt = 7500, 6500, 7000
  $o = foreach ($i in 0, 1, 2) { $x = 33000 * $i; Hcn 'TUONG' ($x - 100) ($y - 100) ($x + $xm[$i] + 100) ($y + $yt[$i] + 100); foreach ($q in $r[$i]) { Hcn 'TUONG' ($x + $q[0] + 100) ($y + $q[1] + 100) ($x + $q[2] - 100) ($y + $q[3] - 100) }
    $k = 0; foreach ($a in 0, 5000, 9000, 16000) { $k++; GtBong ($x + $a) ($y - 3000) 400 "$k" }; $k = 0; foreach ($b in 0, 4000, 7500) { $n = 'ABC'[$k++]; GtBong ($x - 3000) ($y + $b) 400 $n; GtBong ($x + $xm[$i] + 3000) ($y + $b) 400 $n }; HtChu ($x + 7000) ($y - 5500) "MAT BANG TANG $($i + 1)" }
  "$($o -join ','),$(OxCheo 71100 ($y + 100) 74900 ($y + 6900))" }
function GtLoNho($y, $chu) { "$(HtMot 0 $y ''),$(Hcn 'TUONG' 10200 ($y + 6200) 13600 ($y + 10200)),$(Hcn 'TUONG' 10400 ($y + 6400) 13400 ($y + 10000)),$(OxCheo 10400 ($y + 6400) 13400 ($y + 10000)),$(if ($chu) { "$(HtChu 11900 ($y + 7000) $chu)," })$(HtMot 60000 $y ''),$(Hcn 'TUONG' 70200 ($y + 6200) 75600 ($y + 13600)),$(Hcn 'TUONG' 70400 ($y + 6400) 75400 ($y + 13400)),$(GtTen 0 $y 'MAT BANG BAO CHAY TANG 2'),$(GtTen 60000 $y 'MAT BANG BAO CHAY TANG 3')" }
$dsGt = @(  # ten, y, cac m2, mau dong bao, hop, hinh
  @('hai tang, ten ngoai khung, quet hai khung: bo san 70 duoi lo', 0, '24,24,30,30,36,36', 'ten_ngoai_khung=.*mat_bang_tang=1,2', "`"hop`":[$(GtK 0 0),$(GtK 60000 0)]", "$(HtMot 0 0 ''),$(HtX 60000 0),$(GtTen 0 0 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 0 'MAT BANG BAO CHAY TANG 2')"),
  @('quet mot tang, tu tim tang tren: bo san 70 duoi lo', 100000, '24,30,36', 'tang_tren=tu tim "MAT BANG BAO CHAY TANG 2" @67', "`"hop`":$(GtK 0 100000)", "$(HtMot 0 100000 ''),$(HtX 60000 100000),$(GtTen 0 100000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 100000 'MAT BANG BAO CHAY TANG 2')"),
  @('ten khac loai: khong ghep, nhu quet mot tang', 200000, '24,30,36,70', 'tang_tren=khong dung', "`"hop`":$(GtK 0 200000)", "$(HtMot 0 200000 ''),$(HtX 60000 200000),$(GtTen 0 200000 'MAT BANG CHUA CHAY TANG 1'),$(GtTen 60000 200000 'MAT BANG KIEN TRUC TANG 2')"),
  @('cung loai ma ghep phong khong dat: nhu quet mot tang', 300000, '24,30,36,70', 'tang_tren=khong dung .*3 ph', "`"hop`":$(GtK 0 300000)", "$(HtMot 0 300000 ''),$(GtKhac 60000 300000),$(GtTen 0 300000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 300000 'MAT BANG BAO CHAY TANG 2')"),
  @('o X tang 2, tang 3 tu tim co san o do: giu vung 70', 400000, '24,30,36,70', 'tang_tren=tu tim "MAT BANG BAO CHAY TANG 3"', "`"hop`":$(GtK 0 400000)", "$(HtX 0 400000),$(HtMot 60000 400000 ''),$(GtTen 0 400000 'MAT BANG BAO CHAY TANG 2'),$(GtTen 60000 400000 'MAT BANG BAO CHAY TANG 3')"),
  @('"hop_tren": false: khong tu tim', 500000, '24,30,36,70', '', "`"hop`":$(GtK 0 500000),`"hop_tren`":false", "$(HtMot 0 500000 ''),$(HtX 60000 500000),$(GtTen 0 500000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 500000 'MAT BANG BAO CHAY TANG 2')"),
  # Hoang Anh 2: moi to ghi ten hai lan (duoi hinh + khung ten ben phai), ten gan tang 2 nhat la ten o khung ten cua to tang 1; hinh dat trong hai to lech nhau 2 m
  @('moi to hai ten (duoi hinh, khung ten): van tim ra tang 2', 600000, '24,30,36', 'tang_tren=tu tim "MAT BANG BAO CHAY TANG 2" @67', "`"hop`":$(GtK 0 600000)", "$(HtMot 0 600000 ''),$(HtX 60000 600000),$(GtTen 0 600000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 600000 'MAT BANG BAO CHAY TANG 2'),$(GtTen 38000 597000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 100000 597000 'MAT BANG BAO CHAY TANG 2')"),
  @('nha mot tang canh hai nha hai tang cung ten: khong lay tang 2 cua nha ben', 700000, '24,30,36,70', 'tang_tren=khong dung', "`"hop`":$(GtK 0 700000)", "$(HtMot 0 700000 ''),$(HtX 60000 740000),$(GtTen 0 700000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 700000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 120000 700000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 740000 'MAT BANG BAO CHAY TANG 2'),$(GtTen 120000 740000 'MAT BANG BAO CHAY TANG 2')"),
  # Nguoi soat 24/12: tang tren cua nha khac, khong phai tang ke, tang dien hinh deu lam mat phong that
  @('nha A mot tang, nha B hai tang (ten khac nha): khong lay tang 2 nha B', 800000, '24,30,36,70', 'tang_tren=khong dung', "`"hop`":$(GtK 0 800000)", "$(HtMot 0 800000 ''),$(GtTen 0 800000 'MAT BANG BAO CHAY NHA A TANG 1'),$(HtMot 60000 800000 ''),$(GtTen 60000 800000 'MAT BANG BAO CHAY NHA B TANG 1'),$(HtX 120000 800000),$(GtTen 120000 800000 'MAT BANG BAO CHAY NHA B TANG 2')"),
  @('chi co NHA A TANG 1 va NHA B TANG 2: khong ghep', 900000, '24,30,36,70', 'tang_tren=khong dung', "`"hop`":$(GtK 0 900000)", "$(HtMot 0 900000 ''),$(GtTen 0 900000 'MAT BANG BAO CHAY NHA A TANG 1'),$(HtX 60000 900000),$(GtTen 60000 900000 'MAT BANG BAO CHAY NHA B TANG 2')"),
  @('hai nha trung ten, hang A1 B1 A2 B2, chi A2 co lo: quet B1 lay B2', 1000000, '24,30,36,70', 'tang_tren=tu tim "MAT BANG BAO CHAY TANG 2" @187', "`"hop`":$(GtK 60000 1000000)", "$(HtMot 0 1000000 ''),$(GtTen 0 1000000 'MAT BANG BAO CHAY TANG 1'),$(HtMot 60000 1000000 ''),$(GtTen 60000 1000000 'MAT BANG BAO CHAY TANG 1'),$(HtX 120000 1000000),$(GtTen 120000 1000000 'MAT BANG BAO CHAY TANG 2'),$(HtMot 180000 1000000 ''),$(GtTen 180000 1000000 'MAT BANG BAO CHAY TANG 2')"),
  @('hai nha trung ten, hang A1 A2 B1 B2, chi A2 co lo: quet B1 lay B2', 1100000, '24,30,36,70', 'tang_tren=tu tim "MAT BANG BAO CHAY TANG 2" @187', "`"hop`":$(GtK 118000 1100000)", "$(HtMot 0 1100000 ''),$(GtTen 0 1100000 'MAT BANG BAO CHAY TANG 1'),$(HtX 62000 1100000),$(GtTen 62000 1100000 'MAT BANG BAO CHAY TANG 2'),$(HtMot 118000 1100000 ''),$(GtTen 118000 1100000 'MAT BANG BAO CHAY TANG 1'),$(HtMot 180000 1100000 ''),$(GtTen 180000 1100000 'MAT BANG BAO CHAY TANG 2')"),
  @('hai mat bang tang 2 cung ten: khong ro cai nao, khong ghep', 1200000, '24,30,36,70', 'tang_tren=khong dung', "`"hop`":$(GtK 60000 1200000)", "$(HtX 0 1200000),$(GtTen 0 1200000 'MAT BANG BAO CHAY TANG 2'),$(HtMot 60000 1200000 ''),$(GtTen 60000 1200000 'MAT BANG BAO CHAY TANG 1'),$(HtMot 121000 1200000 ''),$(GtTen 121000 1200000 'MAT BANG BAO CHAY TANG 2')"),
  @('thieu tang 2, chi co tang 3: khong ghep', 1300000, '24,30,36,70', 'tang_tren=khong dung', "`"hop`":$(GtK 0 1300000)", "$(HtMot 0 1300000 ''),$(GtTen 0 1300000 'MAT BANG BAO CHAY TANG 1'),$(HtX 60000 1300000),$(GtTen 60000 1300000 'MAT BANG BAO CHAY TANG 3')"),
  @('tang dien hinh 2-5, tang 6 co lo: khong ghep', 1400000, '24,30,36,70', 'tang_tren=khong dung', "`"hop`":$(GtK 0 1400000)", "$(HtMot 0 1400000 ''),$(GtTen 0 1400000 'MAT BANG BAO CHAY TANG 2-5'),$(HtX 60000 1400000),$(GtTen 60000 1400000 'MAT BANG BAO CHAY TANG 6')"),
  @('ram doc hai tang nam cung hang, ram tang tren dai hon: tang duoi van khong co vung o ram', 1600000, '24,30,70', 'tang_tren=tu tim', "`"hop`":$(GtK 0 1600000)", "$(GtRam 0 1600000 14),$(GtRam 60000 1600000 16),$(GtTen 0 1600000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 1600000 'MAT BANG BAO CHAY TANG 2')"),
  # sanh chu L 10,3 m2 (2,3 x 1,6 + 1,4 x 4,8), o X 2,7 x 6 cua tang tren phu 5,5 m2: con 4,8 m2 chu L (2A/P 0,91 m), nguoi van dung duoc
  @('sanh nho chu L con lai ben o thong tang: giu vung 4,8', 1700000, '4.8,24,30,36,70', 'tang_tren=tu tim', "`"hop`":$(GtK 0 1700000)", "$(HtMot 0 1700000 ''),$(GtTuong 1700000 @(@(10200, 11400, 10400, 13400), @(10200, 13200, 14270, 13400), @(14070, 8200, 14270, 13400), @(12500, 8200, 14270, 8400), @(12500, 8200, 12700, 11600), @(10200, 11400, 12700, 11600))),$(HtMot 60000 1700000 ''),$(GtTuong 1700000 @(@(70200, 6200, 70400, 13600), @(70200, 6200, 75600, 6400), @(70200, 13400, 72700, 13600), @(72500, 6200, 72700, 13600), @(72500, 12380, 75600, 12580), @(75400, 6200, 75600, 12580))),$(OxCheo 72700 1706400 75400 1712380),$(GtTen 0 1700000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 1700000 'MAT BANG BAO CHAY TANG 2')"),
  # chung cu 27/12: o X 3 x 3,6 m (co gieng) ghi THONG TANG, tang tren co san = lo thong tang, co vung 10,8; khong ghi chu thi la gieng / hop ky thuat
  @('o X nho ghi THONG TANG, tang tren co san: co vung', 1800000, '10.8,24,30,36,70', 'tang_tren=tu tim', "`"hop`":$(GtK 0 1800000)", (GtLoNho 1800000 'THONG TANG')),
  @('o X nho, hai chu roi GEN KT va THONG TANG: hop gen, khong vung', 1850000, '24,30,36,70', 'tang_tren=tu tim', "`"hop`":$(GtK 0 1850000)", "$(GtLoNho 1850000 'THONG TANG'),$(HtChu 11900 1859000 'GEN KT')"),
  @('ba tang mot hang cach 33 m, bong truc hai ben: bong cua tang 3 khong tinh cho tang 2', 1950000, '22.4,25.8,29.2,30.2,32.6,33.4,64.2', 'ghep_tang=1/2:truc\(4x3\).*2/3:truc\(3x3\)', '"hop":[-7000,1943000,88000,1964000]', (Gt3Tang 1950000)),
  @('o X nho khong ghi chu, tang tren co san: khong vung', 1900000, '24,30,36,70', 'tang_tren=tu tim', "`"hop`":$(GtK 0 1900000)", (GtLoNho 1900000 '')),
  @('tang dien hinh 2-5, mai co lo: khong ghep', 1500000, '24,30,36,70', 'tang_tren=khong dung', "`"hop`":$(GtK 0 1500000)", "$(HtMot 0 1500000 ''),$(GtTen 0 1500000 'MAT BANG BAO CHAY TANG 2-5'),$(HtX 60000 1500000),$(GtTen 60000 1500000 'MAT BANG BAO CHAY MAI')"))
# moi ca ve rieng roi xoa: may tim ten mat bang tren ca ban ve; cuoi cung ve lai ca 2 cho PCCC_RAI go tay
$opGt = foreach ($c in $dsGt) { $c[5]; foreach ($k in 'khoi', 'cu') { HtRai $c[4] $k $c[1] }; '{"op":"xoa","hop":[-30000,-30000,900000,2000000]}' }; $opGt += $dsGt[1][5]
"{`"ops`":[$($opGt -join ',')]}" | Set-Content -Encoding ascii "$T\gt.json"
"{`"ops`":[{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":[-20000,91000,200000,120000],`"l`":`"PCCC_VUNG`"}]}" | Set-Content -Encoding ascii "$T\gt2.json"
# so phong 1-3 va the cua D1-D4 trong vong tron, moi tang mot cho, khong phai ten truc; bong truc tang 1 co them bong chen thang chong len
$soGt = foreach ($c in @(1000, 301500, '1'), @(6200, 301500, '2'), @(10400, 301500, '3'), @(61500, 301200, '1'), @(68500, 301200, '2'), @(74000, 301200, '3'), @(2500, 299500, 'D1'), @(7000, 299500, 'D2'), @(9900, 299500, 'D3'), @(13000, 299500, 'D4'), @(63500, 299500, 'D1'), @(69100, 299500, 'D2'), @(71000, 299500, 'D3'), @(74500, 299500, 'D4')) { GtBong $c[0] $c[1] 250 $c[2] }
$soGt += foreach ($c in @(0, 297500, '1'), @(7100, 297500, '2'), @(15500, 297500, '3'), @(-2500, 300000, 'A'), @(-2500, 306200, 'B')) { GtBong $c[0] $c[1] 400 $c[2] }
# 27/12 (chung cu): ca luoi truc la MOT block (LUOIGT), bong truc la block con co ATTRIBUTE (MODULGT): Explode lam mat ATTRIBUTE nen khong ghep duoc tang. Hinh nhu ca "cung loai ma ghep phong khong dat".
"{`"ops`":[{`"op`":`"xoa`",`"hop`":[-30000,-30000,900000,2000000]},$(HtMot 0 300000 ''),$(GtKhac 60000 300000),$(GtTen 0 300000 'MAT BANG BAO CHAY TANG 1'),$(GtTen 60000 300000 'MAT BANG BAO CHAY TANG 2'),$($soGt -join ',')]}" | Set-Content -Encoding ascii "$T\gt3.json"
$hopGt = "`"hop`":$(GtK 0 300000)"
"{`"ops`":[$(HtRai $hopGt 'khoi' 300000),$(HtRai $hopGt 'cu' 300000)]}" | Set-Content -Encoding ascii "$T\gt4.json"
$lspGt = @("(entmake '((0 . `"BLOCK`") (2 . `"MODULGT`") (70 . 2) (10 0.0 0.0 0.0)))(entmake '((0 . `"CIRCLE`") (8 . `"0`") (10 0.0 0.0 0.0) (40 . 400.0)))(entmake '((0 . `"ATTDEF`") (8 . `"0`") (10 -100.0 -150.0 0.0) (40 . 300.0) (1 . `"`") (3 . `"TEN`") (2 . `"X`") (70 . 0)))(entmake '((0 . `"ENDBLK`")))(princ)",
  "(entmake '((0 . `"BLOCK`") (2 . `"LUOIGT`") (70 . 0) (10 0.0 0.0 0.0)))(princ)") +
  @(@(0, -2500, '1'), @(7100, -2500, '2'), @(15500, -2500, '3'), @(-2500, 0, 'A'), @(-2500, 6200, 'B') | ForEach-Object { "(entmake '((0 . `"INSERT`") (2 . `"MODULGT`") (8 . `"0`") (66 . 1) (10 $($_[0]).0 $($_[1]).0 0.0)))(entmake '((0 . `"ATTRIB`") (8 . `"0`") (10 $($_[0] - 100).0 $($_[1] - 150).0 0.0) (40 . 300.0) (1 . `"$($_[2])`") (2 . `"X`") (70 . 0)))(entmake '((0 . `"SEQEND`")))(princ)" }) +
  @("(entmake '((0 . `"ENDBLK`")))(entmake '((0 . `"INSERT`") (2 . `"LUOIGT`") (8 . `"0`") (10 0.0 300000.0 0.0)))(entmake '((0 . `"INSERT`") (2 . `"LUOIGT`") (8 . `"0`") (10 60000.0 300000.0 0.0)))(princ)")
$kbGt = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'OSMODE', '0', 'PCCC_SPEC', "$T\gt.json", '_.ZOOM', 'W', '-2000,98000', '80000,116000',
  'PCCC_RAI', 'BC_KHOI', '', '', 'C', '-1000,99000', '17000,114500', '', '', '', 'PCCC_SPEC', "$T\gt2.json", 'PCCC_SPEC', "$T\gt3.json") + $lspGt + @('PCCC_SPEC', "$T\gt4.json", '_.QUIT', '_Y')
$kbGt -join "`r`n" | Set-Content -Encoding ascii "$T\kbgt.scr"
$motGt = $env:TKPCCC_RAI_MOT_BUOC; Remove-Item Env:TKPCCC_RAI_MOT_BUOC -ErrorAction SilentlyContinue
$pgt = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbgt.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbgt.out.txt"
$env:TKPCCC_RAI_MOT_BUOC = $motGt
if (-not $pgt.WaitForExit(120000)) { Stop-Process -Id $pgt.Id -Force; $pgt.WaitForExit() }
$kgt = DocKq 'gt'; $kgt2 = DocKq 'gt2'; $kgt4 = DocKq 'gt4'
function M2Gt($d) { (@($d.ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ',') }
for ($i = 0; $i -lt $dsGt.Count; $i++) { $c = $dsGt[$i]
  $m2Gt = @(0, 1 | ForEach-Object { if ($kgt) { M2Gt @($kgt.doc)[2 * $i + $_] } }); $dongGt = @(0, 1 | ForEach-Object { if ($kgt) { @($kgt.rai)[2 * $i + $_].dong -join ' ' } })
  $dungGt = @($dongGt | Where-Object { if ($c[3]) { $_ -match $c[3] } else { $_ -and $_ -notmatch 'tang_tren=' } }).Count
  Kiem ($m2Gt.Count -eq 2 -and $m2Gt[0] -eq $c[2] -and $m2Gt[1] -eq $c[2] -and $dungGt -eq 2) "tang tren tu tim: $($c[0]): ca hai cach ra $($c[2]) m2 (khoi $($m2Gt[0]); cu $($m2Gt[1]); dong bao dung $dungGt/2)" }
$m2Gt = if ($kgt2) { M2Gt @($kgt2.doc)[0] }
Kiem ($m2Gt -eq '24,30,36') "tang tren tu tim: PCCC_RAI go tay quet mot tang cung bo san 70 duoi lo tang tren ($m2Gt)"
$m2Gt = @(0, 1 | ForEach-Object { if ($kgt4) { M2Gt @($kgt4.doc)[$_] } }); $dongGt = @(0, 1 | ForEach-Object { if ($kgt4) { @($kgt4.rai)[$_].dong -join ' ' } })
Kiem ($m2Gt.Count -eq 2 -and $m2Gt[0] -eq '24,30,36' -and $m2Gt[1] -eq '24,30,36' -and @($dongGt | Where-Object { $_ -match 'tang_tren=tu tim' }).Count -eq 2) "tang tren tu tim: luoi truc la mot block, ten truc trong ATTRIBUTE cua block con: ghep duoc theo ten truc du hai tang khong co phong trung co (khoi $($m2Gt[0]); cu $($m2Gt[1]); $([regex]::Match("$($dongGt[0])", 'tang_tren=.{0,60}').Value))"
# 24/12 W3 MAT HEP (DaiHep, BuongHaiVe): mat PhongThat bo vi hep. (a) dai 1,2 m giua hai phong, cua lua sang mot ben = vung rieng; (b) dai mo thang sang phong, khong cua = nhap vao phong;
#   (c) buong thang hai ve co hoc cua 0,5 m, hop bac 48 % = khong vung. Doi chung: lo gia, net cheo dau X, dai ngoai cua so mat dung, sanh rong canh thang.
function MhDai($x, $phai) { # phong 4 x 3,2 | vach 100 co cua lua 2,2 m | dai 1,2 x 3,2 | vach 100 | phong 4 x 3,2 ($phai = 1) hoac ngoai nha
  $xp = if ($phai) { $x + 9600 } else { $x + 5400 }
  "$(Hcn 'TUONG' ($x - 200) -200 $xp 0),$(Hcn 'TUONG' ($x - 200) 3200 $xp 3400),$(Hcn 'TUONG' ($x - 200) 0 $x 3200),$(Hcn 'TUONG' ($x + 4000) 0 ($x + 4100) 500),$(Hcn 'TUONG' ($x + 4000) 2700 ($x + 4100) 3200),$((4000, 4040, 4060, 4100 | ForEach-Object { NetOx ($x + $_) 500 ($x + $_) 2700 }) -join ','),$(Hcn 'TUONG' ($x + 5300) 0 ($x + 5400) 3200)$(if ($phai) { ",$(Hcn 'TUONG' ($x + 9400) 0 ($x + 9600) 3200)" })" }
function MhL($x, $tren) { # phong 8 x 3, tuong tren 100 dai 3,5 m, phan con lai mo sang dai 4,5 x 1,1 m; ben trai dai, qua cua lua 0,9 m, la o 3,4 x 1,1 m; tuong phai co cua lua 3,2 m chay qua ca mieng dai (P.M01 lung: dau tuong nhin sang o cua thi may bac cau 4,5 m); $tren = 1: tren dai la phong 8 x 3
  "$(Hcn 'TUONG' ($x - 200) -200 ($x + 8200) 0),$(Hcn 'TUONG' ($x - 200) 0 $x 7500),$(Hcn 'TUONG' ($x + 8000) 0 ($x + 8100) 400),$(Hcn 'TUONG' ($x + 8000) 3600 ($x + 8100) 7500),$((8000, 8040, 8060, 8100 | ForEach-Object { NetOx ($x + $_) 400 ($x + $_) 3600 }) -join ','),$(Hcn 'TUONG' $x 3000 ($x + 3500) 3100),$(Hcn 'TUONG' ($x + 9500) 0 ($x + 9700) 4200),$((3400, 3440, 3460, 3500 | ForEach-Object { NetOx ($x + $_) 3100 ($x + $_) 4000 }) -join ','),$(HcDa @(@(0, 4200), @(3400, 4200), @(3400, 4000), @(3500, 4000), @(3500, 4200), @(8000, 4200), @(8000, 4300), @(0, 4300) | ForEach-Object { , @(($x + $_[0]), $_[1]) }))$(if ($tren) { ",$(Hcn 'TUONG' $x 7300 ($x + 8000) 7500)" })" }
function MhThang($x, $w) { # hai ve rong 1,9 m, ve phai co net cat nen bac dai 0,9 roi 0,8 m, 9 khe bac 250, net bac tren ve chung; hoc 0,5 x 1,4 m, cua so 0,7 m ben ve phai (nha pho lung); long rong $w; phong 4 x 6 canh ben
  "$(Hcn 'TUONG' ($x - 100) 0 $x 4300),$(Hcn 'TUONG' ($x - 100) 4300 ($x + $w + 100) 4400),$(Hcn 'TUONG' ($x - 100) -100 ($x + $w + 600) 0),$(Hcn 'TUONG' ($x + $w) 2300 ($x + $w + 100) 4300),$(Hcn 'TUONG' ($x + $w + 500) 0 ($x + $w + 600) 1100)," +
  "$(HcDa @(@(0, 1600), @(100, 1600), @(100, 1500), @(600, 1500), @(600, 1100), @(500, 1100), @(500, 1400), @(0, 1400)  | ForEach-Object { , @(($x + $w + $_[0]), $_[1]) })),$((0, 40, 60, 100 | ForEach-Object { NetOx ($x + $w + $_) 1600 ($x + $w + $_) 2300 }) -join ',')," +
  "$((0..8 | ForEach-Object { NetOx $x (1050 + 250 * $_) ($x + 900) (1050 + 250 * $_) }) -join ','),$((2..8 | ForEach-Object { NetOx ($x + $(if ($_ -lt 5) { 1000 } else { 1100 })) (1050 + 250 * $_) ($x + 1900) (1050 + 250 * $_) }) -join ','),$(NetOx $x 3300 ($x + 1900) 3300),$(Hcn 'TUONG' ($x + $w + 1800) -200 ($x + $w + 6200) 6200),$(Hcn 'TUONG' ($x + $w + 2000) 0 ($x + $w + 6000) 6000)" }
function MhGieng($x, $chu) { # phong 4 x 3,5 co cua so 1,2 m nhin ra o 1,2 x 3,5 m co chu, phong 4 x 3,5 (soat 24/12)
  "$(Hcn 'TUONG' ($x - 200) -200 ($x + 9600) 0),$(Hcn 'TUONG' ($x - 200) 3500 ($x + 9600) 3700),$(Hcn 'TUONG' ($x - 200) 0 $x 3500),$(Hcn 'TUONG' ($x + 9400) 0 ($x + 9600) 3500),$(Hcn 'TUONG' ($x + 5300) 0 ($x + 5400) 3500),$(Hcn 'TUONG' ($x + 4000) 0 ($x + 4100) 1000),$(Hcn 'TUONG' ($x + 4000) 2200 ($x + 4100) 3500)," +
  "$((4000, 4040, 4060, 4100 | ForEach-Object { NetOx ($x + $_) 1000 ($x + $_) 2200 }) -join ','),{`"op`":`"chu`",`"l`":`"CHU`",`"t`":`"$chu`",`"cao`":120,`"p`":[$($x + 4700),1750],`"can`":`"giua`"}" }
function MhHaiVe($x, $w, $y, $n, $b, $cat = 0) { "$((0..($n - 1) | ForEach-Object { NetOx $x ($y + $b * $_) ($x + $w / 2 - 50) ($y + $b * $_); NetOx ($x + $w / 2 + 50 + $(if ($_ -ge 4) { $cat } else { 0 })) ($y + $b * $_) ($x + $w) ($y + $b * $_) }) -join ',')" } # hai ve thang canh nhau, $n net bac moi ve; $cat: tu bac thu 5 ve phai lui vao $cat mm (net cat)
function MhThangDai($x) { # buong thang hai ve 2,6 x 4,6 m (hop bac 54 %), dai 1,1 x 3 m mo thang ra chieu nghi, phong 4 x 4,6
  "$(Hcn 'TUONG' ($x - 200) -200 ($x + 8100) 0),$(Hcn 'TUONG' ($x - 200) 4600 ($x + 8100) 4800),$(Hcn 'TUONG' ($x - 200) 0 $x 4600),$(Hcn 'TUONG' ($x + 7900) 0 ($x + 8100) 4600),$(Hcn 'TUONG' ($x + 2600) 900 ($x + 2700) 4600),$(Hcn 'TUONG' ($x + 3800) 0 ($x + 3900) 4600),$(Hcn 'TUONG' ($x + 2700) 3000 ($x + 3800) 3100),$(MhHaiVe $x 2600 1200 11 250)" }
function MhHl($x) { # phong 4 x 8 | vach 200 co o mo 0,9 m | hanh lang 1,1 x 8 | vach 200 co o mo 0,9 m | phong 4 x 8 (soat lan hai 24/12)
  "$(Hcn 'TUONG' ($x - 200) -200 ($x + 9700) 0),$(Hcn 'TUONG' ($x - 200) 8000 ($x + 9700) 8200),$(Hcn 'TUONG' ($x - 200) 0 $x 8000),$(Hcn 'TUONG' ($x + 9500) 0 ($x + 9700) 8000),$((4000, 5300 | ForEach-Object { "$(Hcn 'TUONG' ($x + $_) 0 ($x + $_ + 200) 3000),$(Hcn 'TUONG' ($x + $_) 3900 ($x + $_ + 200) 8000)" }) -join ',')" }
$dsMh = @(  # ten, x0, cac m2, sai so, hinh
  @('(b) hanh lang 1,1 x 8 m giua hai phong 4 x 8, chi co o mo 0,9 m khong cua: vung rieng', 240000, @(8.8, 32, 32), 0.05, (MhHl 240000)),
  @('(a) dai 1,2 m giua hai phong, cua lua: vung rieng', 0, @(3.84, 12.8, 12.8), 0.05, (MhDai 0 1)),
  @('(a) doi chung: lo gia cung co, ben kia ngoai nha', 20000, @(12.8), 0.05, (MhDai 20000 0)),
  @('(a) doi chung: net cheo chay qua dai', 40000, @(12.8, 12.8), 0.05, "$(MhDai 40000 1),$(NetOx 44100 0 49400 3200)"),
  @('(b) dai 4,5 x 1,1 m mo sang phong: mot vung; o 3,4 x 1,1 m co cua: vung rieng', 60000, @(3.74, 24, 29.4), 0.05, (MhL 60000 1)),
  @('(b) doi chung: dai ngoai cua so hai net cua mat dung', 80000, @(24), 0.05, "$(MhL 80000 0),$(NetOx 83500 3000 88000 3000),$(NetOx 83500 3100 88000 3100)"),
  @('(c) buong thang hai ve co hoc cua: khong vung', 100000, @(24), 0.05, (MhThang 100000 1900)),
  @('(c) doi chung: sanh rong 4 m canh thang giu vung', 120000, @(16.1, 24), 0.05, (MhThang 120000 4000)),
  @('(a) am: dai mo thang ra chieu nghi khong nhap vao buong thang, buong thang van khong vung', 140000, @(18.4), 0.05, (MhThangDai 140000)),
  @('(b) am: phong co thang ho nho van nhan dai hep (29,4 - thang 2 x 2)', 160000, @(3.74, 24, 25.4), 0.05, "$(MhL 160000 1),$(MhHaiVe 160000 2000 300 9 250)"),
  @('(b) am: o hep co chu GIENG TROI khong vung', 180000, @(14, 14), 0.05, (MhGieng 180000 'GIENG TROI')),
  @('(b) am: o hep co chu HOP KY THUAT khong vung', 200000, @(14, 14), 0.05, (MhGieng 200000 'HOP KY THUAT')),
  @('(c) am: phong co ten thong voi thang hai ve, moi dau <= 1 lan be ngang: giu vung (18 - ve trai 1,45 x 2,16)', 220000, @(14.87), 0.05, "$(PhongTc 220000 3000 6000),$(MhHaiVe 220000 3000 2800 9 270 100),{`"op`":`"chu`",`"l`":`"CHU`",`"t`":`"PHONG KHACH`",`"cao`":200,`"p`":[221500,1300],`"can`":`"giua`"}"))
$opMh = foreach ($c in $dsMh) { $h = "[$($c[1] - 1500),-1500,$($c[1] + 12000),8500]"; $c[4]; "{`"op`":`"rai_phong`",`"cach`":`"khoi`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}" }
"{`"ops`":[$($opMh -join ',')]}" | Set-Content -Encoding ascii "$T\mh.json"
@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\mh.dwg`"", 'PCCC_SPEC', "$T\mh.json", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kbmh.scr"
$pmh = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbmh.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbmh.out.txt"
if (-not $pmh.WaitForExit(120000)) { Stop-Process -Id $pmh.Id -Force; $pmh.WaitForExit() }
$kmh = DocKq 'mh'
for ($i = 0; $i -lt $dsMh.Count; $i++) { $c = $dsMh[$i]
  $m2 = @(if ($kmh) { @($kmh.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object })
  $dung = $m2.Count -eq $c[2].Count; for ($j = 0; $dung -and $j -lt $m2.Count; $j++) { $dung = [Math]::Abs($m2[$j] - $c[2][$j]) -le $c[3] }
  Kiem $dung "Mat hep $($c[0]): $($c[2] -join ' | ') +- $($c[3]) m2 (co: $($m2 -join ' | '); loi: $(@($kmh.loi | Where-Object { $_ } | ForEach-Object { $_.ly_do }) -join '; '))" }

# 26/12 VACH KINH giua hai cot (hoi truong thong ra ban cong, Hoang Gia T2): tam kinh dung o mep trong do khung nen cach cot 50-100 mm van la ranh (ToiHetDo, RanhKinh), them sau khi bac cau;
#   chu VACH KINH la ghi chu, khong phai ten phong (tenKhac); cach nao nuot ban cong thi khong duoc cong m2 (boDung). A vach kinh hai nhip, C nhip trai co cua di + chu VACH KINH, B cua so kinh 6 m trong tuong (doi chung),
#   D nha pho 5 m, kinh tua hai hong tuong, khong cot, khong cua. Ba huong 0 / xoay 90 / lat, cach khoi | tu. Bo ban va: A, C ra 82,08, D ra 38 (nuot ban cong).
#   A1, A2 (canh): o kinh sat goc phong 9 x 4,5, ben kia la mau tuong hai net 250 mm (A1) hoac cua di 0,95 roi tuong cut 450 (A2): kinh ma thanh khoi tuong thi che ma o cua, cau 9 m chem doi phong, A1 41,02 thanh 23,92 + 17,16, A2 40,92 thanh 20,73 + 20,22.
#   Canh dai khong phai ranh thi phai bo (RanhKinh, DungNenKhoi): HQ quay 300 mm ba net giua tuong va cot chem phong 62,5 thanh 30,95 + 30,41; LL2 lo gia, lan can hai net co tru: khong phai kinh, khong them vung, khong dong soat;
#   V1K tam kinh roi o goc hanh lang vong: chan duong cat, 40,02 + 17,2 dinh nhau; C3K tam kinh roi sau cua khong ma: hai ben cua dinh lam mot vung; D2N (them tam kinh gan mot dau vao tuong), OF1, C1B phong hop kinh giua bon cot trong van phong 165, 108, 235,2 m2 (C1B lung xay gach): van phong mat vung, bi coi la hanh lang vong va chem 5 manh; FI1 tam kinh 1 m gan vao tuong loi: mat 18,9 m2 hanh lang.
#   D1F hanh lang vong quanh ba phong vach kinh: mot vung nhu truoc 26/12, khong mat hanh lang; LK lo gia lan can kinh chi co ghi chu GACH, DOC 1%, LC ban cong chu L lan can kinh: giu vung, mot dong can_soat; LT nhu LK nhung co chu ten phong: khong dong nao.
#   E (mot huong, cach tu): phong 10 x 7 co vach lung va 16 bac thang ben phai, them phong co vach mot net: khoi cung bo buong thang, cach cu phu len do thi khong duoc cong m2 hay tinh mang trong. Bo boDung: 66,35 | 18,72 | 18,72.
#   Dot hai 26/12. CL cua lua hai canh giua hai o kinh co dinh (RanhKinh noi ranh qua khoang giua), K2 khung hai lop kinh 0 / 10 / 90 / 100 co do (ToiHetDo), TH tam kinh roi doc ve thang duoi mep san tang tren: bo dai kinh thi phai do lai khoang thang
#   (KhoangThang trong vong dung lai cua DungNenKhoi). TB nhu E, them chu THANG BO: buong thang bo theo chu cung khong duoc cong m2 (boDung). CX ba cua hang mat tien kinh, ngan nhau bang vach kinh khung 50 ma khoi cung chua nhan: phai lay cach cu (gopKinh); cach cu kep phong giua theo mat cot nen 36,77 thay vi 38,7 (28/12 da om hoc 4,6 x 0,3 giua hai cot mat tien, truoc do 35,15).
#   CY nhu CX, bon cua hang: khong phai cach cu xe vun (tC - gopKinh). OP van phong mo 24 x 12 mat tien kinh, ban va ke ve mot net chia o, mot vach kinh hai net 12 mm giua hai o co ten, them KHO ap tuong: van la xe vun, giu 285,6.
#   SV sanh mat tien kinh co vach lung chua lo mo 3,6 m, hai chu ten: KHONG chia (luat 30/11: khong chia o vach lung, chu ten; NganMong). CN nhu CL nhung chi co hai net nguong suot khoang, khong canh: khong phai cua lua.
#   BQ sanh giao dich, hai quay ke thang mat kinh giua hai o kinh: quay chi co mot mep trong dai, khong phai canh cua (canh co hai mat). TR nhu TH, khong co KHO: khoi cung bo khoang thang thi cach cu phu len khong duoc cong m2 (MatKhoang).
#   V36 nhu SV nhung vach lung la vach kinh khung 50, lo 3,6 m: khong chia (NganMong, khuc lien khong vach tu 1,2 m). Q30 nhu BQ, quay co mep mat da cach mep truoc 30 mm: hai mep trong dai nhung canh ben chay ra ngoai (RanhKinh).
#   BEP nhu TR, them chu BEP trong khoang thang: do la phong that, giu ca nha (MatKhoang tru mat co ten phong). C36 nha pho 3,6 x 11, vach kinh co cua hai canh 1,9 m o giua: khuc trong o cua la co vach, tach hai phong. BEP, C36 chi co cach tu.
#   So tay cua ca cu: CX 39,3 x 2 + 39,1 va CY 39,3 x 2 + 39,1 x 2 (cach cu kep phong giua theo mat cot), CN 64,8 (khong canh nen chua nhan cua lua, no), SV 123,84 (lech 0,1 %).
#   So tay cua ca moi: V36 14 x 8,9 - hai cot 0,24 - vach 0,27 = 124,1, may 124,6 (khong tru cot goc, vach kinh); Q30 14 x 9 = 126; BEP ca nha 46,85 = 5 x 10 - o thang 1,05 x 3; C36 3,6 x 3,95 = 14,22, cua hang 3,6 x 7,06 = 25,4, may 24,91 (- 2 %: cach cu dung o mep trong cot truoc, cao 80 mm).
#   26/12 (boDung). AN nhu BEP, chu "2. AN" (co dau): ten ngan, co so thu tu van la ten phong. LEN nhu BEP, chi co chu LEN: chu chi huong thang khong phai ten, tru khoang 5 x 3,5 (50 - 17,5 = 32,5).
#   SM nam phong 4 x 6, hanh lang 20,8 x 2, sanh thang may 5 x 4,2 mo suot be rong ra hanh lang: khoi cung cat roi sanh; sanh thuoc hanh lang, mot vung 41,6 + 21 = 62,6.
#   CB nhu LEN, chu "21 CO BAC" (co dau): so khong co dau ngan la ghi chu so bac (32,5). KL nhu SM, mieng sanh la vach kinh layer KINH co cua lua: sanh khong vung, hanh lang 41,6. KIN phong 10 x 7, vach lung 5950, bac ve 15 o kin, chu THANG BO: bo khu thang, con 5,95 x 7 = 41,65.
#   SX nhu SM, sanh chi ghi THANG MAY, hai gieng 2,4 x 2 co dau X phia sau: mat ke o X ma khong chua X la sanh, khong phai gieng (laGieng), 62,6. NN nam phong 3,6 x 5,4, hanh lang 22 x 1,8, khu thang 3 x 5,4 mo ra hanh lang, mot ve 1,4 x 2,24, chu THANG BO + HANH LANG: 39,6 + 16,2 + 0,6 - 3,14 = 53,26 (truoc 26/12 mat ca mat 56,4 vi tu 60 m2 tro xuong co chu thang).
#   BM buong thang 3 x 5,4 mot cua, mot ve net roi, giua hai phong 3,6 x 5,4 co cua cach goc 100: chi dem cua cua chinh mat do nen bo ca buong; hanh lang 14,4 x 1,8 = 25,92 + ba phong 19,44 (dem ca cua phong ben: them 13,06).
#   T1 buong thang tang 1 nhu BM, cua hanh lang + cua ra ngoai nha + mot cua so (block CUA_SO, khong net trung mat tuong): dem phong ben kia cua chi co mot (hanh lang) nen bo ca buong (dem ky hieu cua: them 13,06).
#   MS nhu SM, mieng sanh thu con 2 m, khong cua: 41,6 + 5 x 4 + 2 x 0,2 = 62,0. MK nhu SM, tuong sau sanh la mat kinh layer KINH: 62,6 (nhapSanh, NoiQuaCau).
#   BH nhu BM, them hai kho 2,4 x 2,2 o goc hai phong ben, cua mo vao buong thang: ben kia cua co ba phong nhung mot la HANH LANG nen van bo ca buong, co dong can_soat (truoc: them 13,06).
#   NO nha ong 4,2 m, sanh 3,4 m co thang ho mot ve 1 x 2,24 giua hai phong ngu, WC 1,4 x 2 (duoi nguong PhongThat) van dem la phong: 14,28 - 3,15 - 2,24 = 8,89.
#   KP hanh lang 7 x 3 co thang ho 1 x 2,24, mat ngoai layer KINH, sanh thang may 2,4 x 2,2 mieng 1,5: nhap sanh xong van con ca hanh lang, 21 - 2,24 + 5,28 + 0,3 = 24,34 (truoc: mat ca hanh lang lan sanh).
#   SR ba phong + WC trong P.101, thang ho cuoi hanh lang, tuong rao kin quanh nha: mat san chua ca nha khong phai WC, 14,4 x 1,8 + 3 x 5,4 + 0,6 - 1,4 x 2,24 = 39,58; P.101 19,44 - 1,3 x 1,9 = 16,97 (truoc: mat 39,58, khong dong can_soat).
#   NS sau phong, cua chan ngang hanh lang: nua trai ghi HANH LANG 11,2 x 1,8 + dai cua chan 0,9 x 0,2 (ve hanh lang, luat 8a) = 20,34, nua phai ghi SANH co ba phong + thang ho: van rai, 39,58 (truoc: bo ca nua phai).
function VkQ([int]$x, [int]$y) { if ($vkD) { $x, $y = $y, $x }; $x += $vkS; switch ($vkJ) { 0 { @(($vkX + $x), $y) } 1 { @(($vkX - $y), $x) } 2 { @(($vkX - $x), $y) } } }
function VkNet($p, $kin, $l) { "{`"op`":`"net`",`"l`":`"$l`",$(if ($kin) { '"kin":true,' })`"p`":[$(($p | ForEach-Object { $q = VkQ $_[0] $_[1]; "[$($q[0]),$($q[1])]" }) -join ',')]}" }
function VkO($l, [int]$a, [int]$b, [int]$c, [int]$d) { VkNet @(@($a, $b), @($c, $b), @($c, $d), @($a, $d)) $true $l }
function VkChu($x, $y, $t) { $q = VkQ $x $y; ChuTc $q[0] $q[1] $t }
function VkDo([int]$x, [int]$y, [int]$k) { VkNet @(@(0, 0), @(50, 0), @(50, 30), @(40, 30), @(40, 40), @(50, 40), @(50, 100), @(0, 100) | ForEach-Object { , @(($x + $k * $_[0]), ($y + $_[1])) }) $true 'CUA' } # do khung 50 x 100 co khac lap kinh; $k -1: lat
function VkTam([int]$a, [int]$b, [int]$y) { $a += 2; $b -= 2; (@(0, 100) | ForEach-Object { VkNet @(@(($a + 50), ($y + $_)), @(($b - 50), ($y + $_))) $false 'CUA' }) + @((VkO 'CUA' ($a + 40) ($y + 30) ($b - 40) ($y + 40)), (VkDo $a $y 1), (VkDo $b $y -1)) } # mot tam kinh: hai net mep dung o mep TRONG cua do
function VkMon([int]$a, [int]$b, [int]$y, [int]$w, $net, [int]$t) { ($net | ForEach-Object { VkNet @(@(($a + $t), ($y + $_)), @(($b - $t), ($y + $_))) $false '0' }); (VkO '0' $a $y ($a + $t) ($y + $w)); (VkO '0' ($b - $t) $y $b ($y + $w)) } # quay, lan can: hai tam dau day $t, net doc o cac do sau $net
function VkLoGia { (VkO 'TUONG' -200 -200 0 4200); (VkO 'TUONG' 6000 -200 6200 4200); (VkO 'TUONG' 0 4000 6000 4200); (VkO 'TUONG' 0 -200 2000 0); (VkO 'TUONG' 2900 -200 6000 0); (VkO 'TUONG' -200 -1800 0 -200); (VkO 'TUONG' 6000 -1800 6200 -200); (VkChu 3000 2000 'PHONG NGU') } # phong 6 x 4, lo gia 6 x 1,5 phia duoi
function VkPhongKinh([int]$x0, [int]$y0, [int]$x1, [int]$y1) { foreach ($x in $x0, ($x1 - 300)) { foreach ($y in $y0, ($y1 - 300)) { VkO 'COT' $x $y ($x + 300) ($y + 300) } }; $a = $x0 + 300; $b = $x1 - 300; $g = ($a + $b) / 2; $h = ($y0 + $y1) / 2; (VkTam $a ($a + 1200) ($y0 + 100)); (VkTam ($a + 2200) $b ($y0 + 100)); (VkTam $a $g ($y1 - 200)); (VkTam $g $b ($y1 - 200)); $vkD = 1; foreach ($x in ($x0 + 100), ($x1 - 200)) { VkTam ($y0 + 300) $h $x; VkTam $h ($y1 - 300) $x } } # phong kinh giua bon cot 300, cua di o canh duoi
function VkCua($x, $y, [int]$g) { $q = VkQ $x $y; "(entmake (list '(0 . `"INSERT`") '(8 . `"CUA`") '(2 . `"CUA_VK`") (list 10 $($q[0]).0 $($q[1]).0 0.0) '(41 . $(@('1.0', '1.0', '-1.0')[$vkJ])) (cons 50 (* pi $(@(($g / 180.0), (($g + 90) / 180.0), (-$g / 180.0))[$vkJ])))))" } # ban le x, y; duong cua theo goc $g
function VkNha { (VkO 'TUONG' -200 0 0 6300); (VkO 'TUONG' 10800 0 11000 6300); (VkO 'TUONG' 0 6100 10800 6300); (VkO 'TUONG' -200 -1600 0 0); (VkO 'TUONG' 10800 -1600 11000 0); (VkO '0' 0 -1600 10800 -1500); (VkTam 5600 8050 0); (VkTam 8050 10400 0); (0, 5200, 10400 | ForEach-Object { VkO 'COT' $_ 0 ($_ + 400) 400 }); (VkChu 5400 3500 'HOI TRUONG'); (VkChu 5400 -900 'BAN CONG') } # trong nha 10,8 x 6 = 64,8 m2, ban cong 1,5 m phia duoi
function VkThang([int]$kho) { (VkO 'TUONG' -200 -200 0 10200); (VkO 'TUONG' 5000 -200 5200 10200); (VkO 'TUONG' 0 10000 5000 10200); (VkO 'TUONG' 0 -200 1000 0); (VkO 'TUONG' 1900 -200 5000 0); if ($kho) { (VkO 'TUONG' 5200 10000 17200 10200); (VkO 'TUONG' 17200 -3200 17400 10200); (VkO 'TUONG' 5000 -3200 17200 -3000); (VkO 'TUONG' 5000 -3000 5200 -200); (VkChu 11000 3000 'KHO') }; (0..10 | ForEach-Object { VkNet @(@(3950, (6500 + 300 * $_)), @(5000, (6500 + 300 * $_))) $false 'THANG' }); (VkNet @(@(4475, 9500), @(4475, 6600)) $false 'THANG'); (VkNet @(@(4475, 6600), @(4425, 6750)) $false 'THANG'); (VkNet @(@(4475, 6600), @(4525, 6750)) $false 'THANG'); (VkNet @(@(0, 6300), @(5000, 6300)) $false 'NETKHUAT'); (VkChu 2500 3000 'PHONG KHACH') } # nha pho 5 x 10, ve thang 1,05 x 3 sat tuong phai, mui ten dau tren, mep san tang tren net khuat; $kho 1: them kho 156 m2 ben phai
function VkGoc([int]$t) { (VkO 'TUONG' -9200 -200 2700 0); (VkO 'TUONG' -9200 0 -9000 4700); (VkO 'TUONG' -9000 4500 -8000 4700); (VkO 'COT' -200 4400 200 4800); (VkO 'TUONG' 200 4500 2700 4700); (VkO 'TUONG' 2500 0 2700 4500); (0..3 | ForEach-Object { VkTam (-8000 + 1950 * $_) (-6050 + 1950 * $_) 4550 }); (VkO 'TUONG' 0 $t 2500 ($t + 100)); (VkO 'TUONG' 200 ($t + 100) 300 4500); (VkChu -4500 1000 'PHONG HOP'); (VkChu 1300 900 'KHO') } # phong 9 x 4,5 tuong tren la kinh; vach ngang o cao $t, o goc x 0..100 ben duoi no
$dsVk = @(); $opVk = @(); $cuaVk = @(); $vkD = 0 # $vkD 1: doi x voi y (tam kinh doc); $vkS: doi hinh sang phai
foreach ($c in 'A', 'C', 'B', 'D', 'A1', 'A2', 'HQ', 'LL2', 'V1K', 'FI1', 'C3K', 'D2N', 'OF1', 'C1B', 'D1F', 'LK', 'LT', 'LC', 'CL', 'K2', 'TH', 'TR', 'CN', 'BQ', 'SV', 'V36', 'Q30', 'DS') { foreach ($vkJ in 0..2) { $vkX = 48000 * $dsVk.Count; $vkS = $(if ('A1', 'A2', 'HQ' -contains $c) { 6500 } elseif ($c -eq 'C1B' -and $vkJ -ne 1) { -12000 } else { 0 })
    $opVk += switch ($c) {
      'A' { VkNha; VkTam 400 2800 0; VkTam 2800 5200 0 }
      'C' { VkNha; VkTam 450 2800 0; VkTam 2800 4200 0; VkChu 8000 -400 'VACH KINH'; VkChu 2500 -1300 'lan can 1.2m'; $cuaVk += VkCua 4250 0 0 }
      'B' { (VkO 'TUONG' -200 -200 0 5200); (VkO 'TUONG' 8000 -200 8200 5200); (VkO 'TUONG' 0 5000 8000 5200); (VkO 'TUONG' 0 -200 1000 0); (VkO 'TUONG' 7000 -200 8000 0); (VkChu 4000 2500 'PHONG HOP'); 1000, 3000, 5000 | ForEach-Object { VkTam $_ ($_ + 2000) -150 } }
      'D' { (VkO 'TUONG' -200 -1600 0 6300); (VkO 'TUONG' 5000 -1600 5200 6300); (VkO 'TUONG' 0 6100 5000 6300); (VkO '0' 0 -1600 5000 -1500); (VkTam 0 2500 0); (VkTam 2500 5000 0); (VkChu 2500 3500 'PHONG NGU'); (VkChu 2500 -900 'BAN CONG') }
      'A1' { VkGoc 1800; (VkNet @(@(0, 0), @(0, 250)) $false 'TUONG'); (VkNet @(@(100, 0), @(100, 250)) $false 'TUONG'); (VkNet @(@(0, 250), @(100, 250)) $false 'TUONG'); $vkD = 1; VkTam 250 1800 0; $vkD = 0 }
      'A2' { VkGoc 2300; (VkO 'TUONG' 0 0 100 450); $vkD = 1; VkTam 1450 2300 0; $vkD = 0; $cuaVk += VkCua 100 500 90 }
      'HQ' { (VkO 'TUONG' -9200 -200 2700 0); (VkO 'TUONG' -9200 0 -9000 7200); (VkO 'TUONG' -9000 7000 -8000 7200); (VkO 'COT' -200 6900 200 7300); (VkO 'TUONG' 200 7000 2700 7200); (VkO 'TUONG' 2500 0 2700 7000); (0..3 | ForEach-Object { VkTam (-8000 + 1950 * $_) (-6050 + 1950 * $_) 7050 }); (VkO 'TUONG' 0 0 100 6900)
        (VkO 'COT' -5600 3300 -5200 3700); (VkO 'TUONG' -2500 3400 0 3600); (VkMon -8975 -5625 3350 300 @(0, 40, 300) 30); (VkChu -7000 1000 'PHONG HOP'); (VkChu 1300 900 'KHO') }
      'LL2' { VkLoGia; VkMon 0 3000 -1700 100 @(0, 100) 60; VkMon 3000 6000 -1700 100 @(0, 100) 60; $cuaVk += VkCua 2000 -200 0 }
      { 'LK', 'LT' -contains $_ } { VkLoGia; VkChu 3000 -900 $(if ($c -eq 'LT') { 'LE TAN' } else { 'GACH 300X300' }); if ($c -eq 'LK') { VkChu 1000 -900 'DOC 1%' }; VkTam 0 3000 -1700; VkTam 3000 6000 -1700; $cuaVk += VkCua 2000 -200 0 }
      'LC' { (VkO 'TUONG' -200 -200 0 6200); (VkO 'TUONG' 8000 -200 8200 6200); (VkO 'TUONG' 0 6000 8000 6200); (VkO 'TUONG' 0 -200 1800 0); (VkO 'TUONG' 2700 -200 8000 0); (VkChu 4000 3000 'PHONG NGU'); (VkO 'TUONG' -200 -1700 0 -200); (VkO 'TUONG' 8200 6000 9700 6200); (0..3 | ForEach-Object { VkTam (2400 * $_) (2400 * $_ + 2400) -1700 }); $vkD = 1; -1700, 867, 3434 | ForEach-Object { VkTam $_ ($_ + 2566) 9600 }; $vkD = 0; $cuaVk += VkCua 1800 -200 0 }
      { 'V1K', 'FI1' -contains $_ } { (VkO 'TUONG' -200 -200 20200 0); (VkO 'TUONG' -200 12600 20200 12800); (VkO 'TUONG' -200 0 0 12600); (VkO 'TUONG' 20000 0 20200 12600); (VkO 'TUONG' 2000 2000 18000 2200); (VkO 'TUONG' 2000 10400 18000 10600); (VkO 'TUONG' 2000 2200 2200 10400); (VkO 'TUONG' 17800 2200 18000 10400); (VkO 'TUONG' 9900 2200 10100 10400)
        (VkChu 6000 6000 'KHO A'); (VkChu 14000 6000 'KHO B'); (VkChu 10000 900 'HANH LANG'); $vkD = 1; if ($c -eq 'V1K') { VkTam 1000 3000 18950 } else { VkTam 10600 11600 9950 }; $vkD = 0 }
      'C3K' { (VkO 'TUONG' -200 -200 12200 0); (VkO 'TUONG' -200 1700 12200 1900); (VkO 'TUONG' -200 0 0 1700); (VkO 'TUONG' 12000 0 12200 1700); (VkChu 3000 850 'HANH LANG'); (VkChu 9000 850 'SANH'); $vkD = 1; VkTam 350 1350 6400; $vkD = 0; $cuaVk += VkCua 6000 400 90 }
      'D2N' { (VkO 'TUONG' -200 -200 0 11200); (VkO 'TUONG' 15000 -200 15200 11200); (VkO 'TUONG' 0 11000 15000 11200); (VkO 'TUONG' 0 -200 2000 0); (VkO 'TUONG' 2900 -200 15000 0); (VkPhongKinh 5000 3500 10000 7500); $vkD = 1; VkTam 9000 11000 12500; $vkD = 0; $cuaVk += (VkCua 2000 -200 0), (VkCua 6550 3600 0) }
      'OF1' { (VkO 'TUONG' -200 -200 0 9200); (VkO 'TUONG' 12000 -200 12200 9200); (VkO 'TUONG' 0 9000 12000 9200); (VkO 'TUONG' 0 -200 2000 0); (VkO 'TUONG' 2900 -200 12000 0); (VkPhongKinh 3000 2500 9000 6500); (VkChu 1400 8200 'VAN PHONG'); (VkChu 6000 4500 'PHONG HOP'); $cuaVk += (VkCua 2000 -200 0), (VkCua 4550 2600 0) }
      'C1B' { (VkO 'TUONG' -200 -200 0 10000); (VkO 'TUONG' 24000 -200 24200 10000); (VkO 'TUONG' 0 9800 24000 10000); (VkO 'TUONG' 0 -200 1500 0); (VkO 'TUONG' 2400 -200 24000 0); foreach ($x in 8400, 15200) { foreach ($y in 2500, 6900) { VkO 'COT' $x $y ($x + 400) ($y + 400) } }; (VkO 'TUONG' 8800 7000 15200 7200)
        (VkTam 8800 11500 2650); (VkTam 12500 15200 2650); $vkD = 1; foreach ($x in 8550, 15350) { VkTam 2900 4900 $x; VkTam 4900 6900 $x }; $vkD = 0; (VkChu 3500 7800 'VAN PHONG'); (VkChu 12000 4900 'PHONG HOP'); $cuaVk += (VkCua 1500 -200 0), (VkCua 11550 2650 0) }
      'D1F' { (VkO 'TUONG' -200 -200 0 11600); (VkO 'TUONG' 21400 -200 21600 11600); (VkO 'TUONG' 0 -200 21400 0); (VkO 'TUONG' 0 11400 6000 11600); (VkO 'COT' 14000 11300 14400 11700); (VkO 'TUONG' 14400 11400 21400 11600); (3..6 | ForEach-Object { VkTam (2000 * $_) (2000 * $_ + 2000) 11450 }); (VkChu 10700 1100 'HANH LANG')
        foreach ($k in 0..3) { $x = 2200 + 5533 * $k; (VkO 'COT' $x 2200 ($x + 400) 2600); (VkO 'COT' $x 8800 ($x + 400) 9200); $vkD = 1; VkTam 2600 4667 ($x + 150); VkTam 4667 6734 ($x + 150); VkTam 6734 8800 ($x + 150); $vkD = 0
          if ($k -lt 3) { VkChu ($x + 2900) 5700 "HOP $($k + 1)"; foreach ($y in 2350, 8950) { VkTam ($x + 400) ($x + 2966) $y; VkTam ($x + 2966) ($x + 5533) $y } } } }
      'CL' { VkNha; VkTam 400 1600 0; VkTam 4000 5200 0; VkO 'CUA' 1600 0 2850 50; VkO 'CUA' 2750 50 4000 100 }
      'K2' { VkNha; VkMon 400 2800 0 100 @(0, 10, 90, 100) 60; VkMon 2800 5200 0 100 @(0, 10, 90, 100) 60 }
      'CN' { VkNha; VkTam 400 1600 0; VkTam 4000 5200 0; 0, 50 | ForEach-Object { VkNet @(@(1600, $_), @(4000, $_)) $false 'CUA' } }
      { 'BQ', 'Q30' -contains $_ } { (VkO 'TUONG' -200 -200 0 9200); (VkO 'TUONG' 14000 -200 14200 9200); (VkO 'TUONG' 0 9000 14000 9200); (VkO 'TUONG' 0 -200 6000 0); (VkO 'TUONG' 6900 -200 14000 0); (VkTam 0 2000 5500); (VkTam 2000 4000 5500); (VkTam 10000 12000 5500); (VkTam 12000 14000 5500)
        (VkO 'NOITHAT' 4000 5500 7000 6100); (VkO 'NOITHAT' 7000 5500 10000 6100); (VkChu 3000 2500 'SANH GIAO DICH'); if ($c -eq 'Q30') { 4000, 7000 | ForEach-Object { VkNet @(@($_, 5530), @(($_ + 3000), 5530)) $false 'NOITHAT' } }; $cuaVk += VkCua 6000 -200 0 }
      { 'SV', 'V36' -contains $_ } { (VkO 'TUONG' -200 0 0 9200); (VkO 'TUONG' 14000 0 14200 9200); (VkO 'TUONG' 0 9000 14000 9200); (VkO 'COT' 0 0 400 400); (VkO 'COT' 13600 0 14000 400); (0..5 | ForEach-Object { VkTam (400 + 2200 * $_) (2600 + 2200 * $_) 0 }); if ($c -eq 'SV') { (VkO 'TUONG' 7950 160 8050 2700); (VkO 'TUONG' 7950 6300 8050 9000) } else { $vkD = 1; foreach ($y in 100, 1425, 6350, 7675) { (VkMon $y ($y + 1325) 7975 50 @(0, 19, 31, 50) 50) -replace '"l":"0"', '"l":"VACHKINH"' }; $vkD = 0 }; (VkChu 4000 4500 'KHU TRUNG BAY'); (VkChu 11000 4500 'KHU TIEP KHACH') }
      'DS' { (VkO 'TUONG' -200 -1600 0 6300); (VkO 'TUONG' 8000 -1600 8200 6300); (VkO 'TUONG' 0 6100 8000 6300); (VkO '0' 0 -1600 8000 -1500); (VkChu 4000 3000 'HOI TRUONG'); $doDs = 30, 1353, 2677, 4000, 5323, 6647, 7970
        foreach ($i in 0..6) { VkO 'VACHKINH' ($doDs[$i] - 30) @(0, -50)[$i -eq 3] ($doDs[$i] + 30) @(100, 150)[$i -eq 3]; if ($i) { 0, 50, 100 | ForEach-Object { VkNet @(@(($doDs[$i - 1] + 30), $_), @(($doDs[$i] - 30), $_)) $false 'VACHKINH' } } } }
      { 'TH', 'TR' -contains $_ } { VkThang $(if ($c -eq 'TH') { 1 } else { 0 }); $vkD = 1; VkMon 6500 9500 3800 100 @(0, 30, 42, 100) 60; $vkD = 0; $cuaVk += VkCua 1000 -200 0 } }
    $dsVk += , @($c, @('0', '90', 'lat')[$vkJ], @{ A = @(64.8); C = @(64.8); B = @(40); D = @(30); A1 = @(41.02, 5.72, 4.32); A2 = @(40.92, 5.52, 4.62); HQ = @(62.5, 16.8); LL2 = @(24); V1K = @(63.14, 63.14, 40.02, 40.02, 17.2, 17.2); C3K = @(10.2, 10.03); D2N = @(165); OF1 = @(108); C1B = @(235.2); FI1 = @(63.14, 63.14, 40.02, 40.02, 17.2, 17.2); D1F = @(243.96); LK = @(24, 8.4); LT = @(24, 8.4); LC = @(48, 22.1); CL = @(64.8); K2 = @(64.8); TH = @(156, 32.5); TR = @(32.5); CN = @(82.08); BQ = @(126); SV = @(123.72); V36 = @(124.6); Q30 = @(126); DS = @(48) }[$c], "[$($vkX - 23500),-5000,$($vkX + 23500),25000]") } }
$plVk = { param($p) "(entmake (list '(0 . `"LWPOLYLINE`") '(100 . `"AcDbEntity`") '(8 . `"CUA`") '(100 . `"AcDbPolyline`") '(90 . 4) '(70 . 1) $(($p | ForEach-Object { "'(10 $($_[0]).0 $($_[1]).0)" }) -join ' ')))" }
$cuaVk = @("(entmake (list '(0 . `"BLOCK`") '(2 . `"CUA_VK`") '(70 . 0) '(10 0.0 0.0 0.0)))", (& $plVk @(@(0, 0), @(40, 0), @(40, -900), @(0, -900))), (& $plVk @(@(-50, 0), @(0, 0), @(0, 100), @(-50, 100))), (& $plVk @(@(900, 0), @(950, 0), @(950, 100), @(900, 100))),
  "(entmake (list '(0 . `"ARC`") '(8 . `"CUA`") '(10 0.0 0.0 0.0) '(40 . 900.0) '(50 . 4.71238898038469) '(51 . 0.0)))", "(entmake (list '(0 . `"ENDBLK`")))",
  "(entmake (list '(0 . `"BLOCK`") '(2 . `"CUA_SO_VK`") '(70 . 0) '(10 0.0 0.0 0.0)))", (& $plVk @(@(0, 85), @(1200, 85), @(1200, 115), @(0, 115))), "(entmake (list '(0 . `"ENDBLK`")))") + $cuaVk
foreach ($k in 'khoi', 'tu') { if ($k -eq 'tu') { $opVk += '{"op":"xoa","l":"PCCC_*"}' }; foreach ($c in $dsVk) { $opVk += "{`"op`":`"rai_phong`",`"cach`":`"$k`",`"ma`":`"BC_KHOI`",`"hop`":$($c[3]),`"chi_vung`":true}", "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$($c[3])}" } }
$vkX = 48000 * $dsVk.Count; $hopE = "[$($vkX - 3000),-4000,$($vkX + 37000),14000]"
$opE = @('{"op":"tuong","p":[[0,0],[10000,0],[10000,7000],[0,7000]],"d":200,"kin":true}', '{"op":"tuong","p":[[6000,0],[6000,3000]],"d":100,"vach":true}', '{"op":"cua","p":[3000,0],"w":900,"ve":[3000,1500],"mo":"trai"}') +
  (0..15 | ForEach-Object { "{`"op`":`"net`",`"l`":`"KE`",`"p`":[[6200,$(500 + 300 * $_)],[9800,$(500 + 300 * $_)]]}" }) + @('{"op":"tuong","p":[[25000,0],[33000,0],[33000,5000],[25000,5000]],"d":200,"kin":true}', '{"op":"net","l":"TUONG","p":[[29000,100],[29000,4900]]}')
$opVk += [regex]::Replace($opE -join ',', '\[(\d+),', { param($x) "[$([int]$x.Groups[1].Value + $vkX)," }), "{`"op`":`"rai_phong`",`"cach`":`"tu`",`"ma`":`"BC_KHOI`",`"hop`":$hopE,`"chi_vung`":true}", "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$hopE}"
$vkJ = 0; $vkS = 0; $vkX += 60000; $opVk += [regex]::Replace($opE[0..18] -join ',', '\[(\d+),', { param($x) "[$([int]$x.Groups[1].Value + $vkX)," }); $opVk += VkChu 8000 6200 'THANG BO'; $hopTb = "[$($vkX - 3000),-4000,$($vkX + 13000),14000]" # TB
$hopCx = @(foreach ($soCh in 3, 4) { $vkX += 40000; $wCh = 5000 * $soCh; $opVk += @((VkO 'TUONG' -200 0 0 8200); (VkO 'TUONG' $wCh 0 ($wCh + 200) 8200); (VkO 'TUONG' 0 8000 $wCh 8200)) # CX, CY
  foreach ($i in 0..$soCh) { $x = 5000 * $i; foreach ($y in 0, 7600) { $opVk += VkO 'COT' ([Math]::Max($x - 200, 0)) $y ([Math]::Min($x + 200, $wCh)) ($y + 400) }; if ($i -lt $soCh) { $opVk += @((VkTam ($x + 200) ($x + 2500) 0); (VkTam ($x + 2500) ($x + 4800) 0); (VkChu ($x + 2500) 4500 "CUA HANG $($i + 1)")) }
    if ($i % $soCh) { $vkD = 1; foreach ($y in 400, 2200, 4000, 5800) { $opVk += (VkMon $y ($y + 1800) ($x - 25) 50 @(0, 19, 31, 50) 50) -replace '"l":"0"', '"l":"VACHKINH"' }; $vkD = 0 } }
  "[$($vkX - 3000),-4000,$($vkX + $wCh + 3000),14000]" })
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 0 0 12200); (VkO 'TUONG' 24000 0 24200 12200); (VkO 'TUONG' 0 12000 24000 12200)) # OP
foreach ($i in 0..4) { $x = 6000 * $i; $opVk += VkO 'COT' ([Math]::Max($x - 200, 0)) 0 ([Math]::Min($x + 200, 24000)) 400; if ($i -lt 4) { $opVk += @((VkTam ($x + 200) ($x + 3000) 0); (VkTam ($x + 3000) ($x + 5800) 0)) } }
foreach ($x in 1..7) { $x *= 3000; $opVk += $(if ($x -eq 12000) { VkNet @(@($x, 400), @($x, 4000)) $false 'TUONG'; VkNet @(@($x, 8000), @($x, 12000)) $false 'TUONG'; VkNet @(@(11994, 4000), @(11994, 8000)) $false 'VACHKINH'; VkNet @(@(12006, 4000), @(12006, 8000)) $false 'VACHKINH' } else { VkNet @(@($x, 400), @($x, 12000)) $false 'TUONG' }) }
$opVk += @((4000, 8000 | ForEach-Object { VkNet @(@(0, $_), @(24000, $_)) $false 'TUONG' }); (VkNet @(@(24200, 2000), @(28000, 2000), @(28000, 6000), @(24200, 6000)) $false 'TUONG'); (VkChu 1500 6000 'KHU LAM VIEC'); (VkChu 10500 6000 'TIEP KHACH'); (VkChu 13500 6000 'LE TAN'); (VkChu 26000 4000 'KHO'))
$hopOp = "[$($vkX - 3000),-4000,$($vkX + 31000),15000]"; 
$vkX += 50000; $opVk += VkThang 0; $opVk += VkChu 1800 8500 'BEP'; $cuaVk += VkCua 1000 -200 0; $hopBep = "[$($vkX - 3000),-4000,$($vkX + 8000),14000]" # BEP
$vkX += 40000; $opVk += @((VkO 'COT' -220 -220 80 80); (VkO 'COT' 3520 -220 3820 80); (VkO 'TUONG' -220 80 0 11220); (VkO 'TUONG' 3600 80 3820 11220); (VkO 'TUONG' 0 11000 3600 11220); (VkTam 80 850 -160); (VkTam 2750 3520 -160); (VkChu 1800 3500 'CUA HANG'); (VkChu 1800 9000 'VAN PHONG')) # C36
$opVk += @((VkMon 0 850 7000 50 @(0, 19, 31, 50) 50); (VkMon 2750 3600 7000 50 @(0, 19, 31, 50) 50)) -replace '"l":"0"', '"l":"VACHKINH"'; $cuaVk += (VkCua 900 -160 0), (VkCua 2700 -60 180), (VkCua 900 7000 0), (VkCua 2700 7050 180)
$hopC36 = "[$($vkX - 3000),-4000,$($vkX + 7000),14000]"
$hopTen = @(foreach ($chu in '2. \u0102N', 'L\u00caN', '21 C\u1ed4 B\u1eacC') { $vkX += 40000; $opVk += VkThang 0; $opVk += VkChu 1800 8500 $chu; $cuaVk += VkCua 1000 -200 0; "[$($vkX - 3000),-4000,$($vkX + 8000),14000]" }) # AN, LEN, CB
$hopSm = @(foreach ($kl in 0..5) { $vkX += 40000; $opVk += @((VkO 'TUONG' -200 -200 21000 0); (VkO 'TUONG' -200 0 0 8400); (VkO 'TUONG' 20800 0 21000 8400); (VkO 'TUONG' 0 6000 1000 6200))
foreach ($i in 0..4) { $x = 4200 * $i; $opVk += VkO 'TUONG' ($x + 1900) 6000 $(if ($i -lt 4) { $x + 5200 } else { 20800 }) 6200; if ($i) { $opVk += VkO 'TUONG' ($x - 200) 0 $x 6000 }; $cuaVk += VkCua ($x + 1000) 6000 0 }
$opVk += @((VkO 'TUONG' 0 8200 $(if ($kl -in 3, 5) { 5700 } else { 4200 }) 8400); (VkO 'TUONG' $(if ($kl -in 3, 5) { 7700 } else { 9200 }) 8200 20800 8400); (VkO 'TUONG' 4000 8400 4200 12600); (VkO 'TUONG' 9200 8400 9400 12600); $(if ($kl -eq 4) { (VkMon 4200 9200 12400 100 @(0, 50, 100) 60) -replace '"l":"0"', '"l":"KINH"' } else { VkO 'TUONG' 4200 12400 9200 12600 }); (VkChu 1800 7200 'HANH LANG'); (VkChu 6700 10400 $(if ($kl -eq 2) { 'THANG MAY' } elseif ($kl -eq 5) { 'SANH THANG MAY HIEN HUU' } else { 'SANH THANG MAY' })))
  if ($kl -eq 2) { $opVk += @((VkO 'TUONG' 4000 12600 4200 14800); (VkO 'TUONG' 6600 12600 6800 14600); (VkO 'TUONG' 9200 12600 9400 14800); (VkO 'TUONG' 4200 14600 9200 14800); (@(@(4200, 6600), @(6800, 9200)) | ForEach-Object { VkNet @(@($_[0], 12600), @($_[1], 14600)) $false 'THANGMAY'; VkNet @(@($_[0], 14600), @($_[1], 12600)) $false 'THANGMAY' })) }
  if ($kl -eq 1) { $opVk += @((VkMon 4200 5750 8300 100 @(0, 50, 100) 60); (VkMon 7650 9200 8300 100 @(0, 50, 100) 60); (VkO '0' 5750 8300 6750 8350); (VkO '0' 6650 8350 7650 8400)) -replace '"l":"0"', '"l":"KINH"' }
  "[$($vkX - 3000),-4000,$($vkX + 24000),16000]" }) # SM, KL, SX, MS, MK, HU
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 -200 0 7200); (VkO 'TUONG' 10000 -200 10200 7200); (VkO 'TUONG' 0 7000 10000 7200); (VkO 'TUONG' 0 -200 2500 0); (VkO 'TUONG' 3400 -200 10000 0); (VkO 'TUONG' 5950 0 6050 3000); (0..14 | ForEach-Object { VkO 'KE' 6200 (500 + 300 * $_) 9800 (800 + 300 * $_) }); (VkChu 2500 4500 'P.HOP'); (VkChu 8000 6200 'THANG BO')); $cuaVk += VkCua 2500 -200 0 # KIN
$hopKin = "[$($vkX - 3000),-4000,$($vkX + 13000),14000]"
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 -200 22200 0); (VkO 'TUONG' -200 0 0 7600); (VkO 'TUONG' 22000 0 22200 7600); (VkO 'TUONG' 0 7400 22000 7600); (VkO 'TUONG' 0 5400 2300 5600)) # NN
foreach ($i in 0..4) { $x = 3800 * $i; $opVk += (VkO 'TUONG' ($x + 3300) 5400 $(if ($i -lt 4) { $x + 6100 } else { 19000 }) 5600), (VkO 'TUONG' ($x + 3600) 0 ($x + 3800) 5400); $cuaVk += VkCua ($x + 2350) 5400 0 }
$opVk += @((0..8 | ForEach-Object { VkNet @(@(19000, (1400 + 280 * $_)), @(20400, (1400 + 280 * $_))) $false 'THANG' }); (VkChu 20500 4500 'THANG BO'); (VkChu 5700 6500 'HANH LANG'))
$hopNn = "[$($vkX - 3000),-4000,$($vkX + 25000),12000]"
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 -200 14600 0); (VkO 'TUONG' -200 0 0 7600); (VkO 'TUONG' 14400 0 14600 7600); (VkO 'TUONG' 0 7400 14400 7600)) # BM
$opVk += @(@(@(0, 2500), @(3500, 4100), @(5100, 7100), @(8100, 12000), @(13000, 14400)) | ForEach-Object { VkO 'TUONG' $_[0] 5400 $_[1] 5600 }) + @(3600, 6800, 10600 | ForEach-Object { VkO 'TUONG' $_ 0 ($_ + 200) 5400 })
$cuaVk += @(2550, 4150, 7150, 12050 | ForEach-Object { VkCua $_ 5400 0 })
$opVk += @((0..8 | ForEach-Object { VkNet @(@(3800, (1400 + 280 * $_)), @(5200, (1400 + 280 * $_))) $false 'THANG' }); (VkChu 5900 4600 'THANG BO'); (VkChu 10500 6500 'HANH LANG'))
$hopBm = "[$($vkX - 3000),-4000,$($vkX + 17000),12000]"
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 0 0 7600); (VkO 'TUONG' 14400 0 14600 7600); (VkO 'TUONG' 0 7400 14400 7600)) + @(@(-200, 4000), @(5200, 5500), @(6500, 14600) | ForEach-Object { VkO 'TUONG' $_[0] -200 $_[1] 0 }) # T1
$opVk += @(@(@(0, 1300), @(2300, 5500), @(6500, 8300), @(9300, 12100), @(13100, 14400)) | ForEach-Object { VkO 'TUONG' $_[0] 5400 $_[1] 5600 }) + @(3600, 6800, 10600 | ForEach-Object { VkO 'TUONG' $_ 0 ($_ + 200) 5400 })
$cuaVk += @(1350, 5550, 8350, 12150 | ForEach-Object { VkCua $_ 5400 0 }) + @((VkCua 5550 -200 0), "(entmake (list '(0 . `"INSERT`") '(8 . `"0`") '(2 . `"CUA_SO_VK`") (list 10 $($vkX + 4000).0 -200.0 0.0)))")
$opVk += @((0..8 | ForEach-Object { VkNet @(@(3800, (1400 + 280 * $_)), @(5200, (1400 + 280 * $_))) $false 'THANG' }); (VkChu 5700 4350 'THANG BO'); (VkChu 1900 6500 'HANH LANG'))
$hopT1 = "[$($vkX - 3000),-4000,$($vkX + 17000),12000]"
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 -200 14600 0); (VkO 'TUONG' -200 0 0 7600); (VkO 'TUONG' 14400 0 14600 7600); (VkO 'TUONG' 0 7400 14400 7600)) # BH
$opVk += @(@(@(0, 1300), @(2300, 5500), @(6500, 8300), @(9300, 12100), @(13100, 14400)) | ForEach-Object { VkO 'TUONG' $_[0] 5400 $_[1] 5600 }) + @(3600, 6800 | ForEach-Object { (VkO 'TUONG' $_ 0 ($_ + 200) 400); (VkO 'TUONG' $_ 1400 ($_ + 200) 5400) })
$opVk += @((VkO 'TUONG' 10600 0 10800 5400); (VkO 'TUONG' 1100 0 1200 2300); (VkO 'TUONG' 1200 2200 3600 2300); (VkO 'TUONG' 9400 0 9500 2300); (VkO 'TUONG' 7000 2200 9400 2300); (VkChu 2300 1100 'KHO A'); (VkChu 8300 1100 'KHO B'))
$cuaVk += @(1350, 5550, 8350, 12150 | ForEach-Object { VkCua $_ 5400 0 }) + @((VkCua 3800 450 90), (VkCua 7000 450 90))
$opVk += @((0..8 | ForEach-Object { VkNet @(@(3800, (1400 + 280 * $_)), @(5200, (1400 + 280 * $_))) $false 'THANG' }); (VkChu 5700 4350 'THANG BO'); (VkChu 1900 6500 'HANH LANG'))
$hopBh = "[$($vkX - 3000),-4000,$($vkX + 17000),12000]"
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 -200 4400 0); (VkO 'TUONG' -200 0 0 12200); (VkO 'TUONG' 4200 0 4400 12200); (VkO 'TUONG' 0 12000 4200 12200)) + @(4200, 7800 | ForEach-Object { (VkO 'TUONG' 0 $_ 1500 ($_ + 200)); (VkO 'TUONG' 2500 $_ 4200 ($_ + 200)) }) # NO
$opVk += @((VkO 'TUONG' 2700 5700 2800 6200); (VkO 'TUONG' 2700 7200 2800 7800); (VkO 'TUONG' 2800 5700 4200 5800); (0..8 | ForEach-Object { VkNet @(@(0, (5000 + 280 * $_)), @(1000, (5000 + 280 * $_))) $false 'THANG' }); (VkChu 3500 7400 'WC'); (VkChu 1900 4800 'THANG BO'); (VkChu 2100 2000 'P.NGU 1'); (VkChu 2100 10000 'P.NGU 2'))
$cuaVk += (VkCua 1550 4200 0), (VkCua 2450 8000 180), (VkCua 2800 6250 90)
$hopNo = "[$($vkX - 3000),-4000,$($vkX + 8000),15000]"
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 -200 7200 0); (VkO 'TUONG' -200 0 0 7900); (VkO 'TUONG' 7000 0 7200 7900); (VkO 'TUONG' 2200 0 2400 4500); (VkO 'TUONG' 4600 0 4800 4500); (VkO 'TUONG' 0 7700 1050 7900); (VkO 'TUONG' 2550 7700 3200 7900)) # KP
$opVk += @(@(@(0, 700), @(1700, 3000), @(4000, 5400), @(6400, 7000)) | ForEach-Object { VkO 'TUONG' $_[0] 4500 $_[1] 4700 }) + @((VkMon 3200 7000 7700 100 @(0, 50, 100) 60) -replace '"l":"0"', '"l":"KINH"')
$opVk += @((VkO 'TUONG' 400 7900 600 12200); (VkO 'TUONG' 3000 7900 3200 12200); (VkO 'TUONG' 600 10100 1350 10300); (VkO 'TUONG' 2250 10100 3000 10300); (VkO 'TUONG' 600 12000 3000 12200))
$opVk += @((0..8 | ForEach-Object { VkNet @(@((4400 + 280 * $_), 6700), @((4400 + 280 * $_), 7700)) $false 'THANG' }); (VkChu 1800 9000 'SANH THANG MAY'); (VkChu 1500 6200 'HANH LANG')); $cuaVk += @(750, 3050, 5450 | ForEach-Object { VkCua $_ 4500 0 })
$cuaVk += @("(entmake (list '(0 . `"BLOCK`") '(2 . `"THANGMAY`") '(70 . 0) '(10 0.0 0.0 0.0)))") + @(@(0, 0, 2000, 0), @(2000, 0, 2000, 1500), @(2000, 1500, 0, 1500), @(0, 1500, 0, 0), @(0, 0, 2000, 1500), @(2000, 0, 0, 1500) | ForEach-Object { "(entmake (list '(0 . `"LINE`") '(8 . `"0`") '(10 $($_[0]).0 $($_[1]).0 0.0) '(11 $($_[2]).0 $($_[3]).0 0.0)))" }) # cabin co dau X
$cuaVk += "(entmake (list '(0 . `"ENDBLK`")))", "(entmake (list '(0 . `"INSERT`") '(8 . `"THANGMAY`") '(2 . `"THANGMAY`") (list 10 $($vkX + 800).0 10400.0 0.0)))"
$hopKp = "[$($vkX - 3000),-4000,$($vkX + 10000),15000]"
$vkX += 40000; $opVk += VkNet @(@(6100, -200), @(14600, -200), @(14600, 7600), @(-200, 7600), @(-200, -200), @(5100, -200), @(5100, 0), @(0, 0), @(0, 7400), @(14400, 7400), @(14400, 0), @(6100, 0)) $true 'TUONG' # SR
$opVk += VkNet @(@(900, -12200), @(17600, -12200), @(17600, 9300), @(-3200, 9300), @(-3200, -12200), @(-1000, -12200), @(-1000, -12000), @(-3000, -12000), @(-3000, 9100), @(17400, 9100), @(17400, -12000), @(900, -12000)) $true 'TUONG'
$opVk += @((3600, 7400, 11200 | ForEach-Object { VkO 'TUONG' $_ 0 ($_ + 200) 5400 }); (@(@(0, 2300), @(3300, 6100), @(7100, 9900), @(10900, 11400)) | ForEach-Object { VkO 'TUONG' $_[0] 5400 $_[1] 5600 }); (VkO 'TUONG' 0 1800 1300 1900); (VkO 'TUONG' 1200 0 1300 750); (VkO 'TUONG' 1200 1750 1300 1800))
$opVk += @((0..8 | ForEach-Object { VkNet @(@(11400, (1400 + 280 * $_)), @(12800, (1400 + 280 * $_))) $false 'THANG' }); (VkChu 12900 4500 'THANG BO'); (VkChu 600 1200 'WC')); $cuaVk += @(2350, 6150, 9950 | ForEach-Object { VkCua $_ 5400 0 }) + @((VkCua 5150 -200 0), (VkCua 1300 800 90), (VkCua -950 -12200 0), (VkCua 850 -12100 180))
$hopSr = "[$($vkX - 4000),-13000,$($vkX + 18500),10200]"
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 -200 26000 0); (VkO 'TUONG' -200 0 0 7600); (VkO 'TUONG' 25800 0 26000 7600); (VkO 'TUONG' 0 7400 25800 7600); (VkO 'TUONG' 11300 5600 11400 6200); (VkO 'TUONG' 11300 7200 11400 7400); (VkO 'TUONG' 0 5400 2300 5600)) # NS
foreach ($i in 0..5) { $x = 3800 * $i; $opVk += (VkO 'TUONG' ($x + 3300) 5400 $(if ($i -lt 5) { $x + 6100 } else { 22800 }) 5600), (VkO 'TUONG' ($x + 3600) 0 ($x + 3800) 5400); $cuaVk += VkCua ($x + 2350) 5400 0 }
$opVk += @((0..8 | ForEach-Object { VkNet @(@(22800, (1400 + 280 * $_)), @(24200, (1400 + 280 * $_))) $false 'THANG' }); (VkChu 24300 4500 'THANG BO'); (VkChu 5700 6500 'HANH LANG'); (VkChu 17000 6500 'SANH')); $cuaVk += VkCua 11400 6250 90
$hopNs = "[$($vkX - 3000),-4000,$($vkX + 29000),12000]"
$vkX += 40000; $opVk += @((VkO 'TUONG' -200 -200 4400 0); (VkO 'TUONG' -200 0 0 12200); (VkO 'TUONG' 4200 0 4400 12200); (VkO 'TUONG' 0 12000 4200 12200)) + @(4200, 7800 | ForEach-Object { (VkO 'TUONG' 0 $_ 1500 ($_ + 200)); (VkO 'TUONG' 2500 $_ 4200 ($_ + 200)) }) # PS
$opVk += @((0..8 | ForEach-Object { VkNet @(@(0, (5000 + 280 * $_)), @(1000, (5000 + 280 * $_))) $false 'THANG' }); (VkChu 3300 6500 'SANH'); (VkChu 1900 4800 'THANG BO'); (VkChu 2100 2000 'P.NGU 1'); (VkChu 2100 10000 'P.NGU 2')); $cuaVk += (VkCua 1550 4200 0), (VkCua 2450 8000 180)
$hopPs = "[$($vkX - 3000),-4000,$($vkX + 8000),15000]"; foreach ($h in @($hopTb) + $hopCx + @($hopOp, $hopBep, $hopC36) + $hopTen + $hopSm[0..2] + @($hopKin, $hopNn, $hopBm, $hopT1, $hopBh, $hopNo) + $hopSm[3..4] + @($hopKp, $hopSr, $hopNs, $hopSm[5], $hopPs)) { $opVk += "{`"op`":`"rai_phong`",`"cach`":`"tu`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true}", "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}" }
$opVk += "{`"op`":`"xoa`",`"l`":`"PCCC_VUNG`",`"hop`":$hopNn}", "{`"op`":`"rai_phong`",`"cach`":`"tu`",`"ma`":`"BC_KHOI`",`"hop`":$hopNn,`"hop_tren`":$($hopSm[3]),`"chi_vung`":true}" # NN, tang tren la nha MS
"{`"ops`":[$($opVk -join ',')]}" | Set-Content -Encoding ascii "$T\vk.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '-LAYER', 'M', 'NETKHUAT', 'L', 'HIDDEN', '', 'S', '0', '') + $cuaVk + @('PCCC_SPEC', "$T\vk.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbvk.scr"
$pvk = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbvk.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbvk.out.txt"
if (-not $pvk.WaitForExit(120000)) { Stop-Process -Id $pvk.Id -Force; $pvk.WaitForExit() }
$kvk = DocKq 'vk'; $lechVk = { param($s, $d, $e = 0.1) $a = @($s -split '\+' | Where-Object { $_ } | ForEach-Object { [double]$_ }); $a.Count -ne $d.Count -or @(0..($d.Count - 1) | Where-Object { [Math]::Abs($a[$_] - $d[$_]) -gt $e }).Count -gt 0 }
foreach ($i in 0..($dsVk.Count / 3 - 1)) { $c = $dsVk[3 * $i]; $co = @(if ($kvk) { foreach ($k in 0, $dsVk.Count) { foreach ($j in 0..2) { @(@($kvk.doc)[$k + 3 * $i + $j].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending) -join '+' } } })
  Kiem ($co.Count -eq 6 -and @($co | Where-Object { & $lechVk $_ $c[2] }).Count -eq 0) "Vach kinh $(@('A hai nhip giua cot, ban cong ngoai', 'C co cua di + chu VACH KINH', 'B cua so kinh 6 m trong tuong (doi chung)', 'D nha pho, kinh tua hai hong tuong', 'A1 cua so sat goc, mau tuong 250 mm', 'A2 o kinh sat goc canh cua di', 'HQ quay ba net giua tuong va cot', 'LL2 lo gia lan can hai net', 'V1K tam kinh roi o goc hanh lang vong', 'FI1 tam kinh gan tuong loi trong hanh lang vong', 'C3K tam kinh roi sau cua khong ma', 'D2N phong hop kinh giua bon cot trong van phong', 'OF1 phong hop kinh, loi quanh toi 3 m', 'C1B phong hop ba mat kinh, lung tuong gach', 'D1F hanh lang quanh cum phong kinh', 'LK lo gia lan can kinh', 'LT quay le tan mat dung kinh', 'LC ban cong chu L lan can kinh', 'CL cua lua giua hai o kinh co dinh', 'K2 khung hai lop kinh', 'TH tam kinh roi doc ve thang', 'TR nhu TH, khong co kho', 'CN hai net nguong khong canh cua', 'BQ quay ke thang mat kinh', 'SV vach lung chua lo mo 3,6 m', 'V36 vach kinh lung chua lo 3,6 m', 'Q30 quay mat da nho 30 mm', 'DS mot do sau 200 giua cac do 100')[$i]): $($c[2] -join ' + ') m2, ba huong, khoi | tu (co: $($co -join ' | '); loi: $(@($kvk.loi | Where-Object { $_ } | ForEach-Object { $_.ly_do }) -join '; '))" }
$soVk = @(foreach ($dmVk in @('C', 'ch\u1EEF V\u00C1CH'), @('LK', 'lan can k\u00EDnh'), @('LL2', '.'), @('LT', '.'), @('LC', 'lan can k\u00EDnh')) { foreach ($i in 0..(2 * $dsVk.Count - 1)) { if ($dsVk[$i % $dsVk.Count][0] -eq $dmVk[0]) { "$($dmVk[0])$(@(@($kvk.rai)[$i].can_soat | Where-Object { $_ -match $dmVk[1] }).Count)" } } })
Kiem (($soVk -join ' ') -eq ((@('C1') * 6 + @('LK1') * 6 + @('LL20') * 6 + @('LT0') * 6 + @('LC1') * 6) -join ' ')) "Vach kinh: dong can_soat cua C (chu VACH trong o ban cong bo), LK, LC (nghi ban cong sau lan can kinh); LL2, LT khong dong nao (co: $($soVk -join ' '))"
$coE = @(if ($kvk) { @($kvk.doc)[2 * $dsVk.Count].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending })
Kiem ($coE.Count -eq 2 -and [Math]::Abs($coE[0] - 39.78) -le 0.1 -and [Math]::Abs($coE[1] - 37.44) -le 0.1) "Vach kinh E cach cu phu len buong thang khoi cung da bo: khong duoc cong m2 (39,78 | 37,44; co: $($coE -join ' | '))"
foreach ($c in @(1, @(40.17), 'TB buong thang bo theo chu THANG BO, cach cu phu len: khong duoc cong m2'), @(2, @(39.3, 39.3, 36.77), 'CX ba cua hang mat tien kinh, vach kinh trong nha khoi cung chua nhan: lay cach cu'),
  @(3, @(39.05, 39.05, 36.77, 36.77), 'CY nhu CX, bon cua hang: khong phai xe vun'), @(4, @(285.6), 'OP van phong mo, cach cu xe vun theo net ban, ke'),
  @(5, @(46.85), 'BEP bep canh thang nha pho khong kinh: khoang thang co ten phong thi giu'), @(6, @(24.91, 14.22), 'C36 vach kinh 3,6 m co cua hai canh o giua: tach hai phong'),
  @(7, @(46.85), 'AN khoang thang co ten ngan kem so thu tu: giu ca nha'), @(8, @(32.5), 'LEN khoang thang chi co chu LEN: khong phai ten phong, bo khoang'), @(9, @(32.5), 'CB khoang thang ghi 21 CO BAC: khong phai ten phong, bo khoang'),
  @(10, @(62.6, 24, 24, 24, 24, 24), 'SM sanh thang may mo thang ra hanh lang: mot vung voi hanh lang'), @(11, @(41.6, 24, 24, 24, 24, 24), 'KL sanh thang may sau vach kinh cua lua: khong vung'), @(12, @(62.6, 24, 24, 24, 24, 24), 'SX sanh chi ghi THANG MAY, gieng co dau X: van la sanh, mot vung voi hanh lang'), @(13, @(41.65), 'KIN khu thang ghi THANG BO, bac ve o kin: khong vung'),
  @(14, @(53.26, 19.44, 19.44, 19.44, 19.44, 19.44), 'NN hanh lang nho co khu thang ho: giu hanh lang, chi tru phan bac'),
  @(15, @(25.92, 19.44, 19.44, 19.44), 'BM buong thang mot cua, cua hai phong ben sat goc: bo ca buong'),
  @(16, @(25.92, 19.44, 19.44, 19.44), 'T1 buong thang tang 1, cua hanh lang + cua ra ngoai + cua so: bo ca buong'),
  @(17, @(25.92, 19.44, 13.69, 13.69, 5.28, 5.28), 'BH buong thang co cua sang hanh lang va hai kho: bo ca buong'), @(18, @(17.64, 16.8, 8.89), 'NO sanh thang nha ong giua hai phong ngu va mot WC nho: giu sanh, chi tru phan bac'),
  @(19, @(62, 24, 24, 24, 24, 24), 'MS mieng sanh thang may thu con 2 m, khong cua: mot vung voi hanh lang'), @(20, @(62.6, 24, 24, 24, 24, 24), 'MK sanh thang may co mat kinh ngoai nha layer KINH: mot vung voi hanh lang'),
  @(21, @(24.34, 9.9, 9.9, 9.9), 'KP hanh lang co thang ho nhap sanh thang may: con ca hanh lang lan sanh'), @(22, @(39.58, 19.44, 19.44, 16.97), 'SR hanh lang co thang ho, nha co WC trong tuong rao kin: giu hanh lang'),
  @(23, @(39.58, 20.34, 19.44, 19.44, 19.44, 19.44, 19.44, 19.44), 'NS sanh co thang ho va ba phong, cua sang hanh lang: giu sanh'),
  @(24, @(41.6, 24, 24, 24, 24, 24), 'HU sanh thang may ghi HIEN HUU: khong nhap vao hanh lang'), @(25, @(17.64, 16.8, 12.04), 'PS sanh nha pho co thang ho, chi hai phong ke: giu sanh, chi tru phan bac')) {
  $co = @(if ($kvk) { @($kvk.doc)[2 * $dsVk.Count + $c[0]].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending }); Kiem ($co.Count -eq $c[1].Count -and -not (& $lechVk ($co -join '+') $c[1])) "Vach kinh $($c[2]) ($($c[1] -join ' | '); co: $($co -join ' | '))" }
$soThang = @(foreach ($i in 14..25) { @(@($kvk.rai)[2 * $dsVk.Count + $i].can_soat | Where-Object { $_ -match 'khu thang|v\u00E0o h|: ch\u01B0a c' }).Count }) -join ' '
Kiem ($soThang -eq '1 0 0 1 1 1 1 1 1 1 1 1') "Vach kinh: NN, NO, SR, NS, PS giu hanh lang co khu thang, BH bo buong thang canh hanh lang, MS, MK, KP nhap sanh vao hanh lang, HU khong nhap thi co dong can_soat; BM, T1 thi khong (co: $soThang)"
$raiTr = @($kvk.rai)[-1]; $hNn = $hopNn.Trim('[]').Split(','); $soTr = @($raiTr.can_soat | ForEach-Object { [double][regex]::Match($_, '@(-?[\d.]+),').Groups[1].Value })
Kiem ($soTr.Count -eq 1 -and $soTr[0] -gt [double]$hNn[0] -and $soTr[0] -lt [double]$hNn[2]) "Vach kinh NN voi hop_tren la nha MS: dau soat cua tang tren khong ghi sang (co: $($raiTr.can_soat -join ' | '))"

# 28/12 O CUA SO, HATCH BOC COT, TUONG CONG (chung cu, truong hoc trong bo ho so that; DaiCuaSo, HatchOmCot, ThemTuong2Net). Cach khoi, ba huong 0 / xoay 90 / lat, ham Vk* cua nhom VACH KINH, dap an tinh tay. Phong 6 x 4 (TC rong 8).
#   CS mat duoi: tuong, cot, o cua so 1,5 m la block co thuoc tinh chen ti le 1,5 (truoc bi coi la block chu thich), dau kia tua mat hong tuong phai nen khong co nap de bac cau: 24 + 1,5 x 0,05 - 0,4 x 0,1 = 24,04. Giua phong co block the phong 1 x 0,3 (ba net, co thuoc tinh): khong thanh tuong.
#   CL cua lua 3,4 m la block nam net cach 15 mm, day 60, giua hai cot 300: 24 + 3,4 x 0,07 - 2 x 0,3 x 0,05 = 24,21.
#   HC mang hatch day 200 om cot 500 o goc (phai tru cot moi ra dai tuong), sat no la o cua so ba net roi: 24 - 0,36 - 0,15 x 0,4 + 0,91 x 0,05 = 23,63. Mang hatch san 2 x 1,5 om cot 400 giua phong khong thanh tuong.
#   Bon ca do nguoi soat tim ra, phong trong 24 m2 khong duoc chia: CT the phong (chu trong khung) de len tuong 0,1 m; CA ke co thuoc tinh ghi ngoai khung de len tuong; CB dai da hatch 0,4 m phu ca hai cot giua phong; CQ ke ba net, quay hai net, ke ba net ke lien nhau, khong tua tuong.
#   TC mat dung cong: tuong la hai cung thoai khong dong tam, bon o cua so block, bon mau tuong dung giua cac o; goc trai sau cot chi con mau tuong 204 mm: 30.62.
function CsBlk($t, $x, $y, [double]$s, [double]$g) { $q = VkQ $x $y; $f = { param($z) $z.ToString('0.000000', [cultureinfo]::InvariantCulture) }; "(entmake (list '(0 . `"INSERT`") '(8 . `"CUA`") '(2 . `"$t`") (list 10 $($q[0]).0 $($q[1]).0 0.0) '(41 . $(& $f $(if ($vkJ -eq 2) { -$s } else { $s }))) (cons 50 (* pi (/ $(& $f @($g, ($g + 90), -$g)[$vkJ]) 180.0)))))" }
function CsP($x0, $r, $g) { $a = $g * [Math]::PI / 180; @([int]($x0 + $r * [Math]::Sin($a)), [int](14000 - $r * [Math]::Cos($a))) } # goc tu phuong thang xuong
function CsCung($x0, $r, $a, $b) { $q = VkQ $x0 14000; $c = @(@((270 + $a), (270 + $b)), @((360 + $a), (360 + $b)), @((270 - $b), (270 - $a)))[$vkJ] | ForEach-Object { ($_ / 180).ToString('0.00000000', [cultureinfo]::InvariantCulture) }; "(entmake (list '(0 . `"ARC`") '(8 . `"TUONG`") (list 10 $($q[0]).0 $($q[1]).0 0.0) '(40 . $r.0) (cons 50 (* pi $($c[0]))) (cons 51 (* pi $($c[1])))))" }
function CsHat($p) { @('-HATCH', 'P', 'ANSI31', '20', '0', 'W', 'N') + @($p | ForEach-Object { (VkQ $_[0] $_[1]) -join ',' }) + @('C', '', '') }
$thuocCs = { param($y) "(entmake '((0 . `"ATTDEF`") (8 . `"0`") (10 100.0 $y.0 0.0) (40 . 100.0) (1 . `"`") (3 . `"TEN`") (2 . `"X`") (70 . 0)))" }; $netCs = { param($y, $d) "(entmake '((0 . `"LINE`") (8 . `"CUA`") (10 0.0 $y.0 0.0) (11 $d.0 $y.0 0.0)))" }
$lspCs = @(foreach ($b in @('CS_TT', 1000, 100, 200), @('CS_THE', 1000, 300, 50), @('CS_KE', 1000, 250, 400)) { "(entmake '((0 . `"BLOCK`") (2 . `"$($b[0])`") (70 . 2) (10 0.0 0.0 0.0)))"; (& $plVk @(@(0, 0), @($b[1], 0), @($b[1], $b[2]), @(0, $b[2]))); (& $netCs ($b[2] / 2) $b[1]); (& $thuocCs $b[3]); "(entmake '((0 . `"ENDBLK`")))" }) +
  @("(entmake '((0 . `"BLOCK`") (2 . `"CS_KE3`") (70 . 0) (10 0.0 0.0 0.0)))"; (0, 20, 180 | ForEach-Object { (& $netCs $_ 900) -replace 'CUA', '0' }); (0, 900 | ForEach-Object { "(entmake '((0 . `"LINE`") (8 . `"0`") (10 $_.0 0.0 0.0) (11 $_.0 180.0 0.0)))" }); "(entmake '((0 . `"ENDBLK`")))") +
  @("(entmake '((0 . `"BLOCK`") (2 . `"CS_RANH`") (70 . 0) (10 0.0 0.0 0.0)))"; (0..10 | ForEach-Object { (& $netCs (30 * $_) 6000) -replace 'CUA', '0' }); "(entmake '((0 . `"ENDBLK`")))") +
  @("(entmake '((0 . `"BLOCK`") (2 . `"CS_LUA`") (70 . 0) (10 0.0 0.0 0.0)))"; (0, 15, 30, 45, 60 | ForEach-Object { & $netCs $_ 3400 }); "(entmake '((0 . `"ENDBLK`")))")
$dsCs = @(@('CS o cua so la block co thuoc tinh', @(24.04)), @('CL cua lua nam net sat nhau', @(24.21)), @('HC hatch om cot canh o cua so', @(23.63)), @('TC mat dung cong nhieu o cua so', @(30.62)),
  @('CT the phong ba net de len tuong', @(24)), @('CA ke co thuoc tinh de len tuong', @(24)), @('CB dai da hatch 0,4 m phu hai cot', @(24)), @('CQ ke, quay, ke ke lien nhau giua phong 9 m', @(36)),
  @('CK the phong canh cot goc phong', @(24)), @('CR ranh thu nuoc 0,3 m song doc, tuong toi tuong', @(24)), @('CM dau vach nho doi dien cua so mong co ma cua', @(23.5)), @('CX vach trong phong va vach ban cong thang hang, giua la day ba cua so mong', @(15.8)))
$opCs = @(); $vkD = 0; $vkS = 0; $vkX = 0
foreach ($c in $dsCs) { foreach ($vkJ in 0..2) { $k = $c[0].Substring(0, 2); $rong = $(if ($k -eq 'TC') { 8000 } elseif ($k -eq 'CQ') { 9000 } elseif ($k -eq 'CX') { 4000 } else { 6000 }); $opCs += @((VkO 'TUONG' 0 4000 $rong 4200); (VkChu 1500 2600 'PHONG HOP')); if ($k -notin 'TC', 'HC', 'CM', 'CX') { $opCs += VkO 'TUONG' -200 -200 0 4200 }
    if ($k -eq 'CS') { $opCs += @((VkO 'TUONG' 6000 -1400 6200 4200); (VkO 'TUONG' 0 -200 4100 0); (VkO 'COT' 4100 -300 4500 100)); $lspCs += @((CsBlk 'CS_TT' 4500 -150 1.5 0); (CsBlk 'CS_THE' 3000 1500 1 0)) }
    if ($k -eq 'CL') { $opCs += @((VkO 'TUONG' 6000 -200 6200 4200); (VkO 'TUONG' 0 -200 1100 0); (VkO 'TUONG' 5100 -200 6000 0); (VkO 'COT' 1100 -250 1400 50); (VkO 'COT' 4800 -250 5100 50)); $lspCs += CsBlk 'CS_LUA' 1400 -130 1 0 }
    if ($k -eq 'HC') { $opCs += @((VkO 'TUONG' 6000 -200 6200 4200); (VkO 'TUONG' 360 -200 6000 0); (VkO 'COT' -140 -140 360 360); (VkO 'COT' -250 2000 150 2400); (VkO 'TUONG' -200 2400 0 4200); (VkO 'COT' 3800 2050 4200 2450); (-150, -100, -50 | ForEach-Object { VkNet @(@($_, 1090), @($_, 2000)) $false 'CUA' }))
      $lspCs += (CsHat @(@(-200, -200), @(360, -200), @(360, 1000), @(0, 1000), @(0, 1090), @(-200, 1090))) + (CsHat @(@(3000, 1500), @(5000, 1500), @(5000, 3000), @(3000, 3000))) }
    if ($k -in 'CT', 'CA', 'CB', 'CQ', 'CK', 'CR', 'CM', 'CX') { $opCs += @((VkO 'TUONG' $rong -200 ($rong + 200) 4200); (VkO 'TUONG' 0 -200 $rong 0)) }
    if ($k -eq 'CT') { $lspCs += CsBlk 'CS_THE' 5100 1500 1 0 }
    if ($k -eq 'CK') { $opCs += VkO 'COT' 0 0 400 400; $lspCs += CsBlk 'CS_THE' 400 50 1 0 }
    if ($k -eq 'CR') { $lspCs += (CsBlk 'CS_RANH' 0 1500 1 0) -replace '"CUA"', '"0"' }
    if ($k -eq 'CM') { $opCs += @((VkO 'TUONG' -200 -200 0 1000); (VkO 'TUONG' -200 2500 0 4200); (VkO 'TUONG' 3500 1500 6000 1700)); $lspCs += CsBlk 'CS_TT' -100 1000 1.5 90 }
    if ($k -eq 'CX') { $opCs += @((VkO 'TUONG' -200 -200 0 800); (VkO 'TUONG' -200 3200 0 4200); (VkO 'TUONG' -3000 1900 -400 2100); (VkO 'TUONG' 3000 1900 4000 2100)); $lspCs += @(800, 1600, 2400 | ForEach-Object { CsBlk 'CS_TT' -100 $_ 0.8 90 }) }
    if ($k -eq 'CA') { $lspCs += CsBlk 'CS_KE' -100 2500 1 0 }
    if ($k -eq 'CB') { $opCs += @((VkO 'COT' 1500 1800 1900 2200); (VkO 'COT' 4100 1800 4500 2200); (VkO 'COT' 1500 3000 1900 3400)); $lspCs += (CsHat @(@(1500, 1800), @(4500, 1800), @(4500, 2200), @(1500, 2200))) + (CsHat @(@(0, 3000), @(1900, 3000), @(1900, 3400), @(0, 3400))) }
    if ($k -eq 'CQ') { $lspCs += @(((CsBlk 'CS_KE3' 3400 1500 1 0) -replace '"CUA"', '"0"'); ((CsBlk 'CS_KE3' 4900 1500 1 0) -replace '"CUA"', '"0"')); $opCs += @(1500, 1680 | ForEach-Object { VkNet @(@(4300, $_), @(4900, $_)) $false '0' }) }
    if ($k -eq 'TC') { $opCs += @((VkO 'TUONG' 8000 500 8200 4200); (VkO 'COT' -250 800 50 1100); (VkNet @(@(-200, 435), @(-200, 4200), @(0, 4200), @(0, 596)) $false 'TUONG')); $gocCs = -17.206, -13, -8, -5.5, -0.5, 2, 7, 9.5, 13, 17.206
      foreach ($i in 0..8) { if ($i % 2) { $a = CsP 4000 14150 $gocCs[$i]; $lspCs += CsBlk 'CS_TT' $a[0] $a[1] (28.3 * [Math]::Sin(($gocCs[$i + 1] - $gocCs[$i]) * [Math]::PI / 360)) (($gocCs[$i] + $gocCs[$i + 1]) / 2) } else { $lspCs += @((CsCung 4000 14200 $gocCs[$i] $gocCs[$i + 1]); (CsCung 4040 14000 $(if ($i) { $gocCs[$i] } else { -16.77 }) $(if ($i -lt 8) { $gocCs[$i + 1] } else { 16.43 }))) } }
      foreach ($i in 1..8) { $opCs += VkNet @((CsP 4000 14200 $gocCs[$i]), (CsP 4040 14000 $gocCs[$i])) $false 'TUONG' } }
    $h = "[$($vkX - 9500),-9500,$($vkX + 9500),9500]"; $opCs += "{`"op`":`"rai_phong`",`"cach`":`"khoi`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true}", "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}"; $vkX += 22000 } }
#   Phong trong canh WC, cach tu chon, ba kho co chu S de cach cu thang (Rai.cs phongWc, ThongRong): PK kin, cua canh ra hanh lang: lay vung khoi cung, kem dau soat. PH phong do ho 2,4 m ra san, khong cua: khong phai phong, khong vung.
function CwT([int]$a, [int]$b, [int]$c, [int]$d) { "{`"op`":`"tuong`",`"p`":[[$((VkQ $a $b) -join ',')],[$((VkQ $c $d) -join ',')]],`"d`":200}" }
function CwC([int]$x, [int]$y, [int]$w, [int]$vx, [int]$vy) { "{`"op`":`"cua`",`"p`":[$((VkQ $x $y) -join ',')],`"w`":$w,`"ve`":[$((VkQ $vx $vy) -join ',')]}" }
$dsCw = @(@('PK phong trong canh WC, cua canh ra hanh lang', @(29.2, 20, 20, 20, 20, 20, 15)), @('PH phong trong canh WC, ho 2,4 m ra san', @(29.2, 20, 20, 20, 20, 20)))
foreach ($c in $dsCw) { foreach ($vkJ in 0..2) { $vkX += 60000
    $opCs += @((CwT -200 7300 14800 7300); (CwT -100 0 -100 7200); (CwT 14700 0 14700 7200); (CwT 0 5100 14600 5100); (4100, 7300, 10500 | ForEach-Object { CwT $_ 0 $_ 5000 }))
    if ($c[0] -like 'PK*') { $opCs += CwT -200 -100 14800 -100 } else { $opCs += @((CwT -200 -100 7700 -100); (CwT 10100 -100 14800 -100)) }
    $opCs += @((CwC 2000 5100 900 2000 4200); (CwC 5700 5100 800 5700 4200); (CwC 8400 5100 800 8400 4200); (CwC 12600 5100 900 12600 4200); (CwC -100 6200 900 1000 6200))
    $opCs += @((VkChu 1200 1500 'PHONG LAM VIEC'); (VkChu 11800 1500 'PHONG LAM VIEC'); (VkChu 5000 6000 'HANH LANG'); (VkChu 4800 3000 'WC NAM'))
    foreach ($x in 14800, 18800, 22800) { $opCs += @((VkO 'TUONG' $x 0 ($x + 4000) 5000); (VkChu ($x + 800) 2500 'KHO'); (VkChu ($x + 800) 2000 'S=20m2')) }
    $h = "[$($vkX - 29000),-2000,$($vkX + 29000),29000]"; $opCs += "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true}", "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}" } }
"{`"ops`":[$($opCs -join ',')]}" | Set-Content -Encoding ascii "$T\cs.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'OSMODE', '0', '_.ZOOM', 'W', '-10000,-10000', "$vkX,10000") + $lspCs + @('PCCC_SPEC', "$T\cs.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbcs.scr"
$pcs = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbcs.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbcs.out.txt"
if (-not $pcs.WaitForExit(120000)) { Stop-Process -Id $pcs.Id -Force; $pcs.WaitForExit() }
$kcs = DocKq 'cs'; $dsCs += $dsCw
for ($i = 0; $i -lt $dsCs.Count; $i++) { $c = $dsCs[$i]; $co = @(if ($kcs) { foreach ($j in 0..2) { @(@($kcs.doc)[3 * $i + $j].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending) -join '+' } })
  Kiem ($co.Count -eq 3 -and @($co | Where-Object { & $lechVk $_ $c[1] }).Count -eq 0) "O cua so, hatch, tuong cong: $($c[0]), ba huong ($($c[1] -join ' | '); co: $($co -join ' ; '))" }

# 28/12 MOT PHONG HAI PHAN THONG NHAU (nguoi dung 28/12 "Mot vung thoi, roi tu rai ... chua bao het vung"; GopMieng, CoKinh, TraHoc, NapTuong.Rong, MatChayQua). Ba huong 0 / xoay 90 / lat, ham Vk* cua nhom VACH KINH, dap an tinh tay.
#   PN (cach cu) phong ngu om WC: tren 3,6 x 2,0, duoi 4,6 x 2,0, cho ho 3,6 m mot ben goc WC, ben kia tuong thang; hoc truoc WC 0,95 x 0,7, hoc tuong 1,8 x 0,6, vach kinh loi 0,5 x 1,5 (ca be day tuong): 7,2 + 9,2 + 0,665 + 1,08 + 0,75 = 18,9. Chu WC khong vung.
#   PB nhu PN, thay WC bang KHO keo rong toi con loi 1,4 m, phong khong chu, ngach 1,4 x 1,9 = 2,66 co chu KHO: khong gop vao phong (30/11, tu 1,5 m tro xuong), phong 9,2 + 0,665 + 1,08 + 0,75 = 11,7; kho 4,05 x 1,9 = 7,7. PG nhu PN, thay vach kinh loi bang hoc 0,5 x 1,5 khong kinh: hoc nong khong thuoc phong, 18,15.
#   PC (cach cu) gian xuong 8 x 5, cua di 0,9 m vao buong 1,1 x 1,2 sau tuong 200: buong sau canh cua khong phai hoc cua gian (xuong tang 2, 3 bo ho so that): gian van dung 40; buong 1,32 m2 hep, khong chu nen khong vung.
#   PK (khoi cung) khach thong bep: bep 2,8 x 2,986, khach 4,0 x 3,086, hai goc tuong (hai net) cach nhau 2,386 m, bac 0,6 va 0,7: 2,62 x 2,986 + 0,18 x 2,386 + 12,344 = 20,6. PL nhu PK, goc tren lui 0,3 m: mot vung 2,5 x 2,986 + 0,3 x 2,386 + 12,344 = 20,52.
#   PH nhu PK, cho ho 1,4 m: hai vung 4,0 x 2,1 + be day o mo 0,2 x 1,8 = 8,76 va 2,6 x 1,6 + 2,62 x 1,386 = 7,79. PD hai DAU TUONG CUT doi nhau ho 2,4 m: hai vung (12/12 "khep het"). PE goc tuong doi dau tuong cut ho 2,4 m: cung hai vung, 4,0 x 3,7 = 14,8 va 2,6 x 3,0 + be day o mo 0,2 x 2,6 = 8,32. PV nhu PK, vach kinh trong cho ho: hai vung 12,344 - 0,02 x 2,386 = 12,3 va 2,62 x 2,986 = 7,82.
#   PT sanh 1,3 x 2,4 mo xuong gian duoi qua goc tuong, ben kia la o cua 3,3 m da khep, sau o cua la goc phong khac cung muc: loi rong 1,3 m do toi o cua, khong phai toi goc phong xa 5 m (sanh thang may chung cu tang 3): 5,6 x 3,9 + 3,6 x 4,1 = 36,6; 4,3 x 3,9 = 16,77; 1,3 x 2,4 + be day o mo 1,4 x 0,1 = 3,26.
#   PS sanh 4,8 x 10,5 co chu SANH, khoang ben 4,0 x 7,0 thong qua cho ho 4,5 m giua hai buc tuong dai thang hang: van hai vung (Hoang Yen tang 1, ban nguoi dung da duyet), 50,4 va 28 + dai be day tuong 0,2 x 4,9 = 28,98. PO nhu PS, khong chu SANH: mot vung 79,3.
#   PI (cach cu) o giao 3,9 x 3,0 noi hanh lang chu L 1,8 x 5,5 + 1,6 x 5,8 (co chu SANH TANG, hinh khong phai dai hep; mot goc phong, mot mat tuong thang) va hai nhanh 1,6 x 5,6 va 1,6 x 6,2: mot vung hanh lang (22/12; ghep o giao truoc, keo dinh vao sanh roi hai nhanh bi tach), 11,7 + 9,9 + 9,28 + 8,96 + 9,92 = 49,76; kho giua 5,8 x 5,6 = 32,48.
function MpHinh($c) {
  if ('PS', 'PO' -contains $c) { (VkNet @(@(-200, -6200), @(-200, 0), @(4200, 0)) $false 'TUONG'); (VkNet @(@(0, -6200), @(0, -200), @(4200, -200)) $false 'TUONG'); (VkNet @(@(-5200, 4500), @(0, 4500), @(0, 7200)) $false 'TUONG'); (VkNet @(@(-5200, 4700), @(-200, 4700), @(-200, 7200)) $false 'TUONG')
    (VkO 'TUONG' -5200 -6200 -5000 4500); (VkO 'TUONG' -5000 -6200 -200 -6000); (VkO 'TUONG' 4000 0 4200 7200); (VkO 'TUONG' 0 7000 4000 7200); if ($c -eq 'PS') { VkChu -2500 -1000 'SANH TRUOC' }; return }
  if ($c -eq 'PI') { (VkO 'TUONG' -200 -200 0 3000); (VkO 'TUONG' 0 -200 2300 0); (VkO 'TUONG' 2100 -6400 2300 -200); (VkO 'TUONG' 2300 -6400 3900 -6200); (VkO 'TUONG' 3900 -6400 4100 0); (VkO 'TUONG' 3900 0 4100 1000); (VkO 'TUONG' 3900 1000 9400 1200); (VkO 'TUONG' 9400 1000 9600 9000); (VkO 'TUONG' 7600 3200 7800 8800); (VkO 'TUONG' 1600 8800 9600 9000)
    (VkO 'TUONG' 1600 3000 3900 3200); (VkO 'TUONG' 3900 3000 7800 3200); (VkO 'TUONG' 1600 3200 1800 8800); (VkO 'TUONG' 0 8600 1600 8800); (VkO 'TUONG' -200 3000 0 8800); (VkChu 6500 2100 'SANH TANG'); (VkChu 4700 6000 'KHO'); return }
  if ('PN', 'PB', 'PG' -contains $c) {
    (VkO 'TUONG' 4600 2000 4700 4200); (VkO 'TUONG' 4600 -200 4700 500); (VkO 'TUONG' 4700 400 5100 500); (VkO 'TUONG' 0 -200 1200 0); (VkO 'TUONG' 1200 -800 1400 0); (VkO 'TUONG' 1400 -800 3200 -600); (VkO 'TUONG' 3200 -800 3400 0); (VkO 'TUONG' 3400 -200 4600 0)
    (VkO 'TUONG' -200 -200 0 1300); (VkO 'TUONG' -1150 1100 -200 1300); (VkO 'TUONG' -1150 1300 -950 2000); (VkO 'TUONG' -1150 2000 $(if ($c -eq 'PB') { 3200 } else { 1000 }) 2100); (VkO 'TUONG' $(if ($c -eq 'PB') { 3100 } else { 900 }) 2100 $(if ($c -eq 'PB') { 3200 } else { 1000 }) 4000); (VkO 'TUONG' -1150 2100 -950 4000); (VkO 'TUONG' -1150 4000 4600 4200)
    if ($c -eq 'PG') { (VkO 'TUONG' 5100 400 5200 2100); (VkO 'TUONG' 4700 2000 5100 2100) } else { foreach ($i in 0..2) { VkNet @(@((5100 + 50 * $i), 400), @((5100 + 50 * $i), (2000 + 50 * $i)), @(4700, (2000 + 50 * $i))) $false 'CUA' } }
    if ($c -eq 'PB') { (VkChu 3900 3000 'KHO'); (VkChu 0 3000 'KHO') } else { (VkChu 2600 1000 'PHONG NGU'); (VkChu 0 3000 'WC') }; return }
  if ($c -eq 'PC') { (VkO 'TUONG' -200 0 0 5200); (VkO 'TUONG' 8000 0 8200 5200); (VkO 'TUONG' 0 5000 8000 5200); (VkO 'TUONG' -200 -200 3000 0); (VkO 'TUONG' 4000 -200 8200 0); (VkO 'TUONG' 2750 -1600 2950 -200); (VkO 'TUONG' 4050 -1600 4250 -200); (VkO 'TUONG' 2950 -1600 4050 -1400); (VkChu 4000 2500 'KHU SAN XUAT'); $script:cuaMp += VkCua 3050 -200 0; return }
  if ($c -eq 'PD') { (VkO 'TUONG' -200 -200 8200 0); (VkO 'TUONG' -200 4000 8200 4200); (VkO 'TUONG' -200 0 0 4000); (VkO 'TUONG' 8000 0 8200 4000); (VkO 'TUONG' 3900 0 4100 800); (VkO 'TUONG' 3900 3200 4100 4000); return }
  if ($c -eq 'PE') { (VkNet @(@(-3000, 0), @(0, 0), @(0, -700), @(4200, -700)) $false 'TUONG'); (VkNet @(@(-3000, -200), @(-200, -200), @(-200, -900), @(4200, -900)) $false 'TUONG'); (VkO 'TUONG' -3000 0 -2800 3000); (VkO 'TUONG' 4000 -700 4200 3000); (VkO 'TUONG' -3000 3000 4200 3200); (VkO 'TUONG' -200 2400 0 3000); return }
  if ($c -eq 'PT') { (VkNet @(@(-3000, -100), @(0, -100), @(0, 2400)) $false 'TUONG'); (VkNet @(@(-3000, 0), @(-100, 0), @(-100, 2400)) $false 'TUONG'); (VkO 'TUONG' 1300 -4000 1400 -1800); (VkO 'TUONG' 1300 1500 1400 2400); (VkO 'TUONG' -3200 -4000 -3000 0); (VkO 'TUONG' -3200 -4200 7200 -4000)
    (VkNet @(@(7000, -100), @(5000, -100), @(5000, 4000)) $false 'TUONG'); (VkNet @(@(7000, 0), @(5100, 0), @(5100, 4000)) $false 'TUONG'); (VkO 'TUONG' 7000 -4000 7200 0); (VkO 'TUONG' 1200 4000 5200 4200); (VkO 'TUONG' 1200 2600 1400 4000); (VkO 'TUONG' -100 2400 1400 2600); (VkChu 650 1900 'KHO 1'); (VkChu -1000 -2000 'KHO 2'); (VkChu 3200 -2500 'KHO 3'); return }
  $y = $(if ($c -eq 'PH') { 1400 } else { 2386 }); $x = $(if ($c -eq 'PL') { -300 } else { -180 })
  (VkNet @(@(-3000, 0), @(0, 0), @(0, -700), @(4200, -700)) $false 'TUONG'); (VkNet @(@(-3000, -200), @(-200, -200), @(-200, -900), @(4200, -900)) $false 'TUONG'); (VkO 'TUONG' -3000 0 -2800 2986); (VkO 'TUONG' 4000 -700 4200 $y)
  (VkNet @(@(-3000, 2986), @($x, 2986), @($x, $y), @(4200, $y)) $false 'TUONG'); (VkNet @(@(-3000, 3186), @(($x + 200), 3186), @(($x + 200), ($y + 200)), @(4200, ($y + 200))) $false 'TUONG')
  if ($c -eq 'PV') { $vkD = 1; VkTam 0 $y -150; $vkD = 0 } }
$dsMp = @(@('PN phong ngu om WC, du ba hoc', @(18.9)), @('PB nhu PN, loi 1,4 m', @(11.7, 7.7, 2.66)), @('PG nhu PN, hoc nong khong kinh', @(18.15)), @('PC buong sau canh cua', @(40)), @('PK khach thong bep, ho 2,39 m', @(20.6)), @('PL goc tren lui 0,3 m', @(20.52)),
  @('PH nhu PK, ho 1,4 m', @(8.76, 7.79)), @('PD hai dau tuong cut, ho 2,4 m', @(16.08, 15.6)), @('PE goc tuong doi dau tuong cut, ho 2,4 m', @(14.8, 8.32)), @('PV nhu PK, vach kinh trong cho ho', @(12.3, 7.82)), @('PT loi 1,3 m canh o cua da khep', @(36.6, 16.77, 3.26)),
  @('PS sanh, khoang ben qua hai tuong dai', @(50.4, 28.98)), @('PO nhu PS, khong chu SANH', @(79.3)), @('PI o giao hanh lang ba nhanh', @(49.76, 32.48)))
# 28/12 "Mot vung thoi, roi tu rai": phong ngu om WC (ba hoc, dac 69,7 % hop bao) mot dau bao nhu ban da duyet, khong cat ba manh; phong chu L hai canh 3 m, dai 7 m (giua hop bao nam ngoai) van hai manh, hai dau (25/11)
$opMp = @('{"op":"rai","ma":"BC_KHOI","h":3,"vung":[[-63800,-1700],[-62850,-1700],[-62850,-3000],[-62250,-3000],[-62250,-3600],[-59650,-3600],[-59650,-3000],[-58200,-3000],[-58200,-2500],[-57750,-2500],[-57750,-1000],[-58200,-1000],[-58200,1000],[-61800,1000],[-61800,-1000],[-63800,-1000]]}',
  '{"op":"rai","ma":"BC_KHOI","h":3,"vung":[[-50000,0],[-43000,0],[-43000,3000],[-47000,3000],[-47000,7000],[-50000,7000]]}'); $cuaMp = @($cuaVk[0..([array]::IndexOf($cuaVk, "(entmake (list '(0 . `"ENDBLK`")))"))]); $vkD = 0; $vkS = 0; $vkX = 0
foreach ($c in $dsMp) { foreach ($vkJ in 0..2) { $k = $c[0].Substring(0, 2); $opMp += @(MpHinh $k); $h = "[$($vkX - 10900),-10900,$($vkX + 10900),10900]"
    $opMp += "{`"op`":`"rai_phong`",`"cach`":`"$(if ('PN', 'PB', 'PG', 'PC', 'PI' -contains $k) { 'cu' } else { 'khoi' })`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true}", "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}"; $vkX += 22000 } }
"{`"ops`":[$($opMp -join ',')]}" | Set-Content -Encoding ascii "$T\mp.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'OSMODE', '0', '_.ZOOM', 'W', '-10000,-10000', "$vkX,10000") + $cuaMp + @('PCCC_SPEC', "$T\mp.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbmp.scr"
$pmp = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbmp.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbmp.out.txt"
if (-not $pmp.WaitForExit(120000)) { Stop-Process -Id $pmp.Id -Force; $pmp.WaitForExit() }
$kmp = DocKq 'mp'
for ($i = 0; $i -lt $dsMp.Count; $i++) { $c = $dsMp[$i]; $co = @(if ($kmp) { foreach ($j in 0..2) { @(@($kmp.doc)[3 * $i + $j].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending) -join '+' } })
  Kiem ($co.Count -eq 3 -and @($co | Where-Object { & $lechVk $_ $c[1] }).Count -eq 0) "Mot phong hai phan: $($c[0]), ba huong ($($c[1] -join ' + '); co: $($co -join ' ; '))" }
$rMp = @(if ($kmp) { $kmp.rai })
Kiem ($rMp.Count -gt 1 -and $rMp[0].n -eq 1 -and $rMp[0].ho -eq 0 -and $rMp[1].n -eq 2 -and $rMp[1].manh -eq 2) "Mot phong hai phan: phong ngu om WC mot dau bao phu kin, phong chu L hai canh hai dau (co: $($rMp[0].n) ho $($rMp[0].ho), $($rMp[1].n) manh $($rMp[1].manh))"

# 26/12 GIAN PHU CANH HANH LANG, TAY VIN SAT BAC DAU, HOC MO RA HANH LANG CHU L (nha o xa hoi tang 2; DaiHep (c), LaChieuNghi, HinhHanhLang). Cach khoi, ba huong 0 / xoay 90 / lat. Ham Vk*, block CUA_VK cua nhom VACH KINH.
#   GP hanh lang 1,8 x 14,2 ba phong 4 x 4,6; gian phu 2,7 x 1,2 = 3,24 cua co canh tu hanh lang: vung rieng; gian trong 2,7 x 0,8 (duoi nguong 0,9 m) chi co dong can_soat; vung gian phu nao cung co dong can_soat. GR gian trong 2,7 x 1,2: cung la vung. GX net cheo X tren gian phu, dau net cach goc 150 (khong thanh o X, chi `NetCheo` chan): khong vung. GT nhu GR nhung gian trong la ve thang: gian ngoai la dem thang, khong vung, khong dong can_soat. GO nhu GT, bac la o kin 700 x 250, nen doc la cot (OBac caCot).
#   GB phong dai 1,8 x 14,2 khong chu, ngoai gian phu chi con mot cua sang phong khac: khong phai hanh lang (ban cong sau phong), khong vung.
#   ST buong thang 2,7 x 6 hai ve, mep tay vin cach bac dau ve phai 50: truoc ghep voi bac ke thanh tuong, chieu nghi thanh vung 4,8. HC hanh lang chu L khong chu 37,8, hoc 1,4 x 1,1 co cua o vach ben, mieng 1,4 khong cua; ma cua chi 100 nen cua khong co cau, hoc va phong chung mot duong cua (o_nho_qua_cua): 37,8 + 1,54 + mieng 0,42 + toi duong cua 0,11 = 39,87 (truoc: hoc la vung rieng).
#   Vong sua 1 (soat 26/12). TH hanh lang chu L khong chu 14 x 1,8 + 1,8 x 7,2 = 38,16, thang ho hai ve 2,7 x 5,3 mieng 2,7 khong cua: khong phai hoc, hanh lang + mieng 0,54 = 38,7. WM nhu TH, hoc 2,7 x 2,4 co hai lavabo (da bo vi la WC), phong kin phia sau 2,7 x 2,7. TT nhu TH, hanh lang thang 25,2 (phong ben trai 5,8 x 5,3 = 30,74).
#   KG (cach tu) phong khach 5 x 10, ve 6 bac, KHO gam thang vach hai net 100 mm, mat trong cach bac cuoi dung mot buoc 280, mat ngoai thang hang mep ve: vach van la tuong, 45,08 + kho 1,1 x 2,32 = 2,55. BD gian 2,7 x 1,2 co cua thu hai sang buong thang, chieu nghi 1,4 m roi moi toi bac: buong dem, khong vung.
#   TK nhu GP, chu TRUC KT trong gian phu: khong vung. CL nhu GP, the cua D1 va cot +0.000 trong hanh lang: van la hanh lang. LG lo gia ho hai net 50 lom vao, buoc hanh lang ben bo vung: khong con dong can_soat. BC ban cong ba phia lan can hai net 50: khong vung.
#   Vong sua 2 (soat lan 2, 26/12). ST: tay vin van ghep thanh "tuong", chieu nghi bo o muc mat (LaChieuNghi). HW hoc 2,4 x 1,8 giua WC NAM, WC NU, cua WC mo tu hoc, mieng khong cua ra hanh lang thang 25,2: 25,2 + 0,48 + 4,32 = 30 (luat 14/12). GH hoc 2,7 x 1,6 canh hop gen dau X: 25,2 + 0,54 + 4,32 = 30,06.
#   LO lo gia 2,7 x 1,2 mieng khong cua ra hanh lang chu L 38,16, phia ngoai lan can hai net 50: khong nhap, 38,16 + mieng 0,54 = 38,7. KH kho gam thang vach 220 cach bac cuoi 30, buoc 250 (mat trong dung vi tri bac): 44,94 + 0,98 x 2,25 = 2,2. KK (cach tu) nhu KG, vach kho hai net 50: 45,14 + 2,67.
#   Doc nhanh cuoi (26/12): LS nhu LO, lo gia 1,8 x 1,6, lan can hai net 50 nam giua hai tuong ben, mep san cach 200 (ba net khong cach deu: khong phai khung cua so): 38,16 + mieng 0,36 = 38,52. TV thang ho hai ve chay DOC hanh lang chu L (bac 0,95 m vuong goc mieng) trong hoc 3,0 x 2,0: khong phai hoc, 38,16 + mieng 0,6 = 38,76.
#   Soat lan 3 (26/12): CC hoc 2,7 x 1,6 ba ghe 450: 25,2 + 0,54 + 4,32 = 30,06 (o co hinh kin nho chi la DOAN la WC, KhongRai khong lay). CS hoc 2,2 x 1,2 tuong ngoai co cua so 1,8 bon net, cap giua 50 (khung cua so, khong phai lan can): 25,2 + 0,44 + 2,64 = 28,28. TL hoc 2,7 x 1,6 chin o tu 0,3 x 0,6 (canh dai vuong goc mieng, khong phai bac): 30,06 - 1,62 = 28,44.
#   S3 nhu ST nhung co cua chinh ra ngoai va cua hai phong hai ben: la sanh, 2,7 x 1,8 = 4,86. PT phong 2,7 x 2,2 khong chu, cua rieng sang KHO LON, sau vach cuoi ve thang vach ho khe 30: 5,94 (khe duoi 0,6 m khong phai mieng).
#   FB gian 2,7 x 1,2 co cua sang buong thang ma ca hai ve co tay vin sat bac dau, bac cuoi (chieu nghi bi cat roi): van la buong dem, khong vung. TU hoc 2,4 x 1,2 co tu sau 0,5 chia ngan 300 (khong phai bac): 25,2 + 0,48 + 2,88 = 28,56. OK thang ho bac ve o kin 1,25 x 0,28 canh hanh lang chu L: khong phai hoc, 38,7.
#   29/12 (do kin nho khong phai thiet bi WC). TM sanh thang may 2,7 x 2 mo thang ra hanh lang, thung rac 300 (truoc: ca sanh bo vi "WC"): 25,2 + 0,54 + 5,4 = 31,14. TN (30/12) nhu TM, mieng 1,6, hanh lang chu L: 38,16 + 0,32 | 5,4 + cua thang may 0,9 x 0,2. MP phong 2,7 x 2,3 = 6,21 co cua, chu MAY / PHAT / DIEN ba dong, nhan cua EI60 trong vong tron 400 (nha pho b5: phong may phat dien mat vung). MW nhu MP them be xi kin 400 x 600: van la WC, khong vung.
function GpHinh($c) {
  if ('HW', 'GH', 'LO', 'TU', 'OK', 'CC', 'CS', 'TL', 'PT', 'LS', 'TV', 'TM', 'TN', 'MP', 'MW', 'LX', 'GI', 'KL', 'KC', 'KO' -contains $c) { $mo = @{ HW = 8400; TU = 8400; CS = 8200; LS = 7800; TV = 9000; TN = 8150 }[$c]; if (-not $mo) { $mo = 8700 }
    (VkO 'TUONG' -200 -5000 14200 -4800); (VkO 'TUONG' -200 -4800 0 -200); (VkO 'TUONG' 14000 -4800 14200 -200); (VkO 'TUONG' 6900 -4800 7100 -200); (VkO 'TUONG' -200 -200 3000 0); (VkO 'TUONG' 4000 -200 10000 0); (VkO 'TUONG' 11000 -200 14200 0); (VkO 'TUONG' 14000 0 14200 2000); $script:cuaGp += (VkCua 3050 -200 0), (VkCua 10050 -200 0)
    if ('LO', 'OK', 'LS', 'TV', 'TN' -contains $c) { (VkO 'TUONG' -200 0 0 9200); (VkO 'TUONG' 0 9000 2000 9200); (VkO 'TUONG' 1800 1800 2000 9000); (VkO 'TUONG' 2000 1800 6000 2000) } else { (VkO 'TUONG' -200 0 0 2000); (VkO 'TUONG' 0 1800 6000 2000) }; VkO 'TUONG' $mo 1800 14000 2000
    if ($c -eq 'HW') { (VkO 'TUONG' 6000 3800 8400 4000); foreach ($x in 5800, 8400) { (VkO 'TUONG' $x 2000 ($x + 200) 2600); (VkO 'TUONG' $x 3600 ($x + 200) 5200) }; (VkO 'TUONG' 3600 2000 3800 5000); (VkO 'TUONG' 3600 5000 5800 5200); (VkO 'TUONG' 8600 5000 10800 5200); (VkO 'TUONG' 10600 2000 10800 5000); (VkChu 4800 4400 'WC NAM'); (VkChu 9600 4400 'WC NU'); $script:cuaGp += (VkCua 5800 3550 -90), (VkCua 8600 2650 90); return }
    if ($c -eq 'LO') { (VkO 'TUONG' 5800 2000 6000 3200); (VkO 'TUONG' 8700 2000 8900 3200); (VkNet @(@(5800, 3200), @(8900, 3200)) $false 'LANCAN'); (VkNet @(@(5800, 3250), @(8900, 3250)) $false 'LANCAN'); return }
    if ($c -eq 'LS') { (VkO 'TUONG' 5800 2000 6000 3800); (VkO 'TUONG' 7800 2000 8000 3800); foreach ($y in 3600, 3650, 3800) { VkNet @(@(6000, $y), @(7800, $y)) $false 'LANCAN' }; return }
    if ($c -eq 'TV') { (VkO 'TUONG' 5800 2000 6000 4200); (VkO 'TUONG' 9000 2000 9200 4200); (VkO 'TUONG' 6000 4000 9000 4200); foreach ($y in 2000, 3050) { 0..7 | ForEach-Object { VkNet @(@((6800 + 250 * $_), $y), @((6800 + 250 * $_), ($y + 950))) $false 'THANG' } }; foreach ($y in 2950, 3050) { VkNet @(@(6800, $y), @(8550, $y)) $false 'THANG' }; return }
    if ('CC', 'TL' -contains $c) { VkChu 2500 900 'HANH LANG' }
    if ($c -eq 'CS') { (VkO 'TUONG' 5800 2000 6000 3400); (VkO 'TUONG' 8200 2000 8400 3400); (VkO 'TUONG' 6000 3200 6200 3400); (VkO 'TUONG' 8000 3200 8200 3400); foreach ($y in 3200, 3275, 3325, 3400) { VkNet @(@(6200, $y), @(8000, $y)) $false 'CUASO' }; return }
    if ($c -eq 'PT') { (VkO 'TUONG' 6000 1800 6850 2000); (VkO 'TUONG' 7850 1800 8700 2000); (VkO 'TUONG' 5800 2000 6000 8800); (VkO 'TUONG' 8700 2000 8900 7000); (VkO 'TUONG' 8700 8000 8900 10400); (VkO 'TUONG' 6000 8600 8700 8800); (VkO 'TUONG' 6000 6200 7300 6400); (VkO 'TUONG' 7330 6200 8700 6400); (VkO 'TUONG' 8900 6200 13200 6400); (VkO 'TUONG' 13000 6400 13200 10400); (VkO 'TUONG' 8900 10200 13000 10400); (VkChu 11000 8200 'KHO LON'); $script:cuaGp += (VkCua 7800 2000 180), (VkCua 8900 7050 90)
      0..10 | ForEach-Object { (VkNet @(@(6000, (3300 + 280 * $_)), @(7250, (3300 + 280 * $_))) $false 'THANG'); (VkNet @(@(7450, (3300 + 280 * $_)), @(8700, (3300 + 280 * $_))) $false 'THANG') }; foreach ($x in 7250, 7450) { VkNet @(@($x, 3300), @($x, 6100)) $false 'THANG' }; return }
    if ('KL', 'KC', 'KO' -contains $c) { (VkO 'TUONG' 6000 1800 8700 2000); (VkO 'TUONG' 14200 -5000 17800 -4800); (VkO 'TUONG' 17600 -4800 17800 0); if ($c -eq 'KL') { VkO 'TUONG' 14200 0 17800 200 } else { (VkO 'TUONG' 14200 0 15000 200); (VkO 'TUONG' 16000 0 17800 200) }; if ($c -eq 'KC') { $script:cuaGp += VkCua 15050 0 0 }; return }
    if ('LX', 'GI' -contains $c) { VkO 'TUONG' 6000 1800 8700 2000; if ($c -eq 'LX') { VkChu 2500 -2500 'LO GIA' } else { (VkChu 2500 -4300 'GIAT PHOI'); (VkChu 3000 -2000 '301') }; return }
    if ('TM', 'TN' -contains $c) { if ($c -eq 'TN') { VkO 'TUONG' 2000 1800 6550 2000 } else { VkChu 2500 900 'HANH LANG' }; (VkO 'TUONG' 5800 2000 6000 6300); (VkO 'TUONG' 8700 2000 8900 6300); (VkO 'TUONG' 6000 4000 6900 4200); (VkO 'TUONG' 7800 4000 8700 4200); (VkO 'TUONG' 6000 6100 8700 6300); (VkO 'TUONG' 6000 4200 6400 6100); (VkO 'TUONG' 8300 4200 8700 6100)
      (VkNet @(@(6400, 4200), @(8300, 6100)) $false '0'); (VkNet @(@(6400, 6100), @(8300, 4200)) $false '0'); (VkNet @(@(6900, 4100), @(7800, 4100)) $false 'CUA'); (VkO 'NOITHAT' 6100 3600 6400 3900); return }
    if ('MP', 'MW' -contains $c) { (VkO 'TUONG' 6000 1800 6850 2000); (VkO 'TUONG' 7850 1800 8700 2000); (VkO 'TUONG' 5800 2000 6000 4500); (VkO 'TUONG' 8700 2000 8900 4500); (VkO 'TUONG' 6000 4300 8700 4500); $script:cuaGp += (VkCua 7800 2000 180)
      (VkChu 6700 3900 'MAY'); (VkChu 6700 3500 'PHAT'); (VkChu 6700 3100 'DIEN'); (VkChu 8300 2500 'EI60'); $q = VkQ 8300 2500; "{`"op`":`"tron`",`"l`":`"0`",`"c`":[$($q[0]),$($q[1])],`"r`":200}"; if ($c -eq 'MW') { VkO 'NOITHAT' 8000 3600 8400 4200 }; return }
    $y = @{ GH = 3600; TU = 3200; OK = 7300; CC = 3600; TL = 3600 }[$c]; (VkO 'TUONG' 5800 2000 6000 ($y + 200)); (VkO 'TUONG' $mo 2000 ($mo + 200) ($y + 200)); (VkO 'TUONG' 6000 $y $mo ($y + 200))
    if ($c -eq 'GH') { (VkO 'TUONG' 9900 2000 10100 3800); (VkO 'TUONG' 8900 3600 9900 3800); (VkNet @(@(8900, 2000), @(9900, 3600)) $false 'TUONG'); (VkNet @(@(8900, 3600), @(9900, 2000)) $false 'TUONG') }
    if ($c -eq 'CC') { 0..2 | ForEach-Object { VkO 'NOITHAT' (6300 + 650 * $_) 3100 (6750 + 650 * $_) 3550 } }
    if ($c -eq 'TL') { 0..8 | ForEach-Object { VkO 'TU' (6000 + 300 * $_) 3000 (6300 + 300 * $_) 3600 } }
    if ($c -eq 'TU') { (VkNet @(@(6000, 2700), @(8400, 2700)) $false 'TU'); 1..7 | ForEach-Object { VkNet @(@((6000 + 300 * $_), 2700), @((6000 + 300 * $_), 3200)) $false 'TU' } }
    if ($c -eq 'OK') { 0..9 | ForEach-Object { (VkO 'THANG' 6000 (3200 + 280 * $_) 7250 (3480 + 280 * $_)); (VkO 'THANG' 7450 (3200 + 280 * $_) 8700 (3480 + 280 * $_)) } }; return }
  if ('KH', 'KK' -contains $c) { (VkO 'TUONG' -200 -200 0 10200); (VkO 'TUONG' 5000 -200 5200 10200); (VkO 'TUONG' 0 10000 5000 10200); (VkO 'TUONG' 0 -200 1000 0); (VkO 'TUONG' 2000 -200 5000 0); (VkChu 1800 3000 'PHONG KHACH'); (VkChu 4500 6550 'KHO')
    if ($c -eq 'KH') { $d = 220; $y = 4530; $z = 7000 + $d; 0..6 | ForEach-Object { VkNet @(@(3800, (3000 + 250 * $_)), @(5000, (3000 + 250 * $_))) $false 'THANG' } } else { $d = 50; $y = 4630; $z = 7050; 0..5 | ForEach-Object { VkNet @(@(3800, (3000 + 280 * $_)), @(5000, (3000 + 280 * $_))) $false 'THANG' } }
    $x = 3800 + $d; (VkNet @(@(5000, $y), @(3800, $y), @(3800, 5200), @($x, 5200), @($x, ($y + $d)), @(5000, ($y + $d))) $false 'TUONG'); (VkNet @(@(5000, $z), @(3800, $z), @(3800, 6200), @($x, 6200), @($x, 7000), @(5000, 7000)) $false 'TUONG'); $script:cuaGp += (VkCua 1050 -200 0), (VkCua $x 5250 90); return }
  if ('ST', 'S3' -contains $c) { (VkO 'TUONG' -4400 0 -4200 6000); (VkO 'TUONG' -200 0 0 300); (VkO 'TUONG' -200 1300 0 6000); $script:cuaGp += VkCua 0 350 90
    if ($c -eq 'ST') { (VkO 'TUONG' -4400 -200 2900 0); (VkO 'TUONG' -4400 6000 2900 6200); (VkO 'TUONG' 2700 0 2900 6000) } else { (VkO 'TUONG' -4400 -200 800 0); (VkO 'TUONG' 1800 -200 7000 0); (VkO 'TUONG' -4400 6000 7000 6200); (VkO 'TUONG' 6800 0 7000 6000); (VkO 'TUONG' 2700 0 2900 300); (VkO 'TUONG' 2700 1300 2900 6000); (VkChu -2200 3000 'CUA HANG'); (VkChu 4900 3000 'PHONG KHACH'); $script:cuaGp += (VkCua 850 -200 0), (VkCua 2700 1250 -90) }
    0..10 | ForEach-Object { VkNet @(@(0, (1800 + 280 * $_)), @(1200, (1800 + 280 * $_))) $false 'THANG' }; 1..10 | ForEach-Object { VkNet @(@(1500, (1800 + 280 * $_)), @(2700, (1800 + 280 * $_))) $false 'THANG' }
    (VkNet @(@(1250, 1800), @(2700, 1800)) $false 'THANG'); (VkNet @(@(1250, 1850), @(2700, 1850)) $false 'THANG'); (VkNet @(@(1200, 1800), @(1200, 4600)) $false 'THANG'); (VkNet @(@(1250, 1850), @(1250, 4550)) $false 'THANG'); (VkNet @(@(1450, 1850), @(1450, 4550)) $false 'THANG'); (VkNet @(@(1500, 1850), @(1500, 4600)) $false 'THANG'); return }
  if ($c -eq 'HC') { (VkNet @(@(0, 1800), @(6000, 1800), @(6000, 2100), @(5800, 2100), @(5800, 2000), @(0, 2000)) $true 'TUONG'); (VkNet @(@(7400, 1800), @(10000, 1800), @(10000, 2000), @(7500, 2000), @(7500, 6000), @(7400, 6000)) $true 'TUONG'); (VkO 'TUONG' 11000 1800 16000 2000); (VkO 'TUONG' 1800 -200 16200 0); (VkO 'TUONG' 16000 0 16200 6200); (VkO 'TUONG' -200 -5200 0 6200); (VkO 'TUONG' 0 -5200 2000 -5000); (VkO 'TUONG' 1800 -5000 2000 -200); (VkO 'TUONG' 0 6000 16000 6200)
    (VkNet @(@(5800, 3100), @(6000, 3100), @(6000, 3200), @(7400, 3200), @(7400, 3300), @(6000, 3300), @(6000, 4000), @(5800, 4000)) $true 'TUONG'); (VkO 'TUONG' 5800 5000 6000 6000); (VkChu 6700 5500 'WC'); $script:cuaGp += (VkCua 10950 2000 180), (VkCua 5890 2150 90), (VkCua 6000 4050 90); return }
  if ('TH', 'TT', 'WM' -contains $c) { (VkO 'TUONG' -200 -200 14200 0); (VkO 'TUONG' 14000 0 14200 7300)
    if ($c -eq 'TT') { (VkO 'TUONG' -200 0 0 7500); (VkO 'TUONG' 0 7300 14200 7500); (VkO 'TUONG' 0 1800 3000 2000) } else { (VkO 'TUONG' -200 0 0 9200); (VkO 'TUONG' 0 9000 2000 9200); (VkO 'TUONG' 1800 1800 2000 9000); (VkO 'TUONG' 2000 1800 3000 2000); (VkO 'TUONG' 2000 7300 14200 7500) }
    (VkO 'TUONG' 4000 1800 6000 2000); (VkO 'TUONG' 8700 1800 11000 2000); (VkO 'TUONG' 12000 1800 14000 2000); (VkO 'TUONG' 5800 2000 6000 7300); (VkO 'TUONG' 8700 2000 8900 7300); $script:cuaGp += (VkCua 3950 2000 180), (VkCua 11950 2000 180)
    if ($c -eq 'WM') { (VkO 'TUONG' 6000 4400 8700 4600); foreach ($x in 6700, 8000) { foreach ($r in 220, 30) { $q = VkQ $x 4100; "{`"op`":`"tron`",`"l`":`"0`",`"c`":[$($q[0]),$($q[1])],`"r`":$r}" } } }
    else { 0..10 | ForEach-Object { (VkNet @(@(6000, (3200 + 280 * $_)), @(7250, (3200 + 280 * $_))) $false 'THANG'); (VkNet @(@(7450, (3200 + 280 * $_)), @(8700, (3200 + 280 * $_))) $false 'THANG') }; foreach ($x in 7250, 7450) { VkNet @(@($x, 3200), @($x, 6000)) $false 'THANG' } }; return }
  if ($c -eq 'KG') { (VkO 'TUONG' -200 -200 0 10200); (VkO 'TUONG' 5000 -200 5200 10200); (VkO 'TUONG' 0 10000 5000 10200); (VkO 'TUONG' 0 -200 1000 0); (VkO 'TUONG' 2000 -200 5000 0); (VkChu 1800 3000 'PHONG KHACH'); (VkChu 4500 6550 'KHO'); $script:cuaGp += (VkCua 1050 -200 0), (VkCua 3900 5250 90); 0..5 | ForEach-Object { VkNet @(@(3800, (3000 + 280 * $_)), @(5000, (3000 + 280 * $_))) $false 'THANG' }
    (VkNet @(@(5000, 4580), @(3800, 4580), @(3800, 5200), @(3900, 5200), @(3900, 4680), @(5000, 4680)) $false 'TUONG'); (VkNet @(@(5000, 7100), @(3800, 7100), @(3800, 6200), @(3900, 6200), @(3900, 7000), @(5000, 7000)) $false 'TUONG'); return }
  $h = 6300 + $(if ('GR', 'GT', 'GO' -contains $c) { 1200 } else { 800 })
  (VkO 'TUONG' -4400 -200 2000 0); (VkO 'TUONG' -4400 14200 2000 14400); (VkO 'TUONG' -4200 4600 -200 4800); (VkO 'TUONG' -4200 9400 -200 9600); (VkO 'TUONG' 1800 0 2000 5100); (VkO 'TUONG' 1800 6100 2000 14200)
  $o = $(if ($c -eq 'GB') { @(6800, 7800), @(14200, 14200) } else { @(2000, 3000), @(6800, 7800), @(11600, 12600), @(14200, 14200) }); $y = 0; foreach ($k in $o) { if ($k[0] -gt $y) { VkO 'TUONG' -200 $y 0 $k[0] }; $y = $k[1]; if ($k[1] -lt 14200) { $script:cuaGp += VkCua -200 ($k[1] - 50) -90 } }
  if ($c -eq 'GB') { (VkO 'TUONG' -4400 0 -4200 2000); (VkO 'TUONG' -4400 3000 -4200 11600); (VkO 'TUONG' -4400 12600 -4200 14200); $script:cuaGp += (VkCua -4200 2050 90), (VkCua -4200 11650 90) } else { VkO 'TUONG' -4400 0 -4200 14200 }
  if ($c -eq 'TK') { VkChu 3400 5600 'TRUC KT' }; if ($c -eq 'CL') { (VkChu 900 7300 'D1'); (VkChu 900 9000 '+0.000') }
  if ('BC', 'LG', 'BD', 'FB' -contains $c) { $script:cuaGp += VkCua 2000 5150 90
    if ($c -eq 'BC') { foreach ($d in 0, 50) { VkNet @(@(2000, (5000 - $d)), @((4700 + $d), (5000 - $d)), @((4700 + $d), (6200 + $d)), @(2000, (6200 + $d))) $false 'LANCAN' } }
    if ($c -eq 'LG') { (VkO 'TUONG' 2000 4100 3400 4300); (VkO 'TUONG' 2000 7000 3400 7200); foreach ($x in 3200, 3250) { VkNet @(@($x, 4300), @($x, 7000)) $false 'LANCAN' } }
    if ('BD', 'FB' -contains $c) { (VkO 'TUONG' 2000 4800 4900 5000); (VkO 'TUONG' 4700 5000 4900 12000); (VkO 'TUONG' 2000 11800 4700 12000); (VkO 'TUONG' 2000 6200 3600 6400); (VkO 'TUONG' 4600 6200 4700 6400); $script:cuaGp += VkCua 3650 6200 0; 0..10 | ForEach-Object { (VkNet @(@(2000, (7800 + 280 * $_)), @(3250, (7800 + 280 * $_))) $false 'THANG'); (VkNet @(@(3450, (7800 + 280 * $_)), @(4700, (7800 + 280 * $_))) $false 'THANG') }; foreach ($x in 3250, 3450) { VkNet @(@($x, 7800), @($x, 10600)) $false 'THANG' } }
    if ($c -eq 'FB') { foreach ($y in 7850, 10550) { (VkNet @(@(2000, $y), @(3250, $y)) $false 'THANG'); (VkNet @(@(3450, $y), @(4700, $y)) $false 'THANG') }; foreach ($x in 3200, 3500) { VkNet @(@($x, 7800), @($x, 10600)) $false 'THANG' } }; return }
  (VkO 'TUONG' 2000 4800 4900 5000); (VkO 'TUONG' 4700 5000 4900 ($h + 200)); (VkO 'TUONG' 2000 $h 4700 ($h + 200)); (VkO 'TUONG' 2000 6200 3600 6300); (VkO 'TUONG' 4600 6200 4700 6300); $script:cuaGp += (VkCua 2000 5150 90), (VkCua 3650 6200 0)
  if ($c -eq 'GT') { 0..3 | ForEach-Object { VkNet @(@(2000, (6450 + 280 * $_)), @(4700, (6450 + 280 * $_))) $false 'THANG' } }
  if ($c -eq 'GO') { 0..3 | ForEach-Object { VkO 'TUONG' 2000 (6450 + 250 * $_) 2700 (6700 + 250 * $_) } }
  if ($c -eq 'GX') { (VkNet @(@(2150, 5150), @(4550, 6050)) $false '0'); (VkNet @(@(2150, 6050), @(4550, 5150)) $false '0') } }
$dsGp = @(@('GP gian phu cua tu hanh lang, gian trong hep', @(25.56, 18.4, 18.4, 18.4, 3.24), 2), @('GR gian trong du rong', @(25.56, 18.4, 18.4, 18.4, 3.24, 3.24), 2), @('GX gian phu co net cheo X', @(25.56, 18.4, 18.4, 18.4), 0), @('GT gian dem truoc thang, bac cach 0,25 m', @(25.56, 18.4, 18.4, 18.4), 0), @('GO nhu GT, bac ve bang o kin', @(25.56, 18.4, 18.4, 18.4), 0), @('GB o sau phong dai, khong phai hanh lang', @(25.56, 18.4, 18.4, 18.4), 0),
  @('ST buong thang tay vin sat bac dau: bo ca buong, co dong soat chieu nghi', @(24.0), 1), @('HC hoc mo ra hanh lang chu L khong chu', @(39.87, 34, 23.29), 0),
  @('TH thang ho canh hanh lang chu L: khong phai hoc', @(38.7, 27.03, 20.14), 0), @('WM hoc co lavabo canh hanh lang chu L: WC', @(38.7, 27.03, 20.14, 7.29), 0), @('TT thang ho canh hanh lang thang', @(30.74, 27.03, 25.2), 0), @('KG kho gam thang vach 100 trung vi tri bac', @(45.08, 2.55), 0, 'tu'), @('BD buong dem co cua sang buong thang', @(25.56, 18.4, 18.4, 18.4), 0),
  @('TK truc ky thuat', @(25.56, 18.4, 18.4, 18.4), 0), @('CL hanh lang co the cua, cot', @(25.56, 18.4, 18.4, 18.4, 3.24), 2), @('LG lo gia: khong dau soat thua', @(25.56, 18.4, 18.4, 18.4), 0), @('BC ban cong chung lan can hai net 50', @(25.56, 18.4, 18.4, 18.4), 0),
  @('HW hoc truoc cua WC mo ra hanh lang', @(31.74, 31.74, 30), 0), @('GH hoc canh hop gen dau X', @(31.74, 31.74, 30.06), 0), @('LO lo gia lan can canh hanh lang chu L: khong phai hoc', @(38.7, 31.74, 31.74), 0), @('KH kho gam thang vach 220 sau bac cuoi 30', @(44.94, 2.2), 0), @('KK kho gam thang vach 50 trung vi tri bac', @(45.14, 2.67), 0, 'tu'),
  @('FB buong dem, chieu nghi bi tay vin cat roi', @(25.56, 18.4, 18.4, 18.4), 0), @('TU hoc co tu nhieu ngan: van la hoc', @(31.74, 31.74, 28.56), 0), @('OK thang ho bac o kin canh hanh lang chu L', @(38.7, 31.74, 31.74), 0),
  @('LS lo gia 1,8 m, lan can hai net giua hai tuong, mep san ngoai: khong phai hoc', @(38.52, 31.74, 31.74), 0), @('TV thang ho hai ve chay doc hanh lang: khong phai hoc', @(38.76, 31.74, 31.74), 0),
  @('CC hoc hanh lang co ghe cho: van la hoc', @(31.74, 31.74, 30.06), 0), @('CS hoc hanh lang co cua so khung 50', @(31.74, 31.74, 28.28), 0), @('TL hoc hanh lang co tu o kin 300 x 600', @(31.74, 31.74, 28.44), 0), @('S3 sanh vao nha co thang ho, cua hai phong', @(24, 23.4, 4.86), 0), @('PT phong khong chu sau vach cuoi ve thang, vach ho khe 30', @(31.74, 31.74, 25.2, 15.58, 5.94), 0),
  @('TM sanh thang may co thung rac mo ra hanh lang', @(31.74, 31.74, 31.14), 0), @('MP phong nho co nhan cua EI60 trong vong tron', @(31.74, 31.74, 25.2, 6.21), 0), @('MW nhu MP them be xi: WC', @(31.74, 31.74, 25.2), 0), @('LX phong 31,74 m2 mang chu LO GIA (lo gia sau 0,7 m gop voi phong ngu): bo nhung co dau soat', @(31.74, 25.2), 1), @('GI phong tro 31,74 m2 ghi so 301, goc phoi ghi GIAT PHOI: bo nhung co dau soat (30/12)', @(31.74, 25.2), 1),
  @('TN sanh thang may 2,7 x 2 mieng 1,6 m mo ra hanh lang chu L khong chu, co thung rac: vung rieng (30/12)', @(38.48, 31.74, 31.74, 5.58), 0),
  @('KL o 3,4 x 4,8 ap ngoai nha, khong ten, khong cua, khong o mo (truong hoc 29/12): co dau soat', @(31.74, 31.74, 25.2, 16.32), 1, 'tu'), @('KC nhu KL co cua', @(31.74, 31.74, 25.2, 16.32), 0, 'tu'), @('KO nhu KL co o mo 1 m khong cua', @(31.74, 31.74, 25.2, 16.32), 0, 'tu'))
$opGp = @(); $cuaGp = @($cuaVk[0..([array]::IndexOf($cuaVk, "(entmake (list '(0 . `"ENDBLK`")))"))]); $vkD = 0; $vkS = 0; $vkX = 0
foreach ($c in $dsGp) { foreach ($vkJ in 0..2) { $opGp += GpHinh $c[0].Substring(0, 2); $h = "[$($vkX - 18000),-18000,$($vkX + 18000),18000]"; $opGp += "{`"op`":`"rai_phong`",`"cach`":`"$(if ($c[3]) { $c[3] } else { 'khoi' })`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true}", "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}"; $vkX += 40000 } }
"{`"ops`":[$($opGp -join ',')]}" | Set-Content -Encoding ascii "$T\gp.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"") + $cuaGp + @('PCCC_SPEC', "$T\gp.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbgp.scr"
$pgp = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbgp.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbgp.out.txt"
if (-not $pgp.WaitForExit(120000)) { Stop-Process -Id $pgp.Id -Force; $pgp.WaitForExit() }
$kgp = DocKq 'gp'
for ($i = 0; $i -lt $dsGp.Count; $i++) { $c = $dsGp[$i]; $co = @(if ($kgp) { foreach ($j in 0..2) { @(@($kgp.doc)[3 * $i + $j].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending) -join '+' } })
  $soat = @(if ($kgp) { foreach ($j in 0..2) { @(@($kgp.rai)[3 * $i + $j].can_soat | Where-Object { $_ -match 'gian ph|chi\S+u ngh|r\S+ng nh\S+ ph\S+ng|kh\S+ng \S+ m\S+: ngo' }).Count } }) -join ' '
  Kiem ($co.Count -eq 3 -and @($co | Where-Object { & $lechVk $_ $c[1] }).Count -eq 0 -and $soat -eq (@($c[2]) * 3 -join ' ')) "Gian phu, thang, hoc: $($c[0]), ba huong ($($c[1] -join ' | '), can_soat $($c[2]); co: $($co -join ' ; '), can_soat $soat)" }

# 26/12 HANH LANG NOI HANH LANG qua cho khong cua, khong tuong la MOT vung (nguoi dung 22/12; MiengHanhLang nho mieng, HopHanhLang hop o buoc cuoi, nha o xa hoi tang 2). Cach khoi, ba huong 0 / xoay 90 / lat. Hanh lang ngang khong chu 20 x 1,8 them chan 1,8 x 5 = 45, ba phong duoi 28,8 | 28,8 | 26,88; nhanh doc noi len tren, moi phong mot cua co canh, cot o goc phai mieng. Goc mieng 4,5 m ve polyline mot net kin hinh L + cot: ve roi tung o chu nhat thi cau roi cho khac, ban cu cung ra mot vung.
#   ML mieng 1,6 lech mep 0,4 (tuong phai cao hon 0,4), chi co net truc dut trong mieng: 45 + 16,9 x 0,4 + 1,6 x 7,2 = 63,28. MR mieng 4,5 (khoang 4,5 x 1,2 roi moi toi hanh lang doc 1,6), net truc dut: 45 + 4,5 x 1,4 + 1,6 x 4,4 = 58,34.
#   VH nhu ML, hai mep thang nhau, tuong phai la polyline ho hai net, khong cot: cau phu ca o goc 0,2 x 0,2 trong be day tuong, khong duoc loi vao do, net tuong o do khong phai vat trong mieng: 45 + 1,6 x 7,2 = 56,52.
#   Giu hai vung nhu truoc: MC mieng 1,4 co cua co canh, 45 | 1,4 x 7 = 9,8 (dai co cua de ngoai). SP nhu ML ma nhanh doc chi co hai cua (phong dai khong ten), SA nhu ML them chu SANH trong nhanh doc: 45 + 18,5 x 0,4 = 52,4 | 1,6 x 6,8 = 10,88.
#   KN nhu MR, mot net lien (go, vach mot net) giua be day mieng; KF net do trung mep tuong phia hanh lang ngang: 45 | 4,5 x 1,4 + 1,6 x 4,4 = 13,34 (dai mieng ve vung nho hon, luat 8a).
#   Vong sua 1 (26/12), sai so nhom nay 0,02 m2 (VH loi vao o goc chi 0,04). GN hanh lang ngang 20 x 1,8, nhanh cut 1,5 x 4,8 khong cua (mieng day 0,2), hoc 2 x 1,5 (mieng day 0,2), the cua D1; mieng 4,5 nhu MR: 36 + 1,5 x 5 + 2 x 1,7 + 13,34 = 60,24 (hoc, nhanh cut van thuoc hanh lang sau khi ghep). SH nhu GN, chu "SAN HANH LANG": khong phai SANH.
#   BC, RD hanh lang chu L 10 x 1,6 + 1,6 x 6 = 25,6 giu vung, dai 1,8 x 16 ba cua mo thang ra no mang chu BAN CONG, DOC 10%: bo rieng dai. LC nhu tren, khong chu, dai vong qua goc nha, phia ngoai toan lan can hai net cach 60: khong ghep, dai la vung rieng nhu truoc 1,8 x 18 + 8,2 x 1,8 + dai mieng 0,2 x 1,6 (hai ben khong ten: ve vung lon, luat 5) = 47,48. TB buong thang ho 2,6 x 8,4 ba cua: hanh lang 36 giu rieng, buong thang bo.
#   C3 ba hanh lang rong 2,95 noi thang hang: 10 x 2,95 + 9 x 2,95 + 20 x 2,95 + hai mieng 0,2 x 2,95 = 116,23 (chuoi ba khuc: hop lan luot qua hai mieng da nho, vung vua hop lai hop tiep). ST hanh lang 14 x 1,8 = 25,2 mo thang sang sanh truoc thang bo rong hon mieng, ba cua, 2,7 x 2,6 + dai mieng 0,2 x 1,8 (ve vung nho hon, luat 8a) = 7,38: hai vung, buong thang bo.
#   Vong sua 2 (27/12), hop SAU moi buoc loc. TH, PK, SV, TL chung nen: hanh lang ngang 20 x 1,8 = 36, nhanh doc 4,5 x 1,4 + 1,6 x 4,4 = 13,34 (dai mieng 4,5 x 0,2 da o trong). TH moi khuc mot cho bac lech cot 4 net: 36 + 13,34 = 49,34 (ghep som thi hop bao hai nhom bac bien ca vung thanh buong thang, bi bo).
#   PK them chan 1,8 x 5, hoc 1,5 x 1,5 mieng 0,9 (rong hon mieng), phong khong ten mieng 1,5 khong cua (dai mieng ve vung lon, luat 5): 45 + 2,25 + 0,9 x 0,2 + 1,5 x 0,2 = 47,73; + 13,34 = 61,07. Hai phong tren trai: 4 x 3 - 1,9 x 1,7 = 8,77; 3,6 x 1,4 + 6,5 x 1,6 = 15,44.
#   SV sanh thang may 2,2 x 2 o goc hai hanh lang, mo ra ca hai: ve hanh lang ngang (khac cot goc 0,3 x 0,3 duoc lam gon) 36 + 2,2 x 2,2 = 40,84; nhanh doc them dai mieng 0,2 x 1,9: 13,72. Hop nua thi khep vong quanh cot goc: giu hai vung. Phong canh sanh 7,3 x 3 - 2,4 x 2,2 = 16,62.
#   OF gian lam viec mo 11,8 x 11 = 129,8 co chu KHU LAM VIEC CHUNG va chu HANH LANG; hanh lang 8 x 1,8 = 14,4 co chu, mo thang vao gian: hai vung (hai ben co ten, dai mieng 0,2 khong ve ben nao). S2 = SP ve nguoc thu tu, nhanh hai cua dung truoc trong danh sach mat.
#   TL che do TU CHON: PK + bac cua TH + hai kho 14,8 x 19,8 = 293,04; may lay khoi cung (co phong 8,77, cach cu khong co), hanh lang mot vung 61,07: canh cho goi HopHanhLang sau khi chon cach. CT = C3 de may tu chon cach (khoi cung), nhu tang 2 nha o xa hoi: vung vua hop van hop tiep voi khuc thu ba.
#   Quet lai (27/12) khi tap chon khong co PCCC_VUNG da ve (layer vung dang tat): khuc nao da co vung ve san phu qua nua thi thoi, khuc nao chua thi ve. CT0, ML0: khong ve them vung nao (truoc do CT ve chong ca hanh lang, ML ve chong nhanh 10,88).
#   Cac ca con lai xoa vung may, ve tay truoc. ML1 vung hop bi cat nhanh doc o y = 4000: 52,4 + 1,6 x 1,8 = 55,28, nhanh con 26 %: chi ve lai nhanh 10,88. ML2 khung bao 22 x 16 = 352 va khuc ngang 52,4: khung khong tinh la da co vung, nhanh 10,88 van ve.
#   MR0 nhanh doc 13,34: khong hop hanh lang ngang 45 voi vung ve san. MR1 khuc ngang ve lan 1,2 m qua mieng rong 4,5: 45 + 4,5 x 1,2 = 50,4, nhanh moi phu 40 %: nhanh 13,34 khong duoc mat.
#   VH0 nhanh doc lan 0,1 m qua mieng: 1,6 x 7,3 = 11,68. VH1 nhanh doc keo het be ngang hanh lang ngang: 1,6 x 9 = 14,4. Hanh lang ngang 45 khong duoc mat.
#   L1, L2, BN (27/12): hanh lang thang 14 x 1,8 = 25,2, lo gia 2,7 x 1,7 lan can hai net cach 50 mo vao giua canh dai: lo gia khong vung, hanh lang giu. L1 phia tren khong co phong (25,2; hai phong duoi 6,9 x 4,6 = 31,74), con dong can_soat; L2 hai ben la phong (them 5,8 x 4,6 = 26,68 va 5,1 x 4,6 = 23,46), khong dong soat.
#   L3: nhu L1, phia tren la hang hien 1,6 m lan can hai net chay het chieu dai, mot o mo 3 m: hang hien da bo khong phai phong, giu hanh lang va co dong can_soat.
#   BN hinh nguoc: hanh lang ben B 1,8 x 10 co lan can, dai A 12 x 1,8 tuong dac nhin ra ngoai noi dau vao B: van bo ca hai, co dong can_soat; hai phong 5,9 x 4,6 = 27,14 va 5,7 x 4,6 = 26,22.
#   T1, T2, T3 (27/12): hinh ML, ten nhanh doc ghi bang thuoc tinh cua block. T1 SANH: hai vung, khong dong soat; T2 KHU CHO, T4 DKT (the thiet bi, khong chac la ten phong): hai vung, mot dong can_soat. T3 thuoc tinh an SANH, so cua D1, truc A, ma FCU-02 va MCB 20A: khong phai ten phong, van mot vung.
function HnHai($c) { if ($c -eq 'S2') { $o = @(HnHinh 'SP'); [array]::Reverse($o); return $o }; $script:vkS = -10000; $p = 'PK', 'TL' -contains $c
  if ($c -eq 'OF') { (VkO 'TUONG' -200 -5200 20200 -5000); (VkO 'TUONG' -200 -5000 0 6200); (VkO 'TUONG' 20000 -5000 20200 6200); (VkO 'TUONG' 0 6000 20000 6200); (VkO 'TUONG' 8000 -5000 8200 0); (VkO 'TUONG' 8000 1800 8200 6000); (VkO 'TUONG' 3900 -5000 4100 -200); (VkO 'TUONG' 0 -200 2000 0); (VkO 'TUONG' 3000 -200 6000 0); (VkO 'TUONG' 7000 -200 8000 0)
    (VkO 'TUONG' 0 1800 4000 2000); (VkO 'TUONG' 5000 1800 8000 2000); (VkChu 14000 3000 'KHU LAM VIEC CHUNG'); (VkChu 11000 -3000 'HANH LANG'); (VkChu 4500 900 'HANH LANG'); $script:cuaHn += (VkCua 2050 -200 0), (VkCua 6050 -200 0), (VkCua 4950 2000 180); return }
  (VkO 'TUONG' -200 -5200 20200 -5000); (VkO 'TUONG' -200 -5000 0 7800); (VkO 'TUONG' 20000 -5000 20200 7800); (VkO 'TUONG' 0 7600 20000 7800); foreach ($x in 6000, 12200) { VkO 'TUONG' $x -5000 ($x + 200) -200 }; (VkO 'TUONG' 0 -200 3000 0); (VkO 'TUONG' 4000 -200 9000 0); (VkO 'TUONG' 10000 -200 15000 0); (VkO 'TUONG' 16000 -200 $(if ($p) { 18200 } else { 20000 }) 0)
  (VkO 'TUONG' 7800 2000 8000 3400); (VkNet @(@(8000, 3200), @(10900, 3200), @(10900, 3700), @(10700, 3700), @(10700, 3400), @(8000, 3400)) $true 'TUONG'); (VkO 'COT' 10700 3200 10900 3600); (VkO 'TUONG' 10700 4700 10900 6000); (VkO 'TUONG' 10700 7000 10900 7600); (VkO 'TUONG' 0 5000 10700 5200); (VkO 'TUONG' 12700 5000 20000 5200); (VkO 'COT' 12500 1800 13000 2100); (VkO 'TUONG' 12500 $(if ($c -eq 'SV') { 4000 } else { 4500 }) 12700 6000); (VkO 'TUONG' 12500 7000 12700 7600)
  $script:cuaHn += (VkCua 3050 -200 0), (VkCua 9050 -200 0), (VkCua 15050 -200 0), (VkCua 10700 4650 -90), (VkCua 10700 6950 -90), (VkCua 12700 6050 90)
  if ($p) { (VkO 'TUONG' 18000 -5000 18200 -200); (VkO 'TUONG' 0 1800 1500 2000); (VkO 'TUONG' 2400 1800 5000 2000); (VkO 'TUONG' 6500 1800 8000 2000); (VkO 'TUONG' 1000 2000 1200 3700); (VkO 'TUONG' 2700 2000 2900 3700); (VkO 'TUONG' 1200 3500 2700 3700); (VkO 'TUONG' 4000 2000 4200 5000) } else { VkO 'TUONG' 0 1800 8000 2000 }
  if ($c -eq 'SV') { (VkO 'TUONG' 14900 1800 20000 2000); (VkO 'TUONG' 12700 4000 15100 4200); (VkO 'TUONG' 14900 2000 15100 4000); (VkChu 13800 3000 'SANH THANG MAY') } else { (VkO 'TUONG' 12500 1800 20000 2000); (VkO 'TUONG' 12500 2000 12700 3500); $script:cuaHn += VkCua 12700 3550 90 }
  if ('TH', 'TL' -contains $c) { foreach ($i in 0..3) { (VkNet @(@((17000 + 300 * $i), 0), @((17000 + 300 * $i), 1800)) $false 'THANG'); (VkNet @(@(10900, (4800 + 300 * $i)), @(12500, (4800 + 300 * $i))) $false 'THANG') } }
  if ($c -eq 'TL') { (VkO 'TUONG' 20200 -5200 50200 -5000); (VkO 'TUONG' 20000 7800 20200 15000); (VkO 'TUONG' 20200 14800 50200 15000); (VkO 'TUONG' 50000 -5000 50200 14800); (VkO 'TUONG' 35000 -5000 35200 14800); (VkChu 27000 5000 'KHO 1'); (VkChu 42000 5000 'KHO 2') } }
function HnThe([int]$x, [int]$y, $tt) { $q = VkQ $x $y; $script:cuaHn += "(entmake (list '(0 . `"INSERT`") '(8 . `"CHU`") '(66 . 1) '(2 . `"TENPHONG`") (list 10 $($q[0]).0 $($q[1]).0 0.0)))"
    foreach ($k in $tt) { $script:cuaHn += "(entmake (list '(0 . `"ATTRIB`") '(8 . `"CHU`") (list 10 $($q[0] - 300).0 $($q[1]).0 0.0) '(40 . 150.0) '(1 . `"$($k[0])`") '(2 . `"TEN`") '(70 . $($k[1]))))"; $q[1] -= 250 }; $script:cuaHn += "(entmake (list '(0 . `"SEQEND`")))" } # ten bang thuoc tinh block: @(chu, 1 = an)
function HnThem($c) { $script:vkS = $(if ('BC', 'RD', 'LC' -contains $c) { -6000 } elseif ($c -eq 'HB') { -12000 } elseif ('L1', 'L2', 'L3', 'BN' -contains $c) { -7000 } else { -10000 })
  if ($c -eq 'HB') { foreach ($o in @(-200, -4400, 24200, -4200), @(-200, -4200, 0, 12200), @(24000, -4200, 24200, 12200), @(-200, 12200, 24200, 12400), @(5900, -4200, 6100, -200), @(11900, -4200, 12100, -200), @(17900, -4200, 18100, -200), @(0, -200, 2500, 0), @(3500, -200, 8500, 0), @(9500, -200, 14500, 0), @(15500, -200, 20500, 0), @(21500, -200, 24000, 0),
      @(0, 1800, 5000, 2000), @(6600, 1800, 17000, 2000), @(18600, 1800, 24000, 2000), @(11700, 2000, 11900, 9000), @(0, 9000, 5300, 9200), @(6300, 9000, 17300, 9200), @(18300, 9000, 24000, 9200), @(11700, 9200, 11900, 12200)) { VkO 'TUONG' $o[0] $o[1] $o[2] $o[3] }
    foreach ($x in 5000, 17000) { (VkO 'TUONG' ($x - 200) 2000 $x 5000); (VkO 'TUONG' ($x - 200) 6000 $x 9000); (VkO 'TUONG' ($x + 1600) 2000 ($x + 1800) 6500); (VkO 'TUONG' ($x + 1600) 7500 ($x + 1800) 9000); $script:cuaHn += (VkCua ($x - 100) 5050 90), (VkCua ($x + 1700) 6550 90), (VkCua ($x + 350) 9000 0) }
    $script:cuaHn += 2550, 8550, 14550, 20550 | ForEach-Object { VkCua $_ -200 0 }; HnThe 12000 900 @(, @('EXIT', 0)) }
  if ($c -eq 'BT') { foreach ($o in @(-200, -200, 0, 8150), @(-200, 9150, 0, 12900), @(4500, -200, 4700, 12900), @(0, 12700, 4500, 12900), @(0, -200, 1500, 0), @(2500, -200, 4500, 0), @(0, 8000, 600, 8100), @(1700, 8000, 4500, 8100), @(2300, 8100, 2400, 8200), @(2300, 9200, 2400, 12700)) { VkO 'TUONG' $o[0] $o[1] $o[2] $o[3] }
    (VkChu 2200 4000 'P.KHACH'); (VkChu 3450 10500 'WC'); foreach ($i in 0..9) { foreach ($x in 0, 1200) { VkNet @(@($x, (9300 + 270 * $i)), @(($x + 1100), (9300 + 270 * $i))) $false 'THANG' } }; foreach ($x in 1100, 1200) { VkNet @(@($x, 9300), @($x, 11730)) $false 'THANG' }
    $script:cuaHn += (VkCua 1550 -200 0), (VkCua 2400 8250 90), (VkCua -100 8200 90) }
  if ($c -eq 'SS') { foreach ($o in @(-200, -200, 0, 8000), @(4600, -200, 4800, 8000), @(0, -200, 1800, 0), @(2800, -200, 4600, 0), @(0, 5500, 2000, 5700), @(4400, 5500, 4600, 5700), @(1600, 5700, 1700, 6000), @(1600, 6900, 1700, 7600), @(0, 7600, 3000, 7800), @(4000, 7600, 4600, 7800)) { VkO 'TUONG' $o[0] $o[1] $o[2] $o[3] }
    (VkChu 2300 2500 'BEP'); (VkChu 800 6700 'WC'); $script:cuaHn += (VkCua 1850 -200 0), (VkCua 1600 6850 -90), (VkCua 3050 7600 0); HnThe 3100 6500 @(, @('SAN SAU', 0)) }
  if ($c -eq 'CL') { foreach ($o in @(-200, -200, 0, 8200), @(8000, -200, 8200, 8200), @(0, 8000, 8000, 8200), @(0, -200, 1000, 0), @(2000, -200, 8000, 0), @(4000, 5600, 4100, 8000)) { VkO 'TUONG' $o[0] $o[1] $o[2] $o[3] }
    (VkNet @(@(4001, 4000), @(8000, 4000), @(8000, 4100), @(4100, 4100), @(4100, 4200), @(4001, 4200)) $true 'TUONG'); (VkO 'COT' 3698 5200 4098 5600); (VkChu 2000 2000 'HOI TRUONG'); foreach ($i in 0..6) { foreach ($x in 4100, 6150) { VkNet @(@($x, (5300 + 270 * $i)), @(($x + 1850), (5300 + 270 * $i))) $false 'THANG' } }; foreach ($x in 5950, 6150) { VkNet @(@($x, 5300), @($x, 6920)) $false 'THANG' }
    $script:cuaHn += (VkCua 1050 -200 0), (VkCua 4100 4250 90) }
  if ('L1', 'L2', 'L3' -contains $c) { (VkO 'TUONG' -200 -5000 14200 -4800); (VkO 'TUONG' -200 -4800 0 -200); (VkO 'TUONG' 14000 -4800 14200 -200); (VkO 'TUONG' 6900 -4800 7100 -200); (VkO 'TUONG' -200 -200 3000 0); (VkO 'TUONG' 4000 -200 10000 0); (VkO 'TUONG' 11000 -200 14200 0); (VkO 'TUONG' -200 0 0 1800); (VkO 'TUONG' 14000 0 14200 1800); $script:cuaHn += (VkCua 3050 -200 0), (VkCua 10050 -200 0)
    if ($c -eq 'L3') { (VkO 'TUONG' -200 1800 5500 2000); (VkO 'TUONG' 8500 1800 14200 2000); (VkO 'TUONG' -200 2000 0 3600); (VkO 'TUONG' 14000 2000 14200 3600); foreach ($y in 3600, 3650) { VkNet @(@(-200, $y), @(14200, $y)) $false 'LANCAN' }; return }
    $y = $(if ($c -eq 'L1') { 3700 } else { 6800 }); (VkO 'TUONG' 5800 2000 6000 $y); (VkO 'TUONG' 8700 2000 8900 $y); foreach ($y in 3700, 3750) { VkNet @(@($(if ($c -eq 'L1') { 5800 } else { 6000 }), $y), @($(if ($c -eq 'L1') { 8900 } else { 8700 }), $y)) $false 'LANCAN' }
    if ($c -eq 'L1') { (VkO 'TUONG' -200 1800 6000 2000); (VkO 'TUONG' 8700 1800 14200 2000) } else { (VkO 'TUONG' -200 1800 2000 2000); (VkO 'TUONG' 3000 1800 6000 2000); (VkO 'TUONG' 8700 1800 11000 2000); (VkO 'TUONG' 12000 1800 14200 2000); (VkO 'TUONG' -200 2000 0 6800); (VkO 'TUONG' 14000 2000 14200 6800); (VkO 'TUONG' 0 6600 5800 6800); (VkO 'TUONG' 8900 6600 14000 6800); $script:cuaHn += (VkCua 2950 2000 180), (VkCua 11950 2000 180) } }
  if ($c -eq 'BN') { (VkO 'TUONG' -200 1800 3000 2000); (VkO 'TUONG' 4000 1800 9000 2000); (VkO 'TUONG' 10000 1800 12000 2000); (VkO 'TUONG' -200 2000 0 6800); (VkO 'TUONG' 0 6600 12000 6800); (VkO 'TUONG' 5900 2000 6100 6600); (VkO 'TUONG' -200 0 0 1800); (VkO 'TUONG' -200 -200 14000 0); (VkO 'TUONG' 11800 2000 12000 6800); (VkO 'TUONG' 12000 1800 12200 3000); (VkO 'TUONG' 12000 4000 12200 10200); (VkO 'TUONG' 12200 10000 14000 10200)
    foreach ($x in 13800, 13850) { VkNet @(@($x, 0), @($x, 10000)) $false 'LANCAN' }; $script:cuaHn += (VkCua 3950 2000 180), (VkCua 9950 2000 180), (VkCua 12000 3950 -90) }
  if ('GN', 'SH' -contains $c) { (VkO 'TUONG' -200 -5200 20200 -5000); (VkO 'TUONG' -200 -5000 0 7800); (VkO 'TUONG' 20000 -5000 20200 7800); (VkO 'TUONG' 0 7600 20000 7800); (VkO 'TUONG' 3800 -5000 4000 -200); (VkO 'TUONG' 5500 -5000 5700 -200); (VkO 'TUONG' 12200 -5000 12400 -200)
    (VkO 'TUONG' 0 -200 1000 0); (VkO 'TUONG' 2000 -200 4000 0); (VkO 'TUONG' 5500 -200 9000 0); (VkO 'TUONG' 10000 -200 15000 0); (VkO 'TUONG' 16000 -200 20000 0); (VkO 'TUONG' 0 1800 3000 2000); (VkO 'TUONG' 5000 1800 8000 2000); (VkO 'TUONG' 2800 2000 3000 5000); (VkO 'TUONG' 5000 2000 5200 5000); (VkO 'TUONG' 3000 3500 5000 3700)
    (VkO 'TUONG' 7800 2000 8000 3400); (VkNet @(@(8000, 3200), @(10900, 3200), @(10900, 3700), @(10700, 3700), @(10700, 3400), @(8000, 3400)) $true 'TUONG'); (VkO 'COT' 10700 3200 10900 3600); (VkO 'TUONG' 10700 4700 10900 6000); (VkO 'TUONG' 10700 7000 10900 7600); (VkO 'TUONG' 0 5000 10700 5200); (VkO 'TUONG' 12700 5000 20000 5200)
    (VkO 'TUONG' 12500 1800 20000 2000); (VkO 'COT' 12500 1800 13000 2100); (VkO 'TUONG' 12500 2000 12700 3500); (VkO 'TUONG' 12500 4500 12700 6000); (VkO 'TUONG' 12500 7000 12700 7600); (VkChu 14000 900 $(if ($c -eq 'GN') { 'D1' } else { 'SAN HANH LANG +3.600' }))
    $script:cuaHn += (VkCua 1050 -200 0), (VkCua 9050 -200 0), (VkCua 15050 -200 0), (VkCua 10700 4650 -90), (VkCua 10700 6950 -90), (VkCua 12700 3550 90), (VkCua 12700 6050 90) }
  if ('BC', 'RD', 'LC' -contains $c) { (VkO 'TUONG' -200 -6200 0 10200); (VkO 'TUONG' 0 -6200 12200 -6000); (VkO 'TUONG' 0 10000 $(if ($c -eq 'LC') { 10200 } else { 12200 }) 10200); if ($c -eq 'LC') { (VkO 'TUONG' 1800 10200 2000 12200); foreach ($x in 12000, 12060) { VkNet @(@($x, -6000), @($x, $x), @(2000, $x)) $false 'LANCAN' } } else { (VkO 'TUONG' 12000 -6000 12200 10000); (VkChu 11100 6000 $(if ($c -eq 'BC') { 'BAN CONG' } else { 'DOC 10%' })) }
    (VkO 'TUONG' 0 1600 2000 1800); (VkO 'TUONG' 3000 1600 7000 1800); (VkO 'TUONG' 8000 1600 10000 1800); (VkO 'TUONG' 1600 -6000 1800 0); (VkO 'TUONG' 1800 -200 3000 0); (VkO 'TUONG' 4000 -200 7000 0); (VkO 'TUONG' 8000 -200 10000 0); (VkO 'TUONG' 5000 1800 5200 10000); (VkO 'TUONG' 5000 -6000 5200 -200); (VkO 'TUONG' 5200 5000 10000 5200)
    (VkO 'TUONG' 10000 -6000 10200 -4000); (VkO 'TUONG' 10000 -3000 10200 0); (VkO 'TUONG' 10000 1600 10200 3000); (VkO 'TUONG' 10000 4000 10200 7000); (VkO 'TUONG' 10000 8000 10200 10000); $script:cuaHn += (VkCua 2950 1800 180), (VkCua 7950 1800 180), (VkCua 3050 -200 0), (VkCua 7050 -200 0), (VkCua 10000 3950 -90), (VkCua 10000 7950 -90), (VkCua 10000 -3050 -90) }
  if ($c -eq 'TB') { (VkO 'TUONG' -200 -5200 20200 -5000); (VkO 'TUONG' -200 -5000 0 10600); (VkO 'TUONG' 20000 -5000 20200 10600); (VkO 'TUONG' 0 10400 20000 10600); foreach ($x in 6000, 12200) { VkO 'TUONG' $x -5000 ($x + 200) -200 }; (VkO 'TUONG' 0 -200 3000 0); (VkO 'TUONG' 4000 -200 9000 0); (VkO 'TUONG' 10000 -200 15000 0); (VkO 'TUONG' 16000 -200 20000 0); (VkO 'TUONG' 0 1800 6000 2000); (VkO 'TUONG' 8600 1800 20000 2000)
    (VkO 'TUONG' 5800 2000 6000 2500); (VkO 'TUONG' 5800 3500 6000 10400); (VkO 'TUONG' 8600 2000 8800 2500); (VkO 'TUONG' 8600 3500 8800 9200); (VkO 'TUONG' 8600 10200 8800 10400); (VkO 'TUONG' 8800 6000 20000 6200); $script:cuaHn += (VkCua 3050 -200 0), (VkCua 9050 -200 0), (VkCua 15050 -200 0), (VkCua 5800 3450 -90), (VkCua 8800 2550 90), (VkCua 8800 9250 90)
    0..15 | ForEach-Object { VkNet @(@(6000, (4500 + 300 * $_)), @(8600, (4500 + 300 * $_))) $false 'THANG' }; (VkNet @(@(7300, 4500), @(7300, 9000)) $false 'THANG') }
  if ($c -eq 'C3') { (VkO 'TUONG' 0 15300 20000 15500); (VkO 'TUONG' 3800 -3400 14200 -3200); (VkO 'TUONG' 3800 -3200 4000 2950); (VkO 'TUONG' 14000 -3200 14200 2950); (VkO 'TUONG' 7000 -3200 7200 -200); (VkO 'TUONG' 10400 -3200 10600 -200); (VkO 'TUONG' 4000 -200 5000 0); (VkO 'TUONG' 6000 -200 8000 0); (VkO 'TUONG' 9000 -200 11500 0); (VkO 'TUONG' 12500 -200 14000 0)
    (VkO 'TUONG' -200 2950 8000 3150); (VkO 'TUONG' 10950 2950 20200 3150); (VkO 'TUONG' -200 3150 0 15500); (VkO 'TUONG' 20000 3150 20200 15500); (VkO 'TUONG' 0 7500 7800 7700); (VkO 'TUONG' 11150 7500 20000 7700); (VkO 'TUONG' 15400 7700 15600 12150)
    (VkO 'TUONG' 7800 3150 8000 5000); (VkO 'TUONG' 7800 6000 8000 9000); (VkO 'TUONG' 7800 10000 8000 12150); (VkO 'TUONG' 10950 3150 11150 5000); (VkO 'TUONG' 10950 6000 11150 12150); (VkO 'TUONG' 0 12150 3000 12350); (VkO 'TUONG' 4000 12150 8000 12350); (VkO 'TUONG' 10950 12150 13000 12350); (VkO 'TUONG' 14000 12150 17000 12350); (VkO 'TUONG' 18000 12150 20000 12350)
    $script:cuaHn += (VkCua 5050 -200 0), (VkCua 8050 -200 0), (VkCua 11550 -200 0), (VkCua 7800 5950 -90), (VkCua 7800 9950 -90), (VkCua 11150 5050 90), (VkCua 3050 12150 0), (VkCua 13050 12150 0), (VkCua 17050 12150 0) }
  if ($c -eq 'ST') { (VkO 'TUONG' -200 -5200 20200 -5000); (VkO 'TUONG' -200 -5000 0 7200); (VkO 'TUONG' 20000 -5000 20200 7200); (VkO 'TUONG' 0 7000 20000 7200); foreach ($x in 4500, 9000, 14000, 16900) { VkO 'TUONG' $x -5000 ($x + 200) -200 }; (VkO 'TUONG' 0 -200 2000 0); (VkO 'TUONG' 3000 -200 6000 0); (VkO 'TUONG' 7000 -200 11000 0); (VkO 'TUONG' 12000 -200 15000 0); (VkO 'TUONG' 16000 -200 20000 0)
    (VkO 'TUONG' 0 1800 14200 2000); (VkO 'TUONG' 14000 2000 14200 7000); (VkO 'TUONG' 14200 2600 15000 2800); (VkO 'TUONG' 16000 2600 17100 2800); (VkO 'TUONG' 16900 0 17100 400); (VkO 'TUONG' 16900 1400 17100 7000); $script:cuaHn += (VkCua 2050 -200 0), (VkCua 6050 -200 0), (VkCua 11050 -200 0), (VkCua 15050 -200 0), (VkCua 15950 2800 180), (VkCua 17100 450 90)
    0..10 | ForEach-Object { (VkNet @(@(14200, (3200 + 280 * $_)), @(15400, (3200 + 280 * $_))) $false 'THANG'); (VkNet @(@(15700, (3200 + 280 * $_)), @(16900, (3200 + 280 * $_))) $false 'THANG') }; foreach ($x in 15400, 15700) { VkNet @(@($x, 3200), @($x, 6000)) $false 'THANG' } } }
function HnHinh($c) { $script:vkS = -10000; $r = 'MR', 'KN', 'KF' -contains $c; $t = $(if ('ML', 'SP', 'SA', 'T1', 'T2', 'T3', 'T4' -contains $c) { 2200 } else { 1800 }); $cao = $(if ($r) { 7600 } else { 9000 })
  (VkO 'TUONG' -200 -5200 20200 -5000); (VkO 'TUONG' -200 -5000 0 2000); (VkO 'TUONG' 20000 -5000 20200 ($cao + 200)); foreach ($x in 6000, 12200) { VkO 'TUONG' $x -5000 ($x + 200) -200 }; (VkO 'TUONG' 18000 -5000 18200 -200)
  (VkO 'TUONG' 0 -200 3000 0); (VkO 'TUONG' 4000 -200 9000 0); (VkO 'TUONG' 10000 -200 15000 0); (VkO 'TUONG' 16000 -200 18200 0); $script:cuaHn += 3050, 9050, 15050 | ForEach-Object { VkCua $_ -200 0 }
  if ($r) { $b = 12500; $cua = 3500, 6000; (VkO 'TUONG' -200 2000 0 7800); (VkO 'TUONG' 0 7600 20000 7800); (VkO 'TUONG' 0 1800 8000 2000); (VkO 'TUONG' 7800 2000 8000 3400); (VkNet @(@(8000, 3200), @(10900, 3200), @(10900, 3700), @(10700, 3700), @(10700, 3400), @(8000, 3400)) $true 'TUONG'); (VkO 'COT' 10700 3200 10900 3600); (VkO 'TUONG' 10700 4700 10900 6000); (VkO 'TUONG' 10700 7000 10900 7600)
    (VkO 'TUONG' 0 5000 10700 5200); (VkO 'TUONG' 12700 5000 20000 5200); $script:cuaHn += (VkCua 10700 4650 -90), (VkCua 10700 6950 -90) }
  else { $b = $(if ($c -eq 'MC') { 2900 } else { 3100 }); $cua = 3000, 5300, 7500; (VkO 'TUONG' 0 1800 1300 2000); (VkO 'TUONG' 1300 1800 1500 9200); (VkO 'TUONG' 1500 9000 20000 9200); (VkO 'TUONG' ($b + 200) 4600 20000 4800); (VkO 'TUONG' ($b + 200) 6800 20000 7000) }
  if ($c -eq 'VH') { (VkNet @(@(20000, 1800), @(3100, 1800), @(3100, 3000), @(3300, 3000), @(3300, 2000), @(20000, 2000)) $false 'TUONG'); (VkO 'TUONG' 3100 4000 3300 5300); (VkO 'TUONG' 3100 6300 3300 7500); (VkO 'TUONG' 3100 8500 3300 9000); $script:cuaHn += 3050, 5350, 7550 | ForEach-Object { VkCua 3300 $_ 90 }; return }
  (VkO 'TUONG' $b $t 20000 ($t + 200)); (VkO 'COT' $b $t ($b + $(if ($r) { 500 } else { 300 })) ($t + 300)); $y = $t + 200
  foreach ($k in $cua) { if ($k -eq 7500 -and $c -eq 'SP') { $script:cuaHn += VkCua 20200 7550 90 } else { (VkO 'TUONG' $b $y ($b + 200) $k); $y = $k + 1000; $script:cuaHn += VkCua ($b + 200) ($k + 50) 90 } }; (VkO 'TUONG' $b $y ($b + 200) $cao)
  if ($c -eq 'ML') { (VkNet @(@(2300, -300), @(2300, 9300)) $false 'NETKHUAT'); (VkNet @(@(500, 2300), @(4500, 2300)) $false 'NETKHUAT') }; if ($c -eq 'MR') { (VkNet @(@(8900, -300), @(8900, 3300)) $false 'NETKHUAT'); (VkNet @(@(7000, 1900), @(13500, 1900)) $false 'NETKHUAT') }
  $tt = @{ T1 = @(, @('SANH', 0)); T2 = @(, @('KHU CHO', 0)); T4 = @(, @('DKT', 0)); T3 = @(@('SANH', 1), @('D1', 0), @('A', 0), @('FCU-02', 0), @('MCB 20A', 0)) }[$c]
  if ($tt) { HnThe 2300 6500 $tt }
  if ($c -eq 'MC') { $script:cuaHn += VkCua 2550 2000 180 }; if ($c -eq 'SA') { VkChu 2300 6000 'SANH' }; if ('KN', 'KF' -contains $c) { $y = $(if ($c -eq 'KN') { 1900 } else { 1800 }); VkNet @(@(8000, $y), @(12500, $y)) $false '0' } }
$dsHn = @(@('ML mieng lech 0,4 m', @(63.28, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88)), @('MR mieng rong 4,5 m', @(58.34, 28.8, 28.8, 28.04, 26.88, 25.68, 21.9, 17.52)), @('VH goc mieng la tuong hai net ve ho', @(56.52, 43.42, 33.4, 33.4, 28.8, 28.8, 26.88)), @('MC mieng co cua co canh: hai vung', @(45, 43.94, 33.8, 33.8, 28.8, 28.8, 26.88, 9.8)),
  @('SP nhanh doc chi hai cua: phong, hai vung', @(52.4, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88, 10.88)), @('SA nhanh doc co chu SANH: hai vung', @(52.4, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88, 10.88)), @('KN net lien ngang mieng 4,5 m: hai vung', @(45, 28.8, 28.8, 28.04, 26.88, 25.68, 21.9, 17.52, 13.34)), @('KF net lien ngang mieng, trung mep tuong: hai vung', @(45, 28.8, 28.8, 28.04, 26.88, 25.68, 21.9, 17.52, 13.34)),
  @('GN ghep xong van nhan hoc, nhanh cut, co the cua D1', @(60.24, 36.48, 31.2, 25.68, 21.9, 18.24, 17.52, 12.44, 8.4)), @('SH chu SAN HANH LANG khong phai SANH', @(60.24, 36.48, 31.2, 25.68, 21.9, 18.24, 17.52, 12.44, 8.4)), @('BC dai BAN CONG bo rieng, hanh lang giu', @(41, 27.84, 25.6, 23.04, 18.56, 15.36)), @('RD dai DOC 10% bo rieng, hanh lang giu', @(41, 27.84, 25.6, 23.04, 18.56, 15.36)),
  @('LC ban cong lan can khong chu: khong ghep', @(47.48, 41, 27.84, 25.6, 23.04, 18.56, 15.36)), @('TB buong thang ho ba cua: khong ghep', @(48.72, 47.04, 44.8, 36.48, 36, 28.8, 28.8)), @('C3 chuoi ba hanh lang rong 2,95 m', @(116.23, 38.5, 34.71, 33.93, 19.58, 18.91, 10.2, 9.6, 9)), @('ST sanh truoc thang bo mo ra hanh lang: hai vung', @(70, 25.2, 23.04, 21.6, 20.64, 20.3, 13.92, 12.96, 7.38)),
  @('TH moi khuc mot cho bac lech cot', @(49.34, 36.48, 28.8, 28.8, 28.04, 25.68, 21.9, 17.52)), @('PK hoc rong hon mieng van trong vung', @(61.07, 28.8, 28.8, 26.88, 25.68, 21.9, 17.52, 15.44, 8.77)), @('OF gian lam viec mo co chu HANH LANG: hai vung', @(129.8, 32, 18.72, 18.72, 14.4)),
  @('S2 nhu SP, nhanh hai cua dung truoc: hai vung', @(52.4, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88, 10.88)), @('SV sanh thang may o goc hai hanh lang: khep vong, hai vung', @(40.84, 36.48, 28.8, 28.8, 28.04, 25.68, 17.52, 16.62, 13.72)), @('TL tu chon cach: khoi cung, hanh lang mot vung', @(293.04, 293.04, 61.07, 28.8, 28.8, 26.88, 25.68, 21.9, 17.52, 15.44, 8.77)),
  @('CT chuoi ba hanh lang, tu chon cach', @(116.23, 38.5, 34.71, 33.93, 19.58, 18.91, 10.2, 9.6, 9)),
  @('L1 lo gia mo vao hanh lang thang mot ben phong: giu hanh lang', @(31.74, 31.74, 25.2)), @('L2 lo gia mo vao hanh lang thang hai ben phong: giu hanh lang', @(31.74, 31.74, 26.68, 25.2, 23.46)), @('L3 hang hien da bo chay doc hanh lang: giu hanh lang', @(31.74, 31.74, 25.2)), @('BN dai noi dau vao hanh lang ben: van bo', @(27.14, 26.22)),
  @('T1 nhanh doc co thuoc tinh SANH: hai vung', @(52.4, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88, 10.88)), @('T2 nhanh doc co thuoc tinh KHU CHO: hai vung', @(52.4, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88, 10.88)), @('T4 nhanh doc co the thiet bi DKT: hai vung', @(52.4, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88, 10.88)), @('T3 thuoc tinh an, so cua, truc, ma thiet bi khong phai ten: mot vung', @(63.28, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88)),
  @('HB hai nhanh ba cua mo vao mot hanh lang co the EXIT: mot vung', @(66.24, 36.4, 36.3, 35.1, 34.3, 34.3, 33.6, 23.6, 23.6, 23.2, 23.2)), @('BT buong thang mieng 1,1 m canh WC khong phai loi vao', @(, 36.11)), @('SS san sau co the ten canh WC khong phai loi vao', @(, 25.78)),
  @('CL cua buong thang sat cot, mat cot lech mat tuong 2 mm: tru ca buong', @(, 48)))
$laiHn = @{ CT0 = @('hanh lang da hop, khong ve chong'); ML0 = @('hanh lang da hop, khong ve chong'); MR0 = @('nhanh doc ve san rieng, khong hop', @(45, 28.8, 28.8, 28.04, 26.88, 25.68, 21.9, 17.52, 13.34), @(8000, 1800, 12500, 1800, 12500, 7600, 10900, 7600, 10900, 3200, 8000, 3200))
  MR1 = @('khuc ngang ve san lan vao mieng rong, nhanh doc con', @(50.4, 28.8, 28.8, 28.04, 26.88, 25.68, 21.9, 17.52, 13.34), @(0, 0, 18200, 0, 18200, -5000, 20000, -5000, 20000, 1800, 12500, 1800, 12500, 3000, 8000, 3000, 8000, 1800, 0, 1800))
  ML1 = @('vung hop bi cat qua nua nhanh doc, chi ve lai nhanh do', @(55.28, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88, 10.88), @(0, 0, 18200, 0, 18200, -5000, 20000, -5000, 20000, 2200, 3100, 2200, 3100, 4000, 1500, 4000, 1500, 1800, 0, 1800))
  ML2 = @('khung bao ca tang va mot khuc ve san, nhanh doc van co vung', @(352, 52.4, 36.74, 33.4, 33.4, 28.8, 28.8, 26.88, 10.88), @(-1000, -6000, 21000, -6000, 21000, 10000, -1000, 10000), @(0, 0, 18200, 0, 18200, -5000, 20000, -5000, 20000, 2200, 1500, 2200, 1500, 1800, 0, 1800))
  VH0 = @('nhanh doc ve san lan qua mieng, hanh lang ngang con', @(45, 43.42, 33.4, 33.4, 28.8, 28.8, 26.88, 11.68), @(1500, 1700, 3100, 1700, 3100, 9000, 1500, 9000)); VH1 = @('nhanh doc ve san keo het be ngang hanh lang ngang, hanh lang ngang con', @(45, 43.42, 33.4, 33.4, 28.8, 28.8, 26.88, 14.4), @(1500, 0, 3100, 0, 3100, 9000, 1500, 9000)) }; $lspHn = @(); $chHn = @(); $opHn = @(); $cuaHn = @($cuaVk[0..([array]::IndexOf($cuaVk, "(entmake (list '(0 . `"ENDBLK`")))"))]) + "(entmake (list '(0 . `"BLOCK`") '(2 . `"TENPHONG`") '(70 . 2) '(10 0.0 0.0 0.0)))", "(entmake (list '(0 . `"ATTDEF`") '(8 . `"CHU`") '(10 0.0 0.0 0.0) '(40 . 150.0) '(1 . `"`") '(3 . `"TEN`") '(2 . `"TEN`") '(70 . 0)))", "(entmake (list '(0 . `"ENDBLK`")))"; $vkD = 0; $vkX = -18000
foreach ($c in $dsHn) { $maHn = $c[0].Substring(0, 2); $hinhHn = $(if ($maHn -eq 'CT') { 'C3' } else { $maHn }); $rHn = $(if ($maHn -eq 'TL') { 42000 } else { 18000 }); $cachHn = $(if ('TL', 'CT' -contains $maHn) { 'tu' } else { 'khoi' })
  foreach ($vkJ in 0..2) { $vkX += $rHn; $opHn += & $(if ('TH', 'PK', 'OF', 'S2', 'SV', 'TL' -contains $hinhHn) { 'HnHai' } elseif ('GN', 'SH', 'BC', 'RD', 'LC', 'TB', 'C3', 'ST', 'L1', 'L2', 'L3', 'BN', 'HB', 'BT', 'SS', 'CL' -contains $hinhHn) { 'HnThem' } else { 'HnHinh' }) $hinhHn; $h = "[$($vkX - $rHn),-$rHn,$($vkX + $rHn),$rHn]"
    $raiHn = "{`"op`":`"rai_phong`",`"cach`":`"$cachHn`",`"ma`":`"BC_KHOI`",`"chi_vung`":true,"; $docHn = "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}"; $opHn += "$raiHn`"hop`":$h}", $docHn
    $laiJ = $laiHn["$maHn$vkJ"]; if ($laiJ) { $themHn = $(if ($laiJ.Count -gt 1) { "{`"op`":`"xoa`",`"l`":`"PCCC_VUNG`",`"hop`":$h}," }) + (-join ($laiJ | Select-Object -Skip 2 | ForEach-Object { $dHn = $_; $netHn = @(for ($i = 0; $i -lt $dHn.Count; $i += 2) { , @($dHn[$i], $dHn[$i + 1]) }); "$(VkNet $netHn $true 'PCCC_VUNG')," }))
      $lspHn += ('(princ "' + "$(if ($lspHn) { ',' })$themHn$raiHn`"chon`":[".Replace('"', '\"') + '" f)'), "(hn $($vkX - $rHn).0 $($vkX + $rHn).0)", ('(princ "' + "]},$docHn".Replace('"', '\"') + '" f)'); $chHn += , @("$maHn $($laiJ[0])", $(if ($laiJ.Count -gt 1) { $laiJ[1] } else { $c[1] })) }
    $vkX += $rHn + 4000 } }; $vkS = 0
$lspHn = @("(defun hn (a b / s i) (setq s (ssget `"_X`" (list '(-4 . `"<NOT`") '(8 . `"PCCC_VUNG`") '(-4 . `"NOT>`") '(-4 . `">,*,*`") (list 10 a 0.0 0.0) '(-4 . `"<,*,*`") (list 10 b 0.0 0.0))) i -1)",
  '  (repeat (sslength s) (setq i (1+ i)) (princ (strcat (if (> i 0) "," "") "\"" (cdr (assoc 5 (entget (ssname s i)))) "\"") f)))', "(setq f (open `"$($T.Replace('\', '/'))/hn2.json`" `"w`"))", '(princ "{\"ops\":[" f)') + $lspHn + @('(princ "]}" f)', '(close f)')
"{`"ops`":[$($opHn -join ',')]}" | Set-Content -Encoding ascii "$T\hn.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '-LAYER', 'M', 'NETKHUAT', 'L', 'HIDDEN', '', 'S', '0', '') + $cuaHn + @('PCCC_SPEC', "$T\hn.json") + $lspHn + @('PCCC_SPEC', "$T\hn2.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbhn.scr"
$phn = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbhn.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbhn.out.txt"
if (-not $phn.WaitForExit(120000)) { Stop-Process -Id $phn.Id -Force; $phn.WaitForExit() }
$khn = DocKq 'hn'
for ($i = 0; $i -lt $dsHn.Count; $i++) { $c = $dsHn[$i]; $co = @(if ($khn) { foreach ($j in 0..2) { @(@($khn.doc)[3 * $i + $j].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending) -join '+' } })
  Kiem ($co.Count -eq 3 -and @($co | Where-Object { & $lechVk $_ $c[1] 0.02 }).Count -eq 0) "Hanh lang noi hanh lang: $($c[0]), ba huong ($($c[1] -join ' | '); co: $($co -join ' ; '))" }
foreach ($c in @(@('L1', 1), @('L2', 0), @('L3', 1), @('BN', 1), @('T1', 0), @('T2', 1), @('T3', 0), @('T4', 1), @('HB', 0), @('TL', 1), @('CT', 0))) { $i = 0..($dsHn.Count - 1) | Where-Object { $dsHn[$_][0].StartsWith($c[0]) }; $co = @(if ($khn) { 0..2 | ForEach-Object { @(@($khn.rai)[3 * $i + $_].can_soat | Where-Object { $_ -match 'h.nh lang b.n|v. th. |kh.ng t.n, kh.ng c.a' }).Count } }) -join ','
  Kiem ($co -eq (@($c[1]) * 3 -join ',')) "Hanh lang ke lo gia, co the thuoc tinh, mat khong ten khong cua (TL: 8,77), dong can_soat: $($c[0]) can $($c[1]) moi huong (co: $co)" }
$kh2 = DocKq 'hn2'
for ($i = 0; $i -lt $chHn.Count; $i++) { $c = $chHn[$i]; $co = @(if ($kh2) { @($kh2.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending }) -join '+'; Kiem ($kh2 -and @($kh2.rai)[$i].phong -ge $c[1].Count - 1 -and -not (& $lechVk $co $c[1] 0.02)) "Hanh lang noi hanh lang, quet lai: $($c[0]) ($($c[1] -join ' | '); co: $co)" }

# 29/12 THANG RONG (truong hoc th1, gop30): cum ve song song ke nhau co it nhat MOT dau that (mui ten o dau duong di, hoac hai duong cat cheo song song) thi ca cum la thang, ke ca ve rong 2,5 - 4 m. So do that cua th1, goc doi ve 0; moi hinh chay hai cach khoi | tu (dau chi cach khoi bi tay vin, net cat ban cau).
#   T1 thang giua tang 2: ve 2,75 / 3,5 / 2,70 m, gieng 0,4 m co tay vin hai chu nhat long nhau; sanh phia tren, chieu nghi kin phia duoi, phong 9,75 x 4,9 = 47,78 ben kia tuong. Sanh = 9,75 x 3,3 - ve giua 3,5 x 0,3 - gieng 2 x 0,4 x 0,3 = 30,9.
#   T2 nhu T1 bo mui ten, duong di, net cat: giu ca vung, co dau "chua tru". T3 thang ben trai tang 2: hai ve 1,8 m, gieng 0,7 m, net cat HATCH: khong vung tren ve, gieng; hanh lang va phong khong dinh nhau; khong dau ve rong.
#   T4 thang giua tang 1 dat sat tuong ben: mot ve 3,5 m, mui ten hai tam giac kin, mot net cat don: 88,72 - 8,4 toi 11. T5 T1 xoay 30 do, T6 lat, T7 ve nguoc thu tu: nhu T1. T8 ve phai chi co mot tam giac, khong duong di (dung hinh that): khoet nho dau cua ve ke.
#   T9 nhu T4 nhung ve dung GIUA phong nhu ban ve that: vung khong khoet duoc lo giua (nhu ve hep ngay nay) thi giu ca vung, mot dau "chua tru ra duoc"; khoet duoc cung dat. T10 nhu T1, tuong trai lui ra 0,45 m: khe hep canh thang khoet theo, khong noi sanh voi chieu nghi: 10,2 x 3,3 - 1,3 = 32,4.
#   T11-T18 hinh nguoc cua nguoi soat (29/12): ve sau TUONG la thang khac, phong khac. T11 hai nha pho lien ke guong nhau, thang U hep sat tuong chung hai lop (khe 0,45): sanh hai nha con du nhu ban cu. T12 sanh 2,4 x 3,6 co ve 1, ve 2 trong kho gam thang sau tuong: sanh con 5,4.
#   T13 thang hep co mui ten, phong ben kia tuong co day ke dai 3 m buoc 0,3: phong con du 20,6, co dau "con vung". T14 hai buong thang kin ke lung: bo ca hai, khong vung tren chieu nghi. T15 chieu nghi 2,9 m sau hon sanh 2,4 m: giu sanh (co cua), bo chieu nghi.
#   T16 ram doc 16 tam giac kin net khuat: tru ram nhu chu V ho. T17 hai thang rong hai ben tuong, moi ben mot sanh: moi vung mat mot dau. T18 nhu T1, chieu nghi co cua WC: van bo chieu nghi (cua khong dan sang vung nao). T19 hai thang rong cach nhau loi di 0,75 m, hai dau deu co cua ra ngoai: khoet hai ve va loi di, giu CA HAI dau.
function TrQ([double]$x, [double]$y) { if ($trLat) { $x = -$x }; $a = $trGoc * [Math]::PI / 180; @([Math]::Round($trX + $x * [Math]::Cos($a) - $y * [Math]::Sin($a), 1), [Math]::Round($x * [Math]::Sin($a) + $y * [Math]::Cos($a), 1)) }
function TrP($p) { "[$(@(for ($i = 0; $i -lt $p.Count; $i += 2) { "[$((TrQ $p[$i] $p[$i + 1]) -join ',')]" }) -join ',')]" }
function TrNet($p, $l = 'THANG', $kin = $false) { "{`"op`":`"net`",`"l`":`"$l`",$(if ($kin) { '"kin":true,' })`"p`":$(TrP $p)}" }
function TrTuong($p, $kin = $false) { "{`"op`":`"tuong`",`"d`":200,$(if ($kin) { '"kin":true,' })`"p`":$(TrP $p)}" }
function TrCua($x, $y, $w, $vx, $vy) { "{`"op`":`"cua`",`"w`":$w,`"p`":[$((TrQ $x $y) -join ',')],`"ve`":[$((TrQ $vx $vy) -join ',')]}" }
function TrBac($x0, $x1, $y0, $n) { 0..($n - 1) | ForEach-Object { TrNet @($x0, ($y0 + 300 * $_), $x1, ($y0 + 300 * $_)) } }
function TrVin($x0, $y0, $x1, $y1, $d) { foreach ($k in 0, $d) { $a = ($x0 + $k); $b = ($y0 + $k); $c = ($x1 - $k); $e = ($y1 - $k); (TrNet @($a, $b, $c, $b)); (TrNet @($c, $b, $c, $e)); (TrNet @($c, $e, $a, $e)); (TrNet @($a, $e, $a, $b)) } } # hai chu nhat long nhau, bon LINE roi
function TrMui($x, $y, $ben) { foreach ($s in $ben) { (TrNet @($x, $y, ($x + $s * 535), ($y + 185))); (TrNet @(($x + $s * 535), ($y + 185), ($x + $s * 421), ($y + 344))); (TrNet @(($x + $s * 421), ($y + 344), $x, $y)) } } # mui ten rong, dinh x, y, chi xuong
function TrGiua($co) { # thang giua tang 2; $co: d duong di + mui ten du ba ve, m ve phai chi mot tam giac, c net cat
  (TrBac -364 2386 4701 12); (TrBac 2786 6286 5001 12); (TrBac 6686 9386 4701 12); (TrVin 2386 4621 2786 8381 80); (TrVin 6286 4621 6686 8381 80)
  if ($co -match 'd|m') { (TrNet @(1124, 9946, 7949, 9946)); (TrNet @(1124, 9946, 1124, 4701)); (TrNet @(4536, 9946, 4536, 4701)); (TrMui 1124 4701 @(1, -1)) }
  if ($co -match 'd') { (TrNet @(7949, 9946, 7949, 4701)); (TrMui 7949 4701 @(1, -1)) }; if ($co -match 'm') { TrMui 7949 4701 @(, -1) }
  if ($co -match 'c') { (TrNet @(2434, 5444, 4504, 6068, 4504, 6320, 4682, 5939, 4714, 6133, 6455, 6652)); (TrNet @(2466, 5325, 4536, 5949, 4536, 6201, 4714, 5820, 4747, 6015, 6488, 6533)) } }
function TrNha($x = -464) { (TrTuong @($x, 2101, 9486, 2101, 9486, 16501, $x, 16501) $true); (TrTuong @($x, 11401, 9486, 11401)); (TrCua 4511 11401 1600 4511 12500); (TrCua 1500 16501 900 1500 17500) }
function TrBen { # thang ben trai tang 2: phong duoi 5,8 x 5, hanh lang phai 2,2 m, phong tren
  (TrTuong @(2536, -3900, 11036, -3900, 11036, 8101, 2536, 8101) $true); (TrTuong @(8736, -3900, 8736, 1201)); (TrTuong @(8736, 5701, 8736, 8101)); (TrTuong @(2536, 5701, 8736, 5701))
  (TrCua 8736 -1500 900 7800 -1500); (TrCua 8736 7000 900 7800 7000); (TrCua 9900 -3900 1200 9900 -2800); (TrNet @(2636, 1301, 8636, 1301) 'TUONG')
  0..13 | ForEach-Object { TrNet @((4436 + 300 * $_), 1301, (4436 + 300 * $_), 3101) }; 0..12 | ForEach-Object { TrNet @((4736 + 300 * $_), 3801, (4736 + 300 * $_), 5601) }
  (TrNet @(4366, 3101, 8406, 3101, 8406, 3801, 4366, 3801) 'THANG' $true); (TrNet @(4436, 3171, 8336, 3171, 8336, 3731, 4436, 3731) 'THANG' $true); (TrNet @(4436, 3731, 8336, 3171) 'NETKHUAT'); (TrNet @(8336, 3731, 4436, 3171) 'NETKHUAT')
  foreach ($d in 0, -130) { TrNet @((4866 + $d), 3183, (5466 + $d), 2188, (5600 + $d), 2188, (5389 + $d), 2142, (5496 + $d), 2143, (5984 + $d), 1278) 'HATCH' } }
function TrMot($d) { # thang giua tang 1: mot ve, nua bac tren, hai limon; doi ngang $d (sat tuong thi net cat dung o mat tuong)
  (TrBac (3407 + $d) (6907 + $d) 4101 9); (TrNet @((3407 + $d), 6801, (5107 + $d), 6801)); (TrNet @((5107 + $d), 3559, (5107 + $d), 6804)); (TrNet $(if ($d) { @(-364, 7098, (7336 + $d), 6435) } else { @(3004, 7152, 7336, 6435) }))
  foreach ($k in 1, -1) { TrNet @((5107 + $d), 6801, (5107 + $d - 535 * $k), 6616, (5107 + $d - 421 * $k), 6456) 'THANG' $true }
  foreach ($n in @(3327, 7098, 3327, 4021), @(3327, 4021, 3407, 4021), @(3407, 7085, 3407, 4021), @(6907, 6506, 6907, 4021), @(6907, 4021, 6987, 4021), @(6987, 6493, 6987, 4021)) { TrNet @(($n[0] + $d), $n[1], ($n[2] + $d), $n[3]) } }
function TrMuiNho($x, $y, $v) { foreach ($s in 1, -1) { TrNet @($x, $y, ($x + $s * 130), ($y - $v * 280)) } } # dau mui ten hai canh, chi len ($v = 1) hay xuong (-1)
function TrThangU($a, $b, $w, $y0, $n, $y1, $y2) { (TrBac $a ($a + $w) $y0 $n); (TrBac $b ($b + $w) $y0 $n); $p = $a + $w / 2; $q = $b + $w / 2; (TrNet @($p, $y1, $p, $y2)); (TrNet @($p, $y2, $q, $y2)); (TrNet @($q, $y2, $q, $y0)); (TrMuiNho $q $y0 (-1)) } # hai ve hep ngang $w, duong di vong qua $y2
function TrNhaPho { (TrTuong @(-100, -100, 3700, -100, 3700, 13300, -100, 13300) $true); (TrTuong @(-100, 4300, 3700, 4300)); (TrTuong @(-100, 9300, 3700, 9300)); (TrCua 550 4300 800 550 3500); (TrCua 550 9300 800 550 10100); (TrThangU 1100 2400 1200 5300 11 5000 8750) }
function TrLienKe { (TrNhaPho); $trX = $trX + 7650; $trLat = -not $trLat; (TrNhaPho) }
function TrGam { (TrTuong @(-100, -100, 9200, -100, 9200, 3700, -100, 3700) $true); (TrTuong @(5100, -100, 5100, 3700)); (TrTuong @(7700, -100, 7700, 3700)); (TrCua 5800 -100 900 5800 900); (TrCua 5100 2600 900 4200 2600); (TrCua 8450 -100 800 8450 800); (TrCua 2000 -100 900 2000 900)
  (TrBac 6400 7500 600 10); (TrBac 7900 9000 600 10); (TrNet @(6950, 300, 6950, 3300)); (TrMuiNho 6950 3300 1) }
function TrKe { (TrTuong @(-100, -100, 9600, -100, 9600, 6500, -100, 6500) $true); (TrTuong @(6100, -100, 6100, 6500)); (TrCua 1500 -100 1200 1500 1100); (TrCua 7400 -100 900 7400 800); (TrThangU 3500 4800 1200 1500 12 1000 5600)
  (TrBac 6350 9350 1500 12); (TrNet @(6350, 1500, 6350, 4800)); (TrNet @(9350, 1500, 9350, 4800)) }
function TrDoi { (TrTuong @(-100, -100, 9450, -100, 9450, 6500, -100, 6500) $true); (TrTuong @(6100, -100, 6100, 6500)); (TrCua 1500 -100 1200 1500 1100); (TrCua 7700 -100 1200 7700 1100); foreach ($a in 3150, 6300) { (TrBac $a ($a + 2750) 3000 12); (TrNet @(($a + 1375), 2600, ($a + 1375), 6300)); (TrMuiNho ($a + 1375) 6300 1) } }
function TrKeLung { (TrTuong @(-100, -100, 10100, -100, 10100, 8600, -100, 8600) $true); (TrTuong @(-100, 2100, 10100, 2100)); (TrTuong @(2800, 2100, 2800, 8600)); (TrTuong @(5700, 2100, 5700, 8600)); (TrCua 5000 -100 1600 5000 1500); (TrCua 1350 2100 1000 1350 3100); (TrCua 4250 2100 1000 4250 3100); (TrCua 7500 2100 900 7500 3000)
  foreach ($a in 100, 3000) { TrThangU $a ($a + 1300) 1200 4000 10 3700 7400 } }
function TrBaVe { (TrTuong @(-100, -100, 9850, -100, 9850, 13900, -100, 13900) $true); (TrTuong @(-100, 8700, 9850, 8700)); (TrTuong @(4875, 8700, 4875, 13900)); (TrCua 2300 8700 900 2300 9600); (TrCua 7400 8700 900 7400 9600); (TrBac 0 2750 2900 12); (TrBac 3150 6650 2900 12); (TrBac 7050 9750 2900 12)
  (TrNet @(1375, 1450, 8400, 1450)); (TrNet @(4900, 6600, 4900, 1450)); foreach ($a in 1375, 8400) { (TrNet @($a, 1450, $a, 6200)); (TrMuiNho $a 6200 1) } }
function TrLoiDi { (TrTuong @(-100, -100, 6450, -100, 6450, 9100, -100, 9100) $true); (TrCua 3175 -100 1200 3175 1100); (TrCua 3175 9100 900 3175 8200); foreach ($a in 0, 3550) { (TrBac $a ($a + 2800) 2500 12); (TrNet @(($a + 1400), 2100, ($a + 1400), 5800)); (TrMuiNho ($a + 1400) 5800 1) } }
function TrBuong($f) { $h = $f + 5400; (TrTuong @(-100, -100, 8100, -100, 8100, $h, -100, $h) $true); (TrTuong @(3900, -100, 3900, $h)); (TrCua 1900 -100 1000 1900 900); (TrCua 6000 -100 900 6000 900); $q = TrQ 0 $f; $script:chenTr += "(entmake (list (cons 0 `"INSERT`") (cons 2 `"THANGKHOI`") (list 10 $([double]$q[0]).0 $([double]$q[1]).0 0.0)))" } # -INSERT doi don vi 25,4 lan
function TrBuongKin { TrBuong 4000 }; function TrBuongSanh { TrBuong 9000 }
function TrRam { (TrTuong @(-100, -100, 8100, -100, 8100, 6100, -100, 6100) $true); (TrCua 6500 -100 1000 6500 900); 0..15 | ForEach-Object { $a = 700 + 250 * $_; TrNet @(($a - 300), 2000, $a, 1100, ($a - 300), 200) 'NETKHUAT' $true } }
function TrWc { (TrGiua 'dc'); (TrNha); (TrTuong @(-464, 2101, -2964, 2101, -2964, 4701, -464, 4701)); (TrCua -464 3300 800 -1400 3300); "{`"op`":`"chu`",`"l`":`"CHU`",`"p`":[$((TrQ -1900 3700) -join ',')],`"t`":`"WC`",`"cao`":200}" }
function TrPhu($ds, $x, $y) { $q = TrQ $x $y; for ($k = 0; $k -lt $ds.Count; $k++) { $p = @($ds[$k].p); $o = $false; $b = $p.Count - 1; for ($a = 0; $a -lt $p.Count; $a++) { if (($p[$a][1] -gt $q[1]) -ne ($p[$b][1] -gt $q[1]) -and $q[0] -lt ($p[$b][0] - $p[$a][0]) * ($q[1] - $p[$a][1]) / ($p[$b][1] - $p[$a][1]) + $p[$a][0]) { $o = -not $o }; $b = $a }; if ($o) { $k } } } # chi so cac vung chua diem
function TrLuoi($o) { foreach ($i in 0..4) { foreach ($j in 0..4) { , @(($o[0] + 60 + ($o[2] - $o[0] - 120) * $i / 4), ($o[1] + 60 + ($o[3] - $o[1] - 120) * $j / 4)) } } } # 25 diem trong o, cach mep 60
# moi hinh: ten, ma, goc, lat, nguoc, o phai KHONG vung, vung phai co (diem, m2 tu, toi, 1 = co cung duoc: chieu nghi), so dau "khong vung", vung nen khoi | tu (giu nguyen)
$oTr1 = @(@(-364, 4701, 2386, 8001), @(2786, 5001, 6286, 8301), @(6686, 4701, 9386, 8001), @(2386, 4701, 2786, 8001), @(6286, 4701, 6686, 8001), @(-364, 2201, 9386, 4501)); $vTr1 = @(@(4500, 10500, 30.5, 31.4), @(4500, 14000, 47.7, 47.9))
$dsTr = @(@('T1 ba ve rong tang 2, du dau', 'dc', 0, $false, $false, $oTr1, $vTr1, 1), @('T2 nhu T1 khong dau: giu vung', '', 0, $false, $false, @(), @(), 0, @(@(47.78, 35.37, 25.02, 24.57), @(88.72, 47.78))),
  @('T3 hai ve 1,8 m gieng 0,7 m', 'ben', 0, $false, $false, @(@(4736, 1301, 8336, 3101), @(4736, 3801, 8336, 5601), @(4736, 3101, 8336, 3801)), @(@(5500, -1500, 30.5, 39.2), @(9900, 3000, 24.7, 27.5), @(5500, 7000, 13.1, 13.3), @(3400, 3400, 7.6, 8.6, 1)), 0),
  @('T4 mot ve 3,5 m sat tuong, chi mui ten', 'mot', 0, $false, $false, @(, @(-284, 4101, 3216, 6501)), @(@(7000, 5000, 77.4, 80.4), @(4500, 14000, 47.7, 47.9)), 1),
  @('T5 nhu T1 xoay 30 do', 'dc', 30, $false, $false, $oTr1, $vTr1, 1), @('T6 nhu T1 lat guong', 'dc', 0, $true, $false, $oTr1, $vTr1, 1), @('T7 nhu T1 ve nguoc thu tu', 'dc', 0, $false, $true, $oTr1, $vTr1, 1), @('T8 ve phai chi mot tam giac', 'mc', 0, $false, $false, $oTr1, $vTr1, 1),
  @('T9 mot ve 3,5 m giua phong, chi mui ten', 'giua', 0, $false, $false, @(), @(@(1000, 5000, 77.4, 88.8), @(4500, 14000, 47.7, 47.9)), -1), @('T10 nhu T1, khe 0,45 m canh thang', 'dcR', 0, $false, $false, $oTr1, @(@(4500, 10500, 32.1, 32.7), @(4500, 14000, 49.8, 50.2)), 1),
  @('T11 hai nha lien ke, thang hep sat tuong chung', 'TrLienKe', 0, $false, $false, @(), @(@(500, 7000, 13.4, 14.0), @(7150, 7000, 9.5, 14.0), @(1500, 2000, 14.7, 15.4), @(6150, 2000, 14.7, 15.4), @(1500, 11500, 13.3, 13.9), @(6150, 11500, 13.3, 13.9)), 0),
  @('T12 sanh nho canh kho gam thang sau tuong', 'TrGam', 0, $false, $false, @(), @(@(1000, 1800, 17.7, 18.3), @(5500, 3300, 5.1, 5.7)), 0), @('T13 day ke rong sau tuong canh thang hep: giu phong', 'TrKe', 0, $false, $false, @(), @(@(1000, 3000, 33.9, 34.9), @(7000, 500, 20.3, 20.9)), 0, @(@(34.4, 20.6), @(34.4, 20.6))),
  @('T14 hai buong thang kin ke lung', 'TrKeLung', 0, $false, $false, @(@(0, 2200, 2700, 8500), @(2900, 2200, 5600, 8500)), @(@(1000, 1000, 19.7, 20.3), @(8000, 5000, 26.2, 26.8)), 0), @('T15 chieu nghi sau hon sanh', 'TrBaVe', 0, $false, $false, @(, @(0, 0, 9750, 6200)), @(@(4500, 7500, 23.1, 23.7), @(2000, 12000, 23.6, 24.2), @(7000, 12000, 23.6, 24.2)), 1),
  @('T16 ram doc tam giac kin net khuat', 'TrRam', 0, $false, $false, @(, @(700, 300, 4400, 1900)), @(, @(6000, 4000, 40.4, 41.0)), 0), @('T17 hai thang rong hai ben tuong, moi vung mot dau', 'TrDoi', 0, $false, $false, @(@(3150, 3000, 5900, 6300), @(6300, 3000, 9050, 6300)), @(, @(1500, 3000, 28.4, 29.0)), 2),
  @('T18 nhu T1, chieu nghi co cua WC', 'TrWc', 0, $false, $false, ($oTr1 + @(, @(-2864, 2201, -564, 4601))), $vTr1, 1),
  @('T19 hai thang rong, loi di giua 0,75 m, hai dau co cua', 'TrLoiDi', 0, $false, $false, @(@(0, 2500, 2800, 5800), @(3550, 2500, 6350, 5800)), @(@(1000, 1000, 15.6, 16.2), @(1000, 7500, 20.0, 20.6)), 1),
  @('T20 buong thang kin, thang trong block choan 60 % vung', 'TrBuongKin', 0, $false, $false, @(, @(0, 0, 3800, 9300)), @(, @(6000, 4500, 37.0, 37.4)), 0), @('T21 nhu T20, sanh truoc thang dai hon: chi khoet', 'TrBuongSanh', 0, $false, $false, @(, @(0, 9000, 3800, 12000)), @(@(1900, 2000, 33.9, 34.5), @(6000, 4500, 57.0, 57.4), @(1900, 13200, 8.4, 9.1, 1)), 0))
$opTr = @(); $chenTr = @(); $trX = 0
foreach ($c in $dsTr) { foreach ($cachTr in 'khoi', 'tu') { $trX += 60000; $trGoc = $c[2]; $trLat = $c[3]
  $net = @(switch ($c[1]) { 'ben' { TrBen } 'mot' { TrMot -3691 } 'giua' { TrMot 0 } default { if ($c[1] -clike 'Tr*') { & $c[1] } else { TrGiua $c[1] } } }); $nha = @(if ($c[1] -ne 'ben' -and $c[1] -cnotlike 'Tr*') { TrNha $(if ($c[1] -cmatch 'R') { -914 } else { -464 }) }); if ($c[4]) { [array]::Reverse($net) }
  $opTr += $net + $nha; $h = "[$($trX - 22000),-9000,$($trX + 22000),24000]"; $opTr += "{`"op`":`"rai_phong`",`"cach`":`"$cachTr`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true}", "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h,`"du_dinh`":true}" } }
foreach ($x in 60000, 180000) { $opTr += "{`"op`":`"doc`",`"gi`":`"dt`",`"l`":`"PCCC_SOAT`",`"hop`":[$($x - 22000),-9000,$($x + 22000),24000]}" } # chu tren ban ve cua T1, T2 cach khoi: LY_DO_SOAT co the doi loi (bay 91)
"{`"ops`":[$($opTr -join ',')]}" | Set-Content -Encoding ascii "$T\tr.json"
$khoiTr = '(progn (entmake (list (cons 0 "BLOCK") (cons 2 "THANGKHOI") (cons 70 0) (list 10 0.0 0.0 0.0))) (defun lnt (a b c d) (entmake (list (cons 0 "LINE") (cons 8 "0") (list 10 (float a) (float b) 0.0) (list 11 (float c) (float d) 0.0)))) (setq i 0) (repeat 11 (lnt 0 (* 300 i) 1700 (* 300 i)) (lnt 2100 (* 300 i) 3800 (* 300 i)) (setq i (1+ i))) (lnt 850 -1400 850 4150) (lnt 850 4150 2950 4150) (lnt 2950 4150 2950 0) (lnt 2950 0 2820 280) (lnt 2950 0 3080 280) (lnt 1700 0 1700 3000) (lnt 2100 0 2100 3000) (entmake (list (cons 0 "ENDBLK"))) (princ))' # hai ve 1,7 x 3 m, gieng 0,4, duong di thoi ra sanh 1,4 m, mui ten o bac dau ve hai
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '-LAYER', 'M', 'NETKHUAT', 'L', 'HIDDEN', '', 'S', '0', '', $khoiTr) + $chenTr + @('PCCC_SPEC', "$T\tr.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbtr.scr"
$ptr = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbtr.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbtr.out.txt"
if (-not $ptr.WaitForExit(120000)) { Stop-Process -Id $ptr.Id -Force; $ptr.WaitForExit() }
$ktr = DocKq 'tr'
$trX = 0; $sanhTr = @{}
for ($i = 0; $i -lt $dsTr.Count; $i++) { $c = $dsTr[$i]; $trGoc = $c[2]; $trLat = $c[3]; foreach ($j in 0, 1) { $trX += 60000; $n = 2 * $i + $j; $loiTr = @()
  $vgTr = @(if ($ktr) { @($ktr.doc)[$n].ds | Where-Object { $_ } }); $soat = @(if ($ktr) { @($ktr.rai)[$n].can_soat | Where-Object { $_ } }); $m2 = @($vgTr | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending)
  $coDau = @($soat | Where-Object { $_ -match ' v\S+ thang r\S+ng, kh\S+ng v\S+ng: l\S+ ph\S+ng th\S+ b\S+m v\S+ng$' }).Count; $chuaTru = @($soat | Where-Object { $_ -match ' d\S+y n\S+t nh\S+ v\S+ thang r\S+ng, c\S+n v\S+ng: l\S+ thang th\S+ s\S+a ranh$' }).Count; $phuBac = @($soat | Where-Object { $_ -match 'b\S+c thang, ch\S+a tr\S+ ra' }).Count
  foreach ($o in $c[5]) { $k = @(TrLuoi $o | Where-Object { @(TrPhu $vgTr $_[0] $_[1]).Count }).Count; if ($k) { $loiTr += "o $($o -join ',') con vung $k/25 diem" } } # ve, gieng, chieu nghi
  $thayTr = @(); foreach ($v in $c[6]) { $k = @(TrPhu $vgTr $v[0] $v[1]); if ($v[4] -and ($k.Count -eq 0 -or $k.Count -eq 1 -and $thayTr -contains $k[0])) { continue }
    if ($k.Count -ne 1 -or $thayTr -contains $k[0]) { $loiTr += "diem $($v[0]),$($v[1]): $($k.Count) vung, hoac dinh vung khac" } else { $thayTr += $k[0]; if ([double]$vgTr[$k[0]].m2 -lt $v[2] -or [double]$vgTr[$k[0]].m2 -gt $v[3]) { $loiTr += "vung tai $($v[0]),$($v[1]) $($vgTr[$k[0]].m2) m2, can $($v[2])-$($v[3])" } } }
  if ($c[6].Count -and $vgTr.Count -ne $thayTr.Count) { $loiTr += "thua $($vgTr.Count - $thayTr.Count) vung" }
  if ($c[7] -ge 0 -and $coDau -ne $c[7]) { $loiTr += "$coDau dau ve thang rong, can $($c[7])" }; if ($c[7] -lt 0 -and $coDau + $phuBac -ne 1) { $loiTr += "$($coDau + $phuBac) dau thang, can 1" }
  if ($c[8]) { if ((& $lechVk ($m2 -join '+') $c[8][$j] 0.3)) { $loiTr += "vung doi, can $($c[8][$j] -join ' | ')" }; if (-not $chuaTru) { $loiTr += 'thieu dau chua tru' } } elseif ($chuaTru) { $loiTr += "$chuaTru dau chua tru thua" }
  if ([object]::ReferenceEquals($vTr1, $c[6])) { $k = @(TrPhu $vgTr 4500 10500); $s = $(if ($k.Count) { [double]$vgTr[$k[0]].m2 } else { 0 }); if ($i -eq 0) { $sanhTr[$j] = $s } elseif ([Math]::Abs($s - $sanhTr[$j]) -gt 0.3) { $loiTr += "sanh $s khac T1 $($sanhTr[$j])" } }
  Kiem ($ktr -and -not $loiTr) "Thang rong, cach $(@('khoi', 'tu')[$j]): $($c[0]) (vung: $($m2 -join ' | '); $($loiTr -join '; '); can_soat: $($soat -join '; '))" } }
$chuTr = @(foreach ($i in -2, -1) { @($ktr.doc[$i].ds | Where-Object { $_.t } | ForEach-Object { $_.t -replace '\s+', ' ' }) -join ' ; ' })
Kiem ($chuTr[0] -match 'v\S+ thang r\S+ng, kh\S+ng v\S+ng: l\S+ ph\S+ng' -and $chuTr[1] -match 'd\S+y n\S+t nh\S+ v\S+ thang r\S+ng, c\S+n v\S+ng: l\S+ thang' -and ($chuTr -join '') -notmatch ' X:') "Thang rong: chu dau soat tren ban ve noi ve thang rong, khong noi o dau X (T1: $($chuTr[0]); T2: $($chuTr[1]))"

# 26/12 CUNG PHONG (PhanCungPhong, ChuDienTich trong Rai.cs; nha o xa hoi T2, truong hoc): cach cu thang ca khung nhung bo trong loi vao, ngach truoc cua phong ngu (PhongThat bo mat hep sau khi khep o mo): lay vung khoi cung cua dung can do.
#   Can ho: khach 3,6 x 7, hai phong ngu 3,6 x 2,6, ngach 1,6 m sau o mo khong cua, WC cuoi ngach; hai phong vach lung 10 x 7 ben canh de cach cu thang (cach cu mot vung 69,7, khoi cung hai). Dap an tinh tay:
#   CP ngach 1,8 x 1,6: 25,2 + 2,88 + mieng 0,16 = 28,24, ba huong; CN ngach 1,1 x 1,6, ca mieng 1,92 (duoi 2 m2): 27,12; CM nhu CP, mot net lien ve ngang mieng: khong doi, van con dong can_soat.
#   CK nhu CP, o cuoi ngach khong chu, cua mo vao ngach 1,6 x 1,6: khach 25,2 + 2,56 + 0,16 = 27,92, them vung rieng 1,9 x 1,6 = 3,04.
#   CG vach phong ngu gay khuc 0,3 m, phong ngu cach cu keo thang qua vach: doi ca hai, khach 4,4 x 3,7 + ngach 1,3 x 3,6 + 0,3 x 1,5 = 21,41, ngu 3,1 x 3,5 - 0,3 x 1,6 = 10,37.
#   So m2 ghi kem ten phong khong co "S =": TD ten + dong "144m2 - 93 Nguoi" rieng ngay duoi: 192 thanh 144 + 48; TR so m2 khong co ten, TN "144 m2/nguoi": khong doi; TG cach cu chia 144 + 48, ten + 192m2: gop lai 192 (S = 192 dung mot minh thi khong gop, ca "chan: chu S ca khu" tren).
#   Ngach mieng suot 1,6 m khong ve cua ma la khu khong vung (WC khong vung; hop gen = tuong): khach giu 25,2, con dong can_soat: NW bon cau hai vong tron + ket (may khong nhan ra hinh, chi la hinh kin co bon cau) ba huong, NB bon cau elip trong khung kin 0,4 x 0,8 (khung thanh khoi, khoet khoi manh them), NG chu HOP GEN.
#   NL ngach chi co lavabo khung 0,5 x 0,45 la cho rua: van nhap, 28,24 - 0,22 = 28,02. NC khach 4 x 4 "P.201" / "28.8m2" (m2 ca can) va phong ngu 4 x 3,1 sau vach hai net co cua: dap an 16 + 12,4, hai cach chua tach duoc (28,8) thi phai con dong "gop 2 vung"; NS "S = 28.8m2" go dong do nhu truoc.
#   So m2 cua ca phong lan khu khong vung (ThemKhongVung): khong doi, co dong "chua doi, phan them ..." va dong bo trong mot phan. tk-zw khach 4 x 10 "40m2", thang mot ve 1,0 x 3,3 sau vach lung 100: 40 - 3,3 = 36,7; tu 27/12 khoi cung cung tru bac (TruThangVach) nen hai cach giong nhau, khong con hai dong do. wk-z1 phong 4 x 7,2 "28.8m2", WC 1,5 x 2,2 vach mot net: 25,5.
#   bk-b phong 4 x 4 + BAN CONG 4 x 1,5 "22.4m2": 16. br-1k phong 4 x 4 + dai 4 x 0,9 khong chu, chi vao qua cua canh "20m2", hai sanh 9 x 7 ben canh de khoi cung thang: 16.
#   Soat lan 3 (cv, cg, rb co them P.KHO 9 cho cach cu thang): cv-zsu nha 4 x 10 "S = 40m2", cach cu mat nua sau (tuong ngoai layer NET THAY), thang ho 1,0 x 3 o nua sau khoi cung da khoet: net bac dau, cuoi nam tren mep phan them khong tinh la thang, doi thanh 40 - 3 = 37. cv-zgsu thay thang bang hop gen 0,4 x 0,6, chu GEN ghi canh hop: doi thanh 40 (cach nay khong khoet hop 0,24).
#   rB-z P.KHACH 4 x 4 va P.NGU 2 sau vach mot net co cua canh, cach cu mat P.NGU 2: phan them mang ten phong thi van doi (28,8 phu ca hai; dung ra 16 + 12,8 nhung khong duoc bo trong phong). kl-z nhu kg-1z, cua lua layer CUA: khong gop.
#   gt-z nhu br-1k, dai 4 x 0,9 chu GIENG TROI sau vach lien khong cua (khong dau X): khong doi, 16.
#   khopGop: van phong 8 x 6 "48m2", phong hop 3,2 x 2,9 o goc sau vach mot net, cua canh: 38,72 + 9,28, dong "chua doi, gop nhieu vung": kg-1z khong chu, kh-zh chu HOP, kc-zos chu SERVER, o mo khong cua; kc-zo o mo khong cua, khong chu = cung phong: gop 48, dong "da gop theo so m2" de nguoi dung soat.
#   LV loi vao phong khach san 1,6 x 2,2 canh WC 1,9 x 2,2, dau tuong doi dien goc WC (NhapLoiVao, KhoiCung.cs): loi vao thanh mat rieng, tung bo nhu khu rua tay ma khong co dau. Phong 3,6 x 4,8 + mieng 1,6 x 0,1 + loi vao 3,52 = 20,96: dau tuong 300 ba huong (khoi cung);
#   LZ dau tuong 500, hai phong vach lung canh ben de cach cu thang: cach cu cung bo chinh mat do la "khu WC", GhepCum van phai lay lai. LG dau tuong hai ben 300, hai phong soi guong chung tuong, hanh lang 1,8: 2 x 20,93 + 13,32, cach cu thang, ghep ca hai. Khong nhap: LR khu rua tay (chi hai cua WC): 17,41; LC loi vao chung, cua canh sang P.202: 17,41 + 29,82.
#   Khu rua tay 2,4 x 2,8 canh WC, mo suot 1,4 vao lop 8 x 9, co cua ra hien: khong phai loi vao, chi con lop 72,28. LB mot buong WC (ben kia la KHO 7,56), hai lavabo tren ban chu nhat kin (ban thanh khoi cung, tam lavabo ngoai mat; TbTrenKhoi), hai huong; LS giua WC NAM va WC NU, khong ve lavabo (cua cua hai buong WC). LX nhu LV, loi vao mo suot 0,8 vao o xi khong chu: khong phu o xi, 17,41.
function CpRt([bool]$lv) { foreach ($o in @(-200, 200, 0, 12400), @(8000, 200, 8200, 12400), @(0, 12200, 1000, 12400), @(2000, 12200, 8000, 12400), @(0, 3000, 3300, 3200), @(4700, 3000, 8000, 3200), @(-200, 0, 3500, 200), @(4500, 0, 8200, 200), @(2700, 200, 2800, 1200), @(2700, 2200, 2800, 3000), @(5200, 200, 5300, $(if ($lv) { 3000 } else { 1200 })), @(5200, 2200, 5300, 3000)) { VkO 'TUONG' $o[0] $o[1] $o[2] $o[3] }
  (VkChu 4000 8200 'P. SINH HOAT'); (VkChu 1400 1600 'WC NAM'); (VkChu 6600 1600 $(if ($lv) { 'KHO' } else { 'WC NU' })); if ($lv) { foreach ($x in 3000, 5000) { (VkO 'NOITHAT' ($x - 300) 200 ($x + 300) 700); (CpTron $x 450 190); (CpTron $x 450 25) } } }
function CpKs([int]$x, [int]$s, [int]$a, [int]$b, $ten) { foreach ($o in @(1900, 0, 2000, 700), @(1900, 1700, 2000, 2200), @(0, 2200, (2000 + $b), 2300), @((3600 - $a), 2200, 3600, 2300), @(0, 7100, 3600, 7300), @(0, -200, 2300, 0), @(3300, -200, 3600, 0)) { VkO 'TUONG' ($x + $s * $o[0]) $o[1] ($x + $s * $o[2]) $o[3] }; (VkChu ($x + $s * 950) 1000 'WC'); (VkChu ($x + $s * 1800) 4700 $ten) } # goc x, $s = -1: soi guong
function CpLung($x) { foreach ($i in 0, 1) { $a = $x + 11000 * $i; (VkO 'TUONG' ($a - 200) -200 $a 7200); (VkO 'TUONG' ($a + 10000) -200 ($a + 10200) 7200); (VkO 'TUONG' $a 7000 ($a + 10000) 7200); (VkO 'TUONG' $a -200 ($a + 2500) 0); (VkO 'TUONG' ($a + 3500) -200 ($a + 10000) 0); (VkO 'TUONG' ($a + 5950) 0 ($a + 6050) 3000) } }
function CpKho([int]$x) { (VkNet @(@(($x + 300), 0), @($x, 0), @($x, 4000), @(($x + 4000), 4000), @(($x + 4000), 0), @(($x + 1300), 0)) $false 'TUONG'); (VkChu ($x + 2000) 2000 'P.KHO 9') } # phong 4 x 4 tuong mot net, chi cach cu thay: them mot vung cho cach cu thang
function CpTron($x, $y, $r) { $q = VkQ $x $y; "{`"op`":`"tron`",`"l`":`"TB_WC`",`"c`":[$($q[0]),$($q[1])],`"r`":$r}" }
function CpCan([int]$w, $wc = 'WC') { $k = 3600 - $w # ngach sau $w, WC ben trai
  (VkO 'TUONG' -200 -200 0 7200); (VkO 'TUONG' 7300 -200 7500 7200); (VkO 'TUONG' 0 7000 7300 7200); (VkO 'TUONG' 0 -200 5000 0); (VkO 'TUONG' 6000 -200 7300 0); (VkO 'TUONG' 3600 0 3700 2600); (VkO 'TUONG' 3600 4400 3700 7000)
  foreach ($y in 2600, 4300) { (VkO 'TUONG' 0 $y 2500 ($y + 100)); (VkO 'TUONG' 3500 $y 3700 ($y + 100)) }; (VkO 'TUONG' ($k - 100) 2700 $k 3000); (VkO 'TUONG' ($k - 100) 4000 $k 4300); $(if ($wc) { VkChu 900 3500 $wc }); (VkChu 1800 1300 'P.NGU 1'); (VkChu 1800 5700 'P.NGU 2') }
$opCp = @(); $cuaCp = @($cuaVk[0..5]); $hopCp = @(); $vkD = 0; $vkS = 0; $vkX = 0
foreach ($c in @(0, 1800, 0), @(1, 1800, 0), @(2, 1800, 0), @(0, 1100, 0), @(0, 1800, 1), @(0, 1600, 0, '')) { $vkJ = $c[0]; $vkX += 60000; $k = 3600 - $c[1]
  $opCp += @(if ($c.Count -gt 3) { CpCan $c[1] $c[3] } else { CpCan $c[1] }) + @(CpLung 7700); if ($c[2]) { $opCp += VkNet @(@(3650, 2700), @(3650, 4300)) $false '0' }
  $cuaCp += @((VkCua 2550 2600 0), (VkCua 2550 4300 0), (VkCua ($k - 100) 3050 90), (VkCua 5050 -200 0)) + @(10250, 21250 | ForEach-Object { VkCua $_ -200 0 })
  $hopCp += @("[$($vkX - 3000),-3000,$($vkX + 34000),10000]", "[$($vkX - 9000),-3000,$($vkX + 3000),34000]", "[$($vkX - 34000),-3000,$($vkX + 3000),10000]")[$vkJ] }
$vkJ = 0; $vkX += 60000 # CG
$opCp += @((VkO 'TUONG' -200 -200 0 7500); (VkO 'TUONG' 0 7300 6000 7500); (VkO 'TUONG' 5800 -200 6000 7300); (VkO 'TUONG' 0 -200 1400 0); (VkO 'TUONG' 2400 -200 5800 0); (VkO 'TUONG' 4400 3600 4500 7300); (VkO 'TUONG' 4500 3600 5800 3700); (VkO 'TUONG' 0 3500 1300 3600); (VkO 'TUONG' 1200 0 1300 1500); (VkO 'TUONG' 1200 2500 1300 3500); (VkChu 600 1700 'WC')
  (VkO 'TUONG' 2600 3500 4400 3600); (VkO 'TUONG' 4400 3500 5800 3600); (VkO 'TUONG' 2600 3400 2700 3500); (VkO 'TUONG' 2600 1500 2700 2400); (VkO 'TUONG' 2700 1500 3000 1600); (VkO 'TUONG' 2900 0 3000 1500)) + @(CpLung 6200)
$cuaCp += @((VkCua 1450 -200 0), (VkCua 1200 1550 90), (VkCua 2600 2450 90)) + @(8750, 19750 | ForEach-Object { VkCua $_ -200 0 }); $hopCp += "[$($vkX - 3000),-3000,$($vkX + 34000),10000]"
$x = $vkX + 60000; $opCp += "$(ChiaTc $x),$(ChuTc ($x + 6000) 6000 'P. Sinh hoat doan'),$(ChuTc ($x + 6000) 5700 '144m2 - 93 Nguoi')"; $hopCp += "[$($x - 1000),-1000,$($x + 20000),14000]" # TD
$x += 60000; $opCp += "$(ChiaTc $x),$(ChuTc ($x + 6000) 5700 '144m2 - 93 Nguoi')"; $hopCp += "[$($x - 1000),-1000,$($x + 20000),14000]" # TR
$x += 60000; $opCp += "$(ChiaTc $x),$(ChuTc ($x + 6000) 6000 'P. Sinh hoat doan'),$(ChuTc ($x + 6000) 5700 '144 m2/nguoi')"; $hopCp += "[$($x - 1000),-1000,$($x + 20000),14000]" # TN
$x += 60000; $opCp += "$(ChiaTc $x),$(ChuTc ($x + 6000) 6000 'P. Hoi dong'),$(ChuTc ($x + 6000) 5700 '192m2 - 93 Nguoi'),$(Hcn '0' ($x + 16500) 0 ($x + 19500) 4000),$(ChuTc ($x + 18000) 2000 'PHONG A')"; $hopCp += "[$($x - 1000),-1000,$($x + 20000),14000]" # TG
foreach ($c in @(0, 'w'), @(1, 'w'), @(2, 'w'), @(0, 'b'), @(0, 'g'), @(0, 'l')) { $vkJ = $c[0]; $vkX = $x + 60000; $x = $vkX # NW, NB, NG, NL
  $opCp += @((VkO 'TUONG' -200 -200 0 7200); (VkO 'TUONG' 7300 -200 7500 7200); (VkO 'TUONG' 0 7000 7300 7200); (VkO 'TUONG' 0 -200 5000 0); (VkO 'TUONG' 6000 -200 7300 0); (VkO 'TUONG' 3600 0 3700 2600); (VkO 'TUONG' 3600 4400 3700 7000); (VkO 'TUONG' 0 2600 3700 2700); (VkO 'TUONG' 0 4300 3700 4400); (VkO 'TUONG' 1700 2700 1800 4300)) + @(CpLung 7700)
  $opCp += switch ($c[1]) { 'g' { VkChu 2700 3500 'HOP GEN' } 'l' { VkO 'TB_WC' 2750 3850 3250 4300; CpTron 3000 4075 190; CpTron 3000 4075 25 } 'b' { VkO 'TB_WC' 2100 3500 2500 4300 } default { VkO 'TB_WC' 2100 4110 2500 4290; CpTron 2300 3910 190; CpTron 2300 3910 120 } }
  if ($c[1] -eq 'b') { $cuaCp += '((3830 280 0.68) (3810 220 0.6))' | ForEach-Object { "(foreach e '$_ (entmake (list '(0 . `"ELLIPSE`") '(100 . `"AcDbEntity`") '(8 . `"TB_WC`") '(100 . `"AcDbEllipse`") (list 10 $($vkX + 2300).0 (float (car e)) 0.0) (list 11 0.0 (float (cadr e)) 0.0) (cons 40 (caddr e)) '(41 . 0.0) (cons 42 (* 2 pi)))))" } }
  $cuaCp += @((VkCua 5050 -200 0)) + @(10250, 21250 | ForEach-Object { VkCua $_ -200 0 }); $hopCp += @("[$($vkX - 3000),-3000,$($vkX + 34000),10000]", "[$($vkX - 9000),-3000,$($vkX + 3000),34000]", "[$($vkX - 34000),-3000,$($vkX + 3000),10000]")[$vkJ] }
$vkJ = 0; foreach ($c in '28.8m2', 'S = 28.8m2') { $vkX += 60000 # NC, NS
  $opCp += @((VkO 'TUONG' -200 -200 0 7400); (VkO 'TUONG' 4000 -200 4200 7400); (VkO 'TUONG' 0 -200 300 0); (VkO 'TUONG' 1300 -200 4000 0); (VkO 'TUONG' 0 7200 4000 7400); (VkO 'TDM NET THAY' 0 4000 2500 4100); (VkO 'TDM NET THAY' 3500 4000 4000 4100); (VkChu 2000 2300 'P.201'); (VkChu 2000 2000 $c)) + @(CpLung 4600)
  $cuaCp += @((VkCua 350 -200 0), (VkCua 2550 4000 0)) + @(7150, 18150 | ForEach-Object { VkCua $_ -200 0 }); $hopCp += "[$($vkX - 3000),-3000,$($vkX + 34000),10000]" }
function CpPhong([int]$w, [int]$h, [int]$a, [int]$b) { (VkO 'TUONG' -200 -200 0 ($h + 200)); (VkO 'TUONG' $w -200 ($w + 200) ($h + 200)); (VkO 'TUONG' 0 $h $w ($h + 200)); (VkO 'TUONG' 0 -200 $a 0); (VkO 'TUONG' $b -200 $w 0) } # phong $w x $h, o cua $a..$b o tuong duoi
foreach ($c in 'tk', 'wk', 'bk', 'br', 'kg', 'kh', 'ks', 'ko', 'cv', 'cg', 'rb', 'kl', 'gt') { $vkX += 60000
  $opCp += switch ($c) {
    'tk' { (CpPhong 4000 10000 300 1300); (VkChu 2400 3000 'P.KHACH'); (VkChu 2400 2700 '40m2'); (0..11 | ForEach-Object { VkNet @(@(0, (5500 + 300 * $_)), @(1000, (5500 + 300 * $_))) $false 'THANG' }); (VkO 'TUONG' 1000 5500 1100 8800); (CpLung 4600) }
    'wk' { (CpPhong 4000 7200 2000 3000); (VkNet @(@(0, 2200), @(1500, 2200), @(1500, 1600)) $false 'TUONG'); (VkNet @(@(1500, 600), @(1500, 0)) $false 'TUONG'); (VkChu 750 1100 'WC'); (VkChu 2000 5300 'P.201'); (VkChu 2000 5000 '28.8m2'); (CpLung 4600) }
    'bk' { (CpPhong 4000 5600 300 1300); (VkO 'TDM NET THAY' 0 4000 2500 4100); (VkO 'TDM NET THAY' 3500 4000 4000 4100); (VkChu 2000 2300 'P.201'); (VkChu 2000 2000 '22.4m2'); (VkChu 2000 4800 'BAN CONG') }
    { $_ -in 'br', 'gt' } { (CpPhong 4000 5000 300 1300); (VkO 'TDM NET THAY' 0 4000 $(if ($c -eq 'gt') { 3500 } else { 2500 }) 4100); (VkO 'TDM NET THAY' 3500 4000 4000 4100); $(if ($c -eq 'gt') { VkChu 2000 4550 'GIENG TROI' }); (VkChu 2000 2300 'P.201'); (VkChu 2000 2000 '20m2')
      foreach ($a in 4600, 14200) { (VkO 'TUONG' ($a - 200) -200 $a 7200); (VkO 'TUONG' ($a + 9000) -200 ($a + 9200) 7200); (VkO 'TUONG' $a 7000 ($a + 9000) 7200); (VkO 'TUONG' $a -200 ($a + 2500) 0); (VkO 'TUONG' ($a + 3500) -200 ($a + 9000) 0); (VkNet @(@($a, 3500), @(($a + 9000), 3500)) $false '0') } }
    { $_ -in 'cv', 'cg' } { (VkO 'TUONG' -200 -200 0 5000); (VkO 'TUONG' 4000 -200 4200 5000); (VkO 'TUONG' 0 -200 300 0); (VkO 'TUONG' 1300 -200 4000 0); (VkNet @(@(0, 5000), @(4000, 5000)) $false 'TUONG'); (VkO 'TDM NET THAY' -200 5000 0 10200); (VkO 'TDM NET THAY' 4000 5000 4200 10200); (VkO 'TDM NET THAY' 0 10000 4000 10200); (VkChu 2400 3000 'P.KHACH'); (VkChu 2400 2700 'S = 40m2'); (CpLung 4800); (CpKho 27600)
      if ($c -eq 'cg') { (VkO 'TUONG' 0 9400 400 10000); (VkChu 900 9700 'GEN') } else { 0..10 | ForEach-Object { VkNet @(@(0, (6000 + 300 * $_)), @(1000, (6000 + 300 * $_))) $false 'THANG' } } }
    'rb' { (VkO 'TUONG' -200 -200 0 4000); (VkO 'TUONG' 4000 -200 4200 4000); (VkO 'TUONG' 0 -200 300 0); (VkO 'TUONG' 1300 -200 4000 0); (VkO 'TDM NET THAY' -200 4000 0 7400); (VkO 'TDM NET THAY' 4000 4000 4200 7400); (VkO 'TDM NET THAY' 0 7200 4000 7400); (VkNet @(@(0, 4000), @(2500, 4000)) $false 'TUONG'); (VkNet @(@(3500, 4000), @(4000, 4000)) $false 'TUONG'); (VkChu 2000 2300 'P.KHACH'); (VkChu 2000 5600 'P.NGU 2'); (CpLung 4800); (CpKho 27600) }
    default { if ($c -eq 'kl') { VkO 'CUA' 5750 3060 6850 3095 }; (CpPhong 8000 6000 300 1300); (VkNet @(@(4800, 3100), @(5800, 3100)) $false 'TUONG'); (VkNet @(@(6800, 3100), @(8000, 3100)) $false 'TUONG'); (VkNet @(@(4800, 3100), @(4800, 6000)) $false 'TUONG'); (VkChu 2500 3000 'VAN PHONG 1'); (VkChu 2500 2700 '48m2'); $(if ($c -eq 'kh') { VkChu 6400 4600 'HOP' } elseif ($c -eq 'ks') { VkChu 6400 4600 'SERVER' }); (CpLung 8600) } }
  $cuaCp += switch ($c) { 'tk' { (VkCua 350 -200 0); (VkCua 7150 -200 0); (VkCua 18150 -200 0) } 'wk' { (VkCua 2050 -200 0); (VkCua 1500 650 90); (VkCua 7150 -200 0); (VkCua 18150 -200 0) } 'bk' { (VkCua 350 -200 0); (VkCua 2550 4000 0) } 'gt' { (VkCua 350 -200 0); (VkCua 7150 -200 0); (VkCua 16750 -200 0) }
    'br' { (VkCua 350 -200 0); (VkCua 2550 4000 0); (VkCua 7150 -200 0); (VkCua 16750 -200 0) } 'rb' { (VkCua 350 -200 0); (VkCua 2550 4000 0); (VkCua 7350 -200 0); (VkCua 18350 -200 0); (VkCua 27950 0 0) } { $_ -in 'cv', 'cg' } { (VkCua 350 -200 0); (VkCua 7350 -200 0); (VkCua 18350 -200 0); (VkCua 27950 0 0) } default { (VkCua 350 -200 0); $(if ($c -in 'kg', 'kh') { VkCua 5850 3100 0 }); (VkCua 11150 -200 0); (VkCua 22150 -200 0) } }
  $hopCp += "[$($vkX - 3000),-3000,$($vkX + 34000),13000]" }
foreach ($c in @(0, 300), @(1, 300), @(2, 300), @(0, 500, 'z'), @(0, 300, 'r'), @(0, 300, 'c')) { $vkJ = $c[0]; $vkX += 60000 # LV, LZ, LR, LC
  $opCp += @(CpKs 0 1 $c[1] 0 $(if ($c[2] -eq 'r') { 'PHONG CHO' } else { 'P.201' })) + @(VkO 'TUONG' -200 -200 0 7300); $cuaCp += (VkCua 2350 -200 0), (VkCua 1900 1650 -90)
  $opCp += switch ($c[2]) { 'c' { (VkO 'TUONG' 3600 -200 3800 600); (VkO 'TUONG' 3600 1600 3800 7300); (VkO 'TUONG' 3800 -200 8000 0); (VkO 'TUONG' 8000 -200 8200 7300); (VkO 'TUONG' 3800 7100 8000 7300); (VkChu 5900 4700 'P.202') } default { VkO 'TUONG' 3600 -200 3800 7300 } }
  if ($c[2] -eq 'c') { $cuaCp += VkCua 3700 650 90 } elseif ($c[2] -eq 'z') { $opCp += CpLung 4200; $cuaCp += (VkCua 6750 -200 0), (VkCua 17750 -200 0) } elseif ($c[2] -eq 'r') { $opCp += @((VkO 'TUONG' -200 -2500 0 -200); (VkO 'TUONG' 3600 -2500 3800 -200); (VkO 'TUONG' -200 -2700 3800 -2500); (VkChu 1800 -1300 'WC NU')) }
  $hopCp += @("[$($vkX - 3000),-3000,$($vkX + 34000),10000]", "[$($vkX - 9000),-3000,$($vkX + 3000),34000]", "[$($vkX - 34000),-3000,$($vkX + 3000),10000]")[$vkJ] }
$vkJ = 0; $vkX += 60000; $opCp += @(CpKs 0 1 300 300 'P.201') + @(CpKs 7400 -1 300 300 'P.202') + @(0, 3800, 7600 | ForEach-Object { VkO 'TUONG' ($_ - 200) -200 $_ 7300 }) + @((VkO 'TUONG' -200 -2000 0 -200); (VkO 'TUONG' 7400 -2000 7600 -200); (VkO 'TUONG' -200 -2200 7600 -2000)) # LG
$cuaCp += (VkCua 2350 -200 0), (VkCua 1900 1650 -90), (VkCua 4150 -200 0), (VkCua 5500 750 90); $hopCp += "[$($vkX - 3000),-3000,$($vkX + 34000),10000]"
foreach ($c in @(0, $true), @(1, $true), @(0, $false)) { $vkJ = $c[0]; $vkX += 60000; $opCp += CpRt $c[1]; $cuaCp += (VkCua 1050 12200 0), (VkCua 3550 0 0), (VkCua 2700 2150 -90); if (-not $c[1]) { $cuaCp += VkCua 5200 1250 90 }; $hopCp += @("[$($vkX - 3000),-3000,$($vkX + 34000),15000]", "[$($vkX - 15000),-3000,$($vkX + 3000),34000]")[$vkJ] } # LB, LS
$vkJ = 0; $vkX += 60000; $opCp += @(CpKs 0 1 300 0 'P.201') + @((VkO 'TUONG' -200 -200 0 7300); (VkO 'TUONG' 3600 -200 3800 600); (VkO 'TUONG' 3600 1400 3800 7300); (VkO 'TUONG' 3800 400 5500 600); (VkO 'TUONG' 3800 1400 5500 1600); (VkO 'TUONG' 5300 600 5500 1400); (VkO 'TB_WC' 4700 1200 5100 1380); (CpTron 4900 1010 190); (CpTron 4900 1010 120)) # LX
$cuaCp += (VkCua 2350 -200 0), (VkCua 1900 1650 -90); $hopCp += "[$($vkX - 3000),-3000,$($vkX + 34000),10000]"
foreach ($h in $hopCp) { $opCp += "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true}", "{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}" }
"{`"ops`":[$($opCp -join ',')]}" | Set-Content -Encoding ascii "$T\cp.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"") + $cuaCp + @('PCCC_SPEC', "$T\cp.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbcp.scr"
$pcp = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbcp.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbcp.out.txt"
if (-not $pcp.WaitForExit(120000)) { Stop-Process -Id $pcp.Id -Force; $pcp.WaitForExit() }
$kcp = DocKq 'cp'; $i = 0
foreach ($c in @('CP ngach truoc cua phong ngu', 'cu', @(69.7, 69.7, 28.24, 9.36, 9.36), 1, 0), @('CP xoay 90', 'cu', @(69.7, 69.7, 28.24, 9.36, 9.36), 1, 0), @('CP lat', 'cu', @(69.7, 69.7, 28.24, 9.36, 9.36), 1, 0),
  @('CN ngach 1,92 m2', 'cu', @(69.7, 69.7, 27.12, 9.36, 9.36), 1, 0), @('CM net lien ngang mieng ngach: giu, co dong can_soat', 'cu', @(69.7, 69.7, 25.2, 9.36, 9.36), 0, 1), @('CK kho cuoi ngach, cua mo vao ngach', 'cu', @(69.7, 69.7, 27.92, 9.36, 9.36, 3.04), 1, 0), @('CG vach gay khuc: doi ca phong ngu ke', 'cu', @(69.7, 69.7, 21.41, 10.37), 1, 0),
  @('TD so m2 o dong duoi ten phong', 'khoi', @(144, 48), 1, 0), @('TR so m2 khong co ten phong: khong doc', 'khoi', @(192), 0, 0), @('TN m2/nguoi: khong doc', 'khoi', @(192), 0, 0), @('TG ten + m2 cua ca vung gop', 'cu', @(192, 12), 1, 0, 0, 1),
  @('NW ngach co bon cau, khong cua: khong nhap', 'cu', @(69.7, 69.7, 25.2, 9.36, 9.36), 0, 1), @('NW xoay 90', 'cu', @(69.7, 69.7, 25.2, 9.36, 9.36), 0, 1), @('NW lat', 'cu', @(69.7, 69.7, 25.2, 9.36, 9.36), 0, 1), @('NB bon cau elip', 'cu', @(69.7, 69.7, 25.2, 9.36, 9.36), 0, 1), @('NG chu HOP GEN', 'cu', @(69.7, 69.7, 25.2, 9.36, 9.36), 0, 1),
  @('NL ngach chi co lavabo: van nhap', 'cu', @(69.7, 69.7, 28.02, 9.36, 9.36), 1, 0), @('NC m2 ca can kem ten: con dong gop 2 vung', 'cu', @(69.7, 69.7, 28.8), 0, 0, 1), @('NS chu S = go dong do', 'cu', @(69.7, 69.7, 28.8), 0, 0, 0),
  @('tk-zw m2 ca thang ho', 'cu', @(69.7, 69.7, 36.7), 0, 0, 0, 0), @('wk-z1 m2 ca WC', 'cu', @(69.7, 69.7, 25.5), 0, 1, 0, 1), @('bk-b m2 ca ban cong', 'khoi', @(16), 0, 1, 0, 1), @('br-1k m2 ca o sau cua canh', 'khoi', @(63, 63, 16), 0, 1, 0, 1),
  @('kg-1z phong hop sau cua canh: khong gop', 'cu', @(69.7, 69.7, 38.72, 9.28), 0, 0, 0, 1), @('kh-zh chu HOP: khong gop', 'cu', @(69.7, 69.7, 38.72, 9.28), 0, 0, 0, 1), @('kc-zos chu SERVER, o mo: khong gop', 'cu', @(69.7, 69.7, 38.72, 9.28), 0, 0, 0, 1), @('kc-zo o mo khong cua, khong ten: gop, co dau soat', 'cu', @(69.7, 69.7, 48), 1, 0, 0, 1),
  @('cv-zsu thang ho da khoet khoi phan them: doi', 'cu', @(69.7, 69.7, 37, 16), 1, 0, 0, 0), @('cv-zgsu chu GEN canh hop gen nho: doi', 'cu', @(69.7, 69.7, 40, 16), 1, 0, 0, 0), @('rB-z phong co ten sau cua canh: khong bo trong', 'cu', @(69.7, 69.7, 28.8, 16), 1, 0, 0, 0), @('kl-z o sau cua lua: khong gop', 'cu', @(69.7, 69.7, 38.72, 9.28), 0, 0, 0, 1),
  @('gt-z m2 ca gieng troi co chu', 'khoi', @(63, 63, 16), 0, 1, 0, 1), @('LV loi vao canh WC, dau tuong 300', 'khoi', @(20.96), 0, 0), @('LV xoay 90', 'khoi', @(20.96), 0, 0), @('LV lat', 'khoi', @(20.96), 0, 0), @('LZ dau tuong 500, cach cu thang', 'cu', @(69.7, 69.7, 20.96), 1, 0),
  @('LR khu rua tay: khong nhap', 'khoi', @(17.41), 0, 0), @('LC loi vao chung hai phong: khong nhap', 'khoi', @(29.82, 17.41), 0, 0), @('LG hai phong soi guong, dau tuong hai ben', 'cu', @(20.93, 20.93, 13.32), 2, 0),
  @('LB khu rua tay, lavabo tren ban kin: khong nhap', 'khoi', @(72.28, 7.56), 0, 0), @('LB xoay 90', 'khoi', @(72.28, 7.56), 0, 0), @('LS khu rua tay giua hai WC, khong ve lavabo: khong nhap', 'khoi', @(72.28), 0, 0), @('LX loi vao mo vao o xi khong chu: khong phu o xi', 'khoi', @(17.41), 0, 0)) {
  $r = if ($kcp) { @($kcp.rai)[$i] }; $co = @(if ($kcp) { @($kcp.doc)[$i].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object -Descending }); $gh = @(if ($r) { $r.ghep_cum | Where-Object { $_ } }); $tr = @(if ($r) { $r.can_soat | Where-Object { $_ -match 'b\S+ tr\S+ng m\S+t ph\S+n' } }); $gp = @(if ($r) { $r.can_soat | Where-Object { $_ -match '^28\.8@\S+ .*g\S+p 2 v' } }); $cd = @(if ($r) { $r.can_soat | Where-Object { $_ -match ': ch\S+a \S+i, (ph\S+n th\S+m|g\S+p nhi)|: \S+ g\S+p theo s' } }); $i++
  Kiem ($r -and $r.cach -eq $c[1] -and -not (& $lechVk ($co -join '+') $c[2]) -and $gh.Count -eq $c[3] -and $tr.Count -eq $c[4] -and $gp.Count -eq [int]$c[5] -and $cd.Count -eq [int]$c[6] -and ($c[0] -notlike 'br-1k*' -or "$cd" -match 'qua c')) "Cung phong, $($c[0]): $($c[1]), $($c[2] -join ' | ') (co: $($r.cach); $($co -join ' | '); ghep: $($gh -join '; '); soat: $(@($r.can_soat) -join '; '))" }

# 24/12 W6 TEN PHONG + THANG HAI VE, CHU BAN CONG / LO GIA. Ba cach khoi | cu | tu, dap an tinh tay.
# (1) phong 3 x 7,5 (22,5) co ten, hai ve 1,45 x 2 m phu tron be ngang: W6Tn 0 = thang sat tuong cuoi: con 3 x 5,5 = 16,5; 1 = chieu nghi 1,2 m sau thang: con 3 x 4,3 = 12,9; $ng = 1: phong nam ngang.
#   Phong co ten 3 x 6, chieu nghi 1,5 m sau thang, dau co ten 2,5 m (ca hai <= be ngang): con 3 x 2,5 = 7,5. Net bac layer THANG (cach cu coi net layer 0 la tuong).
#   Khong ten, chieu nghi 1,2 m, dau kia 4,3 m > be ngang: khoet ca hai ve lan chieu nghi, con 12,9. Co ten, sau thang con 3 x 3 m (> 0,65 be ngang) la phan nha, khong phai chieu nghi: tru ca hai ve, moi dau thang mot vung, 3 x 3 = 9 va 3 x 3,5 = 10,5 (tu 27/12, TachBoiThang).
#   Am: khong ten, 3 x 6, chieu nghi 2,5 / 1,5 m (moi dau <= be ngang 3 m) = buong thang: khong vung; khong ten, dau kia 4,3 m > 3 m la sanh, phong: giu vung.
# (2) day phong kin cao 4 m (tuong bao ve truoc bang RECTANG: ban ve chi co mot MTEXT thi may doan don vi la m). Bo: 1,2 BAN CONG / 3,1 LO GIA / 3,2 LOGIA / 3,3 "BAN COANG" ma VNI / 3,4 "l<ab> gia" ma TCVN3 / 3,45 MTEXT BAN xuong dong CONG / 4,2 BAN CONG + LAN CAN CAO 1100. Giu: 3,5 PHONG NGU + CUA BAN CONG / 3,6 LAN CAN BAN CONG /
#   3,7 TRAN BAN CONG / 3,8 mot chu PHONG NGU + BAN CONG / 4,1 BAN CONG AN XA / 5,0 PHONG NGU va BAN CONG hai chu chung vung (vao can_soat). Bao chay va dau phun.
# (3) 27/12 thang canh vach lung (nha pho): phong 4 x 8 co ten, loi vao 1 m truoc thang (tuong dac o do thi them mot cau nua che roi dai thang), ve 1,0 x 2,1 m sat tuong, vach lung 100 hai dau ho: dai o mo o dau vach cat phong, tru thang lam phong dut doi (TruThangVach noi lai qua o mo). W6Vl 1 = mot ve: 32 - 2,1 = 29,9 (cach cu lap vach) hay 29,7;
#   2 = hai ve hai ben vach: 27,8 hay 27,6; 3 = vach toi tuong cuoi, sau thang la chieu nghi 1 x 1 m kin: bo theo thang (tu 27/12, TachBoiThang), 31,7 - 2,1 - 1 = 28,6, dau soat chieu nghi; 0 = am: chi co vach, khong thang: 31,7, khong dong nao. Bo TruThangVach: cach khoi, tu phu ca bac.
#   4 = nha pho hep: ve 1,0 x 3,3, sau thang la loi 1 m roi toi WC 1,1 x 2 ke ca tuong (32 - 2,2 - 0,33 = 29,47): khoi cung tru duoc bac 3,3 con 26,2, cach cu khep cau tu dau vach toi tuong WC nen coi loi 1 x 1 m sau thang la chieu nghi, bo theo thang: 26,2 - 1 - o mo 0,1 = 25,1, co dau soat; nha xoay thi ve xien khong tach, giu 29,4, dau soat phu bac thang; tu chon khong duoc lat sang cach cu vi chenh tren 10 % la chinh phan bac (ThangKhoet).
#   5 = hai ve chu U 0,8 x 2,1 canh nhau, chieu nghi 1 m sat tuong cuoi, vach lung canh ve ngoai: khoi cung chia hai vung 2,2 x 8 = 17,6 va 1,8 x 4,9 = 8,8 (tru ca hai ve lan chieu nghi, mau o mo 0,1 m2 sau vach bo di), cach cu mot vung 32 - 0,21 - 2 x 0,8 x 2,1 = 28,4;
#   6 = ve 1,0 x 2,1 giua phong, vach lung mot ben: cach cu mot vung 32 (vach dung roi khong thanh lo) khong tru duoc bac, khoi cung chia hai 2,5 x 8 - 2,1 = 17,9 va 1,4 x 8 + 0,1 x 5,9 = 11,8: dong phu bac thang dung SAU dong hai cach khac nhau (chi 30 dong dau duoc in va ve dau).
#   $ng = 1: doi x <-> y; lon hon: xoay chung ay do (30: vong tu cham o NhapDaiMo, 45: Region hop ra rong). Cot cuoi: dong can_soat cua khoi | cu | tu ('' = khong dong nao).
function W6Vl($x, $kieu, $ng) {
  $pt = { param($a, $b) if ($ng -eq 1) { "[$($x + $b),$a]" } elseif ($ng) { $c, $s = [Math]::Cos($ng * [Math]::PI / 180), [Math]::Sin($ng * [Math]::PI / 180); "[$([Math]::Round($x + 5000 + $c * $a - $s * $b, 4)),$([Math]::Round($s * $a + $c * $b - 500, 4))]" } else { "[$($x + $a),$b]" } }
  $nt = { param($l, $kin, $p) "{`"op`":`"net`",`"l`":`"$l`",`"kin`":$kin,`"p`":[$(($p | ForEach-Object { & $pt $_[0] $_[1] }) -join ',')]}" }
  $o = { param($x0, $y0, $x1, $y1) & $nt 'TUONG' 'true' @(@($x0, $y0), @($x1, $y0), @($x1, $y1), @($x0, $y1)) }
  $rv = if ($kieu -eq 5) { 800 } else { 1000 }; $y0 = 4900; $n = 7; $xv = 1000; $yv = 7000; if ($kieu -eq 4) { $y0 = 1700; $n = 11; $yv = 5000 }; if ($kieu -eq 5) { $xv = 1700 }; if ($kieu -eq 3) { $yv = 8000 }; if ($kieu -eq 6) { $y0 = 3000; $yv = 5100; $xv = 2500 }
  (& $nt 'TUONG' 'true' @(@(300, -200), @(-200, -200), @(-200, 8200), @(4200, 8200), @(4200, -200), @(1300, -200), @(1300, 0), @(4000, 0), @(4000, 8000), @(0, 8000), @(0, 0), @(300, 0))), (& $o $xv $y0 ($xv + 100) $yv)
  if ($kieu -eq 4) { & $o 0 6000 1100 6100; & $o 1000 6100 1100 8000; "{`"op`":`"chu`",`"l`":`"CHU`",`"t`":`"WC`",`"cao`":200,`"p`":$(& $pt 550 7000),`"can`":`"giua`"}" }
  if ($kieu) { foreach ($a in @($(if ($kieu -eq 6) { 1500 } else { 0 })) + @(if ($kieu -in 2, 5) { $rv + 100 })) { foreach ($i in 0..$n) { & $nt 'THANG' 'false' @(@($a, ($y0 + 300 * $i)), @(($a + $rv), ($y0 + 300 * $i))) } } }
  "{`"op`":`"chu`",`"l`":`"CHU`",`"t`":`"PH\u00d2NG KH\u00c1CH`",`"cao`":200,`"p`":$(& $pt 2600 2000),`"can`":`"giua`"}" }
$phVl = '@\S+ v\S+ ph\S+ b\S+c thang'; $cnVl = '1@\S+ chi\S+ ngh\S+ s\S+t v\S+ thang'; $s3 = @("can_soat=1: $cnVl") * 3; $s4 = @('', "can_soat=1: $cnVl", ''); $s4x = @('', "can_soat=1: 3\.3$phVl", ''); $s5 = @('', '', 'can_soat=1: 28\.4@\S+ c\S+ch c\S+ g\S+p 2 v'); $s6 = @('', "can_soat=1: 2\.1$phVl", "can_soat=2: 32@\S+ c\S+ch c\S+ g\S+p 2 v[^;]*; 2\.1$phVl")
$dsVl = @(@('mot ve, vach lung ngan ben', '29.7/29.9', 1, 0), @('mot ve, vach lung, phong ngang', '29.7/29.9', 1, 1), @('hai ve hai ben vach lung', '27.6/27.8', 2, 0), @('hai ve hai ben vach lung, phong ngang', '27.6/27.8', 2, 1),
  @('vach toi tuong cuoi, co chieu nghi: bo theo thang, co dau soat', '28.6', 3, 0, $s3), @('vach toi tuong cuoi, phong ngang: bo chieu nghi theo thang, co dau soat', '28.6', 3, 1, $s3), @('am: vach lung, khong thang', '31.7', 0, 0),
  @('WC sau thang: tu chon khong lat sang cach cu', '26.2|25.1|26.2', 4, 0, $s4), @('WC sau thang, phong ngang', '26.2|25.1|26.2', 4, 1, $s4), @('WC sau thang, xoay 30', '26.2|29.4|26.2', 4, 30, $s4x), @('WC sau thang, xoay 45', '26.2|29.4|26.2', 4, 45, $s4x),
  @('hai ve chu U, vach lung canh ve ngoai', '8.8 + 17.6|28.4|28.4', 5, 0, $s5), @('hai ve chu U, phong ngang', '8.8 + 17.6|28.4|28.4', 5, 1, $s5), @('thang giua phong, vach lung mot ben: dong phu bac dung sau', '11.8 + 17.9|32|32', 6, 0, $s6))
function W6Tn($x, $dai, $y, $ng, $ten) { # ve 9 net bac x 250 tu $y, hai ve 1,45 m cach 0,1
  ($(if ($ng) { "$(PhongTc $x $dai 3000),$((0..8 | ForEach-Object { NetOx ($x + $y + 250 * $_) 0 ($x + $y + 250 * $_) 1450; NetOx ($x + $y + 250 * $_) 1550 ($x + $y + 250 * $_) 3000 }) -join ',')" } else { "$(PhongTc $x 3000 $dai),$(MhHaiVe $x 3000 $y 9 250)" }) -replace '"l":"0"(?=,"p")', '"l":"THANG"' -replace '"l":"0"', '"l":"TUONG"') +
  $(if ($ten) { ",{`"op`":`"chu`",`"l`":`"CHU`",`"t`":`"PH\u00d2NG KH\u00c1CH`",`"cao`":200,`"p`":[$($x + 1500),1500],`"can`":`"giua`"}" }) }
$dsW6 = @(@('co ten, thang sat tuong cuoi', '16.5', 7500, 5500, 0, 1), @('co ten, thang sat tuong cuoi, phong ngang', '16.5', 7500, 5500, 1, 1), @('co ten, chieu nghi 1,2 m sau thang', '12.9', 7500, 4300, 0, 1), @('co ten, chieu nghi 1,2 m, phong ngang', '12.9', 7500, 4300, 1, 1),
  @('co ten, hai dau <= be ngang', '7.5', 6000, 2500, 0, 1), @('co ten, hai dau <= be ngang, phong ngang', '7.5', 6000, 2500, 1, 1),
  @('am: khong ten, chieu nghi 2,5 / 1,5 m la buong thang', '', 6000, 2500, 0, 0), @('am: khong ten, buong thang ngang', '', 6000, 2500, 1, 0), @('khong ten, dau kia 5,5 m > be ngang', '16.5', 7500, 5500, 0, 0),
  @('khong ten, chieu nghi 1,2 m, dau kia 4,3 m > be ngang', '12.9', 7500, 4300, 0, 0), @('co ten, sau thang con 3 x 3 m khong ten: khong phai chieu nghi', '9 | 10.5', 8500, 3500, 0, 1))
$opW6 = @(); $docW6 = @()
for ($i = 0; $i -lt $dsW6.Count; $i++) { $c = $dsW6[$i]; $x = 18000 * $i; $opW6 += W6Tn $x $c[2] $c[3] $c[4] $c[5]; $docW6 += , @(($x - 1000), ($x + 9000), '"ma":"BC_KHOI"') }
$x = 200000
foreach ($c in @(1200, "BAN C\u00d4NG"), @(3100, "L\u00d4 GIA"), @(3200, 'LOGIA'), @(3300, "BAN CO\u00c2NG"), @(3400, "l\u00ab gia"), @(3450, ''), @(4200, "BAN C\u00d4NG", 'LAN CAN CAO 1100'), @(3500, "PH\u00d2NG NG\u1ee6", "C\u1eecA BAN C\u00d4NG"), @(3600, "LAN CAN BAN C\u00d4NG"),
  @(3700, "TR\u1ea6N BAN C\u00d4NG"), @(3800, "PH\u00d2NG NG\u1ee6 + BAN C\u00d4NG"), @(4100, "BAN C\u00d4NG AN X\u00c3"), @(5000, "PH\u00d2NG NG\u1ee6", "BAN C\u00d4NG")) {
  $opW6 += Hcn 'TUONG' $x 0 ($x + $c[0]) 4000; if ($c[1]) { $opW6 += "{`"op`":`"chu`",`"l`":`"CHU`",`"t`":`"$($c[1])`",`"cao`":120,`"p`":[$($x + $c[0] / 2),2800],`"can`":`"giua`"}" } else { $xW6 = $x + 1000 }
  if ($c[2]) { $opW6 += "{`"op`":`"chu`",`"l`":`"CHU`",`"t`":`"$($c[2])`",`"cao`":120,`"p`":[$($x + $c[0] / 2),1200],`"can`":`"giua`"}" }; $x += $c[0] + 200 }
$docW6 += , @(199000, ($x + 1000), '"ma":"BC_KHOI"'); $docW6 += , @(199000, ($x + 1000), '"ma":"SPR_DAU_DOWN","s":3.6')
for ($i = 0; $i -lt $dsVl.Count; $i++) { $c = $dsVl[$i]; $xv = 300000 + 18000 * $i; $opW6 += W6Vl $xv $c[2] $c[3]; $docW6 += , @(($xv - 1000), ($xv + 9000), '"ma":"BC_KHOI"') }
$opW6 += foreach ($c in $docW6) { $h = "[$($c[0]),-1000,$($c[1]),9000]"; foreach ($k in 'khoi', 'cu', 'tu') { "{`"op`":`"rai_phong`",$($c[2]),`"cach`":`"$k`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`",`"hop`":$h},{`"op`":`"xoa`",`"l`":`"PCCC_*`",`"hop`":$h}" } }
$h = "[$(300000 + 18000 * 9 - 1000),-1000,$(300000 + 18000 * 9 + 9000),9000]"; $opW6 += "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"cach`":`"cu`",`"hop`":$h,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"dt`",`"l`":`"PCCC_SOAT`",`"hop`":$h}" # chu cua dau soat, khong chi dong nhat ky
"{`"ops`":[$($opW6 -join ',')]}" | Set-Content -Encoding ascii "$T\w6.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\w6.dwg`"", 'OSMODE', '0', '-LAYER', 'M', 'TUONG', '', '_.RECTANG', '199800,-200', "$x,4200", "(entmake (quote ((0 . `"MTEXT`") (100 . `"AcDbEntity`") (8 . `"0`") (100 . `"AcDbMText`") (10 $xW6.0 2800.0 0.0) (40 . 120.0) (41 . 0.0) (1 . `"BAN\\PCONG`"))))",
  'PCCC_SPEC', "$T\w6.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbw6.scr"
$pw6 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbw6.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbw6.out.txt"
if (-not $pw6.WaitForExit(180000)) { Stop-Process -Id $pw6.Id -Force; $pw6.WaitForExit() }
$kw6 = DocKq 'w6'
$mW6 = @(if ($kw6) { $kw6.doc | ForEach-Object { (@($_.ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ' | ') } })
$dW6 = @(if ($kw6) { $kw6.rai | ForEach-Object { $_.dong -join ' ' } })
$n6 = 3 * $dsW6.Count
for ($i = 0; $i -lt $n6; $i++) { $c = $dsW6[[Math]::Floor($i / 3)]
  Kiem ($mW6.Count -eq $n6 + 6 + 3 * $dsVl.Count + 1 -and $mW6[$i] -eq $c[1]) "W6 thang hai ve, cach $(('khoi', 'cu', 'tu')[$i % 3]), $($c[0]): vung $($c[1]) (co: $($mW6[$i]); $([regex]::Match("$($dW6[$i])", '(bo_buong_thang|khoet_thang)\S*=\S+ m2=\S+').Value))" }
# 29/12: 1 thanh 7 dau, vung khong doi: sau o BAN CONG, LO GIA cua ca nay rong 12,4-16,8 m2, lot o vuong 2,4 m nen kem dau "rong nhu phong" (phong ngu gop voi lo gia thanh mot o bi bo ca hai, 44 h).
for ($i = $n6; $i -lt $n6 + 6; $i++) {
  Kiem ($mW6.Count -eq $n6 + 6 + 3 * $dsVl.Count + 1 -and $mW6[$i] -eq '14 | 14.4 | 14.8 | 15.2 | 16.4 | 20' -and $dW6[$i] -match 'bo_ban_cong=7 ' -and $dW6[$i] -match 'can_soat=7: ([^;]*r\S+ng nh\S+ ph\S+ng[^;]*; ){6}20@' -and $dW6[$i] -notmatch 'ten_khong_vung') `
    "W6 BAN CONG, LO GIA, LOGIA (co dau, khong dau, VNI, TCVN3, xuong dong) khong vung; cua, lan can, tran ban cong, PHONG NGU + BAN CONG, BAN CONG AN giu; chung PHONG NGU giu va bao can_soat; $(('bao chay', 'dau phun')[[Math]::Floor(($i - $n6) / 3)]), cach $(('khoi', 'cu', 'tu')[$i % 3]) (co: $($mW6[$i]); $([regex]::Match("$($dW6[$i])", 'bo_ban_cong=\S+ m2=\S+').Value); $([regex]::Match("$($dW6[$i])", 'can_soat=[^(]*').Value))" }
for ($i = 0; $i -lt 3 * $dsVl.Count; $i++) { $c = $dsVl[[Math]::Floor($i / 3)]; $j = $n6 + 6 + $i; $soat = if ($c.Count -gt 4) { $c[4][$i % 3] } else { '' }; $dung = @($c[1] -split '\|'); $dung = @($dung[($i % 3) % $dung.Count] -replace ' \+ ', ' | ' -split '/')
  Kiem ($mW6.Count -eq $n6 + 6 + 3 * $dsVl.Count + 1 -and $dung -contains $mW6[$j] -and $(if ($soat) { "$($dW6[$j])" -match $soat } else { "$($dW6[$j])" -notmatch 'can_soat' })) `
    "27/12 thang canh vach lung, cach $(('khoi', 'cu', 'tu')[$i % 3]), $($c[0]): vung $($dung -join ' / ') (co: $($mW6[$j]); $([regex]::Match("$($dW6[$j])", '(khoet_thang|can_soat)=[^(]*').Value))" }
$chuVl = @(if ($kw6) { $kw6.doc[-1].ds | Where-Object { $_.t } | ForEach-Object { $_.t -replace '\s+', ' ' } }) -join ' ; '
Kiem ($chuVl -match '^1 v\S+ ph\S+ b\S+c thang' -and $chuVl -notmatch ' X:') "27/12 WC sau thang, xoay 30, cach cu: chu cua dau soat noi vung phu bac thang, khong noi o dau X (co: $chuVl)"

# 24/12 W7 SANH THONG TANG CO THANG (nguoi dung "dang ra bao het vung chu. Tai vi tren no la 1 cai tran roi"): khoang = o dau X + ve thang sat mep ngoai o + chieu nghi (KhoangOX). Ba cach khoi | cu | tu, dap an tinh tay.
# Moi tang 24 x 12 m: phong 36 / 48 / 60 m2, con lai x 12600..24000 (136,8). Khoang x 18000..24000: o X 6 x 10 m, lan can 60 mm, hai ve 7 net bac x 250 dai 1,94 m, chieu nghi giua 1,5 m va cuoi: 6 x 12 = 72.
# W7Tang: $kieu 0 = san kin khong thang; 1 = o X + thang; 2 = san kin, ve thang cung cho; 3 = o X, thang cham mep o bang dau hep; 4 = o X, tuong 200 giua o va thang; 5 = tuong 100, dau X ve lo 100 vao tuong; 6 = nhu 1, them ve 5 bac nam trong goc o X (Hoang Anh 2). $ng = 1: doi x <-> y.
# Tang tren ve thang cung cho: khoang tru hai hop ve 1,75 x 1,94 (cach mep trai 0,25 m, nan sat) + 1,5 x 1,94 = 72 - 6,305 = 65,7.
# W7Kin ($kieu tu 7): o X va thang trong phong kin rieng x 18000..24000, phong ben trai 62,4. 7 = loi di 1,4 m khong chu sau thang (o X 6 x 8,6): 63,6 + 8,4; 8 = nhu 7, lan can mot net; 9 = sau thang con dai 0,8 m: khong vung nhung phai ghi vung_bo;
#   10 = dau X net khuat ve lo 0,1 m vao tuong ba canh: khong an vao tuong, 72; 11 = am: vach 60 mm co cua giua o X va buong thang; 12 = am: buong 6 x 7 co chu THANG BO trong o X, da bo thi khoang khong dung lai. Cot: dinh phong, dinh o X, chan bac, dau bac.
function W7Kin($x, $kieu) {
  $hc = { param($x0, $y0, $x1, $y1) Hcn 'TUONG' ($x + $x0) $y0 ($x + $x1) $y1 }
  $nt = { param($l, $x0, $y0, $x1, $y1) "{`"op`":`"net`",`"l`":`"$l`",`"p`":[[$($x + $x0),$y0],[$($x + $x1),$y1]]}" }
  $d, $yx, $y0, $y1 = @(@(12000, 8600, 8660, 10600), @(12000, 8600, 8600, 10600), @(12000, 9200, 9260, 11200), @(12000, 10000, 10060, 12000), @(12000, 10000, 10060, 12000), @(7000, 5000, 5060, 7000))[$kieu - 7]
  $lo = 0; $lX = 'THANG'; if ($kieu -eq 10) { $lo = 100; $lX = 'NETKHUAT' }; $lc = if ($kieu -eq 11) { 'TUONG' } else { 'THANG' }
  (& $hc -200 -200 24200 12200), (& $hc 0 0 3000 12000), (& $hc 3200 0 7200 12000), (& $hc 7400 0 12400 12000), (& $hc 12600 0 17800 12000), (& $hc 18000 0 24000 $d)
  if ($d -lt 12000) { & $hc 18000 ($d + 200) 24000 12000 }
  (& $nt $lX (18000 - $lo) (-$lo) (24000 + $lo) $yx), (& $nt $lX (18000 - $lo) $yx (24000 + $lo) (-$lo)), (& $nt $lc 18000 $yx 24000 $yx)
  if ($y0 -ne $yx) { & $nt $lc 18000 $y0 24000 $y0 }
  $(if ($kieu -eq 11) { 0..10 } else { (0..6) + (12..18) }) | ForEach-Object { & $nt 'THANG' (18250 + 250 * $_) $y0 (18250 + 250 * $_) $y1 }
  if ($kieu -eq 11) { "{`"op`":`"cua`",`"p`":[$($x + 22950),10030],`"w`":900,`"ve`":[$($x + 22950),9000],`"mo`":`"trai`"}" }
  if ($kieu -eq 12) { "{`"op`":`"chu`",`"l`":`"CHU`",`"t`":`"THANG B\u1ed8`",`"cao`":200,`"p`":[$($x + 19200),2500],`"can`":`"giua`"}" } }
function W7Tang($x, $kieu, $ng, $ten) {
  if ($kieu -ge 7) { return W7Kin $x $kieu }
  $r = { param($l, $k, $p) $q = @($p | ForEach-Object { if ($ng) { "[$($x + $_[1]),$($_[0])]" } else { "[$($x + $_[0]),$($_[1])]" } }) -join ','; "{`"op`":`"net`",`"l`":`"$l`",`"kin`":$k,`"p`":[$q]}" }
  $hc = { param($l, $x0, $y0, $x1, $y1) & $r $l 'true' @(@($x0, $y0), @($x1, $y0), @($x1, $y1), @($x0, $y1)) }
  $nt = { param($l, $x0, $y0, $x1, $y1) & $r $l 'false' @(@($x0, $y0), @($x1, $y1)) }
  $o = @((& $hc 'TUONG' -200 -200 24200 12200), (& $hc 'TUONG' 0 0 3000 12000), (& $hc 'TUONG' 3200 0 7200 12000), (& $hc 'TUONG' 7400 0 12400 12000), (& $hc 'TUONG' 12600 0 24000 12000))
  $y1 = @(0, 10000, 0, 10000, 10000, 10100, 10000)[$kieu]; $yt = @(0, 10060, 10060, 0, 10200, 10100, 10060)[$kieu]
  if ($y1) { $o += (& $nt 'THANG' 18000 0 24000 $y1), (& $nt 'THANG' 18000 $y1 24000 0), (& $nt 'THANG' 17940 0 17940 10060), (& $nt 'THANG' 18000 0 18000 10000) }
  if (1, 3, 6 -contains $kieu) { $o += (& $nt 'THANG' 18000 10000 24000 10000), (& $nt 'THANG' 17940 10060 24000 10060) }
  if (4, 5 -contains $kieu) { $o += & $hc 'TUONG' 18000 10000 24000 $yt }
  if ($yt) { foreach ($k in 0..6) { $o += (& $nt 'THANG' (18250 + 250 * $k) $yt (18250 + 250 * $k) 12000), (& $nt 'THANG' (21250 + 250 * $k) $yt (21250 + 250 * $k) 12000) } }
  if ($kieu -eq 3) { foreach ($k in 0..6) { $o += & $nt 'THANG' 20000 (10060 + 250 * $k) 21900 (10060 + 250 * $k) } }
  if ($kieu -eq 6) { foreach ($k in 1..5) { $o += & $nt 'THANG' 22500 (10000 - 250 * $k) 24000 (10000 - 250 * $k) } }
  if ($ten) { $o += "{`"op`":`"chu`",`"l`":`"CHU`",`"t`":`"M\u1eb6T B\u1eb0NG T\u1ea6NG $ten`",`"cao`":400,`"p`":[$($x + 6000),-3000],`"can`":`"giua`"}" }
  $o }
$b7 = '36 | 48 | 60 | '; $k7 = "${b7}62.4 | "
# Cot 5: vung, mot chuoi hoac ba chuoi theo cach khoi, cu, tu ($null = khong kiem: no); cot 6: m2 trong dong khoang_thong_tang (mac dinh 72, '' = khong co dong do); cot 7: mau them trong nhat ky cach cu
$dsW7 = @(@('mot tang, khong ten tang', @(1), 0, 1, "${b7}64.8 | 72"), @('mot tang, nha nam ngang', @(1), 1, 1, "${b7}64.8 | 72"), @('mot tang, them ve 5 bac trong goc o X', @(6), 0, 1, "${b7}64.8 | 72"), @('mot tang, them ve trong o, nha nam ngang', @(6), 1, 1, "${b7}64.8 | 72"),
  @('hai tang', @(0, 1), 0, 2, '36 | 36 | 48 | 48 | 60 | 60 | 64.8 | 64.8 | 72'), @('ba tang, tang 3 san kin ve thang cung cho: tang 2 tru thang, tang 3 khong khoet', @(0, 1, 2), 0, 3, '36 | 36 | 36 | 48 | 48 | 48 | 60 | 60 | 60 | 64.8 | 64.8 | 65.7 | 136.8'),
  @('ba tang nhu tren, nha nam ngang', @(0, 1, 2), 1, 3, '36 | 36 | 36 | 48 | 48 | 48 | 60 | 60 | 60 | 64.8 | 64.8 | 65.7 | 136.8'), @('tang 2 kem hop_tren tang 3: tru thang', @(1, 2), 0, 9, "${b7}64.8 | 65.7"),
  @('am: thang cham mep o bang dau hep', @(3), 0, 1), @('am: tuong 200 giua o X va thang', @(4), 0, 1), @('am: tuong 100, dau X ve lo vao tuong', @(5), 0, 1),
  @('tang 1 kem hop_tren tang 2: phan duoi khoang bo ca, nhu quet hai tang', @(0, 1), 0, 9, "${b7}64.8", ''),
  @('loi di 1,4 m khong chu sau thang con vung', @(7), 0, 1, @("${k7}72", "8.4 | ${k7}63.6", "${k7}72"), '63\.6'), @('loi di sau thang, lan can mot net', @(8), 0, 1, @($null, "8.4 | ${k7}63.6", "8.4 | ${k7}63.6"), '63\.6'),
  @('dai 0,8 m sau thang: khong vung, ghi vung_bo', @(9), 0, 1, @("${k7}72", "${k7}67.2", "${k7}72"), '67\.2', 'vung_bo=1 '), @('dau X net khuat ve lo vao tuong ba canh', @(10), 0, 1, @("${k7}72", $null, "${k7}72")),
  @('am: vach 60 mm co cua giua o X va buong thang', @(11), 0, 1, '6.3 | 36 | 48 | 60 | 60 | 62.4', ''), @('am: buong kin chu THANG BO trong o X', @(12), 0, 1, @("28.8 | ${k7}".TrimEnd(' |'), "3 | 28.8 | ${k7}".TrimEnd(' |'), "3 | 28.8 | ${k7}".TrimEnd(' |')), ''))
$opW7 = @(); $x = 0
foreach ($c in $dsW7) {
  $hW = @(); for ($i = 0; $i -lt $c[1].Count; $i++) { $opW7 += W7Tang $x $c[1][$i] $c[2] $(if ($c[1].Count -gt 1) { $i + 1 }); $hW += "[$($x - 1000),-5000,$($x + 25000),25000]"; $x += 40000 }
  $h = "[$($hW -join ',')]"; $tr = 'false'; if ($c[3] -eq 9) { $h = $hW[0]; $tr = $hW[1] } elseif ($hW.Count -eq 1) { $h = $hW[0] }
  foreach ($k in 'khoi', 'cu', 'tu') { $opW7 += "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"cach`":`"$k`",`"hop`":$h,`"hop_tren`":$tr,`"chi_vung`":true},{`"op`":`"doc`",`"gi`":`"vung`"},{`"op`":`"xoa`",`"l`":`"PCCC_*`"}" }
  $x += 60000 }
"{`"ops`":[$($opW7 -join ',')]}" | Set-Content -Encoding ascii "$T\w7.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\w7.dwg`"", '-LAYER', 'M', 'NETKHUAT', 'L', 'HIDDEN', '', '', 'PCCC_SPEC', "$T\w7.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbw7.scr"
$pw7 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbw7.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbw7.out.txt"
if (-not $pw7.WaitForExit(240000)) { Stop-Process -Id $pw7.Id -Force; $pw7.WaitForExit() }
$kw7 = DocKq 'w7'
$mW7 = @(if ($kw7) { $kw7.doc | ForEach-Object { (@($_.ds | Where-Object { $_ } | ForEach-Object { [Math]::Round([double]$_.m2, 1) } | Sort-Object) -join ' | ') } })
$dW7 = @(if ($kw7) { $kw7.rai | ForEach-Object { $_.dong -join ' ' } })
for ($i = 0; $i -lt 3 * $dsW7.Count; $i++) { $c = $dsW7[[Math]::Floor($i / 3)]
  $dgW7 = @([regex]::Matches("$($dW7[$i])", '(khoang_thong_tang|khu_x_8d|khoet_thang|o_x_co_thang|bo_o_x_lon|chieu_thong_tang|bo_buong\w*|vung_bo)=[^(]*') | ForEach-Object { $_.Value }) -join '; '
  $v = $c[4]; if ($v -is [array]) { $v = $v[$i % 3]; if (-not $v) { continue } }; $kh = if ($c.Count -gt 5) { $c[5] } else { '72' }
  Kiem ($mW7.Count -eq 3 * $dsW7.Count -and $(if ($v) { $mW7[$i] -eq $v -and $(if ($kh) { $dW7[$i] -match "khoang_thong_tang=1 m2=$kh\(" } else { $dW7[$i] -notmatch 'khoang_thong_tang=' }) -and ($i % 3 -ne 1 -or $dW7[$i] -match $c[6]) } else { $mW7[$i] -match '^(8\.9 \| |11\.2 \| )?36 \| 48 \| ' -and " $($mW7[$i]) " -notmatch ' 72 ' -and $dW7[$i] -notmatch 'khoang_thong_tang=' })) `
    "W7 sanh thong tang, cach $(('khoi', 'cu', 'tu')[$i % 3]), $($c[0]): $(if ($v) { "vung $v" } else { 'khoang khong noi' }) (co: $($mW7[$i]); $dgW7)" }

# 18/12 moc A chong treo (LICH_SU.md 2026-12-18): (a) khoi cung thieu "hop" doc khung = diem bam +- 30 m, ra y het co "hop";
# (b) PCCC_RAI go tay qua han gio (TKPCCC_HAN_RAI_GIAY am = het han ngay, chi cho test) => "qua gio", so doi tuong truoc = sau.
if (Test-Path $tgp) {
  Copy-Item $tgp "$T\tga.dwg"
  '{"ops":[{"op":"xoa","l":"PCCC_VUNG"},{"op":"vung_tu_dong","p":[[59000,13300],[70800,13300]],"cach":"khoi","l":"KC_A"},{"op":"vung_tu_dong","p":[[59000,13300],[70800,13300]],"cach":"khoi","hop":[53800,8800,74200,15600],"l":"KC_B"},' +
   '{"op":"doc","gi":"vung","l":"KC_A"},{"op":"doc","gi":"vung","l":"KC_B"}]}' | Set-Content -Encoding ascii "$T\tga.json"
  $fHan = "$T\han.txt" -replace '\\', '/'
  $demLsp = "(progn (setq f (open `"$fHan`" `"a`")) (write-line (itoa (sslength (ssget `"X`"))) f) (close f) (princ))"
  (@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\tga.json", $demLsp,
    'PCCC_RAI', 'BC_KHOI', '', '', 'C', '53800,8800', '74200,15600', '', '', $demLsp, '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbga.scr"
  $env:TKPCCC_HAN_RAI_GIAY = '-1'
  $pga = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/i `"$T\tga.dwg`" /s `"$T\kbga.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbga.out.txt"
  Remove-Item Env:TKPCCC_HAN_RAI_GIAY
  if (-not $pga.WaitForExit(180000)) { Stop-Process -Id $pga.Id -Force; throw "accoreconsole qua 3 phut (moc A chong treo): $T\kbga.out.txt" }
  $kga = DocKq 'tga'
  $va = if ($kga -and @($kga.doc).Count -eq 2) { @($kga.doc[0].ds) } else { @() }
  $vb = if ($kga -and @($kga.doc).Count -eq 2) { @($kga.doc[1].ds) } else { @() }
  $chuA = ($va | ForEach-Object { ($_.p | ForEach-Object { $_ -join ',' }) -join ';' } | Sort-Object) -join '|'
  $chuB = ($vb | ForEach-Object { ($_.p | ForEach-Object { $_ -join ',' }) -join ';' } | Sort-Object) -join '|'
  Kiem ($kga -and $kga.ok -eq $true -and $va.Count -eq 2 -and $chuA -eq $chuB) "Moc A (a): khoi cung thieu hop (khung = diem +- 30 m) ra y het co hop (khong hop: $($va.Count) vung, $(($va | ForEach-Object { $_.m2 }) -join ','); co hop: $(($vb | ForEach-Object { $_.m2 }) -join ','))"
  $oga = DocRa 'kbga'
  $dem = @(if (Test-Path $fHan) { Get-Content $fHan })
  Kiem ($oga -match 'qu. gi.: PCCC_RAI' -and $oga -match '\d+ \S+ \S+, khung \d+ . \d+ m, Esc' -and $dem.Count -eq 2 -and $dem[0] -eq $dem[1]) `
    "Moc A (b): PCCC_RAI go tay qua han gio => bao qua gio, ban ve khong doi (doi tuong truoc / sau: $($dem -join ' / '))"
} else { 'BO    ban TESTVUNGGIANPHONG.dwg khong co (moc A chong treo)' }
# 26/12 (no 37): chua so duoc hai cach thi phai noi o ban ve, khong chi o nhat ky. Hai phong 5,7 x 4,6 m = 26,22 m2 (tuong hai net 200), han 9 s: cach cu phai dung truoc han 10 s
#   nen dung ngay, lay khoi cung. Mot dong can_soat dau danh sach, tong 52,44 m2 = 52.4, o goc tren trai cac vung (200,4800), va mot vong tron; hai vung van mau ByLayer (goc trung dinh phong 1, khong to mau nghi). Khoi cung qua 30 s di cung mot nhanh ma (ChuaSo).
'{"ops":[' + ((@('0,0,12000,5000', '200,200,5900,4800', '6100,200,11800,4800') | ForEach-Object { $h = $_.Split(','); "{`"op`":`"net`",`"l`":`"TUONG`",`"kin`":true,`"p`":[[$($h[0]),$($h[1])],[$($h[2]),$($h[1])],[$($h[2]),$($h[3])],[$($h[0]),$($h[3])]]}" }) -join ',') + ']}' | Set-Content -Encoding ascii "$T\hs.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\hs.json", '_.ZOOM', 'W', '-1000,-1000', '13000,6000', 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '-1000,-1000', '13000,6000', '', '', '',
  '(princ (strcat "\nHSV=" (if (setq s (ssget "_X" (list (cons 8 "PCCC_VUNG") (cons 62 256)))) (itoa (sslength s)) "0") " HSD=" (if (setq s (ssget "_X" (list (cons 0 "CIRCLE") (cons 8 "PCCC_SOAT")))) (itoa (sslength s)) "0") "/"))', '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbhs.scr"
$env:TKPCCC_HAN_RAI_GIAY = '9'; $motHs = $env:TKPCCC_RAI_MOT_BUOC; Remove-Item Env:TKPCCC_RAI_MOT_BUOC -ErrorAction SilentlyContinue  # dau soat chi co o buoc 1 (ve vung, chua rai)
$phs = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbhs.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbhs.out.txt"
Remove-Item Env:TKPCCC_HAN_RAI_GIAY; $env:TKPCCC_RAI_MOT_BUOC = $motHs
if (-not $phs.WaitForExit(180000)) { Stop-Process -Id $phs.Id -Force; $phs.WaitForExit() }
$ohs = DocRa 'kbhs'
$dhs = [regex]::Match($ohs, 'can_soat=[^\r\n]*').Value
Kiem ($ohs -match 'cach_vung=khoi \(t\S+ ch\S+n: c\S+ch c\S+ ch\S+y qu' -and $dhs -match '^can_soat=1: 52\.4@200,4800 ch\S+a so ' -and $ohs -match 'HSV=2 HSD=1/') `
  "No 37: mot cach qua han thi can_soat co dong 'chua so duoc hai cach' va mot dau tren ban ve (co: '$($dhs -replace '[^ -~]', '?')', $([regex]::Match($ohs, 'HSV=\d+ HSD=\d+').Value))"
# 19/12 no moc A (f) 1: phong 80 x 80 m (4 tuong roi day 200 ghep sat nhau, hop moi tuong cach diem bam 40 m > 30 m) "cach":"khoi" thieu "hop" =>
# noi khung (+- 60 m) ra y het co "hop" (79,8 x 79,8 = 6368,04; ma 18/12: "khong co mat kin"); diem cach phong 360 m => loi ghi da doc +- 240 m, them
# "hop", khong ve vung (KC_A chi 1 vung). Tuong day 400 ve bang "tuong" / net kin khong nhan thanh khoi cung (thu 19/12), nen khong dung o day.
('{"ops":[{"op":"tuong","p":[[-100,0],[80100,0]]},{"op":"tuong","p":[[-100,80000],[80100,80000]]},{"op":"tuong","p":[[0,100],[0,79900]]},' +
 '{"op":"tuong","p":[[80000,100],[80000,79900]]},{"op":"vung_tu_dong","p":[[40000,40000]],"cach":"khoi","l":"KC_A"},{"op":"vung_tu_dong","p":[[40000,40000]],"cach":"khoi",' +
 '"hop":[-1000,-1000,81000,81000],"l":"KC_B"},{"op":"vung_tu_dong","p":[[400000,40000]],"cach":"khoi","l":"KC_A"},{"op":"doc","gi":"vung","l":"KC_A"}]}') | Set-Content -Encoding ascii "$T\kc80.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kc80.dwg`"", 'PCCC_SPEC', "$T\kc80.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkc80.scr"
$pk8 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkc80.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkc80.out.txt"
if (-not $pk8.WaitForExit(180000)) { Stop-Process -Id $pk8.Id -Force; throw "accoreconsole qua 3 phut (no moc A khung 80 m): $T\kbkc80.out.txt" }
$kk8 = DocKq 'kc80'
$m8 = @(if ($kk8) { @($kk8.vung_tu_dong) | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" } })
$l8 = @(if ($kk8) { @($kk8.loi) })
Kiem ($kk8 -and $m8.Count -eq 2 -and $m8[0] -eq '6368.04@100,100,79900,79900' -and $m8[1] -eq $m8[0] -and $l8.Count -eq 1 -and $l8[0].i -eq 6 -and $l8[0].ly_do -match '240 m quanh .*"hop"' -and
  @($kk8.doc[0].ds).Count -eq 1) "No moc A (f) 1: phong 80 x 80 m khoi cung thieu hop noi khung ra y het co hop; diem ngoai moi phong bao doc +- 240 m, khong ve (m2=$($m8 -join ','); loi=$($l8 | ForEach-Object { $_.ly_do }))"
# 19/12 no moc A (f) 1 (review CHAN 1): sanh 100 x 10 m, vach x = 60 m cach diem bam 50 m. Diem CO mat o khung +- 30 m nhung vach bi loc khung
# => truoc khi sua ra 978,04 m2 ok:true (sai); mat cham dai KC_CAU_MAX_M sat mep khung thi phai noi tiep => y het co "hop" = 586,04 m2.
('{"ops":[{"op":"tuong","p":[[0,0],[100000,0],[100000,10000],[0,10000]],"kin":true},{"op":"tuong","p":[[60000,100],[60000,9900]]},' +
 '{"op":"vung_tu_dong","p":[[10000,5000]],"cach":"khoi","l":"KC_A"},{"op":"vung_tu_dong","p":[[10000,5000]],"cach":"khoi","hop":[-1000,-1000,101000,11000],"l":"KC_B"}]}') | Set-Content -Encoding ascii "$T\kcs.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kcs.dwg`"", 'PCCC_SPEC', "$T\kcs.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkcs.scr"
$pks = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkcs.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkcs.out.txt"
if (-not $pks.WaitForExit(180000)) { Stop-Process -Id $pks.Id -Force; throw "accoreconsole qua 3 phut (no moc A sanh 100 m): $T\kbkcs.out.txt" }
$kks = DocKq 'kcs'
$ms = @(if ($kks) { @($kks.vung_tu_dong) | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" } })
Kiem ($kks -and $kks.ok -eq $true -and $ms.Count -eq 2 -and $ms[0] -eq '586.04@100,100,59900,9900' -and $ms[1] -eq $ms[0]) `
  "No moc A (f) 1 (CHAN 1): sanh 100 m vach cach diem 50 m, khoi cung thieu hop noi khung ra y het co hop 586,04 m2 (m2=$($ms -join ' | '))"
# 19/12 review 2 no A: (K5) hanh lang vong 200 x 12 m, 2 vach chan lan o x = 120 m: o khung +- 30 m vach bi loc => may cat vong ra 44,85 m2 (manh cat nam
# trong khung co); phai xet ca mat goc truoc cat vong => noi khung, y het co "hop" 694,44. (K1) sanh 600 x 10 m: chua co vach thi khung da trum het
# (NgoaiKhung = 0) => 5878,04 khong loi; them vach x = 300 m thi toi +- 240 m mat van cham mep => loi "thieu hop ... 240 m", khong ve; co "hop" 2938,04.
('{"ops":[{"op":"net","l":"TUONG","kin":true,"p":[[20000,-100],[-100,-100],[-100,12100],[20000,12100],[20000,11900],[100,11900],[100,100],[20000,100]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[20000,-100],[20000,100],[199900,100],[199900,11900],[20000,11900],[20000,12100],[200100,12100],[200100,-100]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[20000,2900],[3900,2900],[3900,9100],[20000,9100],[20000,8900],[4100,8900],[4100,3100],[20000,3100]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[20000,2900],[20000,3100],[195900,3100],[195900,8900],[20000,8900],[20000,9100],[196100,9100],[196100,2900]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[119900,9000],[120100,9000],[120100,12000],[119900,12000]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[119900,0],[120100,0],[120100,3000],[119900,3000]]},' +
 '{"op":"vung_tu_dong","p":[[2000,6000]],"cach":"khoi"},{"op":"vung_tu_dong","p":[[2000,6000]],"cach":"khoi","hop":[-1000,-1000,201000,13000]}]}') | Set-Content -Encoding ascii "$T\kcv.json"
('{"ops":[{"op":"tuong","p":[[0,0],[600000,0],[600000,10000],[0,10000]],"kin":true},{"op":"vung_tu_dong","p":[[10000,5000]],"cach":"khoi"},' +
 '{"op":"tuong","p":[[300000,100],[300000,9900]]},{"op":"vung_tu_dong","p":[[10000,5000]],"cach":"khoi"},' +
 '{"op":"vung_tu_dong","p":[[10000,5000]],"cach":"khoi","hop":[-1000,-1000,601000,11000]}]}') | Set-Content -Encoding ascii "$T\kc600.json"
# (K6, review 3) K5 + khoang phu x 100..3900, y -5000..-600 ngan voi dai dau khoi bang cau bong (dau tuong cut 1,6 m): khoang phu la mat goc RIENG nen
# soat mat goc khong che; o +- 30 m thay vong => 8c bo cau => nhap khoang vao dai 63,93. Mat vong ra ngoai khung co, hop cham d => noi; y het co "hop" 16,72.
('{"ops":[{"op":"net","l":"TUONG","kin":true,"p":[[20000,-100],[4100,-100],[4100,-5200],[-100,-5200],[-100,12100],[20000,12100],[20000,11900],[100,11900],[100,-5000],[3900,-5000],[3900,100],[20000,100]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[20000,-100],[20000,100],[199900,100],[199900,11900],[20000,11900],[20000,12100],[200100,12100],[200100,-100]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[20000,2900],[3900,2900],[3900,9100],[20000,9100],[20000,8900],[4100,8900],[4100,3100],[20000,3100]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[20000,2900],[20000,3100],[195900,3100],[195900,8900],[20000,8900],[20000,9100],[196100,9100],[196100,2900]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[119900,9000],[120100,9000],[120100,12000],[119900,12000]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[119900,0],[120100,0],[120100,3000],[119900,3000]]},' +
 '{"op":"net","l":"TUONG","kin":true,"p":[[0,-600],[1600,-600],[1600,-400],[0,-400]]},' +
 '{"op":"vung_tu_dong","p":[[2000,-3000]],"cach":"khoi"},{"op":"vung_tu_dong","p":[[2000,-3000]],"cach":"khoi","hop":[-1000,-6000,201000,13000]}]}') | Set-Content -Encoding ascii "$T\kc6.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kcv.dwg`"", 'PCCC_SPEC', "$T\kcv.json", '_.ERASE', 'ALL', '', 'PCCC_SPEC', "$T\kc600.json",
  '_.ERASE', 'ALL', '', 'PCCC_SPEC', "$T\kc6.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkcv.scr"
$pkv = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkcv.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkcv.out.txt"
if (-not $pkv.WaitForExit(180000)) { Stop-Process -Id $pkv.Id -Force; throw "accoreconsole qua 3 phut (review 2 no A): $T\kbkcv.out.txt" }
$kkv = DocKq 'kcv'; $kk6 = DocKq 'kc600'
$mv = @(if ($kkv) { @($kkv.vung_tu_dong) | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" } })
Kiem ($kkv -and $kkv.ok -eq $true -and $mv.Count -eq 2 -and $mv[0] -eq '694.44@100,100,119900,11900' -and $mv[1] -eq $mv[0]) `
  "No moc A review 2 (K5): hanh lang vong 200 m, vach chan lan ngoai khung +- 30 m: thieu hop xet mat goc truoc cat vong, y het co hop 694,44 m2 (m2=$($mv -join ' | '))"
$m6 = @(if ($kk6) { @($kk6.vung_tu_dong) | ForEach-Object { "$($_.m2)" } })
$l6 = @(if ($kk6) { @($kk6.loi) })
Kiem ($kk6 -and $m6.Count -eq 2 -and $m6[0] -eq '5878.04' -and $m6[1] -eq '2938.04' -and $l6.Count -eq 1 -and $l6[0].i -eq 3 -and $l6[0].ly_do -match 'ch\u1ea1m m\u00e9p khung' -and $l6[0].ly_do -match '240 m quanh .*"hop"') `
  "No moc A review 2 (K1): sanh 600 m khung da trum het => 5878,04 khong loi; them vach x = 300 m => +- 240 m van cham mep bao loi thieu hop, khong ve; co hop 2938,04 (m2=$($m6 -join ' | '); loi=$($l6 | ForEach-Object { "$($_.i): $($_.ly_do)" }))"
$kk7 = DocKq 'kc6'
$m7 = @(if ($kk7) { @($kk7.vung_tu_dong) | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" } })
Kiem ($kk7 -and $kk7.ok -eq $true -and $m7.Count -eq 2 -and $m7[0] -eq '16.72@100,-5000,3900,-600' -and $m7[1] -eq $m7[0]) `
  "No moc A review 3 (K6): khoang phu sau cau 8c canh hanh lang vong, thieu hop noi khung khi mat vong ra ngoai khung co, y het co hop 16,72 m2 (m2=$($m7 -join ' | '))"
# 21/12 review 4 no A (va theo lang gieng, MatTrongKhungCo): mat goc ben kia moi cau tren bien mat diem khong co / ra ngoai khung co => noi khung.
# K7C: K6 bo 2 vach x = 120 m, tuong dau xa hanh lang (x 199,9..200,1 m) la doi tuong rieng: +- 30 m hanh lang ho, khong mat => truoc ra 16,72 thay 63,93.
# K7A: lan 3,3 m, vong chi nhan nho chu HANH LANG o x = 100 m (bi loc). N2: phong A 20 x 20 m, o mo 2 m sang B 100 x 10 m, vach B x = 50,2 m bi loc
# => NhapDaiMo so B 1000 > A (truoc 400 thay 400,4). N3: o mo sang hanh lang 60 x 4 m, chu HANH LANG o x = 60 m bi loc (truoc 400,4 thay 400).
function NetT($p) { '{"op":"net","l":"TUONG","kin":true,"p":' + $p + '}' }
$k7oL = NetT '[[20000,-100],[4100,-100],[4100,-5200],[-100,-5200],[-100,12100],[20000,12100],[20000,11900],[100,11900],[100,-5000],[3900,-5000],[3900,100],[20000,100]]'
$k7oR = NetT '[[20000,-100],[20000,100],[199900,100],[199900,11900],[20000,11900],[20000,12100],[200100,12100],[200100,-100]]'
$k7oRc = @((NetT '[[20000,-100],[200100,-100],[200100,100],[20000,100]]'), (NetT '[[20000,11900],[200100,11900],[200100,12100],[20000,12100]]'),
  (NetT '[[199900,100],[200100,100],[200100,11900],[199900,11900]]')) -join ','
$k7cL = NetT '[[20000,2900],[3900,2900],[3900,9100],[20000,9100],[20000,8900],[4100,8900],[4100,3100],[20000,3100]]'
$k7cR = NetT '[[20000,2900],[20000,3100],[195900,3100],[195900,8900],[20000,8900],[20000,9100],[196100,9100],[196100,2900]]'
$k7cLa = NetT '[[20000,3400],[3900,3400],[3900,8600],[20000,8600],[20000,8400],[4100,8400],[4100,3600],[20000,3600]]'
$k7cRa = NetT '[[20000,3400],[20000,3600],[195900,3600],[195900,8400],[20000,8400],[20000,8600],[196100,8600],[196100,3400]]'
$k7st = NetT '[[0,-600],[1600,-600],[1600,-400],[0,-400]]'
$k7chu = '{"op":"chu","l":"TEN_PHONG","p":[100000,1500],"t":"HANH LANG","cao":300}'
$n2aW = NetT '[[20200,9000],[20200,-200],[-200,-200],[-200,20200],[20200,20200],[20200,11000],[20000,11000],[20000,20000],[0,20000],[0,0],[20000,0],[20000,9000]]'
$n2bW = NetT '[[20200,4800],[120400,4800],[120400,15200],[20200,15200],[20200,15000],[120200,15000],[120200,5000],[20200,5000]]'
$n2bV = NetT '[[50200,5000],[50400,5000],[50400,15000],[50200,15000]]'
$n3hW = NetT '[[20200,7800],[80400,7800],[80400,12200],[20200,12200],[20200,12000],[80200,12000],[80200,8000],[20200,8000]]'
$n3hC = '{"op":"chu","l":"TEN_PHONG","p":[60000,10000],"t":"HANH LANG","cao":300}'
$kP = '{"op":"vung_tu_dong","p":[[2000,-3000]],"cach":"khoi"},{"op":"vung_tu_dong","p":[[2000,-3000]],"cach":"khoi","hop":[-1000,-6000,201000,13000]}'
$nP = '{"op":"vung_tu_dong","p":[[10000,10000]],"cach":"khoi"},{"op":"vung_tu_dong","p":[[10000,10000]],"cach":"khoi","hop":[-1000,-1000,121000,21000]}'
$lg = [ordered]@{
  lg7c = @($k7oL, $k7oRc, $k7cL, $k7cR, $k7st, $kP); lg7a = @($k7oL, $k7oR, $k7cLa, $k7cRa, $k7st, $k7chu, $kP)
  lgn2 = @($n2aW, $n2bW, $n2bV, $nP); lgn3 = @($n2aW, $n3hW, $n3hC, $nP)
}
$sLg = @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\lg.dwg`"")
foreach ($lgK in $lg.Keys) {
  ('{"ops":[' + ($lg[$lgK] -join ',') + ']}') | Set-Content -Encoding ascii "$T\$lgK.json"
  if ($lgK -ne 'lg7c') { $sLg += @('_.ERASE', 'ALL', '') }
  $sLg += @('PCCC_SPEC', "$T\$lgK.json")
}
(($sLg + @('_.QUIT', '_Y')) -join "`r`n") | Set-Content -Encoding ascii "$T\kblg.scr"
$plg = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kblg.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kblg.out.txt"
if (-not $plg.WaitForExit(240000)) { Stop-Process -Id $plg.Id -Force; throw "accoreconsole qua 4 phut (review 4 no A lang gieng): $T\kblg.out.txt" }
foreach ($lgC in @(@('lg7c', '63.93@100,-5000,3901,11900', 'K7C tuong dau xa hanh lang la doi tuong rieng'), @('lg7a', '63.93@100,-5000,3901,11900', 'K7A vong nhan nho chu HANH LANG ngoai khung'),
    @('lgn2', '400.4@0,0,20200,20000', 'N2 phong ke cat cut, NhapDaiMo'), @('lgn3', '400@0,0,20000,20000', 'N3 chu HANH LANG ngoai khung, NhapDaiMo'))) {
  $klg = DocKq $lgC[0]
  $mlg = @(if ($klg) { @($klg.vung_tu_dong) | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" } })
  Kiem ($klg -and $klg.ok -eq $true -and $mlg.Count -eq 2 -and $mlg[0] -eq $lgC[1] -and $mlg[1] -eq $mlg[0]) `
    "No moc A review 4 ($($lgC[2])): thieu hop xet mat goc ben kia moi cau, y het co hop $($lgC[1]) (m2=$($mlg -join ' | '))"
}
# 21/12 no moc A canh bao (nguoi dung chon cach (1)): thieu "hop" ma khung tu dat (lan dung cuoi) con loc doi tuong => vung dau cua op kem "canh_bao"
# (+ dong lenh PCCC_SPEC), m2 / hop / ok khong doi. Phong 10 x 10 m: (c) chua co gi ngoai khung => khong canh bao; them tuong cach 200 m => (a) canh bao
# "+- 30 m, 1 doi tuong"; (b) co "hop" => khong canh bao. Ca 3 cung 96,04 m2.
$cbV = '{"op":"vung_tu_dong","p":[[5000,5000]],"cach":"khoi"}'
('{"ops":[{"op":"tuong","p":[[0,0],[10000,0],[10000,10000],[0,10000]],"kin":true},' + $cbV + ',{"op":"tuong","p":[[200000,0],[210000,0]]},' + $cbV +
 ',{"op":"vung_tu_dong","p":[[5000,5000]],"cach":"khoi","hop":[-1000,-1000,11000,11000]}]}') | Set-Content -Encoding ascii "$T\kccb.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kccb.dwg`"", 'PCCC_SPEC', "$T\kccb.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkccb.scr"
$pcb = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkccb.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkccb.out.txt"
if (-not $pcb.WaitForExit(180000)) { Stop-Process -Id $pcb.Id -Force; throw "accoreconsole qua 3 phut (no moc A canh bao): $T\kbkccb.out.txt" }
$kcb = DocKq 'kccb'
$vcb = @(if ($kcb) { @($kcb.vung_tu_dong) })
$mcb = @($vcb | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" })
$cbMong = [regex]::Unescape('thi\u1ebfu "hop": khung t\u1ef1 \u0111\u1eb7t \u00b1 30 m quanh c\u00e1c \u0111i\u1ec3m, 1 \u0111\u1ed1i t\u01b0\u1ee3ng ngo\u00e0i khung kh\u00f4ng \u0111\u01b0\u1ee3c \u0111\u1ecdc, m\u00b2 c\u00f3 th\u1ec3 l\u1ec7ch; truy\u1ec1n "hop" = khung t\u1edd / t\u1ea7ng \u0111\u1ec3 ch\u1eafc ch\u1eafn')
$ocb = DocRa 'kbkccb'
$okCb = $kcb -and $kcb.ok -eq $true -and $mcb.Count -eq 3 -and @($mcb | Where-Object { $_ -eq '96.04@100,100,9900,9900' }).Count -eq 3
Kiem ($okCb -and $vcb[1].canh_bao -ceq $cbMong -and ([regex]::Matches($ocb, '\[TKPCCC\] canh_bao vung_tu_dong: ')).Count -eq 1) `
  "No moc A canh bao (a): thieu hop, tuong ngoai khung +- 30 m => canh bao, m2 giu 96,04 (m2=$($mcb -join ' | '); canh_bao=$($vcb | ForEach-Object { $_.canh_bao }))"
Kiem ($okCb -and $null -eq $vcb[2].canh_bao) "No moc A canh bao (b): co hop => khong canh bao (canh_bao=$(if ($vcb.Count -gt 2) { $vcb[2].canh_bao }))"
Kiem ($okCb -and $null -eq $vcb[0].canh_bao) "No moc A canh bao (c): thieu hop, khong gi ngoai khung => khong canh bao (canh_bao=$(if ($vcb.Count -gt 0) { $vcb[0].canh_bao }))"
# (d) 22/12: MOT op HAI diem o hai phong (10 x 10 va 6 x 10 m chung vach), tuong ngoai khung => canh_bao chi o vung DAU cua op, dong lenh in 1 lan
# ((a)-(c) deu op mot diem: bo "i == 0 &&" o NhanVung.cs van DAT). Goi rieng vi (a) dem dong canh_bao cua ca lan chay kccb.
('{"ops":[{"op":"tuong","p":[[0,0],[16000,0],[16000,10000],[0,10000]],"kin":true},{"op":"tuong","p":[[10000,100],[10000,9900]]},' +
 '{"op":"tuong","p":[[200000,0],[210000,0]]},{"op":"vung_tu_dong","p":[[5000,5000],[13000,5000]],"cach":"khoi"}]}') | Set-Content -Encoding ascii "$T\kccd.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\kccd.dwg`"", 'PCCC_SPEC', "$T\kccd.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbkccd.scr"
$pcd = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbkccd.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbkccd.out.txt"
if (-not $pcd.WaitForExit(180000)) { Stop-Process -Id $pcd.Id -Force; throw "accoreconsole qua 3 phut (no moc A canh bao (d)): $T\kbkccd.out.txt" }
$kcd = DocKq 'kccd'
$vcd = @(if ($kcd) { @($kcd.vung_tu_dong) })
$mcd = @($vcd | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" }) -join ' | '
$ocd = DocRa 'kbkccd'
$ncd = ([regex]::Matches($ocd, '\[TKPCCC\] canh_bao vung_tu_dong: ')).Count
Kiem ($kcd -and $kcd.ok -eq $true -and $mcd -eq '96.04@100,100,9900,9900 | 56.84@10100,100,15900,9900' -and $vcd[0].canh_bao -ceq $cbMong -and $null -eq $vcd[1].canh_bao -and $ncd -eq 1) `
  "No moc A canh bao (d): mot op hai diem => canh bao chi o vung dau, dong lenh in 1 lan (m2=$mcd; so vung co canh_bao=$(@($vcd | Where-Object { $_.canh_bao }).Count); so dong lenh=$ncd)"
# 19/12 no moc A (f) 4: moi ca bat dung mot diem sua cua moc A (da thu: bo diem sua tren ban chep ma thi ca LOI, 12_KET_QUA\KHOI_CUNG_12_12\no_A2).
# (a') loc TRONG block (KhoiCung DocKhoi, sau > 0): phong 10 x 10 m trong block B1, B1 + net xa 2 km trong block B2 (mot doi tuong cap ngoai trum khung).
#      Diem cach phong 400 m: co loc thi khung +- 30..240 m bo phong + net xa (NgoaiKhung > 0) nen loi ghi "240 m quanh ... hop"; khong loc thi khung
#      +- 30 m doc het B2, NgoaiKhung = 0, loi khong co duoi do. (c') PCCC_DIENTICH tu khoa Vung: ranh len PCCC_VUNG (khong co tu khoa: PCCC_DIEN_TICH).
$fMs = "$T\nkms.txt" -replace '\\', '/'
$ghiMs = "(progn (setq f (open `"$fMs`" `"a`")) (write-line (strcat (itoa (getvar `"MILLISECS`")) `" `" (itoa (sslength (ssget `"X`")))) f) (close f) (princ))"
('{"ops":[{"op":"tuong","p":[[-100,0],[10100,0]]},{"op":"tuong","p":[[-100,10000],[10100,10000]]},{"op":"tuong","p":[[0,100],[0,9900]]},' +
 '{"op":"tuong","p":[[10000,100],[10000,9900]]}]}') | Set-Content -Encoding ascii "$T\nkt.json"
# diem xa chay TRUOC: vung KC_A cua diem trong phong la doi tuong cap ngoai ngoai khung, se lam NgoaiKhung > 0 du khong loc trong block
'{"ops":[{"op":"vung_tu_dong","p":[[400000,5000]],"cach":"khoi","l":"KC_A"},{"op":"vung_tu_dong","p":[[5000,5000]],"cach":"khoi","l":"KC_A"},{"op":"doc","gi":"vung","l":"KC_A"}]}' | Set-Content -Encoding ascii "$T\nkb.json"
'{"ops":[{"op":"doc","gi":"vung","l":"PCCC_VUNG"}]}' | Set-Content -Encoding ascii "$T\nkv.json"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\nkb.dwg`"", 'PCCC_SPEC', "$T\nkt.json",
  '(progn (command "_.-BLOCK" "B1" "0,0" "ALL" "") (entmake (quote ((0 . "INSERT") (2 . "B1") (10 0.0 0.0 0.0)))) (entmake (quote ((0 . "LINE") (10 2000000.0 0.0 0.0) (11 2000000.0 10000.0 0.0)))) (command "_.-BLOCK" "B2" "0,0" "ALL" "") (entmake (quote ((0 . "INSERT") (2 . "B2") (10 0.0 0.0 0.0)))) (princ))',
  $ghiMs, 'PCCC_SPEC', "$T\nkb.json", 'PCCC_DIENTICH', 'Vung', '5000,5000', '', 'PCCC_SPEC', "$T\nkv.json", '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbnkb.scr"
$pnk = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbnkb.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbnkb.out.txt"
if (-not $pnk.WaitForExit(180000)) { Stop-Process -Id $pnk.Id -Force; $pnk.WaitForExit() }
$knb = DocKq 'nkb'; $knv = DocKq 'nkv'
$mnb = @(if ($knb) { @($knb.vung_tu_dong) | ForEach-Object { "$($_.m2)@$($_.hop -join ',')" } })
$lnb = @(if ($knb) { @($knb.loi) })
$dnk = @(if (Test-Path "$T\nkms.txt") { Get-Content "$T\nkms.txt" })
Kiem ($knb -and $dnk.Count -eq 1 -and $dnk[0] -match ' 1$' -and $mnb.Count -eq 1 -and $mnb[0] -eq '96.04@100,100,9900,9900' -and $lnb.Count -eq 1 -and $lnb[0].i -eq 0 -and $lnb[0].ly_do -match '240 m quanh .*"hop"') `
  "No moc A (f) 4 (a'): khoi cung loc trong block long (1 doi tuong cap ngoai $($dnk -join '/')): phong 96,04 m2; diem cach 400 m bao doc +- 240 m (m2=$($mnb -join ','); loi=$($lnb | ForEach-Object { $_.ly_do }))"
$vnv = @(if ($knv -and $knv.doc) { @($knv.doc[0].ds) | ForEach-Object { [double]$_.m2 } })
Kiem ($vnv.Count -eq 1 -and [Math]::Abs($vnv[0] - 96.04) -le 0.01) "No moc A (f) 4 (c'): PCCC_DIENTICH Vung (block long) ve 1 vung PCCC_VUNG 96,04 m2 (co: $($vnv -join ','))"
# (b') han gio dung o bo dem MOI trong ThuNet (Explode block de quy): block E6 = 10 x E5 = ... = 10^5 block E1 x 300 net (30 trieu net, layer PCCC_
#      nen khong thanh doan tuong; mot doi tuong cap ngoai). Diem dung cu chi o dau MatChon (~0,2-1,5 s sau khi bat dau) va sau vong Explode
#      (CacMat... khong chay khi khong co doan): han 3 s phai bao qua gio; bo bo dem ThuNet thi Explode het (~10 s / luot) roi xong KHONG qua gio. 10 trieu net thi Explode ~3,6 s, han 3 s roi vao duoi vong khong co diem dung (do 19/12): giu 30 trieu.
#      Khong dung han 0,05 s: diem cu dau MatChon da bat (do 19/12 bang ban chep in vet ngan xep).
Remove-Item "$T\nkms.txt" -ErrorAction SilentlyContinue
$lspK = '(progn (entmake (quote ((0 . "BLOCK") (2 . "E1") (70 . 0) (10 0.0 0.0 0.0)))) (setq i 0) (repeat 300 (entmake (list (quote (0 . "LINE")) (quote (8 . "PCCC_THU_NET")) (list 10 (* i 5.0) 0.0 0.0) (list 11 (* i 5.0) 100.0 0.0))) (setq i (1+ i))) (entmake (quote ((0 . "ENDBLK")))) ' +
  '(setq k 2 d 110.0) (repeat 5 (entmake (list (quote (0 . "BLOCK")) (cons 2 (strcat "E" (itoa k))) (quote (70 . 0)) (quote (10 0.0 0.0 0.0)))) (setq i 0) (repeat 10 (entmake (list (quote (0 . "INSERT")) (cons 2 (strcat "E" (itoa (1- k)))) (list 10 0.0 (* i d) 0.0))) (setq i (1+ i))) (entmake (quote ((0 . "ENDBLK")))) (setq k (1+ k) d (* d 11.0))) ' +
  '(entmake (quote ((0 . "INSERT") (2 . "E6") (10 0.0 0.0 0.0)))) (princ))'
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", $lspK, $ghiMs, 'PCCC_RAI', 'BC_KHOI', '', '', 'C', '-100,-100', '1000,30000000', '', '', $ghiMs, '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbnkh.scr"
$env:TKPCCC_HAN_RAI_GIAY = '3'
$pnh = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbnkh.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbnkh.out.txt"
Remove-Item Env:TKPCCC_HAN_RAI_GIAY
if (-not $pnh.WaitForExit(300000)) { Stop-Process -Id $pnh.Id -Force; $pnh.WaitForExit() }
$onh = DocRa 'kbnkh'
$dnh = @(if (Test-Path "$T\nkms.txt") { Get-Content "$T\nkms.txt" | ForEach-Object { , ($_ -split ' ') } })
$msNh = if ($dnh.Count -eq 2) { [int]$dnh[1][0] - [int]$dnh[0][0] } else { -1 }
Kiem ($onh -match 'qu. gi.: PCCC_RAI' -and $dnh.Count -eq 2 -and $dnh[0][1] -eq $dnh[1][1]) `
  "No moc A (f) 4 (b'): han 3 s dung giua vong Explode block long 6 cap (bo dem ThuNet), ban ve khong doi ($msNh ms, doi tuong $(($dnh | ForEach-Object { $_[1] }) -join ' / '))"
# (b'') review no A NEN SUA 4: diem dung MOI trong KhoiCung.cs (DocKhoi, ThemTuong2Net ...): cai_dat cach_vung = khoi, chon CHI 3 net TUONG (chu U) bang !ss;
#      3000 INSERT block E1 (1000 net lop 0) nam trong khung, khong duoc chon => ThuNet khong doc, chi DungNenKhoi doc. Han 2 s phai bao qua gio va xong
#      trong 60 s (do 19/12: ~4,4 s); bo 6 KiemEsc cua KhoiCung.cs tren ban chep thi chay > 120 s (12_KET_QUA\KHOI_CUNG_12_12\no_A3).
Remove-Item "$T\nkms.txt" -ErrorAction SilentlyContinue
$cdCu = if (Test-Path "$T\cai_dat.json") { [IO.File]::ReadAllText("$T\cai_dat.json") } else { $null }
'{"cach_vung":"khoi"}' | Set-Content -Encoding ascii "$T\cai_dat.json"
$lspU = '(progn (foreach s (quote (((0.0 0.0) (10000.0 0.0)) ((0.0 0.0) (0.0 10000.0)) ((10000.0 0.0) (10000.0 10000.0)))) (entmake (list (quote (0 . "LINE")) (quote (8 . "TUONG")) (cons 10 (car s)) (cons 11 (cadr s))))) ' +
  '(entmake (quote ((0 . "BLOCK") (2 . "E1") (70 . 0) (10 0.0 0.0 0.0)))) (setq i 0) (repeat 1000 (entmake (list (quote (0 . "LINE")) (quote (8 . "0")) (list 10 (+ 2000.0 i) 2000.0 0.0) (list 11 (+ 2000.0 i) 3000.0 0.0))) (setq i (1+ i))) (entmake (quote ((0 . "ENDBLK")))) ' +
  '(repeat 3000 (entmake (quote ((0 . "INSERT") (8 . "0") (2 . "E1") (10 0.0 0.0 0.0))))) (setq ss (ssget "X" (quote ((8 . "TUONG"))))) (princ))'
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", $lspU, $ghiMs, 'PCCC_RAI', 'BC_KHOI', '', '', '!ss', '', '', $ghiMs, '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbnku.scr"
$env:TKPCCC_HAN_RAI_GIAY = '2'
$pnu = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbnku.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbnku.out.txt"
Remove-Item Env:TKPCCC_HAN_RAI_GIAY
$xongNu = $pnu.WaitForExit(60000); if (-not $xongNu) { Stop-Process -Id $pnu.Id -Force; $pnu.WaitForExit() }
if ($null -eq $cdCu) { Remove-Item "$T\cai_dat.json" -ErrorAction SilentlyContinue } else { [IO.File]::WriteAllText("$T\cai_dat.json", $cdCu) }
$onu = DocRa 'kbnku'
$dnu = @(if (Test-Path "$T\nkms.txt") { Get-Content "$T\nkms.txt" | ForEach-Object { , ($_ -split ' ') } })
$msNu = if ($dnu.Count -eq 2) { [int]$dnu[1][0] - [int]$dnu[0][0] } else { -1 }
Kiem ($xongNu -and $onu -match 'qu. gi.: PCCC_RAI' -and $dnu.Count -eq 2 -and $dnu[0][1] -eq $dnu[1][1]) `
  "No moc A (f) 4 (b''): cach_vung = khoi, han 2 s dung trong DungNenKhoi (3 trieu net block khong chon), xong trong 60 s, ban ve khong doi ($msNu ms, doi tuong $(($dnu | ForEach-Object { $_[1] }) -join ' / '))"
# (d') PCCC_RAI chon > 25 000 doi tuong cap ngoai: tu choi ngay sau khi chon, khong treo, ban ve khong doi.
Remove-Item "$T\nkms.txt" -ErrorAction SilentlyContinue
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '(progn (setq i 0) (repeat 25001 (entmake (list (quote (0 . "POINT")) (list 10 (* (rem i 200) 50.0) (* (/ i 200) 50.0) 0.0))) (setq i (1+ i))) (princ))',
  $ghiMs, 'PCCC_RAI', 'BC_KHOI', '', '', 'ALL', '', $ghiMs, '_.QUIT', '_Y') -join "`r`n") | Set-Content -Encoding ascii "$T\kbnkd.scr"
$pnd = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbnkd.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbnkd.out.txt"
$xongNd = $pnd.WaitForExit(180000); if (-not $xongNd) { Stop-Process -Id $pnd.Id -Force; $pnd.WaitForExit() }
$ond = DocRa 'kbnkd'
$dnd = @(if (Test-Path "$T\nkms.txt") { Get-Content "$T\nkms.txt" | ForEach-Object { ($_ -split ' ')[1] } })
Kiem ($xongNd -and $ond -match '\[TKPCCC\] V\S+ng ch\S+n qu\S+ l\S+n \(> 25000' -and $ond -notmatch 'Esc = d' -and $dnd.Count -eq 2 -and $dnd[0] -eq '25001' -and $dnd[1] -eq '25001') `
  "No moc A (f) 4 (d'): PCCC_RAI chon 25 001 doi tuong => tu choi ngay sau khi chon, khong treo, ban ve khong doi ($($dnd -join ' / '))"
# W4 24/12 KHOI CUNG: cau gia, canh xien, nguong cua, go trong o X (nha pho tang lung, tang 1; khach san); dap an tinh tay (cau khep o mep tren vach: 5,5 x 2,65 - 0,75 x 0,1 = 14,5; o X tru go L ngoai: 16,975 - 1,3 x 3,45 = 12,49). Phan $dsW4: ten, x0, diem do / rai, vung, hinh.
function W4Net($p, $kin, $l = 'TUONG') { "{`"op`":`"net`",`"l`":`"$l`",$(if ($kin) { '"kin":true,' })`"p`":[$(($p | ForEach-Object { "[$($_[0]),$($_[1])]" }) -join ',')]}" }
# phong 6,0 / 6,2 x 3,5 goc phai duoi khoet hop ky thuat; tuong day WC x 6000..8200 tho qua tuong WC 0,2 m; $goc 0: nhanh doc co cua so sat goc; 1: khong nhanh doc (dau tuong cut)
function W4L($x, $goc) { "$(Hcn 'TUONG' ($x - 200) -200 ($x + 8500) 0),$(Hcn 'TUONG' ($x - 200) 3500 ($x + 8500) 3700),$(Hcn 'TUONG' ($x - 200) 0 $x 3500),$(Hcn 'TUONG' ($x + 8300) 0 ($x + 8500) 3500),$(Hcn 'TUONG' ($x + 6000) 1100 ($x + 8300) 1200),$(Hcn 'TUONG' ($x + 6200) 1200 ($x + 6300) 3500)" +
  $(if (-not $goc) { ",$(Hcn 'TUONG' ($x + 6000) 0 ($x + 6100) 500),$((0, 40, 65, 100 | ForEach-Object { W4Net @(@(($x + 6000 + $_), 500), @(($x + 6000 + $_), 1100)) $false '0' }) -join ',')" }) }
# phong 5,5 x 3,55, vach 0,75 m ngan chieu nghi thang o goc trai tren, cua chong chay (block W4C) noi dau vach voi tuong tren
function W4Cn($x) { "$(Hcn 'TUONG' ($x - 200) -200 ($x + 5700) 0),$(Hcn 'TUONG' ($x - 200) 3550 ($x + 5700) 3750),$(Hcn 'TUONG' ($x - 200) 0 $x 3550),$(Hcn 'TUONG' ($x + 5500) 0 ($x + 5700) 3550),$(Hcn 'TUONG' $x 2550 ($x + 750) 2650)" }
# phong 6 x 3,5 co cua ra hop ky thuat 2,2 x 1,1 (cua 0,8 m, mau tuong 100 x 100 duoi cua); $nguong: hai net nguong ngang o cua
function W4Ng($x, $nguong) { "$(Hcn 'TUONG' ($x - 200) -200 ($x + 8500) 0),$(Hcn 'TUONG' ($x - 200) 3500 ($x + 8500) 3700),$(Hcn 'TUONG' ($x - 200) 0 $x 3500),$(Hcn 'TUONG' ($x + 8300) 0 ($x + 8500) 3500),$(Hcn 'TUONG' ($x + 6000) 900 ($x + 6100) 3500),$(Hcn 'TUONG' ($x + 6100) 1100 ($x + 8300) 1200),$(Hcn 'TUONG' ($x + 6000) 0 ($x + 6100) 100)" +
  $(if ($nguong) { ",$(W4Net @(@(($x + 6000), 100), @(($x + 6000), 900)) $false '0'),$(W4Net @(@(($x + 6100), 100), @(($x + 6100), 900)) $false '0')" }) }
# o X 3,5 x 4,85 net khuat ve lech, go hai net chu L trong o; phong 4 x 5 ben canh
function W4X($x) { "$(PhongTc $x 3500 4850),$(PhongTc ($x + 5000) 4000 5000),$(W4Net @(@($x, 0), @(($x + 3500), 4850)) $false 'NETKHUAT'),$(W4Net @(@($x, 3350), @(($x + 3400), 0)) $false 'NETKHUAT'),$(W4Net @(@(($x + 1300), 0), @(($x + 1300), 3450), @($x, 3450)) $false '0'),$(W4Net @(@(($x + 1200), 0), @(($x + 1200), 3350), @($x, 3350)) $false '0')" }
# V1 24/12 bac thang ve bang o kin. W5T: phong 4 x 5, san trong, 11 o 1000 x 250 cach tuong 4,8 m; W5V: phong 6,4 x 2,9 ngan bang hai mau vach, moi mau 2 o 200 x 1000, cua 0,9 m; W5S: phong 8,6 x 1,9 co 3 vach 200 x 1000 tu tuong tren
function W5T($x) { "$(PhongTc $x 4000 5000),$((0..10 | ForEach-Object { Hcn '0' ($x + 9000) (1000 + 250 * $_) ($x + 10000) (1250 + 250 * $_) }) -join ',')" }
function W5V($x) { "$(PhongTc $x 6400 2900),$((@(3000, 0), @(3200, 0), @(3000, 1900), @(3200, 1900) | ForEach-Object { Hcn 'TUONG' ($x + $_[0]) $_[1] ($x + $_[0] + 200) ($_[1] + 1000) }) -join ',')" }
function W5S($x) { "$(PhongTc $x 8600 1900),$((2000, 4200, 6400 | ForEach-Object { Hcn 'TUONG' ($x + $_) 900 ($x + $_ + 200) 1900 }) -join ',')" }
# soat 24/12. W4Sanh: buong thang hai ve 1,9 m, chieu nghi 1,05 m, dau kia la sanh 1,9 x 2,7 m co cua (W4D) sang hai phong 4 x 6; W4Mot: phong 5 x 4, cua 0,9 m canh mot net + hai net nguong (W4E) ra o 1,2 x 2 khong chu
function W4Sanh($x) { "$(Hcn 'TUONG' ($x - 100) -100 $x 4700),$(Hcn 'TUONG' ($x - 100) 5500 $x 6100),$(Hcn 'TUONG' ($x + 1900) -100 ($x + 2000) 4700),$(Hcn 'TUONG' ($x + 1900) 5500 ($x + 2000) 6100),$(Hcn 'TUONG' $x -100 ($x + 1900) 0),$(Hcn 'TUONG' $x 6000 ($x + 1900) 6100),$(Hcn 'TUONG' ($x - 4300) -200 ($x - 4100) 6200),$(Hcn 'TUONG' ($x - 4100) -200 ($x - 100) 0)," +
  "$(Hcn 'TUONG' ($x - 4100) 6000 ($x - 100) 6200),$(Hcn 'TUONG' ($x + 6000) -200 ($x + 6200) 6200),$(Hcn 'TUONG' ($x + 2000) -200 ($x + 6000) 0),$(Hcn 'TUONG' ($x + 2000) 6000 ($x + 6000) 6200),$(MhHaiVe $x 1900 1050 9 250),$(NetOx $x 3300 ($x + 1900) 3300)" }
function W4Mot($x) { "$(Hcn 'TUONG' ($x - 200) -200 ($x + 6500) 0),$(Hcn 'TUONG' ($x - 200) 4000 ($x + 6500) 4200),$(Hcn 'TUONG' ($x - 200) 0 $x 4000),$(Hcn 'TUONG' ($x + 6300) 0 ($x + 6500) 4000),$(Hcn 'TUONG' ($x + 1200) 0 ($x + 1300) 500),$(Hcn 'TUONG' ($x + 1200) 1400 ($x + 1300) 4000),$(Hcn 'TUONG' $x 2000 ($x + 1200) 2100)" }
$dsW4 = @(
  @('dau tuong cut sat cua so nhanh doc la goc chu L: mot vung, khong nuot hop ky thuat sau cua so (OGocDac + khoiO, LaCuaSo)', 0, '3000,2500', '21.46', (W4L 0 $false)),
  @('am: dau tuong cut khong co nhanh doc van khep, hai vung', 20000, '3000,2500', '14.26', (W4L 20000 $true)),
  @('vach chieu nghi canh cua khong ma, cua ve net nguong: mot vung, tru chieu nghi (GomDuongCua, OGocDac + duong cua)', 40000, '3000,1000', '18.78', (W4Cn 40000)),
  @('am: vach do khong co cua van khep, hai vung', 60000, '3000,1000', '14.5', (W4Cn 60000)),
  @('hatch hai vong ghep, dau tuong ve 3 luot xuoi 2 nguoc: khong sinh canh xien (HopVongCham)', 80000, '1500,1500', '9', "$(Hcn 'TUONG' 79900 3000 83100 3100),$(Hcn 'TUONG' 83000 -100 83100 3000),$(Hcn 'TUONG' 79900 2151 80000 3000)"),
  @('hai net nguong ngang o cua khong phai tuong: khong nuot hop ky thuat (ThemTuong2Net)', 100000, '3000,2500', '21', (W4Ng 100000 $true)),
  @('am: cung hinh, khong ve net nguong', 120000, '3000,2500', '21', (W4Ng 120000 $false)),
  @('go hai net vat qua dau X net khuat: ca o khong vung (MatQuaX)', 140000, '', '20', (W4X 140000)),
  @('am: go do co cua la vach that, giu vung', 160000, '', '12.49 | 20', (W4X 160000)),
  @('V1 thang ngoai nha ve 11 o kin 1000 x 250 ke canh dai: bac thang, khong bac cau qua san toi tuong (OBac)', 180000, '', '20', (W5T 180000)),
  @('V1 am: chi 2 o ke nhau (vach day 400) hai ben cua van bac cau, hai phong', 200000, '1500,1400', '8.7', (W5V 200000)),
  @('V1 am: 3 vach bang nhau song song, khong ke nhau, van bac cau, bon phong (o 2 x 1,9 + dai o mo 0,2 x 0,9)', 220000, '3000,900', '3.98', (W5S 220000)),
  @('am: sanh 1,9 x 2,7 m co cua hai phong, thang hang voi thang hai ve: giu vung, tru ca hai ve lan chieu nghi 1,9 x 2,95 (BuongHaiVe, tung dau)', 240000, '', '5.6 | 24 | 24', (W4Sanh 245000)),
  @('am: cua canh mot net, hai net nguong cach 100: khong doan nguoc, phong khong nuot o sau cua (GomDuongCua)', 260000, '', '20', (W4Mot 260000)))
$opW4 = $dsW4 | ForEach-Object { $h = "[$($_[1] - 1500),-1500,$($_[1] + 13000),6500]"
  if ($_[2]) { $q = $_[2] -split ','; "{`"op`":`"vung_tu_dong`",`"p`":[[$($_[1] + [int]$q[0]),$($q[1])]],`"cach`":`"khoi`",`"hop`":$h,`"l`":`"W4`"}" }
  else { "{`"op`":`"rai_phong`",`"ma`":`"BC_KHOI`",`"hop`":$h,`"chi_vung`":true,`"cach`":`"khoi`"},{`"op`":`"doc`",`"gi`":`"vung`",`"l`":`"PCCC_VUNG`",`"hop`":$h}" } }
"{`"ops`":[$((@($dsW4 | ForEach-Object { $_[4] }) + @($opW4)) -join ',')]}" | Set-Content -Encoding ascii "$T\w4.json"
# block cua: ban le (0,0), canh hai net doc +x, cung toi vi tri dong (0,-r); W4C them mot net nguong o vi tri dong
$blkW4 = foreach ($b in @(@('W4C', 900, $true), @('W4D', 800, $false))) { $r = $b[1]
  "(entmake (quote ((0 . `"BLOCK`") (2 . `"$($b[0])`") (70 . 0) (10 0.0 0.0 0.0))))"
  "(entmake (quote ((0 . `"LINE`") (8 . `"CUA`") (10 0.0 0.0 0.0) (11 $r.0 0.0 0.0))))"
  "(entmake (quote ((0 . `"LINE`") (8 . `"CUA`") (10 0.0 -40.0 0.0) (11 $r.0 -40.0 0.0))))"
  "(entmake (quote ((0 . `"ARC`") (8 . `"CUA`") (10 0.0 0.0 0.0) (40 . $r.0) (50 . 4.71238898) (51 . 0.0))))"
  if ($b[2]) { "(entmake (quote ((0 . `"LINE`") (8 . `"CUA`") (10 0.0 0.0 0.0) (11 0.0 -$r.0 0.0))))" }
  '(entmake (quote ((0 . "ENDBLK"))))' }
# W4E: canh mot net +x, hai net nguong x = 0 va -100
$blkW4 += '(entmake (quote ((0 . "BLOCK") (2 . "W4E") (70 . 0) (10 0.0 0.0 0.0))))', '(entmake (quote ((0 . "LINE") (8 . "CUA") (10 0.0 0.0 0.0) (11 900.0 0.0 0.0))))', '(entmake (quote ((0 . "LINE") (8 . "CUA") (10 0.0 0.0 0.0) (11 0.0 -900.0 0.0))))',
  '(entmake (quote ((0 . "LINE") (8 . "CUA") (10 -100.0 0.0 0.0) (11 -100.0 -900.0 0.0))))', '(entmake (quote ((0 . "ARC") (8 . "CUA") (10 0.0 0.0 0.0) (40 . 900.0) (50 . 4.71238898) (51 . 0.0))))', '(entmake (quote ((0 . "ENDBLK"))))'
$blkW4 += foreach ($c in @(@('W4C', 40750, 3550), @('W4D', 106100, 900), @('W4D', 126100, 900), @('W4D', 161300, 2000), @('W4D', 245000, 5500), @('W4D', 247000, 5500), @('W4E', 261300, 1400))) { "(entmake (quote ((0 . `"INSERT`") (2 . `"$($c[0])`") (8 . `"CUA`") (10 $($c[1]).0 $($c[2]).0 0.0))))" }
# hatch day + tuong trai 100 (vong 1 chu L, vong 2 tho dau ve di ve nhieu luot, lech 0,02 mm; diem dau vong 1 o goc phai: vong ho thi khep cheo qua phong)
$vongW4 = @(@(83000, -100), @(83000, 0), @(80000, 0), @(80000, 300), @(79900, 300), @(79900, 0), @(78400, 0), @(78400, -100)),
  @(@(80000.13, 2150), @(79900.15, 2150.02), @(80000.02, 2150.02), @(80000.02, 2150.37), @(79900.15, 2150.37), @(79900.15, 2150.02), @(80000.02, 2150), @(80000.02, 2150.02), @(79900.15, 2150.02), @(79900, 300), @(80000, 300))
$blkW4 += "(entmake (quote ((0 . `"HATCH`") (100 . `"AcDbEntity`") (8 . `"TUONG`") (100 . `"AcDbHatch`") (10 0.0 0.0 0.0) (210 0.0 0.0 1.0) (2 . `"SOLID`") (70 . 1) (71 . 0) (91 . 2) $((0, 1 | ForEach-Object { $v = $vongW4[$_]
  "(92 . 3) (72 . 0) (73 . 1) (93 . $($v.Count)) $(($v | ForEach-Object { '(10 {0:0.00} {1:0.00} 0.0)' -f $_[0], $_[1] }) -join ' ') (97 . 0)" }) -join ' ') (75 . 1) (76 . 1) (98 . 1) (10 0.0 0.0 0.0))))"
(@('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", '_.SAVEAS', '2018', "`"$T\w4.dwg`"", 'OSMODE', '0', '-LAYER', 'M', 'NETKHUAT', 'L', 'HIDDEN', '', '') + $blkW4 + @('PCCC_SPEC', "$T\w4.json", '_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$T\kbw4.scr"
$pw4 = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kbw4.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kbw4.out.txt"
if (-not $pw4.WaitForExit(60000)) { Stop-Process -Id $pw4.Id -Force; $pw4.WaitForExit() }
$kw4 = DocKq 'w4'; $iD = 0
foreach ($c in $dsW4) {
  $m = if (-not $kw4) { 'khong co kq' } elseif ($c[2]) { "$(@($kw4.vung_tu_dong | Where-Object { $_.hop[0] -ge $c[1] - 1500 -and $_.hop[2] -le $c[1] + 13000 })[0].m2)" } else { @(@($kw4.doc)[$iD].ds | Where-Object { $_ } | ForEach-Object { [double]$_.m2 } | Sort-Object) -join ' | ' }
  if (-not $c[2]) { $iD++ }
  Kiem ($kw4 -and $m -eq $c[3]) "Khoi cung W4, $($c[0]): $($c[3]) (co: $m)" }
# E-f: thoi gian doan don vi (dem cua co canh, mot lan moi ban ve) tren ban ve that (TESTVUNGBCHAY, nha pho: INSUNITS 1 nen co dong bao kem so ms)
if ($tvb -and (Test-Path "$T\kbtv.out.txt")) { $msDv += @([regex]::Matches((DocRa 'kbtv'), 'cua co canh mm:\d+, (\d+) ms') | ForEach-Object { [int]$_.Groups[1].Value }) }
if ($msDv.Count -gt 0) { Kiem (($msDv | Measure-Object -Maximum).Maximum -lt 500) "E-f don vi: dem cua co canh tren ban ve that $($msDv -join ' / ') ms (< 500 ms)" }

# chay_spec.ps1: -Dwg tuong doi tinh theo thu muc hien tai cua PowerShell; thu muc co dau (chu a huyen) va dau cach.
$tmVN = "$T\Nh$([char]0xE0) A"
New-Item -ItemType Directory $tmVN | Out-Null
'{"ops":[{"op":"tron","l":"X","c":[0,0],"r":100}]}' | Set-Content -Encoding ascii "$tmVN\s1.json"
'{"ops":[{"op":"doc","gi":"layer","l":"X"}]}' | Set-Content -Encoding ascii "$tmVN\s2.json"
$env:TKPCCC_CAD_DLL = "$T\TKPCCC.Cad.dll"
Push-Location $tmVN
try {
  & "$GOC\07_CAD\.claude\skills\tkpccc-ve-cad\scripts\chay_spec.ps1" -Spec 's1.json' -Dwg 'ban ve.dwg' | Out-Null
  & "$GOC\07_CAD\.claude\skills\tkpccc-ve-cad\scripts\chay_spec.ps1" -Spec 's2.json' -Dwg 'ban ve.dwg' | Out-Null
} catch { "chay_spec.ps1 loi: $_" } finally { Pop-Location; Remove-Item Env:\TKPCCC_CAD_DLL }
$kc2 = if (Test-Path -LiteralPath "$tmVN\s2.kq.json") { Get-Content -Raw -Encoding UTF8 -LiteralPath "$tmVN\s2.kq.json" | ConvertFrom-Json }
Kiem ((Test-Path -LiteralPath "$tmVN\ban ve.dwg") -and $kc2 -and $kc2.ok -eq $true -and $kc2.doc[0].ds[0].l -eq 'X' -and $kc2.doc[0].ds[0].n -eq 1) `
  'chay_spec.ps1: DWG tuong doi theo $PWD, thu muc co dau: lan 1 tao ban ve, lan 2 mo lai dung ban ve do'
# 19_TINH_TOAN_PCCC (KE_HOACH_THUY_LUC 9.2 muc 4): ca phep tinh thuan (exe ngoai AutoCAD) + ca lenh PCCC_TT_* trong accoreconsole + trang giao dien tren desktop an; in dong LOI cua chung.
foreach ($s in 'thu_tinh_toan.ps1', 'thu_cad_tinh.ps1', 'thu_trang.ps1') {
  $o = @(& powershell -NoProfile -ExecutionPolicy Bypass -File "$GOC\07_CAD\19_TINH_TOAN_PCCC\04_KIEM_THU_TINH\$s")
  $ma = $LASTEXITCODE
  $o | Where-Object { "$_" -match '^(LOI|CO LOI)' }
  Kiem ($ma -eq 0) "19_TINH_TOAN_PCCC ${s}: $(@($o | Where-Object { "$_" -match '^(TAT CA DAT|CO \d+ LOI|CO LOI)' })[-1])"
}
# 07_BOC_KHOI_LUONG: loi thuan, ca lenh trong accoreconsole (dung DLL vua dich), cua so tren desktop an.
$KL = "$GOC\07_CAD\09_PCCC\07_BOC_KHOI_LUONG\04_KIEM_THU"
foreach ($s in 'thu_kl_thuan.ps1', 'thu_kl.ps1', 'thu_kl_mau.ps1', 'thu_kl_trang.ps1') {
  $them = if ($s -in 'thu_kl.ps1', 'thu_kl_mau.ps1') { '-Dll', $T } else { @() }
  $o = @(& powershell -NoProfile -ExecutionPolicy Bypass -File "$KL\$s" @them)
  $ma = $LASTEXITCODE
  $o | Where-Object { "$_" -match '^(LOI|CO LOI)' }
  Kiem ($ma -eq 0) "07_BOC_KHOI_LUONG ${s}: $(@($o | Where-Object { "$_" -match '^(TAT CA DAT|CO \d+ LOI|CO LOI)' })[-1])"
}
# Trang Cai dat (luoi layer), trang Bao chay (o chon day): ma that tren desktop an.
$o = @(& powershell -NoProfile -ExecutionPolicy Bypass -File "$PSScriptRoot\thu_trang_cai_dat.ps1")
$ma = $LASTEXITCODE
$o | Where-Object { "$_" -match '^(LOI|CO LOI)' }
Kiem ($ma -eq 0) "trang Cai dat, Bao chay: $(@($o | Where-Object { "$_" -match '^(TAT CA DAT|CO \d+ LOI|CO LOI)' })[-1])"
# Ca rieng tung thao tac (chay le: -Chi <ten>).
foreach ($f in Get-ChildItem "$PSScriptRoot\ca_*.ps1") { . $f.FullName }
"Thu muc thu: $T"
Stop-Process -Id $canh.Id -Force -ErrorAction SilentlyContinue
if (Test-Path "$T\canh_may.txt") { Get-Content "$T\canh_may.txt" | ForEach-Object { "LOI   canh_may tat ca bi ket: $_"; $loi++ } }
Remove-Item Env:TKPCCC_RAI_MOT_BUOC -ErrorAction SilentlyContinue
if ($boQua) { "BO QUA $boQua ca (khong co Python)" }
if ($loi) { exit 1 } else { 'TAT CA DAT' }
