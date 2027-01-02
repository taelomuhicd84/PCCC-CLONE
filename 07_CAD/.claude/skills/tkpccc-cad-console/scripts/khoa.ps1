# khoa.ps1 -Tep <ps1> [-Doi "<doi so>"]: giu khoa Global\TKPCCC_ACAD roi chay mot kich ban dung accoreconsole. ASCII only.
param([Parameter(Mandatory = $true)][string]$Tep, [string]$Doi = '')
if ($Doi -match '-Chi\b') { throw 'chay_thu.ps1 -Chi tu giu khoa: goi thang, boc them khoa.ps1 la tu khoa nhau' }
$m = New-Object Threading.Mutex($false, 'Global\TKPCCC_ACAD')
try { [void]$m.WaitOne() } catch [Threading.AbandonedMutexException] { }
$ma = 1
try {
  $p = Start-Process powershell -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$Tep`" $Doi" -NoNewWindow -PassThru -Wait
  $ma = $p.ExitCode
} finally { $m.ReleaseMutex() }
exit $ma
