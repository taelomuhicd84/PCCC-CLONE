# Kiem thu TKPCCC.Hub.exe tren NHA GIA (khong sua cau hinh may that): build Hub + Mcp ra thu muc tam, chay /cai, /kiem, /go
# roi doc lai file JSON, lien ket bundle. Lenh CLI (claude, agy) o che do nha gia chi ghi ra, khong chay. File chi dung chu ASCII.
# Chay: powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\thu_hub.ps1
$ErrorActionPreference = 'Stop'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$GOC = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$T = Join-Path $env:TEMP ('tkpccc_hub_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
$BIN = "$T\cad\16_HUB_CAI_DAT"; $BINM = "$T\cad\18_MCP"
# 17/11: 3 plugin rieng (PCCC, YouTube, Bot chat), moi plugin mot bundle
New-Item -ItemType Directory $BIN, $BINM, "$T\cad\TKPCCC.bundle\Contents", "$T\cad\TKPCCC_YouTube.bundle\Contents", "$T\cad\TKPCCC_BotChat.bundle\Contents", "$T\cad\13_YOUTUBE\webview2" | Out-Null
'gia' | Set-Content "$T\cad\TKPCCC.bundle\Contents\TKPCCC.Cad.dll"
'gia' | Set-Content "$T\cad\TKPCCC_YouTube.bundle\Contents\TKPCCC.YouTube.dll"
'gia' | Set-Content "$T\cad\TKPCCC_BotChat.bundle\Contents\TKPCCC.BotChat.dll"
$WV2 = 'Microsoft.Web.WebView2.Core.dll', 'Microsoft.Web.WebView2.WinForms.dll', 'WebView2Loader.dll'
foreach ($f in $WV2) { 'gia' | Set-Content "$T\cad\13_YOUTUBE\webview2\$f" }
Copy-Item "$GOC\07_CAD\cai_dat.*" "$T\cad"
Remove-Item -LiteralPath "$T\cad\cai_dat.bat" -Stream user.drive.id -ErrorAction SilentlyContinue   # o thuong, ke ca khi repo nam tren Google Drive

& "$FW\csc.exe" /nologo /target:winexe /codepage:65001 /out:"$BIN\TKPCCC.Hub.exe" /r:"$FW\System.Web.Extensions.dll" /r:System.Core.dll `
  /r:System.Windows.Forms.dll /r:System.Drawing.dll "$GOC\07_CAD\14_HUB\Hub.cs" "$GOC\07_CAD\05_NEN_TANG\chung\HangDoi.cs"
if ($LASTEXITCODE) { throw 'Bien dich Hub loi' }
& "$FW\csc.exe" /nologo /target:exe /codepage:65001 /out:"$BINM\TKPCCC.Mcp.exe" /r:"$FW\System.Web.Extensions.dll" /r:System.Core.dll `
  "$GOC\07_CAD\06_VE_TU_DONG_AI\mcp\Mcp.cs" "$GOC\07_CAD\05_NEN_TANG\chung\HangDoi.cs"
if ($LASTEXITCODE) { throw 'Bien dich Mcp loi' }
Copy-Item "$GOC\07_CAD\01_TRI_THUC_VE\TU_VUNG.md" $BINM

# Nha gia: Claude Desktop co san 1 may chu khac + khoa khac (chuoi co ngoac kep, gach cheo, chu Viet), Gemini co khoa dang nhap.
$NHA = "$T\nha"
$DESK = "$NHA\AppData\Roaming\Claude\claude_desktop_config.json"
$GEM = "$NHA\.gemini\settings.json"
New-Item -ItemType Directory (Split-Path $DESK), (Split-Path $GEM) | Out-Null
$VIET = 'Vi' + [char]0x1EC7 + 't'
[IO.File]::WriteAllText($DESK, '{"mcpServers":{"khac":{"command":"x.exe","args":["-v"]}},"giu":1,"ghi":"a\"b\\c ' + $VIET + '"}', (New-Object Text.UTF8Encoding $false))
'{"security":{"auth":{"selectedType":"oauth-personal"}}}' | Set-Content -Encoding ascii $GEM
$LK = "$NHA\AppData\Roaming\Autodesk\ApplicationPlugins\TKPCCC.bundle"
$LKYT = "$NHA\AppData\Roaming\Autodesk\ApplicationPlugins\TKPCCC_YouTube.bundle"
$LKBOT = "$NHA\AppData\Roaming\Autodesk\ApplicationPlugins\TKPCCC_BotChat.bundle"
$MCP = "$BINM\TKPCCC.Mcp.exe"

$loi = 0
function Kiem($dk, $ten) { if ($dk) { "DAT   $ten" } else { "LOI   $ten"; $script:loi++ } }
function Hub($doiSo, $ra) {
  $p = Start-Process -FilePath "$BIN\TKPCCC.Hub.exe" -ArgumentList (@('/goc', "`"$NHA`"") + $doiSo + @('/ra', "`"$ra`"")) -Wait -PassThru
  @{ ma = $p.ExitCode; ra = [IO.File]::ReadAllText($ra) }
}
$coClaude = [bool](Get-Command claude -ErrorAction SilentlyContinue)
$coAgy = [bool](Get-Command agy -ErrorAction SilentlyContinue) -or (Test-Path "$env:LOCALAPPDATA\agy\bin\agy.exe")
$cai = @('plugin', 'plugin_yt', 'plugin_bot', 'claude_desktop', 'gemini', 'wv2_dll', 'net48', 'wv2_runtime', 'cli_claude', 'brave') + $(if ($coClaude) { 'claude_code' }) + $(if ($coAgy) { 'agy' })

try {
  $r = Hub @('/cai', ($cai -join ',')) "$T\r1.txt"
  Kiem ($r.ma -eq 0) "cai $($cai -join ', ') thoat ma 0"
  Kiem ((Test-Path "$LK\Contents\TKPCCC.Cad.dll") -and ((Get-Item $LK -Force).Attributes -band [IO.FileAttributes]::ReparsePoint)) 'plugin: lien ket bundle trong ApplicationPlugins gia'
  Kiem ((Test-Path "$LKYT\Contents\TKPCCC.YouTube.dll") -and (Test-Path "$LKBOT\Contents\TKPCCC.BotChat.dll")) 'plugin YouTube, Bot chat: moi plugin mot lien ket bundle rieng'
  $d = Get-Content -Raw -Encoding UTF8 $DESK | ConvertFrom-Json
  Kiem ($d.mcpServers.cad.command -eq $MCP -and $d.mcpServers.khac.command -eq 'x.exe' -and $d.mcpServers.khac.args[0] -eq '-v') 'Claude Desktop: them cad, giu may chu khac'
  Kiem ($d.giu -eq 1 -and $d.ghi -eq ('a"b\c ' + $VIET))'Claude Desktop: giu khoa khac, chuoi dac biet nguyen ven'
  Kiem (@(Get-ChildItem "$DESK.tkpccc_*.bak").Count -eq 1) 'Claude Desktop: co ban sao luu truoc khi sua'
  $g = Get-Content -Raw -Encoding UTF8 $GEM | ConvertFrom-Json
  Kiem ($g.mcpServers.cad.command -eq $MCP -and $g.security.auth.selectedType -eq 'oauth-personal') 'Gemini CLI: them cad, giu dang nhap'
  if ($coClaude) { Kiem ($r.ra -match [regex]::Escape("(th") -and $r.ra -match [regex]::Escape("claude mcp add -s user cad `"$MCP`"")) 'Claude Code: nha gia chi ghi lenh claude mcp add, khong chay' }
  if ($coAgy) { Kiem ($r.ra -match [regex]::Escape("agy mcp add cad `"$MCP`"")) 'Antigravity: nha gia chi ghi lenh agy mcp add, khong chay' }
  Kiem (@($WV2 | Where-Object { Test-Path "$T\cad\TKPCCC_YouTube.bundle\Contents\$_" }).Count -eq 3) 'YouTube: chep 3 DLL WebView2 vao bundle YouTube'
  Kiem ($r.ra -match '\(th.\) m. https://dotnet\.microsoft\.com/' -and $r.ra -match '\(th.\) m. https://developer\.microsoft\.com/microsoft-edge/webview2/' -and $r.ra -match '\(th.\) m. https://docs\.claude\.com/' -and $r.ra -match '\(th.\) m. https://brave\.com/download/')'phan mem hang khac: chi mo trang tai chinh thuc (nha gia: chi ghi, khong mo)'

  $r = Hub @('/kiem') "$T\r2.txt"
  Kiem ($r.ra -match 'KIEM mcp 1 ') 'kiem: may chu MCP bat tay duoc (initialize)'
  Kiem ($r.ra -match 'KIEM plugin 1 ' -and $r.ra -match 'KIEM claude_desktop 1 ' -and $r.ra -match 'KIEM gemini 1 ' -and $r.ra -match 'KIEM wv2_dll 1 ' -and $r.ra -match 'KIEM plugin_yt 1 ' -and $r.ra -match 'KIEM plugin_bot 1 ') 'kiem: 3 plugin, Claude Desktop, Gemini, DLL WebView2 da xong'
  Kiem ((@('acad', 'net48', 'plugin', 'plugin_yt', 'plugin_bot', 'mcp', 'claude_code', 'claude_desktop', 'gemini', 'agy', 'cli_claude', 'cli_agy', 'wv2_runtime', 'wv2_dll', 'brave') | Where-Object { $r.ra -notmatch "KIEM $_ " }).Count -eq 0) 'kiem: du 15 muc trong 4 nhom'

  $r = Hub @('/go', 'plugin,plugin_yt,claude_desktop,gemini') "$T\r3.txt"
  Kiem (-not (Test-Path $LKYT) -and (Test-Path "$LKBOT\Contents\TKPCCC.BotChat.dll") -and (Test-Path "$T\cad\TKPCCC_YouTube.bundle\Contents\TKPCCC.YouTube.dll")) 'go rieng plugin YouTube: Bot chat van cai, file YouTube con nguyen'
  Kiem ($r.ma -eq 0 -and -not (Test-Path $LK) -and (Test-Path "$T\cad\TKPCCC.bundle\Contents\TKPCCC.Cad.dll")) 'go plugin: bo lien ket, file trong bundle con nguyen'
  $d = Get-Content -Raw -Encoding UTF8 $DESK | ConvertFrom-Json
  $g = Get-Content -Raw -Encoding UTF8 $GEM | ConvertFrom-Json
  Kiem ($null -eq $d.mcpServers.cad -and $d.mcpServers.khac.command -eq 'x.exe' -and $null -eq $g.mcpServers.cad) 'go cad khoi Claude Desktop, Gemini; giu may chu khac'

  # Thu muc that (khong phai lien ket) o cho lien ket: khong duoc xoa.
  New-Item -ItemType Directory "$LK\Contents" | Out-Null
  'cua nguoi dung' | Set-Content "$LK\Contents\giu.txt"
  $r = Hub @('/go', 'plugin') "$T\r4.txt"
  Kiem ($r.ma -ne 0 -and (Test-Path "$LK\Contents\giu.txt")) 'go plugin: thu muc that khong bi xoa'
  Kiem (Test-Path "$NHA\AppData\Roaming\TKPCCC\hub.log") 'ghi nhat ky hub.log'

  # ---- Ban chep (du an tren Google Drive, gia bang luong user.drive.id nhu thu_cai_dat.ps1); duong dan co dau cach + chu Viet ----
  function Ghi($f, $chu) { New-Item -ItemType Directory -Force (Split-Path $f) | Out-Null; [IO.File]::WriteAllText($f, $chu) }
  function Doc($f) { if (Test-Path -LiteralPath $f) { [IO.File]::ReadAllText($f) } else { '' } }
  function LaLienKet($f) { (Test-Path -LiteralPath $f) -and [bool]((Get-Item -LiteralPath $f -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) }
  function LaBanChep($f) { (Test-Path -LiteralPath "$f\Contents") -and -not (LaLienKet $f) }
  function KiemMuc($ma) { $x = Hub @('/kiem') "$T\k.txt"; ($x.ra -split "`r?`n" | Where-Object { $_ -match "KIEM $ma " }) -replace "^.*KIEM $ma " }
  $DA = "$T\D" + [char]0x1EF1 + ' ' + [char]0xE1 + 'n 1\07_CAD'
  New-Item -ItemType Directory (Split-Path $DA) | Out-Null
  Copy-Item "$T\cad" $DA -Recurse
  $BIN = "$DA\16_HUB_CAI_DAT"
  $NHA = "$T\nh" + [char]0xE0 + ' 2'; $PLG = "$NHA\AppData\Roaming\Autodesk\ApplicationPlugins"
  $LK = "$PLG\TKPCCC.bundle"; $LKYT = "$PLG\TKPCCC_YouTube.bundle"
  $G = "$DA\TKPCCC.bundle"; $D1 = 'Contents\TKPCCC.Cad.dll'; $D2 = 'Contents\TKPCCC.UI.dll'; $NG = 'Contents\nguon_vat_tu.txt'; $PT = 'Contents\phim_tat.txt'
  Ghi "$(Split-Path $DA)\03_DU_LIEU\vat_tu.json" '{}'
  Ghi "$T\khac\03_DU_LIEU\vat_tu.json" '{}'; $KHAC = "$T\khac\07_CAD\..\03_DU_LIEU\vat_tu.json"
  Ghi "$G\$D1" 'cad 1'; Ghi "$G\$D2" 'ui 1'; Ghi "$G\Contents\tinh_toan\03\bang.json" 'bang 1'; Ghi "$G\$PT" 'BC1=PCCC_BOTRI'
  [IO.File]::SetLastWriteTimeUtc("$G\$D1", '2020-01-01')

  "--- o thuong, cho tu nap dang la ban chep"
  Ghi "$G\$NG" "$DA\..\03_DU_LIEU\vat_tu.json"; New-Item -ItemType Directory $PLG | Out-Null; Copy-Item $G $LK -Recurse; Ghi "$LK\$PT" 'RR=PCCC_RAI'
  $r = Hub @('/cai', 'plugin') "$T\r.txt"
  Kiem ((LaBanChep $LK) -and (Doc "$LK\$PT") -eq 'RR=PCCC_RAI' -and $r.ra -notmatch 'xo. tay') 'o thuong, cai gap ban chep: giu nguyen, khong khuyen xoa tay'
  Ghi "$LK\$NG" $KHAC
  Kiem ((KiemMuc 'plugin') -match '^0 .*\.bundle') 'o thuong, ban chep cua du an khac: bao doi ten thu muc, khong bao Go (Go se tu choi)'
  Ghi "$LK\$NG" "$DA\..\03_DU_LIEU\vat_tu.json"; Ghi "$G\$NG" $KHAC   # goi mang nguon sai: build.bat dung giua chung, Drive dong bo tu may khac
  Kiem ((KiemMuc 'plugin') -match '^1 ') 'kiem: nguon ghi trong goi bi sai thi van nhan ra ban chep cua minh'
  $r = Hub @('/go', 'plugin') "$T\r.txt"; $r2 = Hub @('/cai', 'plugin') "$T\r.txt"
  Kiem ($r.ma -eq 0 -and $r2.ma -eq 0 -and (LaLienKet $LK) -and (Doc "$LK\$PT") -eq 'RR=PCCC_RAI' -and @(Get-ChildItem "$LK.da_go_*").Count -eq 1) 'o thuong, go ban chep roi cai: thanh lien ket, con phim tat'
  Get-ChildItem "$LK.da_go_*" | Remove-Item -Recurse -Force
  Ghi "$G\$PT" 'BC1=PCCC_BOTRI'

  "--- du an tren Google Drive"
  Set-Content -LiteralPath "$DA\cai_dat.bat" -Stream user.drive.id -Value 'local-1'
  Kiem ((KiemMuc 'plugin') -match '^0 .*Google Drive') 'kiem: con lien ket thang vao Google Drive thi chua dat'
  Remove-Item "$G\$NG"
  $r = Hub @('/cai', 'plugin') "$T\r.txt"
  Kiem ($r.ma -eq 0 -and (LaBanChep $LK) -and (Doc "$LK\$D1") -eq 'cad 1' -and (Doc "$LK\Contents\tinh_toan\03\bang.json") -eq 'bang 1' -and (Doc "$LK\$PT") -eq 'BC1=PCCC_BOTRI' -and (Doc "$G\$D1") -eq 'cad 1') 'cai: lien ket cu thanh thu muc that du noi dung, goi trong du an con nguyen'
  Kiem ((Doc "$LK\$NG").Trim() -eq "$DA\..\03_DU_LIEU\vat_tu.json") 'cai: nguon_vat_tu.txt ghi truoc khi chep, dung chu Viet'
  Kiem (@(Get-ChildItem $PLG).Count -eq 1) 'cai: chi goi duoc chon'
  Kiem ((KiemMuc 'plugin') -match '^1 .*build xong') 'kiem: ban chep giong goi (gio ghi khac) la dat, noi build xong tu co ban moi'
  $gio = (Get-Item "$LK\$D2").LastWriteTimeUtc; Ghi "$G\$D2" 'ui 2'; [IO.File]::SetLastWriteTimeUtc("$G\$D2", $gio)
  Kiem ((KiemMuc 'plugin') -match '^0 .*build\.bat.*cai_dat\.bat /lai') 'kiem: DLL trong goi doi noi dung (cung co, cung gio) thi bao ban chep cu, chi cach lam'
  Ghi "$LK\$PT" 'RR=PCCC_RAI'
  $r = Hub @('/cai', 'plugin') "$T\r.txt"
  Kiem ($r.ma -eq 0 -and (Doc "$LK\$D2") -eq 'ui 2' -and (Doc "$LK\$PT") -eq 'RR=PCCC_RAI' -and (KiemMuc 'plugin') -match '^1 ') 'cai de: len ban moi, khong mat phim tat'
  Ghi "$G\$D1" 'cad 3'; $giu = [IO.File]::Open("$G\$D1", 'Open', 'Read', 'None')
  $r = Hub @('/cai', 'plugin') "$T\r.txt"; $giu.Close()
  Kiem ($r.ma -ne 0 -and $r.ra -match 'TKPCCC\.Cad\.dll' -and (Doc "$LK\$D1") -eq 'cad 1') 'cai: mot file khong chep duoc thi bao loi, noi ro ten file'
  Ghi "$G\Contents\block_alias.json" 'gan 1'; $r = Hub @('/cai', 'plugin') "$T\r.txt"
  Ghi "$LK\Contents\block_alias.json" 'nguoi dung gan'; Ghi "$G\Contents\block_alias.json" 'gan 2'
  $r = Hub @('/cai', 'plugin') "$T\r.txt"
  Kiem ($r.ma -eq 0 -and $r.ra -match 'block_alias\.json da sua' -and (Doc "$LK\Contents\block_alias.json") -eq 'gan 2') 'cai: file plugin da ghi trong ban chep bi cat rieng thi bao ten file'
  Ghi "$G\$D1" 'cad 1'; $r = Hub @('/cai', 'plugin') "$T\r.txt"; Ghi "$G\$D1" 'cad 3'
  Rename-Item $LK 'TKPCCC.bundle.tam'
  $r = Hub @('/cai', 'plugin') "$T\r.txt"
  Kiem ($r.ma -eq 0 -and (Doc "$LK\$D1") -eq 'cad 3' -and (Doc "$LK\$PT") -eq 'RR=PCCC_RAI' -and -not (Test-Path "$LK.tam")) 'cai khi ban chep dang cat tam (thu_gui.ps1 bi ngat): tra lai, con phim tat'

  Ghi "$LK\$NG" $KHAC
  $k = KiemMuc 'plugin'
  Kiem ($k -match '^0 ' -and $k.Contains("$T\khac")) 'kiem: ban chep cua du an khac con ton tai la chua dat, noi ro thu muc'
  $r = Hub @('/go', 'plugin') "$T\r.txt"
  Kiem ($r.ma -ne 0 -and $r.ra.Contains("$T\khac") -and (Doc "$LK\$D1") -eq 'cad 3' -and @(Get-ChildItem $PLG).Count -eq 1) 'go: ban chep cua du an khac giu nguyen, khong bao da go'
  Remove-Item "$LK\$NG"
  Kiem ((KiemMuc 'plugin') -match '^0 ') 'kiem: thu muc that khong ro nguon la chua dat'
  Ghi "$LK\$NG" "$T\da_doi_ten\07_CAD\..\03_DU_LIEU\vat_tu.json"
  Kiem ((KiemMuc 'plugin') -match '^0 .*da_doi_ten') 'kiem: ban chep tro du an da doi ten la chua dat'
  $r = Hub @('/cai', 'plugin') "$T\r.txt"
  Kiem ($r.ma -eq 0 -and (KiemMuc 'plugin') -match '^1 ' -and (Doc "$LK\$PT") -eq 'RR=PCCC_RAI') 'cai de len ban chep do: lay ban o day, con phim tat'

  Ghi "$LK\Contents\mau_cua_toi.json" 'mau'
  $giu = [IO.File]::Open("$LK\$D1", 'Open', 'Read', 'Read')
  $r = Hub @('/go', 'plugin') "$T\r.txt"; $giu.Close()
  Kiem ($r.ma -ne 0 -and $r.ra.Contains($PLG) -and (Doc "$LK\$D1") -eq 'cad 3') 'go khi AutoCAD dang giu DLL: bao loi dung duong dan chu Viet, ban chep con nguyen'
  $r = Hub @('/go', 'plugin') "$T\r.txt"
  $cat = @(Get-ChildItem "$LK.da_go_*")
  Kiem ($r.ma -eq 0 -and -not (Test-Path $LK) -and $cat.Count -eq 1 -and (Doc "$($cat[0].FullName)\Contents\mau_cua_toi.json") -eq 'mau' -and (Doc "$($cat[0].FullName)\$D1") -eq 'cad 3' -and (Doc "$G\$D1") -eq 'cad 3') 'go: doi ten thanh .da_go_<ngay gio>, khong mat file nao'
  $r = Hub @('/cai', 'plugin') "$T\r.txt"
  Kiem ($r.ma -eq 0 -and (Doc "$LK\$PT") -eq 'RR=PCCC_RAI') 'go roi cai lai: con phim tat'

  Remove-Item "$DA\TKPCCC_YouTube.bundle\Contents\*WebView2*"
  $r = Hub @('/cai', 'plugin_yt,wv2_dll') "$T\r.txt"
  Kiem ($r.ma -eq 0 -and @($WV2 | Where-Object { Test-Path "$LKYT\Contents\$_" }).Count -eq 3 -and (KiemMuc 'plugin_yt') -match '^1 ') 'YouTube: 3 DLL WebView2 cai sau plugin cung sang ban chep'
  Ghi "$LKYT\$NG" $KHAC; Remove-Item "$DA\TKPCCC_YouTube.bundle\Contents\*WebView2*", "$LKYT\Contents\*WebView2*"
  $r = Hub @('/cai', 'wv2_dll') "$T\r.txt"
  Kiem ($r.ra -match 'giu nguyen' -and (Doc "$LKYT\$NG") -eq $KHAC -and -not (Get-ChildItem "$LKYT\Contents\*WebView2*")) 'YouTube: ban chep cua du an khac thi khong dung toi, co bao'
}
finally { }

"Thu muc thu: $T"
if ($loi) { "CO $loi LOI"; exit 1 } else { 'TAT CA DAT' }
