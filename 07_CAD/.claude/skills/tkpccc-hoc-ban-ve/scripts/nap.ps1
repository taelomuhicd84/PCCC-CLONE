# nap.ps1 -Ds <danh sach .json cua "gom.py nap">: lenh PCCC_NAPBLOCK chep hinh vao kho, roi chen lai tung hinh, dat canh anh boc tu ban goc.
# Ra canh danh sach: .log (moi muc mot dong NAP), _doi_chieu.png. Tu giu khoa Global\TKPCCC_ACAD. Chay build.bat truoc; duong dan danh sach phai la ASCII. ASCII only.
param([Parameter(Mandatory = $true)][string]$Ds)
$ErrorActionPreference = 'Stop'
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$CAD = (Resolve-Path "$PSScriptRoot\..\..\..\..").Path
$Ds = (Resolve-Path $Ds).Path; $log = [IO.Path]::ChangeExtension($Ds, '.log')
$T = Join-Path $env:TEMP ('tkpccc_nap_' + [guid]::NewGuid().ToString('N').Substring(0, 8)); New-Item -ItemType Directory $T | Out-Null
$m = New-Object Threading.Mutex($false, 'Global\TKPCCC_ACAD')
try { [void]$m.WaitOne() } catch [Threading.AbandonedMutexException] { }
try {
  # kb.scr ghi bang ASCII, duong dan repo co dau thi hong: chay ban chep trong $T, nguon_vat_tu.txt chi ve kho block cua repo
  Copy-Item "$CAD\TKPCCC.bundle\Contents\*" $T -Include TKPCCC.Cad.dll, *.json
  [IO.File]::WriteAllText("$T\nguon_vat_tu.txt", "$CAD\..\03_DU_LIEU\vat_tu.json"); $env:TKPCCC_CAD_DLL = "$T\TKPCCC.Cad.dll"
  while (@(Get-Process accoreconsole -ErrorAction SilentlyContinue).Count -gt 0) { Start-Sleep -Milliseconds 500 }
  @('INSUNITS', '4', 'NETLOAD', "`"$T\TKPCCC.Cad.dll`"", 'PCCC_NAPBLOCK', "`"$Ds`"") -join "`r`n" | Set-Content -Encoding ascii "$T\kb.scr"
  $p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList "/s `"$T\kb.scr`" /l en-US" -WorkingDirectory $T -NoNewWindow -PassThru -RedirectStandardOutput "$T\kb.out.txt"
  if (-not $p.WaitForExit(900000)) { Stop-Process -Id $p.Id -Force; throw "PCCC_NAPBLOCK qua 15 phut, xem $T\kb.out.txt" }
  (Get-Content -Raw -Encoding Unicode "$T\kb.out.txt") -replace "`b", '' | Set-Content -Encoding utf8 $log
  python -X utf8 "$PSScriptRoot\doi_chieu.py" spec $Ds "$T\in.json"
  & "$CAD\.claude\skills\tkpccc-ve-cad\scripts\chay_spec.ps1" -Spec "$T\in.json" | Out-Null
} finally { $m.ReleaseMutex(); Remove-Item Env:\TKPCCC_CAD_DLL -ErrorAction SilentlyContinue }
Get-Content -Encoding utf8 $log | Where-Object { $_ -match 'nap=|\[TKPCCC\] NAP .*L.I' }
$anh = @(Get-ChildItem "$T\anh\in_*.png" | Sort-Object { [int]($_.BaseName -replace '\D') } | ForEach-Object { $_.FullName })
python -X utf8 "$PSScriptRoot\doi_chieu.py" so $Ds @anh
Remove-Item -Recurse -Force $T
