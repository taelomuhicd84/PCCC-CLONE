# Bien dich bo quet: Thu10_MangOng.cs + them.cs + rv\*.cs (chuong trinh cua nguoi review cuoi dot D) + QMain.cs -> %TEMP%\tt_quet\<Exe>.exe. G19 = thu muc 19_TINH_TOAN_PCCC can quet (mac dinh: cung cay voi file nay).
param([string]$G19 = "$PSScriptRoot\..\..\..", [string]$Exe = 'quet')
$G19 = (Resolve-Path $G19).Path
$RA = "$env:TEMP\tt_quet"; New-Item -ItemType Directory -Force $RA | Out-Null
$FW = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$u = [Text.Encoding]::UTF8
$t = [IO.File]::ReadAllText("$G19\04_KIEM_THU_TINH\Thu10_MangOng.cs", $u).TrimEnd()
[IO.File]::WriteAllText("$RA\$Exe.cs", $t.Substring(0, $t.LastIndexOf('}')) + ((@("$PSScriptRoot\them.cs") + @(Get-ChildItem "$PSScriptRoot\rv\*.cs" | ForEach-Object FullName) | ForEach-Object { [IO.File]::ReadAllText($_, $u) }) -join "`n") + "}`n", (New-Object Text.UTF8Encoding($false)))
$nguon = @()
foreach ($d in "$G19\05_NEN_TANG_TINH\cad", "$G19\10_THUY_LUC\cad") { foreach ($f in Get-ChildItem "$d\*.cs") { if ((Get-Content -Raw -Encoding UTF8 $f.FullName) -match 'Autodesk') { continue }; $nguon += $f.FullName } }
& "$FW\csc.exe" /nologo /optimize+ /target:exe /platform:x64 /codepage:65001 /main:QMain /out:"$RA\$Exe.exe" /r:System.Core.dll /r:System.Drawing.dll "/r:$FW\System.Web.Extensions.dll" $nguon "$G19\04_KIEM_THU_TINH\ThuChung.cs" "$G19\04_KIEM_THU_TINH\Thu10_CaMau.cs" "$RA\$Exe.cs" "$PSScriptRoot\QMain.cs"
if ($LASTEXITCODE -eq 0) { "$RA\$Exe.exe" }
exit $LASTEXITCODE
