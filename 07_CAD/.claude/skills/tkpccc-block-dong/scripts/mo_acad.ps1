# mo_acad.ps1 [-Phut n]: mo MOT acad.exe that chay may_chu.scr, giu khoa Global\TKPCCC_ACAD toi khi no tat; qua gio thi tat dung PID minh mo. ASCII only.
param([int]$Phut=15)
$G='C:\TKPCCC_THU\hk2\bd'; New-Item -ItemType Directory -Force $G,"$G\log","$G\hd" | Out-Null
Copy-Item "$PSScriptRoot\may_chu.lsp" $G -Force
"(load `"C:/TKPCCC_THU/hk2/bd/may_chu.lsp`")`r`n(mc)`r`n_.QUIT`r`n_Y`r`n" | Set-Content -Encoding ascii "$G\may_chu.scr"
if(Get-Process acad -ErrorAction SilentlyContinue){'DANG CO ACAD MO, KHONG MO THEM'; exit 2}
Remove-Item "$G\dung.txt","$G\viec.lsp","$G\viec_chay.lsp","$G\kq.txt","$G\pid.txt" -ErrorAction SilentlyContinue
$env:TKPCCC_CAD_HANG_DOI="$G\hd"; $env:TKPCCC_CAI_DAT="$G\cai_dat.json"
$m=New-Object Threading.Mutex($false,'Global\TKPCCC_ACAD'); try{[void]$m.WaitOne()}catch [Threading.AbandonedMutexException]{}
try{
  if(Get-Process acad -ErrorAction SilentlyContinue){'DANG CO ACAD MO, KHONG MO THEM'; exit 2}
  $acad=if($env:ACAD_DIR){$env:ACAD_DIR}else{'C:\Program Files\Autodesk\AutoCAD 2021'}
  $p=Start-Process "$acad\acad.exe" -ArgumentList "/nologo /b `"$G\may_chu.scr`"" -PassThru
  $null=$p.Handle; $p.Id | Set-Content -Encoding ascii "$G\pid.txt"
  if(-not $p.WaitForExit($Phut*60000)){Stop-Process -Id $p.Id -Force; "QUA $Phut PHUT, DA TAT PID $($p.Id)"} else {"acad tu thoat, ma $($p.ExitCode)"}
}finally{$m.ReleaseMutex()}
