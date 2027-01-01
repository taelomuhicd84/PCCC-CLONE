# Kiem thu may chu MCP khong can mo AutoCAD: build Mcp.exe + plugin ra thu muc tam, gui initialize / tools/list / tools/call
# qua stdin, dong vai plugin bang accoreconsole (chay PCCC_SPEC tren viec lay tu hang doi). File chi dung chu ASCII.
# Chay: powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\thu_mcp.ps1
$ErrorActionPreference = 'Stop'
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$GOC = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
# Moi thu muc so 07_CAD\NN_TEN la mot hang muc tinh nang (26/11): cad\*.cs -> TKPCCC.Cad.dll, ui\*.cs -> TKPCCC.UI.dll (nhu build.bat). Nhom linh vuc (09_PCCC\NN_*) gom ca cap con.
$CS_CAD = @(Get-ChildItem "$GOC\07_CAD\??_*\cad\*.cs", "$GOC\07_CAD\??_*\??_*\cad\*.cs" | Where-Object { $_.FullName -notlike "*\20_Tinh_PCCC\*" } | ForEach-Object FullName); $CS_UI = @(Get-ChildItem "$GOC\07_CAD\??_*\ui\*.cs", "$GOC\07_CAD\??_*\??_*\ui\*.cs" | Where-Object { $_.FullName -notlike "*\20_Tinh_PCCC\*" } | ForEach-Object FullName)
$T = Join-Path $(if ($env:TKPCCC_THU) { $env:TKPCCC_THU } else { 'C:\TKPCCC_THU' }) ('tkpccc_mcp_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $T | Out-Null
# canh_may.ps1: tat accoreconsole ket o cho hoi diem truoc khi no lam sap may (nhu chay_thu.ps1).
Start-Process powershell -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSScriptRoot\canh_may.ps1`" -Cha $PID -ThuMuc `"$T`""

& "$FW\csc.exe" /nologo /target:exe /codepage:65001 /out:"$T\TKPCCC.Mcp.exe" /r:"$FW\System.Web.Extensions.dll" /r:System.Core.dll `
  "$GOC\07_CAD\06_VE_TU_DONG_AI\mcp\Mcp.cs" "$GOC\07_CAD\05_NEN_TANG\chung\HangDoi.cs"
if ($LASTEXITCODE) { throw 'Bien dich Mcp loi' }
& "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\TKPCCC.Cad.dll" `
  /r:"$ACAD\acdbmgd.dll" /r:"$ACAD\accoremgd.dll" /r:"$FW\System.Web.Extensions.dll" /r:System.Core.dll /r:System.IO.Compression.dll /r:System.Management.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll `
  $CS_CAD "$GOC\07_CAD\05_NEN_TANG\chung\HangDoi.cs"
if ($LASTEXITCODE) { throw 'Bien dich plugin loi' }
# VoAcad.cs: kich ban ket o cho hoi diem thi nam cho toi qua gio, khong doc EOF roi keu bip vo tan (da lam sap may 23/12, 24/12).
& "$FW\csc.exe" /nologo /platform:x64 /out:"$T\accoreconsole.exe" "$PSScriptRoot\VoAcad.cs"
if ($LASTEXITCODE) { throw 'Bien dich VoAcad loi' }
$env:ACAD_GOC = $ACAD; $ACAD = $T
Copy-Item "$GOC\03_DU_LIEU\vat_tu.json", "$GOC\03_DU_LIEU\khoi_luong.json", "$GOC\07_CAD\01_TRI_THUC_VE\TU_VUNG.md" $T

# Hang doi rieng cho lan thu: ca Mcp.exe lan accoreconsole deu doc bien moi truong nay.
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"
'vao', 'dang', 'ra' | ForEach-Object { New-Item -ItemType Directory "$T\hd\$_" | Out-Null }

$psi = New-Object Diagnostics.ProcessStartInfo "$T\TKPCCC.Mcp.exe"
$psi.UseShellExecute = $false; $psi.RedirectStandardInput = $true; $psi.RedirectStandardOutput = $true
$psi.StandardOutputEncoding = [Text.Encoding]::UTF8; $psi.CreateNoWindow = $true
$mcp = [Diagnostics.Process]::Start($psi)
function Gui($o) {
  $b = [Text.Encoding]::UTF8.GetBytes(($o | ConvertTo-Json -Depth 20 -Compress) + "`n")
  $mcp.StandardInput.BaseStream.Write($b, 0, $b.Length); $mcp.StandardInput.BaseStream.Flush()
}
function Nhan($ms) {
  $t = $mcp.StandardOutput.ReadLineAsync()
  if (-not $t.Wait($ms)) { throw 'May chu MCP khong tra loi' }
  $t.Result | ConvertFrom-Json
}
$loi = 0
function Kiem($dk, $ten) { if ($dk) { "DAT   $ten" } else { "LOI   $ten"; $script:loi++ } }

