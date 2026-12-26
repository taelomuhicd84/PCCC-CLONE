# Kiem thu cai_dat.bat + cai_dat.ps1 tren NHA GIA (%APPDATA% gia, du an gia co chu Viet trong duong dan): khong dung toi plugin AutoCAD dang dung.
# Google Drive duoc gia bang luong user.drive.id tren cai_dat.bat; setx, reg, tasklist la exe gia ghi lai doi so: khong sua bien moi truong that.
# Chay (khoang 30 giay): powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\thu_cai_dat.ps1     (file chi dung chu ASCII)
$ErrorActionPreference = 'Stop'
$BAT = Split-Path -Parent $PSScriptRoot
$T = Join-Path $env:TEMP ('tkpccc_cai_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
$DA = "$T\D" + [char]0x1EF1 + ' ' + [char]0xE1 + 'n 1\07_CAD'; $DA2 = "$T\cay_thu\07_CAD"
$PLG = "$T\nha\Autodesk\ApplicationPlugins"
$BA = 'TKPCCC.bundle', 'TKPCCC_BotChat.bundle', 'TKPCCC_YouTube.bundle'
$C = 'TKPCCC.bundle\Contents'; $DLL = "$C\TKPCCC.Cad.dll"; $B3 = "$C\tinh_toan\03\bang.json"
New-Item -ItemType Directory "$T\gia", "$T\nha" | Out-Null
'class G { static void Main(string[] a) { System.IO.File.AppendAllText(System.AppDomain.CurrentDomain.BaseDirectory + "goi.txt", string.Join("|", a) + "\r\n"); System.Console.Write(System.Environment.GetEnvironmentVariable("TKPCCC_GIA_IN")); } }' | Set-Content "$T\gia\g.cs"
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo "/out:$T\gia\setx.exe" "$T\gia\g.cs"
if ($LASTEXITCODE) { throw 'Bien dich exe gia loi' }
foreach ($g in 'reg', 'tasklist') { Copy-Item "$T\gia\setx.exe" "$T\gia\$g.exe" }
# Nhu phan mem diet virus: mo file ngay khi no vua hien ra, khong cho doi ten.
'using System.IO; class K { static void Main(string[] a) { while (true) try { using (File.Open(a[0], FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) System.Threading.Thread.Sleep(20000); return; } catch (IOException) { } } }' | Set-Content "$T\gia\k.cs"
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo "/out:$T\gia\giu.exe" "$T\gia\k.cs"
$env:PATH = "$T\gia;$env:PATH"; $env:APPDATA = "$T\nha"

$loi = 0
function Kiem($dk, $ten) { if ($dk) { "DAT   $ten" } else { "LOI   $ten"; $script:loi++ } }
function Ghi($f, $chu) { New-Item -ItemType Directory -Force (Split-Path $f) | Out-Null; [IO.File]::WriteAllText($f, $chu) }
function Doc($f) { if (Test-Path -LiteralPath $f) { [IO.File]::ReadAllText($f) } else { '' } }
function LaLienKet($b) { (Test-Path -LiteralPath "$PLG\$b") -and [bool]((Get-Item -LiteralPath "$PLG\$b" -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) }
function LaBanChep($b) { (Test-Path -LiteralPath "$PLG\$b\Contents") -and -not (LaLienKet $b) }
function CoDau($f) { [bool](Get-Item -LiteralPath $f -Stream Zone.Identifier -ErrorAction SilentlyContinue) }
# Nhu mot lan build: ba goi, noi dung file mang $chu; $gd = du an nam tren Google Drive. DLL vua build chua co dau Internet (Drive gan sau).
function Dung($cad, $chu, [bool]$gd) {
  Copy-Item "$BAT\cai_dat.*" (New-Item -ItemType Directory -Force $cad)
  Remove-Item -LiteralPath "$cad\cai_dat.bat" -Stream user.drive.id -ErrorAction SilentlyContinue
  if ($gd) { Set-Content -LiteralPath "$cad\cai_dat.bat" -Stream user.drive.id -Value 'local-1' }
  Ghi "$(Split-Path $cad)\03_DU_LIEU\vat_tu.json" '{}'
  foreach ($b in $BA) {
    Ghi "$cad\$b\PackageContents.xml" '<goi/>'
    $f = "$cad\$b\Contents\$($b -replace '\.bundle$' -replace '^TKPCCC$', 'TKPCCC.Cad' -replace '_', '.').dll"
    if (Test-Path $f) { Remove-Item $f }
    Ghi $f "$b $chu"
  }
  Ghi "$cad\$B3" "bang $chu"; Ghi "$cad\$C\block_alias.json" "gan $chu"
}
# Cua so rieng, bang ma 437: nhu nguoi dung bam dup file .bat.
function Cai($cad, $doiSo) {
  $p = Start-Process cmd.exe "/c chcp 437 >nul & `"$cad\cai_dat.bat`" $doiSo" -WindowStyle Hidden -Wait -PassThru -RedirectStandardOutput "$T\ra.txt" -RedirectStandardError "$T\loi.txt"
  @{ ma = $p.ExitCode; ra = (Doc "$T\ra.txt") + (Doc "$T\loi.txt") }
}

"--- du an tren o thuong: lien ket nhu truoc"
Dung $DA 'ban 1' $false
$r = Cai $DA
Kiem ($r.ma -eq 0 -and @($BA | Where-Object { LaLienKet $_ }).Count -eq 3 -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle ban 1') 'cai: ba lien ket ve du an'
Kiem ((Doc "$DA\$C\nguon_vat_tu.txt").Trim() -eq "$DA\..\03_DU_LIEU\vat_tu.json") 'nguon_vat_tu.txt giu dung chu Viet du chay tu cua so bang ma 437'
Dung $DA2 'cay thu' $false
$r = Cai $DA2 '/lai'
Kiem ((Doc "$PLG\$DLL") -eq 'TKPCCC.bundle cay thu') '/lai: lien ket cu tro ve cho vua build'
Kiem ((Doc "$T\gia\goi.txt").Trim() -eq "TKPCCC_DLL|$DA\$DLL") 'TKPCCC_DLL tro DLL cua du an; /lai khong doi bien nay'
$r = Cai $DA2 '/go'
Kiem ($r.ma -eq 0 -and -not (Get-ChildItem $PLG) -and (Doc "$DA2\$DLL") -and (Doc "$T\gia\goi.txt") -match 'delete\|HKCU\\Environment\|/v\|TKPCCC_DLL') '/go: go lien ket va bien, file trong du an con nguyen'
Copy-Item "$DA\TKPCCC.bundle" $PLG -Recurse; Ghi "$PLG\$DLL" 'nguoi dung tu chep'
$r = Cai $DA '/lai'; $r = Cai $DA; $r = Cai $DA '/go'
Kiem ((LaBanChep 'TKPCCC.bundle') -and (Doc "$PLG\$DLL") -eq 'nguoi dung tu chep') 'thu muc that nguoi dung tu chep: giu nguyen'
Remove-Item "$PLG\TKPCCC.bundle" -Recurse -Force

"--- du an tren Google Drive: chep thay cho lien ket"
Dung $DA 'ban 1' $true
Set-Content -LiteralPath "$DA\$DLL" -Stream Zone.Identifier -Value '[ZoneTransfer]', 'ZoneId=3'
Ghi "$DA\$C\phim_tat.txt" 'BC1=PCCC_BOTRI'
$r = Cai $DA '/lai'
Kiem ($r.ma -eq 0 -and -not (Get-ChildItem $PLG)) '/lai khi chua cai goi nao: khong cai them'
cmd /c mklink /J "$PLG\TKPCCC.bundle" "$DA\TKPCCC.bundle" | Out-Null
$r = Cai $DA '/lai'
Kiem ($r.ma -eq 0 -and (LaBanChep 'TKPCCC.bundle') -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle ban 1' -and -not (CoDau "$PLG\$DLL")) '/lai: lien ket cu thanh ban chep, DLL het dau Internet'
Kiem ((CoDau "$DA\$DLL") -and (Doc "$DA\$DLL") -eq 'TKPCCC.bundle ban 1' -and @(Get-ChildItem $PLG).Count -eq 1) 'goi trong du an con nguyen, hai goi chua cai van chua cai'
Kiem ((Doc "$PLG\$B3") -eq 'bang ban 1' -and (Doc "$PLG\$C\phim_tat.txt") -eq 'BC1=PCCC_BOTRI') 'chep ca thu muc con va phim tat dang co'
Kiem ((Get-ChildItem "$PLG\TKPCCC.bundle" -Recurse -File | Sort-Object CreationTimeUtc)[0].Name -eq 'nguon_vat_tu.txt') 'chep nguon_vat_tu.txt truoc het: dut giua chung thi lan sau chep not'

# Nguoi dung doi phim tat, plugin ve lai anh, ghi block_alias.json vao ban chep (luc Drive chua chay); build ban 2 trong luc AutoCAD dang mo giu DLL
# (doc va doi ten duoc, ghi de khong duoc). DLL ban 2 chua co dau Internet.
Ghi "$PLG\$C\phim_tat.txt" 'RR=PCCC_RAI'; Ghi "$PLG\$C\anh_block\BC.png" 'anh plugin moi ve'; Ghi "$DA\$C\anh_block\BC.png" 'anh cu'; Ghi "$PLG\$C\block_alias.json" 'nguoi dung gan'
Dung $DA 'ban 2' $true
Ghi "$DA\$C\TKPCCC.Cad.dll.cu123" 'cu'; Ghi "$DA\$C\plot.log" 'log'
$giu = [IO.File]::Open("$PLG\$DLL", 'Open', 'Read', 'Read, Delete')
$r = Cai $DA '/lai'
Kiem ($r.ma -eq 0 -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle ban 2' -and (Doc "$PLG\$B3") -eq 'bang ban 2') 'build khi AutoCAD dang mo, DLL chua kip co dau: ban chep van len ban moi'
Kiem ((Doc "$PLG\$C\phim_tat.txt") -eq 'RR=PCCC_RAI' -and (Doc "$PLG\$C\anh_block\BC.png") -eq 'anh plugin moi ve') 'giu phim tat nguoi dung da doi, khong de anh cu len anh plugin moi ve'
$giu.Close(); Ghi "$PLG\$C\dut.dll.moi" 'chep do'
$r2 = Cai $DA '/lai'
Kiem ($r2.ma -eq 0 -and -not (Get-ChildItem "$PLG\TKPCCC.bundle" -Recurse -File | Where-Object { $_.Name -match '\.cu|\.moi$|\.log$' })) 'AutoCAD tat roi: lan sau don ban cu va file chep do; khong chep file .cu, .log'
$sua = @(Get-ChildItem "$PLG\TKPCCC.bundle" -Recurse -File | Where-Object { $_.Name -match '\.sua_' })
Kiem ((Doc "$PLG\$C\block_alias.json") -eq 'gan ban 2' -and $sua.Count -eq 1 -and (Doc $sua[0].FullName) -eq 'nguoi dung gan' -and $r.ra -match 'block_alias\.json da sua') 'file plugin da ghi trong ban chep: len ban moi, ban nguoi dung sua cat rieng va bao ten'

Dung $DA2 'cay thu' $false; $r = Cai $DA2 '/lai'; Dung $DA2 'cay thu' $true; $r2 = Cai $DA2 '/lai'
Kiem ((LaBanChep 'TKPCCC.bundle') -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle ban 2') 'build o cay khac (cay dung thu) khong de len ban dang dung'
Dung $DA 'ban 3' $true
$giu = [IO.File]::Open("$DA\$B3", 'Open', 'Read', 'None')
$r = Cai $DA '/lai'
$giu.Close()
Kiem ($r.ma -eq 1 -and $r.ra -match 'bang\.json' -and $r.ra -match 'CHUA XONG' -and (Doc "$PLG\$B3") -eq 'bang ban 2') 'mot file khong doc duoc: noi ro ten, ma 1, ban cu cua file do con nguyen'
# File moi to de chuong trinh kia kip mo giua luc dang ghi: ban cu da doi ten xong thi file moi khong dua vao duoc.
[IO.File]::WriteAllBytes("$DA\$B3", (New-Object byte[] 60000000))
$k = Start-Process "$T\gia\giu.exe" "`"$PLG\$B3.moi`"" -WindowStyle Hidden -PassThru
$r = Cai $DA '/lai'
$k.Kill(); $k.WaitForExit()
Kiem ($r.ma -eq 1 -and $r.ra -match 'bang\.json' -and (Test-Path "$PLG\$B3.moi") -and (Doc "$PLG\$B3") -eq 'bang ban 2') 'file moi bi chuong trinh khac giu, khong dua vao duoc: tra lai ban cu'
Dung $DA 'ban 3' $true

# thu_gui.ps1 bi ngat giua chung: ban chep nam lai duoi ten .tam.
Rename-Item "$PLG\TKPCCC.bundle" 'TKPCCC.bundle.tam'
$env:TKPCCC_GIA_IN = 'acad.exe'; $r = Cai $DA '/lai'; $env:TKPCCC_GIA_IN = ''
Kiem (-not (Test-Path "$PLG\TKPCCC.bundle")) 'ban chep dang cat tam, AutoCAD cua lan thu con mo: chua tra lai'
$r = Cai $DA '/lai'
Kiem (-not (Test-Path "$PLG\TKPCCC.bundle.tam") -and (Doc "$PLG\$B3") -eq 'bang ban 3' -and (Doc "$PLG\$C\phim_tat.txt") -eq 'RR=PCCC_RAI') 'lan thu bi ngat, AutoCAD da tat: tra lai ban chep, len ban moi, con phim tat'

Rename-Item (Split-Path $DA) 'du an 2'; $DA = "$T\du an 2\07_CAD"
Dung $DA 'ban 4' $true; $r = Cai $DA '/lai'
Kiem ((Doc "$PLG\$DLL") -eq 'TKPCCC.bundle ban 4' -and (Doc "$PLG\$C\phim_tat.txt") -eq 'RR=PCCC_RAI') 'doi ten thu muc du an roi build: ban chep len ban moi (nhu lien ket)'

[IO.File]::Delete("$T\gia\goi.txt")
Rename-Item "$PLG\TKPCCC.bundle" 'TKPCCC.bundle.tam'
$env:TKPCCC_GIA_IN = 'acad.exe'; $r = Cai $DA2; $env:TKPCCC_GIA_IN = ''
Kiem (-not (Test-Path "$PLG\TKPCCC.bundle.tam")) 'chay thang cai_dat.bat khi AutoCAD dang mo: ban chep dang cat tam cung duoc tra lai'
Kiem ($r.ma -eq 0 -and @($BA | Where-Object { LaBanChep $_ }).Count -eq 3 -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle cay thu' -and (Doc "$PLG\$C\phim_tat.txt") -eq 'RR=PCCC_RAI') 'chay thang cai_dat.bat: chep ca ba goi, lay ban o day'
Kiem ((Doc "$T\gia\goi.txt").Trim() -eq "TKPCCC_DLL|$PLG\$DLL") 'TKPCCC_DLL tro ban chep, khong tro DLL tren Google Drive'

Remove-Item "$PLG\TKPCCC_YouTube.bundle" -Recurse -Force; Ghi "$PLG\TKPCCC_YouTube.bundle\Contents\giu.txt" 'cua nguoi dung'; Ghi "$PLG\$C\mau_cua_toi.json" 'mau nguoi dung luu'
$giu = [IO.File]::Open("$PLG\$DLL", 'Open', 'Read', 'Read, Delete')
$r = Cai $DA2 '/go'
$giu.Close()
Kiem ($r.ma -eq 1 -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle cay thu' -and (Test-Path "$PLG\TKPCCC.bundle\PackageContents.xml")) '/go khi AutoCAD dang mo: bao chua xong, ban chep con nguyen'
$r = Cai $DA2 '/go'
Kiem ($r.ma -eq 0 -and -not (Test-Path "$PLG\TKPCCC.bundle") -and -not (Test-Path "$PLG\TKPCCC_BotChat.bundle") -and (Doc "$PLG\TKPCCC_YouTube.bundle\Contents\giu.txt") -eq 'cua nguoi dung') '/go: go ban chep lay tu day, thu muc that khac giu nguyen'
Kiem ((Get-ChildItem "$PLG\TKPCCC.bundle.da_go_*\Contents\mau_cua_toi.json") -and (Doc "$DA2\$C\phim_tat.txt") -eq 'RR=PCCC_RAI' -and (Doc "$DA2\$DLL") -eq 'TKPCCC.bundle cay thu') '/go: khong xoa gi (file nguoi dung con), phim tat cat ve du an, goi trong du an con nguyen'

Remove-Item $T -Recurse -Force
if ($loi) { "CO $loi LOI"; exit 1 } else { 'TAT CA DAT' }
