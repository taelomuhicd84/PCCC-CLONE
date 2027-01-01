# dong_acad.ps1: bao may_chu.lsp dung, dong em dung AutoCAD do mo_acad.ps1 mo (theo pid.txt). ASCII only.
$G='C:\TKPCCC_THU\hk2\bd'; New-Item -ItemType File -Force "$G\dung.txt" | Out-Null; $id=[int](Get-Content "$G\pid.txt")
if(@(Get-Process acad -ErrorAction SilentlyContinue).Count -ne 1 -or -not (Get-Process -Id $id -ErrorAction SilentlyContinue)){'Khong chac AutoCAD nao: khong dong, tu kiem tra'; exit 2}
# AutoCAD con ban thi COM tra RPC_E_CALL_REJECTED: thu lai toi 30 s (02/01: khong thu lai thi AutoCAD treo den het gio, giu khoa cua ca may)
for($k=0;$k -lt 30;$k++){ Start-Sleep 1; try{ $a=[Runtime.InteropServices.Marshal]::GetActiveObject('AutoCAD.Application.24'); foreach($d in @($a.Documents)){if($d){$d.Close($false)}}; $a.Quit(); break }catch{ if(-not (Get-Process -Id $id -ErrorAction SilentlyContinue)){break}; if($k -eq 29){"COM: $($_.Exception.Message)"} } }
for($i=0;$i -lt 20 -and (Get-Process -Id $id -ErrorAction SilentlyContinue);$i++){Start-Sleep 1}; if(Get-Process -Id $id -ErrorAction SilentlyContinue){'CHUA TAT'}else{"da tat sau $i s"}
