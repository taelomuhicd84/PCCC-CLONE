# Test tong viec tinh toan PCCC: build roi chay_thu + thu_mcp song song (khoang 7 phut), in dong LOI va so dem. Khong sua file trong $W khi dang chay.
# powershell -NoProfile -ExecutionPolicy Bypass -File test_tong.ps1 -W <worktree hoac goc repo> -Log <thu muc log> -Main <goc repo cay chinh>
param([Parameter(Mandatory = $true)][string]$W, [Parameter(Mandatory = $true)][string]$Log, [Parameter(Mandatory = $true)][string]$Main)
$env:TKPCCC_DU_LIEU = $Main
New-Item -ItemType Directory -Force $Log | Out-Null
$t0 = Get-Date
& cmd /c "`"$W\07_CAD\build.bat`" < nul" *> "$Log\build.log"
"build exit=$LASTEXITCODE  $([int]((Get-Date)-$t0).TotalSeconds)s"
if ($LASTEXITCODE -ne 0) { exit 1 }
$ds = @()
foreach ($ten in 'chay_thu', 'thu_mcp') {
  $p = Start-Process powershell -ArgumentList '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$W\07_CAD\04_KIEM_THU\$ten.ps1`"" -NoNewWindow -PassThru -RedirectStandardOutput "$Log\$ten.log" -RedirectStandardError "$Log\$ten.err"
  $null = $p.Handle   # giu handle ngay, khong thi mat ma thoat
  $ds += , @($ten, $p)
}
foreach ($d in $ds) { $d[1].WaitForExit(); "$($d[0]) exit=$($d[1].ExitCode)  $([int]((Get-Date)-$t0).TotalSeconds)s" }
foreach ($ten in 'chay_thu', 'thu_mcp') {
  $dong = @(Get-Content "$Log\$ten.log" -Encoding UTF8)
  $so = foreach ($k in 'DAT ', 'LOI ', 'BO QUA \(') { @($dong -match "^\s*$k").Count }
  "== $ten  DAT $($so[0])  LOI $($so[1])  BO QUA $($so[2])"
  $dong | Where-Object { $_ -match '^\s*LOI |TAT CA DAT|19_TINH' }
  if ((Get-Item "$Log\$ten.err").Length) { Get-Content "$Log\$ten.err" -Tail 10 }
}
