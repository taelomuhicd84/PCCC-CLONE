# boc.ps1 [-Lenh HM_BOC|HM_ANH] [-Han 240]: bien dich BocMau.cs roi chay trong MOT accoreconsole (giu khoa chung ca may Global\TKPCCC_ACAD). ASCII only.
# Tep dang doc ma accoreconsole sap hoac qua han (giay) thi ghi hong.txt va chay tiep tep sau. Chay lai duoc: tep da co ket qua thi bo qua.
# Can: <HM_THU_MUC>\ds.txt + dwg\ (gom.py chep) hoac to.txt (HM_ANH). AutoCAD khong o o C thi dat $env:ACAD_DIR.
param([string]$Lenh = 'HM_BOC', [int]$Han = 240)
$ErrorActionPreference = 'Stop'
$W = if ($env:HM_THU_MUC) { $env:HM_THU_MUC } else { 'C:\TKPCCC_THU\hocmau' }
$env:HM_THU_MUC = $W
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$CAD = (Resolve-Path "$PSScriptRoot\..\..\..\..").Path
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$B = "$W\bin"
New-Item -ItemType Directory -Force $B, "$W\boc", "$W\anh", "$W\dwg", "$W\to" | Out-Null
$m = New-Object Threading.Mutex($false, 'Global\TKPCCC_ACAD')
try { [void]$m.WaitOne() } catch [Threading.AbandonedMutexException] { }
try {
  while (@(Get-Process accoreconsole -ErrorAction SilentlyContinue).Count -gt 0) { Start-Sleep -Milliseconds 500 }
  & "$FW\csc.exe" /nologo /optimize+ /target:library /platform:x64 /codepage:65001 /out:"$B\BocMau.dll" /r:"$ACAD\acdbmgd.dll" /r:"$ACAD\accoremgd.dll" /r:System.Core.dll /r:System.Drawing.dll `
    "$PSScriptRoot\BocMau.cs" "$CAD\19_TINH_TOAN_PCCC\05_NEN_TANG_TINH\cad\SoVn.cs"
  if ($LASTEXITCODE) { throw 'Bien dich BocMau.dll loi' }
  & "$FW\csc.exe" /nologo /platform:x64 /out:"$B\accoreconsole.exe" "$CAD\04_KIEM_THU\VoAcad.cs"
  if ($LASTEXITCODE) { throw 'Bien dich VoAcad loi' }
  $env:ACAD_GOC = $ACAD
  Copy-Item "$CAD\15_THU_VIEN_BLOCK\01_PCCC\PCCC_Blocks.dwg" "$B\nen.dwg" -Force
  [IO.File]::WriteAllText("$B\chay.scr", ("FILEDIA`r`n0`r`n(command `"_.NETLOAD`" `"" + $B.Replace('\', '/') + "/BocMau.dll`")`r`n$Lenh`r`n_.QUIT`r`n_Y`r`n"), [Text.Encoding]::ASCII)
  Start-Process powershell -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$CAD\04_KIEM_THU\canh_may.ps1`" -Cha $PID -ThuMuc `"$B`""
  while ($true) {
    [IO.File]::WriteAllText("$W\dang.txt", '')
    $p = Start-Process "$B\accoreconsole.exe" -ArgumentList "/i `"$B\nen.dwg`" /s `"$B\chay.scr`" /l en-US" -WorkingDirectory $B -NoNewWindow -PassThru -RedirectStandardOutput "$B\chay.out.txt"
    $vi = 'sap'
    while (-not $p.WaitForExit(500)) {
      if (((Get-Date) - (Get-Item "$W\dang.txt").LastWriteTime).TotalSeconds -gt $Han) { $vi = 'qua gio'; Stop-Process -Id $p.Id -Force; [void]$p.WaitForExit(20000) }
    }
    $d = [IO.File]::ReadAllText("$W\dang.txt").Trim()
    if ($d -eq 'XONG') { break }
    if ($d -eq '') { Get-Content "$B\chay.out.txt" -Encoding Unicode -Tail 15; throw 'accoreconsole khong chay duoc lenh (NETLOAD bi chan? xem SECURELOAD, TRUSTEDPATHS)' }
    Add-Content -Encoding ascii "$W\hong.txt" "$d|$vi"
    "$vi o $d, chay tiep"
  }
} finally { $m.ReleaseMutex() }
"$Lenh xong: $((Get-ChildItem "$W\boc" -Filter *.gz).Count) tep da boc, $(if (Test-Path "$W\hong.txt") { (Get-Content "$W\hong.txt").Count } else { 0 }) hong, $((Get-ChildItem "$W\anh" -Filter *.png).Count) anh block"
