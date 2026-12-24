# viec.ps1 -F <file lsp> [-Giay n]: giao mot viec cho AutoCAD dang mo, cho ket qua, in phan kq.txt moi. ASCII only.
param([Parameter(Mandatory=$true)][string]$F,[int]$Giay=90)
$G='C:\TKPCCC_THU\hk2\bd'; $k0=@(Get-Content "$G\kq.txt" -ErrorAction SilentlyContinue).Count
Copy-Item $F "$G\viec.tmp"; Move-Item "$G\viec.tmp" "$G\viec.lsp" -Force
for($i=0;$i -lt $Giay*2;$i++){ Start-Sleep -Milliseconds 500; $d=@(Get-Content "$G\kq.txt" -ErrorAction SilentlyContinue); if($d.Count -gt $k0 -and $d[-1] -eq 'HET'){break} }
$d | Select-Object -Skip $k0
"--- log moi nhat"; $l=Get-ChildItem "$G\log" -Filter *.log | Sort-Object LastWriteTime | Select-Object -Last 1; if($l){$l.FullName; $l.Length}
