# Ca thu thao tac spec "khi_bot" (07_CAD/09_PCCC/08_KHI_BOT/cad). Chay le: chay_thu.ps1 -Chi khi_bot. Khong dat bien $t, $loi, $c, $f (de bien cua bo thu).
# Phan thuan bien dich rieng KhiBotLoi.cs. Phan ve (mm): S (x0 = 0) phong 6 x 5 m, hanh lang phia tren, cua giua tuong; B (x0 = 100000) nha 24 x 12 m hai vung xa, cua o vung phai; D (x0 = 200000) nhu S, da co dau khoi; T (x0 = 300000) nhu S, sol-khi.
#   Ca thu tu do tren toa do tra ve, khong goi lai ham cua plugin.
try {
@'
using System; using System.Collections.Generic; using TKPCCC.KhiBot;
public static class KbThuan {
  static double[] P(double x, double y) { return new double[] { x, y }; }
  public static string Cap() { // luoi 3 hang x 2 cot, cua o goc duoi trai
    List<double[]> l = new List<double[]>(); foreach (double y in new double[] { 2, 6, 10 }) foreach (double x in new double[] { 2, 7 }) l.Add(P(x, y));
    List<double[]> k = KhiBotLoi.XepCap(l, 0, 0.45, P(0, 0), (x, y, kh) => true); if (k.Count != 6) return "so cap " + k.Count;
    for (int i = 0; i < 6; i++) { if (Math.Abs(KhiBotLoi.Cach(P(k[i][0], k[i][1]), P(k[i][2], k[i][3])) - 0.45) > 1e-6) return "cap cach sai"; if (i > 0 && KhiBotLoi.Cach(k[i], k[i - 1]) > 5.01) return "khong di ran"; }
    if (k[0][0] != 2 || k[0][1] != 2) return "khong bat dau gan cua"; return Math.Sign(k[0][3] - k[0][1]) != Math.Sign(k[2][3] - k[2][1]) ? "" : "hai hang cung phia";
  }
  public static string Hep() { List<double[]> k = KhiBotLoi.XepCap(new List<double[]> { P(2, 1), P(6, 1) }, 0, 0.45, P(0, 1), (x, y, kh) => true); return k.Count == 2 && Math.Abs(k[0][1] + k[0][3] - 2) < 1e-6 && Math.Abs(k[0][1] - k[0][3]) > 0.4 ? "" : "cap khong can quanh tim"; }
  public static string Vuong() { List<double[]> k = KhiBotLoi.XepCap(new List<double[]> { P(2, 2), P(2, 6) }, 0, 0.45, P(0, 0), (x, y, kh) => !kh || y < 2 || y > 6.2); return k[0][3] < 2 && k[1][3] > 6.2 ? "" : "khoi khong doi phia khi vuong"; }
  public static string HaiDau() { List<double[]> mau = new List<double[]> { P(0, 0), P(4, 0), P(9, 0) }, a = new List<double[]> { P(1, 0) }, b = new List<double[]> { P(1, 0.4) };
    return KhiBotLoi.ThieuHaiDau(mau, a, 5, b, 7).Count + " " + KhiBotLoi.ThieuHaiDau(mau, a, 5, new List<double[]>(), 7).Count + " " + KhiBotLoi.ThieuHaiDau(mau, new List<double[]>(), 5, b, 9).Count; }
  public static string Doi() { double[] q = KhiBotLoi.Doi(P(0, 0), new List<double[]> { P(0, 0), P(5, 0) }, 5, 1, (x, y) => x * x + y * y > 0.25); return q != null && KhiBotLoi.Cach(q, P(5, 0)) <= 5.011 && KhiBotLoi.Cach(q, P(0, 0)) > 0.5 ? "" : "doi qua buoc"; }
  public static string Di() { double d; List<double[]> l = KhiBotLoi.Di(P(0, 0), P(4, 3), 0, (a, b) => KhiBotLoi.Cat(a, b, P(3, -1), P(3, 2)) ? 50 : 0, out d); if (d > 9) return "di xuyen vat can"; for (int i = 1; i < l.Count; i++) if (Math.Abs(l[i][0] - l[i - 1][0]) > 1e-6 && Math.Abs(l[i][1] - l[i - 1][1]) > 1e-6) return "doan xeo"; return ""; }
  public static string Goc() { double c = Math.Cos(0.5), s = Math.Sin(0.5); double g = KhiBotLoi.GocChinh(new List<double[]> { P(0, 0), P(8 * c, 8 * s), P(8 * c - 3 * s, 8 * s + 3 * c), P(-3 * s, 3 * c) }); return Math.Abs(g - 0.5) < 1e-6 ? "" : "goc " + g; }
}
'@ | Set-Content -Encoding ascii "$T\KbThuan.cs"
Add-Type -Path "$GOC\07_CAD\09_PCCC\08_KHI_BOT\cad\KhiBotLoi.cs", "$T\KbThuan.cs" -ReferencedAssemblies System.Core
foreach ($kbMuc in @('Cap', 'luoi 3 x 2: cap cach 0,45 m, di ran tu goc gan cua, hai hang ke doi phia'), @('Hep', 'phong mot hang: cap nam can hai ben tim'), @('Vuong', 'dau khoi vuong thi sang phia kia'), @('Doi', 'doi dau ne cot khong vuot buoc'), @('Di', 'day vuong goc, vong qua vat can'), @('Goc', 'truc phong xoay')) {
  $kbR = [KbThuan]::($kbMuc[0]).Invoke(); Kiem ($kbR -eq '') "khi_bot thuan: $($kbMuc[1]) ($kbR)"
}
Kiem ([KbThuan]::HaiDau() -eq '1 3 3') "khi_bot thuan: diem thieu mot trong hai nhom la thieu, TCVN 7568-14 5.13.2 ($([KbThuan]::HaiDau()))"

$env:TKPCCC_CAD_HANG_DOI = "$T\hd"; $env:TKPCCC_TT_DIR = "$GOC\07_CAD\19_TINH_TOAN_PCCC"; Copy-Item "$GOC\03_DU_LIEU\bo_tri_chuong_exit.json" $T; Copy-Item "$GOC\03_DU_LIEU\khoang_cach_rai.json" $T
function KbP($x0, $ds) { '[' + (($ds | ForEach-Object { "[$($_[0] + $x0),$($_[1])]" }) -join ',') + ']' }
function KbO($x1, $y1, $x2, $y2) { @(($x1, $y1), ($x2, $y1), ($x2, $y2), ($x1, $y2)) }
function KbTuong($x0, $ds, $them) { "{`"op`":`"tuong`",`"d`":200,`"p`":$(KbP $x0 $ds)$them}" }
function KbVung($x0, $ds) { "{`"op`":`"net`",`"l`":`"PCCC_VUNG`",`"kin`":true,`"p`":$(KbP $x0 $ds)}" }
function KbCua($x0, $x, $y, $w, $vy) { "{`"op`":`"cua`",`"p`":[$($x + $x0),$y],`"w`":$w,`"ve`":[$($x + $x0),$vy],`"mo`":`"trai`"}" }
function KbTen($x0, $x, $y, $ten) { "{`"op`":`"chu`",`"l`":`"TEN PHONG`",`"t`":`"$ten`",`"p`":[$($x + $x0),$y],`"cao`":250,`"can`":`"giua`"}" }
function KbPhong($x0) { KbTuong $x0 (KbO 0 0 6000 7200) ',"kin":true'; KbTuong $x0 @((0, 5000), (6000, 5000)); KbVung $x0 (KbO 100 100 5900 4900); KbVung $x0 (KbO 100 5100 5900 7100); KbCua $x0 3000 5000 900 3000; KbCua $x0 0 6100 1000 6100; KbTen $x0 1500 1500 'PHONG SERVER'; KbTen $x0 4500 6800 'HANH LANG' }
function KbOp($x0, $h, $p, $them) { "{`"op`":`"khi_bot`",`"hop`":[$($x0 + $h[0]),$($h[1]),$($x0 + $h[2]),$($h[3])],`"p`":[$($x0 + $p[0]),$($p[1])]$them}" }
function KbGhi($ten, $op) { "{`"ops`":[$($op -join ',')]}" | Set-Content -Encoding ascii "$T\$ten.json" }
function KbCho($d, $ma) { , @($d.dat | Where-Object { $_.ma -like $ma } | ForEach-Object { , @([double]$_.p[0], [double]$_.p[1]) }) }
function KbXa($a, $b) { [Math]::Sqrt([Math]::Pow($a[0] - $b[0], 2) + [Math]::Pow($a[1] - $b[1], 2)) }
$kbHs = @(-1000, -1000, 7000, 8200); $kbHb = @(-1000, -3500, 25000, 13000); $kbKhi = ',"chat":"khi","so_binh":4,"binh":"N2 80 L","to":"FG-01"'
KbGhi 'kb_nen' (@(KbPhong 0) + @(KbPhong 200000) + @(KbPhong 300000) + '{"op":"dat","ma":"BC_KHOI","p":[[203000,2500]]}' +
  @((KbTuong 100000 (KbO 0 0 24000 12000) ',"kin":true'), (KbVung 100000 (KbO 100 100 12000 11900)), (KbVung 100000 (KbO 12000 100 23900 11900)), (KbVung 100000 (KbO 100 -3000 23900 -100)), (KbCua 100000 18000 0 1600 -2000), (KbTen 100000 12000 6500 'KHO SON')) + @(400, 1050, 1700 | ForEach-Object { $y = $_; 23900, 23970, 24030, 24100 | ForEach-Object { "{`"op`":`"net`",`"l`":`"KINH`",`"p`":[[$(100000 + $_),$y],[$(100000 + $_),$($y + 600)]]}" } }))
