# canh_may.ps1 -Cha <PID tien trinh goi> -ThuMuc <thu muc thu cua luot do>: tat accoreconsole bi ket truoc khi no lam sap may. ASCII only.
# Vi sao (23/12): kich ban lech dau nhac (vd _.QUIT roi vao cho hoi diem) roi het, accoreconsole in "Invalid point." va keu bip khong ngung; moi tieng bip taskhostw mo mot luong,
# 12 giay = 35.000 luong, 2,4 GB, vai phut la het RAM (man hinh xanh 0xEF). Script nao goi accoreconsole thi bat canh ngay sau khi tao thu muc thu:
#   Start-Process powershell -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"<repo>\07_CAD\04_KIEM_THU\canh_may.ps1`" -Cha $PID -ThuMuc `"$T`""
# Tat khi: file ra (<ten>.out.txt canh <ten>.scr) dung yen 2 giay o "Invalid point." (luc ket co luot keu bip, co luot im), hoac taskhostw > 1500 luong,
# hoac RAM trong < 1,2 GB (may it RAM: dat bien TKPCCC_RAM_MIN, don vi GB, vd 0.5). Ket im o cho hoi khac khong hai may: script goi tu tat bang WaitForExit(han). CHI tat accoreconsole co duong dan thu muc thu do trong dong lenh. Moi lan tat ghi <ThuMuc>\canh_may.txt.
# accoreconsole sap thi AutoCAD bung bang "AutoCAD Error Report" (senddmp.exe) len man hinh nguoi dung: tu dong bang do, khong gui bao cao (nguoi dung dan 26/12).
# -ChiDongBang: chi dong bang, khong tat gi (script da co cach chan ket rieng).
# Cha thoat (ke ca Ctrl+C, bi tat ngang) thi tat accoreconsole con sot cua luot do roi tu thoat.
param([Parameter(Mandatory = $true)][int]$Cha, [Parameter(Mandatory = $true)][string]$ThuMuc, [switch]$ChiDongBang)
$ThuMuc = $ThuMuc.TrimEnd('\') + '\'
function AcadCuaToi { Get-CimInstance Win32_Process -Filter "Name='accoreconsole.exe'" | Where-Object { $_.CommandLine -and $_.CommandLine.IndexOf($ThuMuc, [StringComparison]::OrdinalIgnoreCase) -ge 0 } }
Add-Type -Namespace TK -Name CuaSo -MemberDefinition @'
[DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern System.IntPtr FindWindow(string lop, string ten);
[DllImport("user32.dll")] public static extern bool PostMessage(System.IntPtr h, uint m, System.IntPtr w, System.IntPtr l);
'@
function DongBaoLoi {
  $h = [TK.CuaSo]::FindWindow([NullString]::Value, 'AutoCAD Error Report')
  if ($h -eq [IntPtr]::Zero) { return }
  [void][TK.CuaSo]::PostMessage($h, 0x10, [IntPtr]::Zero, [IntPtr]::Zero)   # WM_CLOSE, nhu bam dau X
  "$(Get-Date -f 'dd HH:mm:ss') DONG bang AutoCAD Error Report" | Add-Content -Encoding ascii -LiteralPath ($ThuMuc + 'canh_may.txt')
}
$dung = @{}
$ramMin = if ($env:TKPCCC_RAM_MIN) { [double]$env:TKPCCC_RAM_MIN } else { 1.2 }
function KetHoiDiem($p) {
  if ($p.CommandLine -notmatch '/s\s+"?([^"]+?)\.scr') { return $false }
  try { $f = [IO.File]::Open($Matches[1] + '.out.txt', 'Open', 'Read', 'ReadWrite') } catch { return $false }
  try { $n = $f.Length; $b = New-Object byte[] ([math]::Min(80, $n)); [void]$f.Seek(-$b.Length, 'End'); [void]$f.Read($b, 0, $b.Length) } finally { $f.Close() }
  $k = "$($p.ProcessId) $n"
  if (([Text.Encoding]::ASCII.GetString($b) -replace "`0", '') -notmatch 'Invalid point\.\s*$') { return $false }
  if (-not $dung[$k]) { $dung[$k] = Get-Date }
  ((Get-Date) - $dung[$k]).TotalSeconds -ge 2
}
function TatAcad($vi, $ds) {
  foreach ($p in $ds) {
    Stop-Process -Id $p.ProcessId -Force -ErrorAction SilentlyContinue
    "$(Get-Date -f 'dd HH:mm:ss') TAT $($p.ProcessId) ($vi): $($p.CommandLine)" | Add-Content -Encoding ascii -LiteralPath ($ThuMuc + 'canh_may.txt')
  }
}
$tr = Get-Process -Id $Cha -ErrorAction SilentlyContinue
while ($tr -and -not $tr.HasExited) {
  Start-Sleep -Milliseconds 400
  DongBaoLoi
  if ($ChiDongBang -or -not (Get-Process accoreconsole -ErrorAction SilentlyContinue)) { continue }
  $lu = (Get-Process taskhostw -ErrorAction SilentlyContinue | ForEach-Object { $_.Threads.Count } | Measure-Object -Maximum).Maximum
  $ram = [math]::Round((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1MB, 1)
  if ($lu -gt 1500 -or $ram -lt $ramMin) { TatAcad "taskhostw $lu luong, RAM trong $ram GB" (AcadCuaToi); continue }
  TatAcad 'dung o Invalid point.' @(AcadCuaToi | Where-Object { KetHoiDiem $_ })
}
if (-not $ChiDongBang) { TatAcad 'tien trinh cha da thoat' (AcadCuaToi) }
Start-Sleep -Seconds 3; DongBaoLoi   # kich ban cuoi sap thi bang hien sau khi cha thoat
