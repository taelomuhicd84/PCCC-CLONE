# Thu phan doc phien + cho chua skill cua plugin Bot chat (12_BOT_CHAT\03_PHIEN_LICH_SU\PhienAi.cs, nguoi dung 18/11) KHONG can AutoCAD.
# Chay: powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\thu_bot.ps1  -> phai ra TAT CA DAT.
$ErrorActionPreference = 'Stop'
$GOC = Split-Path (Split-Path $PSScriptRoot)
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$T = Join-Path $env:TEMP ('tkpccc_bot_' + [Guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $T | Out-Null
& "$FW\csc.exe" /nologo /target:exe /platform:x64 /codepage:65001 /out:"$T\ThuBot.exe" /r:System.Core.dll /r:"$FW\System.Web.Extensions.dll" `
  "$GOC\07_CAD\04_KIEM_THU\ThuBot.cs" "$GOC\07_CAD\12_BOT_CHAT\03_PHIEN_LICH_SU\PhienAi.cs"
if ($LASTEXITCODE) { throw 'Bien dich ThuBot loi' }
& "$T\ThuBot.exe" $T
$ma = $LASTEXITCODE
# Thu muc du an cua khung chat: ca 12_BOT_CHAT\ (tru lenh AutoCAD) voi API AutoCAD gia, repo gia o $T\repo.
$nguon = @(Get-ChildItem "$GOC\07_CAD\12_BOT_CHAT" -Recurse -Filter *.cs | Where-Object Name -ne 'LenhBotChat.cs' | ForEach-Object FullName)
& "$FW\csc.exe" /nologo /nowarn:0649 /target:exe /platform:x64 /codepage:65001 /main:TKPCCC.ThuBotDuAn /out:"$T\ThuBotDuAn.exe" /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll `
  /r:"$FW\System.Web.Extensions.dll" /r:"$FW\WPF\PresentationCore.dll" /r:"$FW\WPF\WindowsBase.dll" /r:"$FW\System.Xaml.dll" `
  "$PSScriptRoot\ThuBotDuAn.cs" $nguon "$GOC\07_CAD\05_NEN_TANG\chung\GiaoDienNho.cs" "$GOC\07_CAD\05_NEN_TANG\cad\CaiDat.cs"
if ($LASTEXITCODE) { throw 'Bien dich ThuBotDuAn loi' }
New-Item -ItemType Directory "$T\repo\07_CAD", "$T\repo\03_DU_LIEU" | Out-Null
'{}' | Set-Content -Encoding ascii "$T\repo\07_CAD\.mcp.json"
"$T\repo\03_DU_LIEU\vat_tu.json" | Set-Content -Encoding ascii "$T\nguon_vat_tu.txt"
# agy gia: gui loi nhan (-p) thi ghi thu muc no dang chay vao cwd.txt; khung chat con tu goi "agy models".
New-Item -ItemType Directory "$T\agy\bin" | Out-Null
'class A { static void Main(string[] a) { if (a.Length > 0 && a[0] == "-p") System.IO.File.WriteAllText(System.AppDomain.CurrentDomain.BaseDirectory + "cwd.txt", System.Environment.CurrentDirectory); } }' | Set-Content -Encoding ascii "$T\Agy.cs"
& "$FW\csc.exe" /nologo "/out:$T\agy\bin\agy.exe" "$T\Agy.cs"
if ($LASTEXITCODE) { throw 'Bien dich agy gia loi' }
$env:TKPCCC_CAI_DAT = "$T\cai_dat.json"; $env:LOCALAPPDATA = $T; $env:PATH = "$env:WINDIR\System32"   # khong dung cai dat cua nguoi dung; khong thay claude, agy that
& "$T\ThuBotDuAn.exe" $T
$ma += $LASTEXITCODE
Remove-Item -Recurse -Force $T -ErrorAction SilentlyContinue
exit $ma