KbGhi 'kb_s1' @((KbOp 0 $kbHs @(3000, 2500) "$kbKhi,`"dan`":[[500000,0]]"), '{"op":"dem"}', '{"op":"doc","gi":"chu","l":"PCCC_NHAN","hop":[490000,-9000,510000,9000]}')
KbGhi 'kb_s2' @((KbOp 0 $kbHs @(1000, 4000) "$kbKhi,`"dan`":[[500000,0]]"), '{"op":"dem"}')
KbGhi 'kb_sai' @((KbOp 0 $kbHs @(3000, 2500) ',"chat":"khi"'), (KbOp 0 $kbHs @(3000, 2500) ',"chat":"bot"'), (KbOp 0 $kbHs @(3000, 2500) ',"chat":"co2"'), (KbOp 0 $kbHs @(-500, 2500) $kbKhi), (KbOp 0 $kbHs @(3000, 2500) "$kbKhi,`"h`":99"), '{"op":"dem"}')
KbGhi 'kb_trong' @((KbOp 0 $kbHs @(3000, 2500) "$kbKhi,`"tu`":`"trong`""), '{"op":"dem"}')
KbGhi 'kb_b' @((KbOp 100000 $kbHb @(18000, 6000) ',"chat":"bot","dn":100,"ten":"Vung 2","lit":500'), (KbOp 100000 $kbHb @(6000, 6000) ',"chat":"bot","dn":100,"ten":"Vung 1","kieu_van":"dien_tu"'), '{"op":"dem"}')
KbGhi 'kb_b2' @((KbOp 100000 $kbHb @(18000, 6000) ',"chat":"bot","dn":100,"ten":"Vung 2","lit":500'), '{"op":"dem"}')
KbGhi 'kb_d' @((KbOp 200000 $kbHs @(3000, 2500) $kbKhi), (KbOp 300000 $kbHs @(3000, 2500) ',"chat":"sol_khi","so_binh":3'))
KbGhi 'kb_c' @((KbOp 600000 $kbHs @(3000, 2500) $kbKhi), '{"op":"dem"}')
KbGhi 'kb_anh1' @('{"op":"anh","hop":[-1000,-1000,7000,8200],"rong":1600}'); KbGhi 'kb_anh2' @('{"op":"anh","hop":[99000,-3500,125000,13000],"rong":1600}'); KbGhi 'kb_anh3' @('{"op":"anh","hop":[299000,-1000,307000,8200],"rong":1600}')
function KbSpec($ds) { $ds | ForEach-Object { 'PCCC_SPEC'; "$T\$_.json" } }
[void](ChayKb 'kbx' ((KbSpec @('kb_nen', 'kb_s1', 'kb_s2', 'kb_sai', 'kb_b', 'kb_b2', 'kb_d', 'kb_anh1', 'kb_anh2', 'kb_anh3')) + @('OSMODE', '0', '_.ZOOM', '_E', '_.COPY', '_W', '-1000,-1000', '7000,8200', '', '0,0', '600000,0') + (KbSpec @('kb_c', 'kb_trong'))))

$kbN = DocKq 'kb_nen'; $kb1 = DocKq 'kb_s1'; $d = $kb1.doc[0]; Kiem ($kbN.loi.Count -eq 0 -and $kb1.loi.Count -eq 0 -and $d.phong) "khi_bot: dung nen, ve phong khi khong loi ($($kbN.loi.ly_do) $($kb1.loi.ly_do))"
$kbH = KbCho $d 'BC_NHIET'; $kbK = KbCho $d 'BC_KHOI'; $n = 0; for ($x = 200; $x -lt 5900; $x += 300) { for ($y = 200; $y -lt 4900; $y += 300) { if (@($kbH | Where-Object { (KbXa $_ @($x, $y)) -le 5100 }).Count -lt 1 -or @($kbK | Where-Object { (KbXa $_ @($x, $y)) -le 7200 }).Count -lt 1) { $n++ } } }
Kiem ($kbH.Count -ge 1 -and $kbH.Count -eq $kbK.Count -and $n -eq 0 -and @($kbH | Where-Object { $a = $_; @($kbK | Where-Object { [Math]::Abs((KbXa $a $_) - 450) -lt 2 }).Count -eq 1 }).Count -eq $kbH.Count) "khi_bot: moi dau nhiet co mot dau khoi canh 0,45 m, moi diem trong tam ca hai ($($kbH.Count) cap, $n diem thieu)"
$kbNgoai = @('KHI_TU', 'KHI_NUT_XA', 'KHI_NUT_HOAN', 'KHI_DEN', 'BC_COI_DEN', 'BC_MODULE' | Where-Object { $q = KbCho $d $_; $q.Count -eq 1 -and $q[0][1] -gt 5050 -and $q[0][1] -lt 7100 -and [Math]::Abs($q[0][0] - 3000) -lt 3000 }); Kiem ($kbNgoai.Count -eq 6) "khi_bot: tu, nut xa, nut tam dung, den, coi den, module deu o phia hanh lang canh cua ($($kbNgoai -join ' '))"
$kbY = @('KHI_TU', 'KHI_NUT_XA', 'KHI_NUT_HOAN' | ForEach-Object { , (KbCho $d $_)[0] }); Kiem ((KbXa $kbY[1] $kbY[2]) -lt 600 -and (KbXa $kbY[0] $kbY[1]) -lt 700) 'khi_bot: nut tam dung, nut xa, tu thanh mot day lien nhau'
$q = KbCho $d 'BC_CHUONG'; Kiem ($q.Count -eq 1 -and $q[0][1] -lt 4950 -and $q[0][1] -gt 4300) "khi_bot: chuong o trong phong canh cua ($($q[0] -join ','))"
$q = KbCho $d 'KHI_BINH'; $n = @($q | Where-Object { $_[0] -gt 100 -and $_[0] -lt 5900 -and $_[1] -gt 100 -and $_[1] -lt 4900 -and ($_[0] -lt 700 -or $_[0] -gt 5300 -or $_[1] -lt 700) }).Count; Kiem ($q.Count -eq 4 -and $n -eq 4) "khi_bot: du 4 binh khai, sat tuong trong phong ($n)"
Kiem ((KbCho $d 'BC_DTCD').Count -eq 2 -and $d.day_m -gt 5 -and @($kb1.doc[1].ds | Where-Object { $_.t -match 'FG-01' }).Count -eq 1) "khi_bot: hai mach co dien tro cuoi, cau dan ghi o to khac ($($d.day_m) m day)"
Kiem (@($d.canh_bao | Where-Object { $_ -match '2\.5\.3' }).Count -eq 1 -and @($d.canh_bao | Where-Object { $_ -match 'kh\u00f4ng t\u00ednh' }).Count -eq 1) 'khi_bot: nhac so binh la so khai, thoi gian thoat QCVN 10:2025 2.5.3'
$kb2 = DocKq 'kb_s2'; Kiem ($kb2.loi.Count -eq 0 -and $kb2.ve -eq $kb2.xoa -and $kb2.xoa -eq $kb1.ve -and ($kb2.dem | ConvertTo-Json) -eq ($kb1.dem | ConvertTo-Json)) "khi_bot: goi lai bang diem khac trong phong thi thay dung cum cu (ve $($kb2.ve), xoa $($kb2.xoa))"
$q = DocKq 'kb_sai'; Kiem ($q.loi.Count -eq 5 -and $q.ve -eq 0 -and $q.xoa -eq 0 -and $q.loi[0].ly_do -match 'so_binh' -and $q.loi[1].ly_do -match 'dn' -and $q.loi[2].ly_do -match 'chat' -and ($q.dem | ConvertTo-Json) -eq ($kb1.dem | ConvertTo-Json)) "khi_bot: thieu so binh, thieu dn, chat la, diem ngoai phong, tran qua cao thi bao loi, cum cu con nguyen ($($q.loi.Count) loi, ve $($q.ve), xoa $($q.xoa))"
$q = DocKq 'kb_trong'; $d = $q.doc[0]; Kiem ($q.loi.Count -eq 0 -and (KbCho $d 'KHI_TU')[0][1] -lt 4950 -and (KbCho $d 'KHI_DEN')[0][1] -gt 5050) "khi_bot tu:trong: tu trong phong, den van ngoai cua ($($q.loi.ly_do))"
$kbB = DocKq 'kb_b'; $d = $kbB.doc[0]; $q = KbCho $d 'SPR_VAN_OSY_DN100'; $r = KbCho $d 'SPR_VAN_TRAN'
Kiem ($kbB.loi.Count -eq 0 -and $q.Count -eq 2 -and $r.Count -eq 1 -and @($q | Where-Object { $_[0] -gt 112000 -and ([Math]::Min([Math]::Min($_[1] - 100, 11900 - $_[1]), 123900 - $_[0]) -lt 1700) }).Count -eq 2 -and (KbCho $d 'FOAM_TU').Count -eq 1 -and -not ($r[0][0] -gt 122000 -and $r[0][1] -lt 2500)) "khi_bot bot: van giam sat, van tran, van giam sat sat tuong ngoai trong vung, khong dung truoc cua so ($($q | ForEach-Object { $_ -join ',' }); $($kbB.loi.ly_do))"
$d = $kbB.doc[1]; Kiem ((KbCho $d 'VAN_DIEN_TU').Count -eq 1 -and (KbCho $d 'BC_NHIET').Count -ge 4 -and @((KbCho $d 'BC_NHIET') | Where-Object { $_[0] -gt 112000 }).Count -eq 0 -and @($d.canh_bao | Where-Object { $_ -match 'kh\u00f4ng c\u00f3 c\u1eeda ri\u00eang' }).Count -eq 1 -and (KbCho $d 'FOAM_DEN').Count -eq 0 -and (KbCho $d 'BC_CHUONG')[0][1] -gt 50) 'khi_bot bot: vung khong cua dung cua gan nhat va bao, khong ve trung den, dau bao nam trong vung minh'
$q = DocKq 'kb_b2'; Kiem ($q.loi.Count -eq 0 -and $q.ve -gt 0 -and ($q.dem.cai.FOAM_TU -eq 2 -or ($q.dem | ConvertTo-Json -Depth 5) -match 'FOAM_TU') -and $q.xoa -le $kbB.ve / 2 + 8) "khi_bot bot: ve lai vung 2 khong dung vung 1 (ve $($q.ve), xoa $($q.xoa))"
$q = DocKq 'kb_d'; $d = $q.doc[0]; Kiem ($q.loi.Count -eq 0 -and (KbCho $d 'BC_NHIET').Count -eq 0 -and (KbCho $d 'BC_KHOI').Count -eq 0 -and @($d.canh_bao | Where-Object { $_ -match '5\.13\.2' }).Count -eq 1) "khi_bot: phong da co dau khoi thi khong ve chong, bao thieu nhom nhiet ($($q.loi.ly_do))"
$d = $q.doc[1]; $r = KbCho $d 'KHI_TREO'; Kiem ($r.Count -eq 3 -and (KbXa $r[0] $r[1]) -gt 2000 -and (KbXa $r[1] $r[2]) -gt 2000 -and @($d.dat | Where-Object { $_.ma -eq 'KHI_TREO' } | Where-Object { $a = ([double]$_.goc - 90) * [Math]::PI / 180; $x = [double]$_.p[0] - 300000 + 800 * [Math]::Cos($a); $y = [double]$_.p[1] + 800 * [Math]::Sin($a); $x -gt 100 -and $x -lt 5900 -and $y -gt 100 -and $y -lt 4900 }).Count -eq 3) "khi_bot sol_khi: 3 binh treo chia deu theo tuong, mieng phun vao phong ($($r | ForEach-Object { $_ -join ',' }))"
$q = DocKq 'kb_c'; Kiem ($q.loi.Count -eq 0 -and $q.xoa -gt 20 -and $q.ve -ge $q.xoa -and (KbCho $q.doc[0] 'KHI_BINH')[0][0] -gt 600000) "khi_bot: mat bang chep sang cho khac goi lai thi thay cum ben do, cum goc con nguyen (ve $($q.ve), xoa $($q.xoa); $($q.loi.ly_do))"
'kb_anh1', 'kb_anh2', 'kb_anh3' | ForEach-Object { $q = DocKq $_; "anh $_ : $($q.anh)" }
} catch { Kiem $false "khi_bot: ca thu hong: $($_.Exception.Message) $($_.InvocationInfo.PositionMessage)" }