try {
  Gui @{ jsonrpc = '2.0'; id = 1; method = 'initialize'; params = @{ protocolVersion = '2025-06-18'; capabilities = @{}; clientInfo = @{ name = 'thu'; version = '0' } } }
  $r = Nhan 15000
  Kiem ($r.result.serverInfo.name -eq 'tkpccc-cad' -and $r.result.protocolVersion -eq '2025-06-18') 'initialize'
  $hd = [string]$r.result.instructions
  Kiem ($hd.Length -gt 200 -and $hd.Length -le 1900 -and $hd -match 'luoi_truc') "huong dan tom tat duoi 2 KB ($($hd.Length) ky tu)"
  $tv = [IO.File]::ReadAllText("$T\TU_VUNG.md"); $dau = $tv.IndexOf("`n---")   # do o FILE: Mcp.cs cat o 1900 nen $hd luon dat
  Kiem ($dau -gt 0 -and $dau -le 1900) "phan dau TU_VUNG.md khong qua 1900 ky tu ($dau ky tu)"
  Gui @{ jsonrpc = '2.0'; method = 'notifications/initialized' }
  Gui @{ jsonrpc = '2.0'; id = 2; method = 'tools/list' }
  $r = Nhan 15000
  Kiem (((@($r.result.tools) | ForEach-Object { $_.name }) -join ',') -eq 'cad_tt,cad_chay,cad_anh') 'tools/list co cad_tt, cad_chay, cad_anh'

  # Chua co song.json: phai bao ngay la AutoCAD chua mo, khong treo.
  Gui @{ jsonrpc = '2.0'; id = 3; method = 'tools/call'; params = @{ name = 'cad_chay'; arguments = @{ ops = @(@{ op = 'dem' }) } } }
  $r = Nhan 15000
  Kiem ($r.result.isError -eq $true -and $r.result.content[0].text -match 'AutoCAD') 'bao AutoCAD chua mo khi khong co nhip song'

  # Gia lam plugin con song, gui viec that, roi chay viec do bang accoreconsole nhu plugin se lam.
  '{"luc":"' + (Get-Date).ToUniversalTime().ToString('o') + '","ban_ve":"thu.dwg"}' | Set-Content -Encoding ascii "$T\hd\song.json"
  Gui @{ jsonrpc = '2.0'; id = 4; method = 'tools/call'; params = @{ name = 'cad_chay'; arguments = @{ ops = @(@{ op = 'luoi_truc'; x = @(3600, 3600); y = @(3600) }) } } }
  $viec = $null
  for ($i = 0; $i -lt 100 -and -not $viec; $i++) { Start-Sleep -Milliseconds 100; $viec = Get-ChildItem "$T\hd\vao\*.json" | Select-Object -First 1 }
  Kiem ($null -ne $viec) 'Mcp.exe ghi viec vao hang doi'
  if ($viec) {
    Move-Item $viec.FullName "$T\hd\dang\"
    @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\hd\dang\$($viec.Name)", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kb.scr"
    $p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb.out.txt"
    if (-not $p.WaitForExit(120000)) { Stop-Process -Id $p.Id -Force }
    # Review 15/11 (R3b viec 5): accoreconsole phai chay DLL vua build, khong phai ban bundle tu nap (Initialize in duong dan DLL)
    $nap = @([regex]::Matches(((Get-Content -Raw -Encoding Unicode "$T\kb.out.txt") -replace "`0", ''), 'plugin PCCC \(([^)]+)\)') | ForEach-Object { $_.Groups[1].Value })
    Kiem ($nap.Count -ge 1 -and @($nap | Where-Object { $_ -ine "$T\TKPCCC.Cad.dll" }).Count -eq 0) "DLL dang chay la ban vua build ($($nap -join ', ')); khac thi accoreconsole dang nap bundle tu nap: chay 07_CAD\cai_dat.bat /go roi thu lai"
    $r = Nhan 60000
    $kq = $r.result.content[0].text | ConvertFrom-Json
    Kiem ($r.result.isError -eq $false -and $kq.ok -eq $true -and $kq.ve -eq 29) "cad_chay tra ket qua cua plugin (ve = $($kq.ve), can 29)"
    Kiem (-not (Test-Path "$T\hd\dang\$($viec.Name)") -and -not (Test-Path "$T\hd\ra\$($viec.Name)")) 'hang doi don sach sau khi xong'
  }

  # hut_khoi: mot phong 20 x 15 m tren PCCC_VUNG, dat ten bang chu; plugin tra he, vung o "doc"
  '{"luc":"' + (Get-Date).ToUniversalTime().ToString('o') + '","ban_ve":"thu.dwg"}' | Set-Content -Encoding ascii "$T\hd\song.json"
  $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"; $env:TKPCCC_ONG_GIO_DIR = "$T\ong_gio"
  Gui @{ jsonrpc = '2.0'; id = 41; method = 'tools/call'; params = @{ name = 'cad_chay'; arguments = @{ ops = @(
    @{ op = 'net'; l = 'PCCC_VUNG'; kin = $true; p = @(@(0, 0), @(20000, 0), @(20000, 15000), @(0, 15000)) }, @{ op = 'chu'; l = 'TEN'; p = @(5000, 7000); t = 'HOI TRUONG'; cao = 300 },
    @{ op = 'hut_khoi'; cua_so = @(-2000, -2000, 22000, 17000); dat = @{ HK_TANG = 3; HK_NT_CAO = 3.5 } }, @{ op = 'hut_khoi'; cua_so = @(0, 0, 20000, 15000); dat = @{ HK_SAI = 1 } }) } } }
  $viec = $null
  for ($i = 0; $i -lt 100 -and -not $viec; $i++) { Start-Sleep -Milliseconds 100; $viec = Get-ChildItem "$T\hd\vao\*.json" | Select-Object -First 1 }
  if ($viec) {
    Move-Item $viec.FullName "$T\hd\dang\"
    @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\hd\dang\$($viec.Name)", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kb_hk.scr"
    $p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb_hk.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb_hk.out.txt"
    if (-not $p.WaitForExit(120000)) { Stop-Process -Id $p.Id -Force }
    $r = Nhan 60000
    $kq = $r.result.content[0].text | ConvertFrom-Json; $d = @($kq.doc)[0]
    Kiem (@($d.he).Count -eq 1 -and $d.he[0].q -gt 0 -and $d.he[0].h -gt 0 -and @($d.vung).Count -eq 1 -and $d.vung[0].hut -eq 1 -and $d.vung[0].dieu -match 'D\.2') "hut_khoi: mot phong ra mot he co Q, H, ly do ($($d.he[0].ten) q=$($d.he[0].q) h=$($d.he[0].h))"
    Kiem (@($kq.loi).Count -eq 1 -and $kq.loi[0].ly_do -match 'HK_SAI') "hut_khoi: ma o sai thi bao dung ma ($(@($kq.loi | ForEach-Object { $_.ly_do }) -join ' | '))"
  } else { Kiem $false 'hut_khoi: Mcp.exe khong ghi viec' }

  # Thao tac hoc tu ban ve mau (02/01): mot goi di dung duong AI dung. Nha 12 x 8 m: hanh lang 2 m o duoi co cua ra ngoai, tren la mot vung tach thanh hai phong.
  Copy-Item "$GOC\07_CAD\15_THU_VIEN_BLOCK\01_PCCC\PCCC_Blocks.dwg", "$GOC\07_CAD\15_THU_VIEN_BLOCK\01_PCCC\PCCC_DONG.dwg", "$GOC\07_CAD\15_THU_VIEN_BLOCK\01_PCCC\block_alias.json", `
    "$GOC\07_CAD\01_TRI_THUC_VE\ve\mau-thuyet-minh-pccc.md", "$GOC\03_DU_LIEU\so_do_dia_chi.json", "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T
  '{"luc":"' + (Get-Date).ToUniversalTime().ToString('o') + '","ban_ve":"thu.dwg"}' | Set-Content -Encoding ascii "$T\hd\song.json"
  $nha = @(-500, -500, 12500, 8500); $ra = @(, @(0, 1000))
  Gui @{ jsonrpc = '2.0'; id = 42; method = 'tools/call'; params = @{ name = 'cad_chay'; arguments = @{ ops = @(
    @{ op = 'tuong'; kin = $true; p = @(@(0, 0), @(12000, 0), @(12000, 8000), @(0, 8000)) }, @{ op = 'tuong'; p = @(@(0, 2000), @(12000, 2000)) },
    @{ op = 'cua'; p = @(0, 1000); w = 1000; ve = @(-1000, 1000) }, @{ op = 'cua'; p = @(3000, 2000); w = 900; ve = @(3000, 4000) }, @{ op = 'cua'; p = @(9000, 2000); w = 900; ve = @(9000, 4000) },
    @{ op = 'net'; l = 'PCCC_VUNG'; kin = $true; p = @(@(100, 100), @(11900, 100), @(11900, 1900), @(100, 1900)) }, @{ op = 'net'; l = 'PCCC_VUNG'; kin = $true; p = @(@(100, 2100), @(11900, 2100), @(11900, 7900), @(100, 7900)) },
    @{ op = 'tach_vung'; p = @(3000, 5000); qua = @(@(6000, 2000), @(6000, 8000)) }, @{ op = 'dat'; ma = 'BC_KHOI_DC'; p = @(@(3000, 5000), @(9000, 5000), @(6000, 1000)) },
    @{ op = 'chen'; ten = 'DP_TU_MODULE'; trang_thai = 'Tu trung tam'; p = @(1000, 3000) }, @{ op = 'dat'; ma = 'BC_R2ML'; p = @(1000, 3800) },
    @{ op = 'chuong_nut_den'; hop = $nha; loi_ra = $ra; ma = 'BC_NUTAN_DC'; ma_chuong = 'BC_COI_DEN_DC' }, @{ op = 'den_exit'; hop = $nha; loi_ra = $ra }, @{ op = 'day_bc'; hop = $nha; tu = @(1000, 3000); he = 'dia_chi'; ten = 'LOOP 1' },
    @{ op = 'vong_bv'; ma = 'BC_KHOI_DC'; r = 7.5 }, @{ op = 'thoat_nan'; p = @(@(100, 100), @(11900, 100), @(11900, 1900), @(100, 1900)) }, @{ op = 'thuyet_minh'; he = @('BC'); p = @(20000, 8000) },
    @{ op = 'so_do'; he = 'bc_dc'; p = @(0, -30000); tang = @(, @{ ten = 'TANG 1'; loop = 1; dem = @{ BC_KHOI_DC = 3; BC_NUTAN_DC = 1 } }) },
    @{ op = 'doc'; gi = 'thu_vien'; t = 'DP_TU' }, @{ op = 'dem' }) } } }
  $viec = $null
  for ($i = 0; $i -lt 100 -and -not $viec; $i++) { Start-Sleep -Milliseconds 100; $viec = Get-ChildItem "$T\hd\vao\*.json" | Select-Object -First 1 }
  if ($viec) {
    Move-Item $viec.FullName "$T\hd\dang\"
    @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_SPEC', "$T\hd\dang\$($viec.Name)", '_.QUIT', '_Y') -join "`r`n" | Set-Content -Encoding ascii "$T\kb_moi.scr"
    $p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb_moi.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb_moi.out.txt"
    if (-not $p.WaitForExit(120000)) { Stop-Process -Id $p.Id -Force }
    $r = Nhan 60000
    $r.result.content[0].text | Set-Content -Encoding UTF8 "$T\kb_moi.kq.json"
    $kq = $r.result.content[0].text | ConvertFrom-Json; $d = @{}; @($kq.doc) | ForEach-Object { $d[$(if ($_.op) { $_.op } else { $_.gi })] = $_ }
    Kiem ($r.result.isError -eq $false -and @($kq.loi | Where-Object { $_ }).Count -eq 0) "goi thao tac moi qua MCP khong loi ($(@($kq.loi | Where-Object { $_ } | ForEach-Object { "$($_.op): $($_.ly_do)" }) -join ' | '))"
    Kiem ($d.tach_vung.n -eq 2 -and $d.vong_bv.n -eq 3 -and $d.thoat_nan.n -eq 1 -and @($d.thuyet_minh.he).Count -eq 1 -and $d.chen.n -eq 1 -and $d.so_do.he -eq 'bc_dc' -and @($kq.day_bc).Count -eq 1 -and @($kq.day_bc[0].mach | Where-Object { $_.loai -eq 'vong' }).Count -eq 1) 'tach_vung, vong_bv, thoat_nan, thuyet_minh, chen, so_do bc_dc, day_bc tra ket qua qua MCP'
    Kiem ($kq.dem.BC_NUTAN_DC -eq 1 -and $kq.dem.BC_COI_DEN_DC -eq 1 -and $kq.dem.DEN_EXIT -ge 1 -and $kq.dem.DEN_SUCO -ge 1 -and $kq.dem.BC_KHOI_DC -eq 3) "chuong_nut_den, den_exit dat thiet bi qua MCP, so_do khong bi dem ($($kq.dem | ConvertTo-Json -Compress))"
  } else { Kiem $false 'goi thao tac moi: Mcp.exe khong ghi viec' }

  # cad_anh: Mcp.exe phai goi thanh goi {"ops":[{"op":"anh",...}]}. Thao tac "anh" that kiem o chay_thu.ps1;
  # o day dua chinh file viec sang "ra" lam ket qua gia de khong phai mo accoreconsole lan nua.
  '{"luc":"' + (Get-Date).ToUniversalTime().ToString('o') + '","ban_ve":"thu.dwg"}' | Set-Content -Encoding ascii "$T\hd\song.json"
  Gui @{ jsonrpc = '2.0'; id = 5; method = 'tools/call'; params = @{ name = 'cad_anh'; arguments = @{ hop = @(0, 0, 100, 100); rong = 800 } } }
  $viec = $null
  for ($i = 0; $i -lt 100 -and -not $viec; $i++) { Start-Sleep -Milliseconds 100; $viec = Get-ChildItem "$T\hd\vao\*.json" | Select-Object -First 1 }
  $g = if ($viec) { Get-Content -Raw -Encoding UTF8 $viec.FullName | ConvertFrom-Json }
  Kiem ($g -and $g.ops[0].op -eq 'anh' -and $g.ops[0].rong -eq 800 -and @($g.ops[0].hop).Count -eq 4) 'cad_anh ghi goi {op: anh, hop, rong} vao hang doi'
  if ($viec) {
    Move-Item $viec.FullName "$T\hd\ra\"
    $r = Nhan 15000
    Kiem ($r.result.isError -eq $false -and $r.result.content[0].text -match '"anh"') 'cad_anh tra ket qua cua plugin'
  }

  # Bot chat gan ban ve cua loi nhan vao env TKPCCC_CAD_BAN_VE (19/11): Mcp.exe ghi "ban_ve" vao goi, de ten AI tu ghi (ten cu trong hoi thoai).
  '{"luc":"' + (Get-Date).ToUniversalTime().ToString('o') + '","ban_ve":"thu.dwg"}' | Set-Content -Encoding ascii "$T\hd\song.json"
  $psi.EnvironmentVariables['TKPCCC_CAD_BAN_VE'] = 'D:\thu muc\Ban ve A.dwg'
  $mcp2 = [Diagnostics.Process]::Start($psi)
  try {
    $b = [Text.Encoding]::UTF8.GetBytes((@{ jsonrpc = '2.0'; id = 6; method = 'tools/call'; params = @{ name = 'cad_chay'; arguments = @{ ban_ve = 'cu.dwg'; ops = @(@{ op = 'dem' }) } } } | ConvertTo-Json -Depth 20 -Compress) + "`n")
    $mcp2.StandardInput.BaseStream.Write($b, 0, $b.Length); $mcp2.StandardInput.BaseStream.Flush()
    $viec = $null
    for ($i = 0; $i -lt 100 -and -not $viec; $i++) { Start-Sleep -Milliseconds 100; $viec = Get-ChildItem "$T\hd\vao\*.json" | Select-Object -First 1 }
    $g = if ($viec) { Get-Content -Raw -Encoding UTF8 $viec.FullName | ConvertFrom-Json }
    Kiem ($g -and $g.ban_ve -eq 'D:\thu muc\Ban ve A.dwg' -and $g.ops[0].op -eq 'dem') "env TKPCCC_CAD_BAN_VE ghi de ban_ve cua goi: $(if ($g) { $g.ban_ve })"
    if ($viec) { Move-Item $viec.FullName "$T\hd\ra\"; [void]$mcp2.StandardOutput.ReadLineAsync().Wait(15000) }
  }
  finally { $mcp2.StandardInput.Close(); if (-not $mcp2.WaitForExit(5000)) { $mcp2.Kill() } }

  # No moc A (f) 3: goi truoc chiem luong chinh (file nam trong "dang", timer Cau.cs khong keu) thi het gio phai bao "dang chay goi truoc", rut viec khoi "vao".
  '{"luc":"' + (Get-Date).ToUniversalTime().ToString('o') + '","ban_ve":"thu.dwg"}' | Set-Content -Encoding ascii "$T\hd\song.json"
  '{"ops":[{"op":"dem"}]}' | Set-Content -Encoding ascii "$T\hd\dang\goi_truoc.json"
  $psi.EnvironmentVariables['TKPCCC_CAD_CHO_GIAY'] = '1'
  $mcp3 = [Diagnostics.Process]::Start($psi)
  try {
    $b = [Text.Encoding]::UTF8.GetBytes((@{ jsonrpc = '2.0'; id = 7; method = 'tools/call'; params = @{ name = 'cad_chay'; arguments = @{ ops = @(@{ op = 'dem' }) } } } | ConvertTo-Json -Depth 20 -Compress) + "`n")
    $mcp3.StandardInput.BaseStream.Write($b, 0, $b.Length); $mcp3.StandardInput.BaseStream.Flush()
    $t3 = $mcp3.StandardOutput.ReadLineAsync()
    $tx = if ($t3.Wait(15000)) { [string]($t3.Result | ConvertFrom-Json).result.content[0].text } else { 'khong tra loi' }
    Kiem ($tx -match 'AutoCAD \u0111ang ch\u1ea1y g\u00f3i tr\u01b0\u1edbc' -and @(Get-ChildItem "$T\hd\vao\*.json").Count -eq 0) "het gio khi con goi trong 'dang': bao dang chay goi truoc, rut viec ($($tx.Length) ky tu)"
  }
  finally { $mcp3.StandardInput.Close(); if (-not $mcp3.WaitForExit(5000)) { $mcp3.Kill() }; Remove-Item "$T\hd\dang\goi_truoc.json" -ErrorAction SilentlyContinue }

  # Review no A NEN SUA 2: file cu (> 10 phut) nam lai trong "dang" (AutoCAD tat giua goi, khong ai don) thi KHONG bao "dang chay goi truoc".
  '{"luc":"' + (Get-Date).ToUniversalTime().ToString('o') + '","ban_ve":"thu.dwg"}' | Set-Content -Encoding ascii "$T\hd\song.json"
  '{"ops":[{"op":"dem"}]}' | Set-Content -Encoding ascii "$T\hd\dang\goi_cu.json"
  (Get-Item "$T\hd\dang\goi_cu.json").LastWriteTimeUtc = (Get-Date).ToUniversalTime().AddMinutes(-20)
  $mcp4 = [Diagnostics.Process]::Start($psi)
  try {
    $b = [Text.Encoding]::UTF8.GetBytes((@{ jsonrpc = '2.0'; id = 8; method = 'tools/call'; params = @{ name = 'cad_chay'; arguments = @{ ops = @(@{ op = 'dem' }) } } } | ConvertTo-Json -Depth 20 -Compress) + "`n")
    $mcp4.StandardInput.BaseStream.Write($b, 0, $b.Length); $mcp4.StandardInput.BaseStream.Flush()
    $t4 = $mcp4.StandardOutput.ReadLineAsync()
    $tx = if ($t4.Wait(15000)) { [string]($t4.Result | ConvertFrom-Json).result.content[0].text } else { 'khong tra loi' }
    Kiem ($tx -match 'AutoCAD \u0111ang b\u1eadn' -and $tx -notmatch 'g\u00f3i tr\u01b0\u1edbc' -and @(Get-ChildItem "$T\hd\vao\*.json").Count -eq 0) "het gio, file cu 20 phut trong 'dang': KHONG bao dang chay goi truoc, bao AutoCAD ban ($($tx.Length) ky tu)"
  }
  finally { $mcp4.StandardInput.Close(); if (-not $mcp4.WaitForExit(5000)) { $mcp4.Kill() }; Remove-Item "$T\hd\dang\goi_cu.json" -ErrorAction SilentlyContinue }

  # Review no A NEN SUA 3: plugin DA nhan goi nay (vao -> dang, giu ten) ma qua han + 30 s chua xong => bao "KHONG gui lai goi nay", khong bao "goi truoc".
  '{"luc":"' + (Get-Date).ToUniversalTime().ToString('o') + '","ban_ve":"thu.dwg"}' | Set-Content -Encoding ascii "$T\hd\song.json"
  $mcp5 = [Diagnostics.Process]::Start($psi)
  try {
    $b = [Text.Encoding]::UTF8.GetBytes((@{ jsonrpc = '2.0'; id = 9; method = 'tools/call'; params = @{ name = 'cad_chay'; arguments = @{ ops = @(@{ op = 'dem' }) } } } | ConvertTo-Json -Depth 20 -Compress) + "`n")
    $mcp5.StandardInput.BaseStream.Write($b, 0, $b.Length); $mcp5.StandardInput.BaseStream.Flush()
    $viec = $null
    for ($i = 0; $i -lt 50 -and -not $viec; $i++) { Start-Sleep -Milliseconds 100; $viec = Get-ChildItem "$T\hd\vao\*.json" | Select-Object -First 1 }
    if ($viec) { Move-Item $viec.FullName "$T\hd\dang\" }
    $t5 = $mcp5.StandardOutput.ReadLineAsync()
    $tx = if ($t5.Wait(45000)) { [string]($t5.Result | ConvertFrom-Json).result.content[0].text } else { 'khong tra loi' }
    Kiem ($viec -and $tx -match 'KH\u00d4NG g\u1eedi l\u1ea1i g\u00f3i n\u00e0y' -and $tx -notmatch 'g\u00f3i tr\u01b0\u1edbc') "qua han + 30 s, goi nay dang chay trong 'dang': bao KHONG gui lai goi nay ($($tx.Length) ky tu)"
  }
  finally { $mcp5.StandardInput.Close(); if (-not $mcp5.WaitForExit(5000)) { $mcp5.Kill() }; Remove-Item "$T\hd\dang\*.json" -ErrorAction SilentlyContinue }
}
finally { $mcp.StandardInput.Close(); if (-not $mcp.WaitForExit(5000)) { $mcp.Kill() } }
"Thu muc thu: $T"
if ($loi) { exit 1 } else { 'TAT CA DAT' }
