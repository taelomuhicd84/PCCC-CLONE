param([string]$G19, [string]$Src, [string]$Out)
$ErrorActionPreference = 'Stop'
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$nguon = @()
foreach ($d in @("$G19\05_NEN_TANG_TINH\cad", "$G19\10_THUY_LUC\cad")) {
  foreach ($f in Get-ChildItem "$d\*.cs") {
    if ((Get-Content -Raw -Encoding UTF8 $f.FullName) -match 'Autodesk') { continue }
    $nguon += $f.FullName
  }
}
$thu = @("$G19\04_KIEM_THU_TINH\ThuChung.cs", "$G19\04_KIEM_THU_TINH\Thu10_CaMau.cs") + @(Get-ChildItem "$Src\*.cs" | ForEach-Object FullName)
New-Item -ItemType Directory -Force $Out | Out-Null
$exe = "$Out\ThuRv.exe"
& "$FW\csc.exe" /nologo /target:exe /platform:x64 /codepage:65001 /out:"$exe" /r:System.Core.dll /r:System.Drawing.dll "/r:$FW\System.Web.Extensions.dll" $nguon $thu
if ($LASTEXITCODE) { Write-Host "CO LOI BIEN DICH"; exit 1 }
$env:TKPCCC_TT_DIR = $G19
[Console]::OutputEncoding = [Text.Encoding]::UTF8
Push-Location $Out
try { & $exe; $kq = $LASTEXITCODE } finally { Pop-Location }
exit $kq
