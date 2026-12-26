# Thu tren AutoCAD CO GIAO DIEN (khong nam trong bo bat buoc): script tu mo mot AutoCAD that khoang 1-2 phut roi tu tat.
# Nap ban build trong bundle (chay 07_CAD\build.bat truoc) tu mot thu muc tam, mo palette PCCC (lenh PCCC, PCCC_BLOCK, phim tat PHX = PCCC_HELP), roi goi may chu MCP that
# (07_CAD\18_MCP\TKPCCC.Mcp.exe) qua cau noi: cad_tt, cad_chay (pdf + rai + tuyen + anh), cad_anh; PCCC_DAT go ? (bang chon vat tu). Doc bang bang UI Automation.
# Chi chay khi KHONG co AutoCAD nao dang mo. Thu vien block, anh, hang doi deu nam trong thu muc tam: khong dung toi file cua nguoi dung.
# Chay: powershell -ExecutionPolicy Bypass -File 07_CAD\04_KIEM_THU\thu_gui.ps1     (file chi dung chu ASCII)
$ErrorActionPreference = 'Stop'
$ACAD = if ($env:ACAD_DIR) { $env:ACAD_DIR } else { 'C:\Program Files\Autodesk\AutoCAD 2021' }
$GOC = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$B = "$GOC\07_CAD\TKPCCC.bundle\Contents"
if (Get-Process acad -ErrorAction SilentlyContinue) { throw 'Dang co AutoCAD mo: dong lai roi chay (script nay tu mo va tu tat mot AutoCAD rieng).' }
foreach ($f in "$B\TKPCCC.Cad.dll", "$B\TKPCCC.UI.dll", "$B\vat_tu.json", "$GOC\07_CAD\18_MCP\TKPCCC.Mcp.exe") { if (-not (Test-Path $f)) { throw "Thieu $f - chay 07_CAD\build.bat truoc" } }
# 26/11: may co lien ket bundle trong ApplicationPlugins (cai_dat.bat, build.bat) thi AutoCAD cua lan thu tu nap ban bundle TRUOC khi kich ban NETLOAD ban chep:
# DLL chay tu thu muc bundle cua nguoi dung (phim_tat.txt khong co PHX, anh_block ghi vao bundle). Go tam lien ket (chi lien ket, khong dung file), tra lai
# trong finally; lan truoc bi ngat giua chung thi tra lai ngay dau lan nay (file ghi $GHI_LK). 26/12: ban chep that (cai_dat.ps1) thi doi ten tam thanh
# *.bundle.tam (AutoCAD chi nap *.bundle), dong ghi khong co dich.
$PLG = "$env:APPDATA\Autodesk\ApplicationPlugins"
$GHI_LK = "$env:TEMP\tkpccc_gui_lien_ket.txt"
function TraLienKet {
  if (-not (Test-Path $GHI_LK)) { return }
  foreach ($d in Get-Content $GHI_LK) {
    $ten, $dich = $d -split '\|', 2
    if ($ten -and -not (Test-Path "$PLG\$ten")) { if ($dich) { cmd /c mklink /J "$PLG\$ten" "$dich" | Out-Null } elseif (Test-Path "$PLG\$ten.tam") { Rename-Item "$PLG\$ten.tam" $ten } }
  }
  Remove-Item $GHI_LK
}
TraLienKet
$lk = @()
if (Test-Path $PLG) {
  foreach ($d in (cmd /c dir /AL "$PLG")) { if ($d -match '<JUNCTION>\s+(TKPCCC\S*\.bundle)\s+\[(.+)\]') { $lk += "$($Matches[1])|$($Matches[2])" } }
  foreach ($ten in 'TKPCCC.bundle', 'TKPCCC_BotChat.bundle', 'TKPCCC_YouTube.bundle') {
    if ((Test-Path "$PLG\$ten") -and -not ($lk | Where-Object { $_ -like "$ten|*" })) { $lk += "$ten|" }
  }
}
$T = Join-Path $(if ($env:TKPCCC_THU) { $env:TKPCCC_THU } else { 'C:\TKPCCC_THU' }) ('tkpccc_gui_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory "$T\b" | Out-Null
Copy-Item "$B\TKPCCC.Cad.dll", "$B\TKPCCC.UI.dll", "$B\vat_tu.json", "$B\khoi_luong.json", "$B\ky_hieu.json", "$B\khoang_cach_rai.json", "$B\chon-loai-dau-bao.md" "$T\b"
# 17/11: YouTube, Bot chat la 2 plugin rieng (bundle rieng): nap tu ban chep, mo bang lenh rieng.
$BYT = "$GOC\07_CAD\TKPCCC_YouTube.bundle\Contents"; $BBOT = "$GOC\07_CAD\TKPCCC_BotChat.bundle\Contents"
New-Item -ItemType Directory "$T\yt", "$T\bot" | Out-Null
Copy-Item "$BYT\TKPCCC.YouTube.dll", "$BYT\Microsoft.Web.WebView2.Core.dll", "$BYT\Microsoft.Web.WebView2.WinForms.dll", "$BYT\WebView2Loader.dll" "$T\yt"
Copy-Item "$BBOT\TKPCCC.BotChat.dll" "$T\bot"
$env:TKPCCC_CAD_HANG_DOI = "$T\hd"   # ca AutoCAD lan Mcp.exe mo tu day deu thua huong bien nay
$env:TKPCCC_CAI_DAT = "$T\cai_dat.json"   # phep lan chuot tren o "Cach vung": hong thi cung khong ghi vao cai dat cua nguoi dung
# Phim tat PHX = PCCC_HELP (phim_tat.txt canh DLL): kich ban go PHX, bang lenh hien ra = phim tat da dang ky va PCCC_HELP mo bang.
'PHX=PCCC_HELP' | Set-Content -Encoding ascii "$T\b\phim_tat.txt"
# PHX de cuoi: phim tat gui PCCC_HELP bat dong bo (SendStringToExecute), dat truoc thi lenh sau cua kich ban chen ngang.
@('NETLOAD', "`"$T\b\TKPCCC.Cad.dll`"", 'INSUNITS', '4', 'PCCC', 'PCCC_BLOCK', 'PCCC_BOTRI', 'PCCC_TIENICH',
  'NETLOAD', "`"$T\yt\TKPCCC.YouTube.dll`"", 'NETLOAD', "`"$T\bot\TKPCCC.BotChat.dll`"", 'TKYOUTUBE', 'TKBOTCHAT',
  'PCCC_DAT', '?', '3000000,0', '3001000,0', '', 'PHX') -join "`r`n" | Set-Content -Encoding ascii "$T\gui.scr"
$loi = 0
function Kiem($dk, $ten) { if ($dk) { "DAT   $ten" } else { "LOI   $ten"; $script:loi++ } }
Add-Type -AssemblyName System.Drawing
function DocAnh($f) {
  if (-not $f -or -not (Test-Path $f)) { return @{ rong = 0; mau = 0 } }
  $bmp = New-Object Drawing.Bitmap $f
  $du = $bmp.LockBits((New-Object Drawing.Rectangle 0, 0, $bmp.Width, $bmp.Height), 'ReadOnly', 'Format32bppArgb')
  $byte = New-Object byte[] ($du.Stride * $du.Height)
  [Runtime.InteropServices.Marshal]::Copy($du.Scan0, $byte, 0, $byte.Length)
  $kq = @{ rong = $bmp.Width; mau = (New-Object 'Collections.Generic.HashSet[byte]' (, $byte)).Count }
  $bmp.UnlockBits($du); $bmp.Dispose()
  $kq
}

$mcp = $null   # $acad (tien trinh) gan duoi: PowerShell khong phan biet hoa thuong, gan som thi de mat $ACAD
try {
  if ($lk.Count) {
    $lk | Set-Content -Encoding UTF8 $GHI_LK
    foreach ($d in $lk) { $ten, $dich = $d -split '\|', 2; if ($dich) { cmd /c rmdir "$PLG\$ten" } else { Rename-Item "$PLG\$ten" "$ten.tam" } }
  }
  $acad = Start-Process "$ACAD\acad.exe" -ArgumentList "/nologo /b `"$T\gui.scr`"" -PassThru
  # Cau noi ghi song.json khi plugin da nap va AutoCAD da co ban ve.
  for ($i = 0; $i -lt 180 -and -not (Test-Path "$T\hd\song.json"); $i++) { Start-Sleep -Seconds 1 }
  Kiem (Test-Path "$T\hd\song.json") "AutoCAD mo, NETLOAD plugin, cau noi chay (sau $i giay)"
  if (-not (Test-Path "$T\hd\song.json")) { throw 'AutoCAD khong nap duoc plugin trong 3 phut (co hop thoai dang cho?)' }
  Add-Type -AssemblyName UIAutomationClient; Add-Type -AssemblyName UIAutomationTypes
  Add-Type -TypeDefinition @'
using System; using System.Collections.Generic; using System.Runtime.InteropServices; using System.Text;
public static class WinU {
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr dc, uint f);
  delegate bool CB(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr h, CB cb, IntPtr l);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  public static List<string> ChuCon(IntPtr h) {
    List<string> kq = new List<string>();
    EnumChildWindows(h, delegate(IntPtr c, IntPtr l) { StringBuilder sb = new StringBuilder(64); GetWindowText(c, sb, 64); kq.Add(sb.ToString()); return true; }, IntPtr.Zero);
    return kq;
  }
  [DllImport("user32.dll")] static extern bool EnumWindows(CB cb, IntPtr l);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  /// Cua so cap cao dang hien cua tien trinh pid co tieu de bat dau bang dau (UIA RootElement.FindAll bo sot hop thoai modal mo tu kich ban).
  public static IntPtr TimCuaSo(uint pid, string dau) {
    IntPtr kq = IntPtr.Zero;
    EnumWindows(delegate(IntPtr h, IntPtr l) {
      uint p; GetWindowThreadProcessId(h, out p);
      if (p != pid || !IsWindowVisible(h)) return true;
      StringBuilder sb = new StringBuilder(128); GetWindowText(h, sb, 128);
      if (sb.ToString().StartsWith(dau)) { kq = h; return false; }
      return true; }, IntPtr.Zero);
    return kq;
  }
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, string l);
  [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
  /// Cua so con dau tien co ten lop chua lop va chu bat dau bang chu (UIA khong thay o con cua hop thoai nay).
  public static IntPtr Con(IntPtr h, string lop, string chu) {
    IntPtr kq = IntPtr.Zero;
    EnumChildWindows(h, delegate(IntPtr c, IntPtr l) {
      StringBuilder t = new StringBuilder(128), k = new StringBuilder(128); GetWindowText(c, t, 128); GetClassName(c, k, 128);
      if (k.ToString().Contains(lop) && t.ToString().StartsWith(chu)) { kq = c; return false; }
      return true; }, IntPtr.Zero);
    return kq;
  }
  public static void DatChu(IntPtr h, string s) { SendMessage(h, 0x000C, IntPtr.Zero, s); } // WM_SETTEXT: o tim nhan EN_CHANGE, bang loc lai
  public static int SoDongDs(IntPtr h) { return (int)SendMessage(h, 0x018B, IntPtr.Zero, null); } // LB_GETCOUNT
  public static void BamDongDau(IntPtr h) { PostMessage(h, 0x0201, (IntPtr)1, (IntPtr)0x00050005); PostMessage(h, 0x0202, IntPtr.Zero, (IntPtr)0x00050005); } // chuot trai xuong, len tai (5, 5)
  public static void Bam(IntPtr h) { PostMessage(h, 0x00F5, IntPtr.Zero, IntPtr.Zero); } // BM_CLICK
  public static void LanXuong(IntPtr h) { PostMessage(h, 0x020A, (IntPtr)(-120 * 65536), IntPtr.Zero); } // WM_MOUSEWHEEL, mot nac xuong
  [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")] static extern IntPtr LayChu(IntPtr h, int m, IntPtr w, StringBuilder l);
  /// Chu (WM_GETTEXT) cua moi cua so con co ten lop chua lop. GetWindowText khac tien trinh khong doc duoc dong dang chon cua ComboBox.
  public static Dictionary<IntPtr, string> ChuLop(IntPtr h, string lop) {
    Dictionary<IntPtr, string> kq = new Dictionary<IntPtr, string>();
    EnumChildWindows(h, delegate(IntPtr c, IntPtr l) {
      StringBuilder t = new StringBuilder(128), k = new StringBuilder(128); GetClassName(c, k, 128);
      if (k.ToString().Contains(lop)) { LayChu(c, 0x000D, (IntPtr)128, t); kq[c] = t.ToString(); }
      return true; }, IntPtr.Zero);
    return kq;
  }
}
'@
  $AE = [Windows.Automation.AutomationElement]; $TS = [Windows.Automation.TreeScope]
  $soBlock = @((Get-Content -Raw -Encoding UTF8 "$GOC\03_DU_LIEU\vat_tu.json" | ConvertFrom-Json).vat_tu | Where-Object { $_.loai -eq 'block' }).Count

  # Go ? o dau nhac ma (kich ban khoi dong: PCCC_DAT ?): mo bang chon ui/BangChonVatTu.cs thay cho in dong lenh. Kich ban chi nap o dau nhac dong lenh
  # nen dung cho toi khi bang dong; sau do tu dap 2 diem dat + Enter. Khong goi lenh qua COM: AutoCAD ban thi tu choi (RPC_E_CALL_REJECTED), ket qua chap chon.
  $hop = $null
  for ($i = 0; $i -lt 120 -and -not $hop; $i++) {
    Start-Sleep -Milliseconds 500
    $hw = [WinU]::TimCuaSo([uint32]$acad.Id, 'TKPCCC - M')
    if ($hw -ne [IntPtr]::Zero) { $hop = $AE::FromHandle($hw) }
  }
  function SoDong($e) { foreach ($c in [WinU]::ChuCon([IntPtr]$e.Current.NativeWindowHandle)) { if ($c -match '^V.t t.: (\d+)$') { return [int]$Matches[1] } }; -1 }
  Kiem $hop "PCCC_DAT go ? mo bang chon '$(if ($hop) { $hop.Current.Name })'"
  if ($hop) {
    $n0 = SoDong $hop
    Kiem ($n0 -eq $soBlock) "bang chon: $n0 dong (can $soBlock block)"
    $o = [WinU]::Con($hw, 'EDIT', '')
    Kiem ($o -ne [IntPtr]::Zero) 'bang chon co o tim'
    [WinU]::DatChu($o, 'dau bao khoi')
    Start-Sleep -Milliseconds 500
    $n1 = SoDong $hop
    Kiem ($n1 -ge 2 -and $n1 -lt $n0) "bang chon loc khong dau 'dau bao khoi': $n1 dong"
    $h = [IntPtr]$hop.Current.NativeWindowHandle; $r = $hop.Current.BoundingRectangle
    $bmp = New-Object Drawing.Bitmap ([int]$r.Width), ([int]$r.Height)
    $g = [Drawing.Graphics]::FromImage($bmp); $dc = $g.GetHdc(); [void][WinU]::PrintWindow($h, $dc, 2); $g.ReleaseHdc($dc); $g.Dispose()
    $bmp.Save("$T\bang_chon.png"); $bmp.Dispose()
    $nut = [WinU]::Con($hw, 'BUTTON', 'Ch')
    Kiem ($nut -ne [IntPtr]::Zero) 'bang chon co nut Chon'
    [WinU]::Bam($nut)
  }
  Start-Sleep -Seconds 8   # cho PCCC_BLOCK trong kich ban khoi dong chay xong

  $psi = New-Object Diagnostics.ProcessStartInfo "$GOC\07_CAD\18_MCP\TKPCCC.Mcp.exe"
  $psi.UseShellExecute = $false; $psi.RedirectStandardInput = $true; $psi.RedirectStandardOutput = $true
  $psi.StandardOutputEncoding = [Text.Encoding]::UTF8; $psi.CreateNoWindow = $true
  $mcp = [Diagnostics.Process]::Start($psi)
  function Gui($o) {
    $b = [Text.Encoding]::UTF8.GetBytes(($o | ConvertTo-Json -Depth 20 -Compress) + "`n")
    $mcp.StandardInput.BaseStream.Write($b, 0, $b.Length); $mcp.StandardInput.BaseStream.Flush()
  }
  function Nhan($ms) {
    $t = $mcp.StandardOutput.ReadLineAsync()
    if (-not $t.Wait($ms)) { throw 'May chu MCP khong tra loi' }
    $t.Result | ConvertFrom-Json
  }
  function GoiCongCu($id, $ten, $ts) {
    Gui @{ jsonrpc = '2.0'; id = $id; method = 'tools/call'; params = @{ name = $ten; arguments = $ts } }
    (Nhan 150000).result
  }
  Gui @{ jsonrpc = '2.0'; id = 1; method = 'initialize'; params = @{ protocolVersion = '2025-06-18'; capabilities = @{}; clientInfo = @{ name = 'thu_gui'; version = '0' } } }
  [void](Nhan 15000)

  $r = GoiCongCu 2 'cad_tt' @{}
  $tt = if ($r.isError) { $null } else { $r.content[0].text | ConvertFrom-Json }
  Kiem ($tt -and $tt.ok -eq $true -and $tt.ban_ve -match '\.dwg$') "cad_tt qua cau noi that: $(if ($tt) { $tt.ban_ve } else { $r.content[0].text })"

  $r = GoiCongCu 3 'cad_chay' @{ ops = @(
      @{ op = 'pdf'; file = "$GOC\07_CAD\04_KIEM_THU\mau_kt.pdf"; trang = 1; tl = 200; p = @(200000, 0) },
      @{ op = 'rai'; ma = 'BC_KHOI'; hop = @(0, 0, 6500, 4500); s = 4000 },
      @{ op = 'tuyen'; ma = 'DAY_BC'; kieu = 'noi_tiep' },
      @{ op = 'anh'; hop = @(-1000, -1000, 7500, 5500); rong = 800 }) }
  $k = if ($r.isError) { $null } else { $r.content[0].text | ConvertFrom-Json }
  Kiem ($k -and $k.ok -eq $true -and $k.pdf[0].n -ge 20 -and $k.rai[0].n -eq 4 -and $k.tuyen[0].doan -eq 1) "cad_chay: pdf + rai 4 dau bao + tuyen: $($r.content[0].text)"
  $da = DocAnh ([string]@($k.anh)[0])
  Kiem ($da.rong -eq 800 -and $da.mau -gt 1) "anh trong goi cad_chay: PNG 800 px co net (-PLOT trong AutoCAD co giao dien), thay rong $($da.rong)"

  $r = GoiCongCu 4 'cad_anh' @{ rong = 640 }
  $k2 = if ($r.isError) { $null } else { $r.content[0].text | ConvertFrom-Json }
  $da2 = DocAnh ([string]@($k2.anh)[0])
  Kiem ($da2.rong -eq 640 -and $da2.mau -gt 1) "cad_anh toan ban ve: PNG 640 px co net: $($r.content[0].text)"

  # Palette chinh (lenh PCCC; PCCC_BLOCK, PCCC_HELP mo dung phan he): tim khung theo ten trong cua so AutoCAD (UI Automation), roi doc chu cua MOI cua so con
  # bang EnumChildWindows (ca trang dang an): "The: n" (Quy trinh ve), "Block: n" (Thu vien), "Lenh: n" (Lenh). DataGridView trong AutoCAD chi hien la "Pane".
  # Chup anh palette bang PrintWindow (ca khi bi che).
  $dk = New-Object Windows.Automation.AndCondition(
    (New-Object Windows.Automation.PropertyCondition($AE::ProcessIdProperty, $acad.Id)),
    (New-Object Windows.Automation.PropertyCondition($AE::NameProperty, 'TKPCCC - PCCC')))
  $khung = $AE::RootElement.FindFirst($TS::Descendants, $dk)
  $so = @{}
  if ($khung) {
    foreach ($c in [WinU]::ChuCon([IntPtr]$khung.Current.NativeWindowHandle)) { if ($c -match '^(The|Block|Lenh|BoTri|TienIch): (\d+)$') { $so[$Matches[1]] = [int]$Matches[2] } }
  }
  Kiem ($khung -and -not $khung.Current.IsOffscreen) "lenh PCCC mo palette 'TKPCCC - PCCC'"
  Kiem ($so['The'] -eq 8) "Quy trinh ve: $($so['The']) the (can 8: 6 buoc + ADIM + CDIM)"
  # Plugin rieng: TKYOUTUBE mo cua so rieng co gian, thu nho duoc; TKBOTCHAT mo palette Bot chat.
  $yt = $AE::RootElement.FindFirst($TS::Descendants, (New-Object Windows.Automation.AndCondition(
    (New-Object Windows.Automation.PropertyCondition($AE::ProcessIdProperty, $acad.Id)), (New-Object Windows.Automation.PropertyCondition($AE::NameProperty, 'TKPCCC - YouTube')))))
  $coGian = $false; $thuNho = $false
  if ($yt) {
    try { $coGian = $yt.GetCurrentPattern([Windows.Automation.TransformPattern]::Pattern).Current.CanResize } catch { }
    try { $thuNho = $yt.GetCurrentPattern([Windows.Automation.WindowPattern]::Pattern).Current.CanMinimize } catch { }
  }
  Kiem ($yt -and $coGian -and $thuNho) "plugin YouTube: TKYOUTUBE mo cua so rieng, keo gian ($coGian), thu nho ($thuNho) duoc"
  $bot = $AE::RootElement.FindFirst($TS::Descendants, (New-Object Windows.Automation.AndCondition(
    (New-Object Windows.Automation.PropertyCondition($AE::ProcessIdProperty, $acad.Id)), (New-Object Windows.Automation.PropertyCondition($AE::NameProperty, 'TKPCCC - Bot chat')))))
  Kiem ($bot) "plugin Bot chat: TKBOTCHAT mo palette 'TKPCCC - Bot chat'"
  Kiem ($so['Block'] -eq $soBlock) "PCCC_BLOCK mo phan he Thu vien: $($so['Block']) dong block (can $soBlock)"
  $soLenh = [regex]::Matches((Get-Content -Raw -Encoding UTF8 "$GOC\07_CAD\05_NEN_TANG\cad\Lenh.cs"), 'new\[\] \{ "PCCC').Count
  Kiem ($so['Lenh'] -eq $soLenh) "phim tat PHX mo PCCC_HELP (phan he Lenh): $($so['Lenh']) lenh (can $soLenh)"
  # PCCC_BOTRI (phan he Bo tri BC): moi dong co tri so trong khoang_cach_rai.json la mot lua chon thiet bi.
  $soTb = @((Get-Content -Raw -Encoding UTF8 "$GOC\03_DU_LIEU\khoang_cach_rai.json" | ConvertFrom-Json).thiet_bi).Count
  # PCCC_TIENICH: luoi the tien ich (BangTienIch.THE), nhom "Tat ca", o tim trong.
  $soTi = [regex]::Matches((Get-Content -Raw -Encoding UTF8 "$GOC\07_CAD\10_TIEN_ICH\ui\BangTienIch.cs"), 'new\[\] \{ "\d", "').Count
  Kiem ($so['TienIch'] -eq $soTi) "PCCC_TIENICH mo phan he Tien ich: $($so['TienIch']) the (can $soTi)"
  Kiem ($so['BoTri'] -eq $soTb) "PCCC_BOTRI mo (phan he Bo tri BC): $($so['BoTri']) thiet bi (can $soTb)"
  if ($khung) {
    $h = [IntPtr]$khung.Current.NativeWindowHandle; $r = $khung.Current.BoundingRectangle
    if ($h -ne [IntPtr]::Zero -and $r.Width -ge 10) {
      $bmp = New-Object Drawing.Bitmap ([int]$r.Width), ([int]$r.Height)
      $g = [Drawing.Graphics]::FromImage($bmp); $dc = $g.GetHdc()
      $ok = [WinU]::PrintWindow($h, $dc, 2)
      $g.ReleaseHdc($dc); $g.Dispose(); $bmp.Save("$T\palette_pccc.png"); $bmp.Dispose()
      Kiem $ok "chup anh $T\palette_pccc.png"
    }
  }
  $anh = @(Get-ChildItem "$T\b\anh_block\*.png" -ErrorAction SilentlyContinue)
  Kiem ($anh.Count -eq $soBlock) "anh xem truoc: $($anh.Count) file (can $soBlock)"
  if ($anh.Count) {
    $bmp = New-Object Drawing.Bitmap $anh[0].FullName; $p = $bmp.GetPixel(0, 0); $bmp.Dispose()
    Kiem ($p.A -eq 0) "anh xem truoc nen trong suot (o bang to mau nen theo kieu mau palette) ($($anh[0].Name) goc = $p)"
  }

  $r = GoiCongCu 5 'cad_chay' @{ ops = @(@{ op = 'dem' }) }
  $k3 = if ($r.isError) { $null } else { $r.content[0].text | ConvertFrom-Json }
  Kiem ($k3 -and $k3.dem.BC_KHOI -eq 6) "nut Chon nhan BC_KHOI (dong dau sau loc), PCCC_DAT dat 2 diem: BC_KHOI = $(if ($k3) { $k3.dem.BC_KHOI }) (can 4 rai MCP + 2)"

  # Tab Bo tri: o "Cach vung" va danh sach "Cho can soat" (24/12). Phong vach lung + chu PHONG B ngoai troi = 2 dau PCCC_SOAT; mo lai PCCC_BOTRI thi danh sach doc lai, chon dong thi phong toi.
  # Hai diem PCCC_DAT luc dau cach nhau 1 m lam plugin doan ban ve theo m (ca ban ve dai duoi 2 m): dat lai mm.
  $acApp = [Runtime.InteropServices.Marshal]::GetActiveObject('AutoCAD.Application')
  for ($i = 0; $i -lt 20; $i++) { try { $acApp.ActiveDocument.SetVariable('INSUNITS', [int16]4); break } catch { Start-Sleep -Milliseconds 500 } }
  $r = GoiCongCu 11 'cad_chay' @{ ops = @(
      @{ op = 'tuong'; p = @(@(5000000, 0), @(5010000, 0), @(5010000, 7000), @(5000000, 7000)); d = 200; kin = $true },
      @{ op = 'tuong'; p = @(@(5006000, 0), @(5006000, 3000)); d = 100; vach = $true },
      @{ op = 'cua'; p = @(5003000, 0); w = 900; ve = @(5003000, 1500); mo = 'trai' },
      @{ op = 'chu'; l = 'CHU'; p = @(5017000, 5000); t = 'PHONG B'; cao = 200 },
      @{ op = 'rai_phong'; ma = 'BC_KHOI'; hop = @(4999500, -500, 5019000, 8000); chi_vung = $true }) }
  $k6 = if ($r.isError) { $null } else { $r.content[0].text | ConvertFrom-Json }
  foreach ($lenh in "PCCC_TIENICH`n", "PCCC_BOTRI`n") { for ($i = 0; $i -lt 20; $i++) { try { $acApp.ActiveDocument.SendCommand($lenh); break } catch { Start-Sleep -Milliseconds 500 } }; Start-Sleep -Seconds 2 }
  # UI Automation khong thay o con cua palette: tim theo ten lop cua so.
  $hp = if ($khung) { [IntPtr]$khung.Current.NativeWindowHandle } else { [IntPtr]::Zero }
  function CachVung { @([WinU]::ChuLop($hp, 'COMBOBOX').GetEnumerator() | Where-Object { $_.Value -match '^(T\S+ ch\S+n|Kh\S+i c\S+ng|C\S+ch c\S+)$' }) }
  $oCach = @(CachVung)
  Kiem ($oCach.Count -eq 1) "tab Bo tri co o 'Cach vung', dang chon: $($oCach | ForEach-Object { $_.Value })"
  if ($oCach.Count -eq 1) {
    [WinU]::LanXuong($oCach[0].Key); Start-Sleep -Milliseconds 500
    $sauLan = @(CachVung)
    Kiem ($sauLan.Count -eq 1 -and $sauLan[0].Value -eq $oCach[0].Value) "lan chuot tren o 'Cach vung' khong doi lua chon: $($sauLan | ForEach-Object { $_.Value })"
  }
  $hs = [WinU]::Con($hp, 'LISTBOX', ''); $soDong = 0; $caoNhin = 0
  if ($hs -ne [IntPtr]::Zero) {
    $soDong = [WinU]::SoDongDs($hs); [WinU]::BamDongDau($hs); Start-Sleep -Seconds 1
    try { $caoNhin = [double]$acApp.ActiveDocument.GetVariable('VIEWSIZE') } catch { }
  }
  Kiem ($k6 -and @($k6.rai)[0].dau_soat -eq 2 -and $soDong -eq 2 -and [Math]::Abs($caoNhin - 10000) -lt 1) "danh sach Cho can soat: $soDong dong (can 2 = dau_soat $(if ($k6) { @($k6.rai)[0].dau_soat })), chon dong 1 thi khung nhin cao $caoNhin (can 10000)"

  # Nguoi dung 19/11: "dung bot chat o tab nay, qua tab file khac van lam duoc, khong nhan dien sai file". Mo ban ve thu hai (COM, tu thanh ban dang hien),
  # goi viec khoa ban_ve = ban ve dau: phai ve vao ban ve dau (chay nen), "anh" trong goi bi tu choi; cad_tt khong khoa thi la ban ve dang hien.
  $dau = if ($tt) { [string]$tt.ban_ve } else { 'Drawing1.dwg' }
  $app = $null; $moi = $null
  for ($i = 0; $i -lt 40 -and -not $moi; $i++) {
    try { if (-not $app) { $app = [Runtime.InteropServices.Marshal]::GetActiveObject('AutoCAD.Application') }; $moi = $app.Documents.Add() } catch { Start-Sleep -Milliseconds 500 }
  }
  Kiem $moi 'COM mo ban ve thu hai'
  Start-Sleep -Seconds 3
  Kiem ($hs -ne [IntPtr]::Zero -and [WinU]::SoDongDs($hs) -eq 0) "doi ban ve: danh sach Cho can soat doc lai theo ban ve moi (0 dong)"
  $r = GoiCongCu 6 'cad_chay' @{ ban_ve = $dau; ops = @(@{ op = 'tron'; l = 'NEN_BOT'; c = @(0, 0); r = 100 }, @{ op = 'anh'; rong = 640 }) }
  $k4 = if ($r.isError) { $null } else { $r.content[0].text | ConvertFrom-Json }
  Kiem ($k4 -and $k4.ban_ve -eq $dau -and $k4.ve -eq 1 -and @($k4.loi).Count -eq 1 -and $k4.loi[0].op -eq 'anh') "viec khoa '$dau' chay nen khi ban ve khac dang hien (ve 1, anh tu choi): $($r.content[0].text)"
  $r = GoiCongCu 7 'cad_tt' @{}
  $tt2 = if ($r.isError) { $null } else { $r.content[0].text | ConvertFrom-Json }
  Kiem ($tt2 -and $tt2.ban_ve -ne $dau -and $r.content[0].text -notmatch 'NEN_BOT') "cad_tt khong khoa = ban ve dang hien '$(if ($tt2) { $tt2.ban_ve })', khong co layer NEN_BOT"
  $r = GoiCongCu 8 'cad_chay' @{ ban_ve = $dau; ops = @(@{ op = 'doc'; gi = 'dt'; l = 'NEN_BOT' }) }
  Kiem (-not $r.isError -and $r.content[0].text -match 'NEN_BOT') "ban ve dau co vong tron layer NEN_BOT (ve nen dung file): $($r.content[0].text)"
  $r = GoiCongCu 9 'cad_chay' @{ ban_ve = 'khong_mo.dwg'; ops = @(@{ op = 'dem' }) }
  Kiem ($r.content[0].text -match 'kh.ng c.n m') "ban ve khong con mo: tu choi ca goi"
  # Nguoi dung 26/11: "ra lenh o tab do, qua tab khac thao tac, tab cu van thuc thi". Ban ve thu hai dang do lenh LINE (cho diem):
  # viec khoa ban ve dau van chay nen ngay (truoc day ca hang doi dung cho toi khi nguoi dung xong lenh, MCP bao "dang ban" sau 60 s).
  # Gui LINE MOT lan (gui lai khi COM tu choi thi LINE thu hai lot vao dau nhac diem va ket thuc lenh), tu tien trinh rieng: SendCommand ngoai tien trinh
  # co the cho toi khi lenh xong. Do lenh = AutoCAD het "quiescent".
  for ($i = 0; $i -lt 40; $i++) { try { if ($app.GetAcadState().IsQuiescent) { break } } catch { }; Start-Sleep -Milliseconds 500 }
  $guiLine = Start-Process powershell -WindowStyle Hidden -PassThru -ArgumentList '-NoProfile', '-Command', "[Runtime.InteropServices.Marshal]::GetActiveObject('AutoCAD.Application').ActiveDocument.SendCommand('_.LINE ')"
  $ranh = $true
  for ($i = 0; $i -lt 20 -and $ranh; $i++) { Start-Sleep -Milliseconds 500; try { $ranh = $app.GetAcadState().IsQuiescent } catch { $ranh = 'tu choi' } }
  $giay = [Diagnostics.Stopwatch]::StartNew()
  $r = GoiCongCu 10 'cad_chay' @{ ban_ve = $dau; ops = @(@{ op = 'tron'; l = 'NEN_BOT'; c = @(500, 0); r = 100 }) }
  $k5 = if ($r.isError) { $null } else { $r.content[0].text | ConvertFrom-Json }
  Kiem ($ranh -ne $true -and $k5 -and $k5.ban_ve -eq $dau -and $k5.ve -eq 1 -and $giay.Elapsed.TotalSeconds -lt 20) "ban ve dang hien do lenh LINE (quiescent: $ranh): viec khoa '$dau' chay nen ngay ($([int]$giay.Elapsed.TotalSeconds) s): $($r.content[0].text)"
  if (-not $guiLine.HasExited) { Stop-Process -Id $guiLine.Id -Force }
}
finally {
  if ($mcp) { try { $mcp.StandardInput.Close() } catch { }; if (-not $mcp.WaitForExit(5000)) { $mcp.Kill() } }
  # AutoCAD rieng cua lan thu: tat han, khong luu Drawing1.
  if ($acad -is [Diagnostics.Process] -and -not $acad.HasExited) { Stop-Process -Id $acad.Id -Force }
  Start-Sleep -Seconds 2   # acad nha thu muc bundle roi moi tao lai lien ket
  TraLienKet
}
"Thu muc thu: $T"
if ($loi) { exit 1 } else { 'TAT CA DAT' }
