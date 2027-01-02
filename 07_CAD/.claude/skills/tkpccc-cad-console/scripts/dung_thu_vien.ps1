# Ve lai hinh trong PCCC_Blocks.dwg theo hinh_bc.json + vat_tu.json hien tai, them ma moi, KHONG mat block nguoi dung da sua bang BEDIT. ASCII only.
#   dung_thu_vien.ps1 -Dll <thu muc co TKPCCC.Cad.dll> [-Cu origin/main] [-Ra C:\TKPCCC_THU\thu_vien]
# 1. Dung thu vien tu du lieu CU (git show <Cu>) de biet hinh mac dinh cu. 2. Ma nao hinh_bc.json doi ma block trong PCCC_Blocks.dwg con dung hinh mac dinh cu
# thi bo di cho PCCC_LIB ve lai; khac hinh cu = nguoi dung da sua: giu, bao ten. 3. So tung block: ngoai ma doi, ma moi thi phai y nguyen.
# Ket qua: <Ra>\moi\PCCC_Blocks.dwg, tu chep vao 15_THU_VIEN_BLOCK\01_PCCC sau khi doc dong cuoi. May chi mot accoreconsole: script tu giu khoa Global\TKPCCC_ACAD.
param([Parameter(Mandatory = $true)][string]$Dll, [string]$Cu = 'origin/main', [string]$Ra = 'C:\TKPCCC_THU\thu_vien')
$ErrorActionPreference = 'Stop'
$CAD = (Resolve-Path "$PSScriptRoot\..\..\..\..").Path; $TV = "$CAD\15_THU_VIEN_BLOCK\01_PCCC"
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$env:TKPCCC_MAU_RIENG = "$Ra\rieng"; $env:TKPCCC_CAI_DAT = "$Ra\cai_dat.json"; $env:TKPCCC_CAD_HANG_DOI = "$Ra\hd"
# Chi xoa thu muc trong hoac thu muc co tep dau cua chinh kich ban nay
$dau = "$Ra\dung_thu_vien.dau"
if (Test-Path -LiteralPath $Ra) {
  if ((Get-ChildItem -LiteralPath $Ra -Force) -and -not (Test-Path -LiteralPath $dau)) { throw "-Ra $Ra dang co du lieu, khong phai thu muc nhap cua dung_thu_vien.ps1: chon thu muc khac hoac tu xoa" }
  Remove-Item -LiteralPath $Ra -Recurse -Force
}
New-Item -ItemType Directory "$Ra\cu", "$Ra\moi", "$Ra\rieng" | Out-Null
'' | Set-Content -Encoding ascii $dau
foreach ($d in 'cu', 'moi') { Copy-Item "$Dll\TKPCCC.Cad.dll" "$Ra\$d" }
# git ghi thang ra tep: di qua ong dan PowerShell thi hong dau tieng Viet
foreach ($f in @('03_DU_LIEU/vat_tu.json', 'vat_tu.json'), @('07_CAD/15_THU_VIEN_BLOCK/01_PCCC/hinh_bc.json', 'hinh_bc.json')) {
  $p = Start-Process git -ArgumentList "-C `"$CAD`" show $($Cu):$($f[0])" -NoNewWindow -Wait -PassThru -RedirectStandardOutput "$Ra\cu\$($f[1])"
  if ($p.ExitCode) { throw "git show $($Cu):$($f[0]) loi" }
}
Copy-Item "$CAD\..\03_DU_LIEU\vat_tu.json", "$TV\hinh_bc.json" "$Ra\moi"; Copy-Item "$TV\PCCC_Blocks.dwg" "$Ra\goc.dwg"; '{}' | Set-Content -Encoding ascii "$Ra\cai_dat.json"
# Moi doi tuong cua moi block mot dong (bo handle, chu so huu); dong MS: cho bay mau trong model space.
@'
(defun tv-ghi (tep / o b ten e s i d)
  (setq o (open tep "w") b (tblnext "BLOCK" T))
  (while b
    (setq ten (cdr (assoc 2 b)) e (if (= (substr ten 1 1) "*") nil (tblobjname "BLOCK" ten)))
    (if e (while (setq e (entnext e))
      (setq d (vl-remove-if '(lambda (x) (member (car x) '(-2 -1 5 102 330 360))) (entget e)))
      (write-line (strcat ten "|" (vl-prin1-to-string d)) o)))
    (setq b (tblnext "BLOCK")))
  (if (setq s (ssget "X" '((0 . "INSERT") (410 . "Model")))) (repeat (setq i (sslength s)) (setq e (entget (ssname s (setq i (1- i)))))
    (write-line (strcat "MS|" (cdr (assoc 2 e)) "|" (rtos (cadr (assoc 10 e)) 2 3) "," (rtos (caddr (assoc 10 e)) 2 3)) o)))
  (close o) (princ))
(defun tv-bo (ds / b s) (foreach b ds (if (setq s (ssget "X" (list '(0 . "INSERT") (cons 2 b)))) (command "_.ERASE" s "")) (command "_.-PURGE" "_B" b "_N")) (princ))
(defun tv-bay (/ s i n e) (setq s (ssget "X" '((0 . "INSERT") (410 . "Model"))) n (sslength s) i 0)
  (while (< i n) (setq e (entget (ssname s (- n 1 i)))) (entmod (subst (list 10 (* 1000.0 (rem i 8)) (* -1000.0 (/ i 8)) 0.0) (assoc 10 e) e)) (setq i (1+ i))) (princ))
'@ | Set-Content -Encoding ascii "$Ra\tv.lsp"
$R = $Ra -replace '\\', '/'
function Chay($ten, $mo, $dong) {
  (@("(load `"$R/tv.lsp`")") + $dong + @('_.QUIT', '_Y')) -join "`r`n" | Set-Content -Encoding ascii "$Ra\$ten.scr"
  $a = "/s `"$Ra\$ten.scr`" /l en-US"; if ($mo) { $a = "/i `"$mo`" $a" }
  $p = Start-Process "$ACAD\accoreconsole.exe" -ArgumentList $a -WorkingDirectory $Ra -NoNewWindow -PassThru -RedirectStandardOutput "$Ra\$ten.out.txt"
  if (-not $p.WaitForExit(180000)) { Stop-Process -Id $p.Id -Force; throw "accoreconsole qua 3 phut: $Ra\$ten.out.txt" }
}
$SS = "$PSScriptRoot\so_thu_vien.py"
$khoa = New-Object Threading.Mutex($false, 'Global\TKPCCC_ACAD'); try { [void]$khoa.WaitOne() } catch [Threading.AbandonedMutexException] { }
try {
  Chay 'b1' '' @('INSUNITS', '4', 'NETLOAD', "`"$Ra\cu\TKPCCC.Cad.dll`"", 'PCCC_LIB', '')
  Chay 'b2' "$Ra\cu\PCCC_Blocks.dwg" @("(tv-ghi `"$R/cu.txt`")")
  Chay 'b3' "$Ra\goc.dwg" @("(tv-ghi `"$R/goc.txt`")")
  & python -X utf8 $SS chon $Ra; if ($LASTEXITCODE) { throw 'so_thu_vien.py chon loi' }
  Chay 'b4' "$Ra\goc.dwg" @("(tv-bo '($(Get-Content "$Ra\bo.txt")))", '_.SAVEAS', '2018', "`"$Ra\moi\PCCC_Blocks.dwg`"")
  Chay 'b5' '' @('INSUNITS', '4', 'NETLOAD', "`"$Ra\moi\TKPCCC.Cad.dll`"", 'PCCC_LIB', '')
  Chay 'b6' "$Ra\moi\PCCC_Blocks.dwg" @('(tv-bay)', "(tv-ghi `"$R/moi.txt`")", '_.ZOOM', '_E', '_.QSAVE')
} finally { $khoa.ReleaseMutex() }
& python -X utf8 $SS so $Ra
exit $LASTEXITCODE
