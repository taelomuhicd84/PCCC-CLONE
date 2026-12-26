# Kiem thu cai_dat.bat + cai_dat.ps1 tren NHA GIA (%APPDATA% gia, du an gia co chu Viet trong duong dan): khong dung toi plugin AutoCAD dang dung.
# Dau "tai tu Internet" Google Drive gan len DLL duoc gia bang luong Zone.Identifier; setx, reg la exe gia ghi lai doi so: khong sua bien moi truong that.
# Chay: powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\thu_cai_dat.ps1     (file chi dung chu ASCII)
$ErrorActionPreference = 'Stop'
$BAT = Split-Path -Parent $PSScriptRoot
$T = Join-Path $env:TEMP ('tkpccc_cai_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
$DA = "$T\D" + [char]0x1EF1 + ' ' + [char]0xE1 + 'n 1\07_CAD'; $DA2 = "$T\cay_thu\07_CAD"
$PLG = "$T\nha\Autodesk\ApplicationPlugins"
$BA = 'TKPCCC.bundle', 'TKPCCC_BotChat.bundle', 'TKPCCC_YouTube.bundle'
$C = 'TKPCCC.bundle\Contents'; $DLL = "$C\TKPCCC.Cad.dll"
New-Item -ItemType Directory "$T\gia", "$T\nha" | Out-Null
'class G { static void Main(string[] a) { System.IO.File.AppendAllText(System.AppDomain.CurrentDomain.BaseDirectory + "goi.txt", string.Join("|", a) + "\r\n"); } }' | Set-Content "$T\gia\g.cs"
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo "/out:$T\gia\setx.exe" "$T\gia\g.cs"
if ($LASTEXITCODE) { throw 'Bien dich exe gia loi' }
Copy-Item "$T\gia\setx.exe" "$T\gia\reg.exe"
$env:PATH = "$T\gia;$env:PATH"; $env:APPDATA = "$T\nha"

$loi = 0
function Kiem($dk, $ten) { if ($dk) { "DAT   $ten" } else { "LOI   $ten"; $script:loi++ } }
function Ghi($f, $chu) { New-Item -ItemType Directory -Force (Split-Path $f) | Out-Null; [IO.File]::WriteAllText($f, $chu) }
function Doc($f) { if (Test-Path -LiteralPath $f) { [IO.File]::ReadAllText($f) } else { '' } }
function LaLienKet($b) { (Test-Path -LiteralPath "$PLG\$b") -and [bool]((Get-Item -LiteralPath "$PLG\$b" -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) }
function LaBanChep($b) { (Test-Path -LiteralPath "$PLG\$b\Contents") -and -not (LaLienKet $b) }
function CoDau($f) { [bool](Get-Item -LiteralPath $f -Stream Zone.Identifier -ErrorAction SilentlyContinue) }
# Nhu mot lan build: ba goi, DLL mang noi dung $chu; $dau = du an nam tren Google Drive.
function Dung($cad, $chu, [bool]$dau) {
  Copy-Item "$BAT\cai_dat.*" (New-Item -ItemType Directory -Force $cad)
  foreach ($b in $BA) {
    Ghi "$cad\$b\PackageContents.xml" '<goi/>'
    $f = "$cad\$b\Contents\$($b -replace '\.bundle$' -replace '^TKPCCC$', 'TKPCCC.Cad' -replace '_', '.').dll"
    Ghi $f "$b $chu"
    if ($dau) { Set-Content -LiteralPath $f -Stream Zone.Identifier -Value '[ZoneTransfer]', 'ZoneId=3' }
  }
  Ghi "$cad\$C\tinh_toan\03\bang.json" "bang $chu"
}
# Cua so rieng, bang ma 437: nhu nguoi dung bam dup file .bat.
function Cai($cad, $doiSo) {
  $p = Start-Process cmd.exe "/c chcp 437 >nul & `"$cad\cai_dat.bat`" $doiSo" -WindowStyle Hidden -Wait -PassThru -RedirectStandardOutput "$T\ra.txt" -RedirectStandardError "$T\loi.txt"
  @{ ma = $p.ExitCode; ra = (Doc "$T\ra.txt") + (Doc "$T\loi.txt") }
}
function GoSach { foreach ($b in $BA) { if (LaLienKet $b) { [IO.Directory]::Delete("$PLG\$b") } elseif (Test-Path "$PLG\$b") { Remove-Item "$PLG\$b" -Recurse -Force } } }

"--- du an tren o thuong: lien ket nhu truoc"
Dung $DA 'ban 1' $false
$r = Cai $DA
Kiem ($r.ma -eq 0 -and @($BA | Where-Object { LaLienKet $_ }).Count -eq 3 -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle ban 1') 'cai: ba lien ket ve du an'
Kiem ((Doc "$DA\$C\nguon_vat_tu.txt").Trim() -eq "$DA\..\03_DU_LIEU\vat_tu.json") 'nguon_vat_tu.txt giu dung chu Viet du chay tu cua so bang ma 437'
Kiem ((Doc "$T\gia\goi.txt") -match [regex]::Escape("TKPCCC_DLL|$DA\$DLL")) 'TKPCCC_DLL tro DLL cua du an'
Dung $DA2 'cay thu' $false
$r = Cai $DA2 '/lai'
Kiem ((Doc "$PLG\$DLL") -eq 'TKPCCC.bundle cay thu') '/lai: lien ket cu tro ve cho vua build'
$r = Cai $DA2 '/go'
Kiem ($r.ma -eq 0 -and -not (Get-ChildItem $PLG) -and (Doc "$DA2\$DLL")) '/go: go lien ket, file trong du an con nguyen'
Ghi "$PLG\$DLL" 'nguoi dung tu chep'
$r = Cai $DA '/lai'; $r2 = Cai $DA
Kiem ((LaBanChep 'TKPCCC.bundle') -and (Doc "$PLG\$DLL") -eq 'nguoi dung tu chep') 'thu muc that: giu nguyen'
GoSach

"--- du an tren Google Drive (DLL mang dau tai tu Internet): chep thay cho lien ket"
Dung $DA 'ban 1' $true
Ghi "$DA\$C\phim_tat.txt" 'BC1=PCCC_BOTRI'
$r = Cai $DA '/lai'
Kiem ($r.ma -eq 0 -and -not (Get-ChildItem $PLG)) '/lai khi chua cai goi nao: khong cai them'
cmd /c mklink /J "$PLG\TKPCCC.bundle" "$DA\TKPCCC.bundle" | Out-Null
$r = Cai $DA '/lai'
Kiem ($r.ma -eq 0 -and (LaBanChep 'TKPCCC.bundle') -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle ban 1' -and -not (CoDau "$PLG\$DLL")) '/lai: lien ket cu thanh ban chep, DLL het dau Internet'
Kiem ((CoDau "$DA\$DLL") -and (Doc "$DA\$DLL") -eq 'TKPCCC.bundle ban 1' -and @(Get-ChildItem $PLG).Count -eq 1) 'goi trong du an con nguyen, hai goi chua cai van chua cai'
Kiem ((Doc "$PLG\$C\tinh_toan\03\bang.json") -eq 'bang ban 1' -and (Doc "$PLG\$C\phim_tat.txt") -eq 'BC1=PCCC_BOTRI') 'chep ca thu muc con va phim tat dang co'

# Nguoi dung doi phim tat, plugin ve lai anh; build ban 2 trong luc AutoCAD dang mo giu DLL (doc va doi ten duoc, ghi de khong duoc).
Ghi "$PLG\$C\phim_tat.txt" 'RR=PCCC_RAI'; Ghi "$PLG\$C\anh_block\BC.png" 'anh plugin moi ve'; Ghi "$DA\$C\anh_block\BC.png" 'anh cu'
Dung $DA 'ban 2' $true
Ghi "$DA\$C\TKPCCC.Cad.dll.cu123" 'cu'; Ghi "$DA\$C\plot.log" 'log'
$giu = [IO.File]::Open("$PLG\$DLL", 'Open', 'Read', 'Read, Delete')
$r = Cai $DA '/lai'
Kiem ($r.ma -eq 0 -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle ban 2' -and (Doc "$PLG\$C\tinh_toan\03\bang.json") -eq 'bang ban 2') 'build khi AutoCAD dang mo: ban chep van len ban moi'
Kiem ((Doc "$PLG\$C\phim_tat.txt") -eq 'RR=PCCC_RAI' -and (Doc "$PLG\$C\anh_block\BC.png") -eq 'anh plugin moi ve') 'giu phim tat nguoi dung da doi, khong de anh cu len anh plugin moi ve'
$giu.Close()
$r = Cai $DA '/lai'
Kiem ($r.ma -eq 0 -and -not (Get-ChildItem "$PLG\TKPCCC.bundle" -Recurse -File | Where-Object { $_.Name -match '\.cu|\.moi$|\.log$' })) 'AutoCAD tat roi: lan sau don ban cu; khong chep file .cu, .log'

Dung $DA2 'cay thu' $false; $r = Cai $DA2 '/lai'; Dung $DA2 'cay thu' $true; $r2 = Cai $DA2 '/lai'
Kiem ((LaBanChep 'TKPCCC.bundle') -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle ban 2') 'build o cay khac (cay dung thu) khong de len ban dang dung'
Dung $DA 'ban 3' $true
$giu = [IO.File]::Open("$DA\$C\tinh_toan\03\bang.json", 'Open', 'Read', 'None')
$r = Cai $DA '/lai'
$giu.Close()
Kiem ($r.ma -eq 1 -and $r.ra -match 'bang\.json' -and $r.ra -match 'CHUA XONG' -and (Doc "$PLG\$C\tinh_toan\03\bang.json") -eq 'bang ban 2') 'mot file khong doc duoc: noi ro ten, ma 1, ban cu cua file do con nguyen'

[IO.File]::Delete("$T\gia\goi.txt")
$r = Cai $DA2
Kiem ($r.ma -eq 0 -and @($BA | Where-Object { LaBanChep $_ }).Count -eq 3 -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle cay thu' -and (Doc "$PLG\$C\phim_tat.txt") -eq 'RR=PCCC_RAI') 'chay thang cai_dat.bat: chep ca ba goi, lay ban o day'
Kiem ((Doc "$T\gia\goi.txt") -match [regex]::Escape("TKPCCC_DLL|$PLG\$DLL")) 'TKPCCC_DLL tro ban chep, khong tro DLL tren Google Drive'

Remove-Item "$PLG\TKPCCC_YouTube.bundle" -Recurse -Force; Ghi "$PLG\TKPCCC_YouTube.bundle\Contents\giu.txt" 'cua nguoi dung'
$giu = [IO.File]::Open("$PLG\$DLL", 'Open', 'Read', 'Read, Delete')
$r = Cai $DA2 '/go'
$giu.Close()
Kiem ($r.ma -eq 1 -and (Doc "$PLG\$DLL") -eq 'TKPCCC.bundle cay thu' -and (Test-Path "$PLG\TKPCCC.bundle\PackageContents.xml")) '/go khi AutoCAD dang mo: bao chua xong, ban chep con nguyen'
$r = Cai $DA2 '/go'
Kiem (-not (Test-Path "$PLG\TKPCCC.bundle") -and -not (Test-Path "$PLG\TKPCCC_BotChat.bundle") -and (Doc "$PLG\TKPCCC_YouTube.bundle\Contents\giu.txt") -eq 'cua nguoi dung') '/go: xoa ban chep lay tu day, thu muc that khac giu nguyen'
Kiem ((Doc "$DA2\$C\phim_tat.txt") -eq 'RR=PCCC_RAI' -and (Doc "$DA2\$DLL") -eq 'TKPCCC.bundle cay thu') '/go: phim tat cat ve du an, goi trong du an con nguyen'

Remove-Item $T -Recurse -Force
if ($loi) { "CO $loi LOI"; exit 1 } else { 'TAT CA DAT' }
