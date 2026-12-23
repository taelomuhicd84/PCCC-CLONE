# Review C5 (chi doc): xac nhan PCCC_TT_NGUON Enter = giu (khong phai tu chon) va PCCC_TT_TANG ngoai hop thoai them dong tang moi.
# Thu muc rieng duoi %TEMP%, khong cham repo / worktree / bundle.
$ErrorActionPreference = 'Stop'
$WT = 'C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\.claude\worktrees\tinh-toan-pccc\07_CAD\19_TINH_TOAN_PCCC'
$ACAD = 'C:\Program Files\Autodesk\AutoCAD 2021'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$T = Join-Path $env:TEMP ('tkpccc_rv_c5_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Force $T | Out-Null
$kq = & powershell -NoProfile -ExecutionPolicy Bypass -File "$WT\04_KIEM_THU_TINH\bien_dich_thu.ps1" -Ra "$T\dll"
$kq | Where-Object { $_ -notmatch 'warning CS' } | Write-Host
if (-not ($kq -match '^OK ')) { Write-Host 'LOI bien dich'; exit 1 }
& "$FW\csc.exe" /nologo /target:library /platform:x64 /codepage:65001 /out:"$T\dll\ThuCadTinh.dll" `
  "/r:$ACAD\acdbmgd.dll" "/r:$ACAD\accoremgd.dll" "/r:$T\dll\TKPCCC.Cad.dll" "$WT\04_KIEM_THU_TINH\ThuCadTinh.cs" | Out-Null
if ($LASTEXITCODE) { Write-Host 'LOI bien dich ThuCadTinh'; exit 1 }
$env:TKPCCC_TT_DIR = $WT
$dong = @('INSUNITS', '4', 'NETLOAD', "`"$T\dll\TKPCCC.Cad.dll`"", 'NETLOAD', "`"$T\dll\ThuCadTinh.dll`"", '_.SAVEAS', '2018', "`"$T\n.dwg`"",
  # 1) quet lan dau, chon diem nguon sprinkler 0,0 (dau ong chinh ca A)
  'THU_TT_DUNG', 'A', 'PCCC_TT_THUYLUC', '', '', '0', 'Khong', '0,0', '', '',
  # 2) PCCC_TT_NGUON: Enter, Enter (HUONG_DAN 4.8 / DS_LENH: "Enter = tu chon")
  'PCCC_TT_NGUON', '', '',
  # 3) PCCC_TT_TANG ngoai hop thoai (nhu the palette), hai lan
  'THU_TT_DUNG', 'TRANGTHAI', 'PCCC_TT_TANG', '', '', 'THU_TT_DUNG', 'TRANGTHAI', 'PCCC_TT_TANG', '', '', 'THU_TT_DUNG', 'TRANGTHAI',
  # 4) phien moi: PCCC_TT_TANG co khung truoc, roi PCCC_TT_THUYLUC go tay (lan quet dau cua ban ve)
  'THU_TT_DUNG', 'A', 'PCCC_TT_TANG', '-5000,-10000', '30000,10000', '0,0', 'THU_TT_DUNG', 'TRANGTHAI',
  'PCCC_TT_THUYLUC', '', '', '0', 'Khong', '', '', '', 'THU_TT_DUNG', 'TRANGTHAI',
  '_.QSAVE')
($dong -join "`r`n") + "`r`n" | Set-Content -Encoding ascii "$T\n.scr"
$p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\n.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\n.out.txt"
if (-not $p.WaitForExit(300000)) { Stop-Process -Id $p.Id -Force; Write-Host 'LOI qua 5 phut' }
$out = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes("$T\n.out.txt")) -replace "`0", ''
[IO.File]::WriteAllText("$T\n.out.utf8.txt", $out, (New-Object Text.UTF8Encoding($false)))
Write-Host "THU MUC: $T"
