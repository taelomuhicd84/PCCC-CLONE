# Ham dung chung cho tao_mau.ps1 va lap_hsnt.ps1 (Word COM). Nap bang: . "$PSScriptRoot\hsnt_chung.ps1"

function Chuan-Hoa([string]$s) {
  # bo ky tu dieu khien Word (cuoi o bang, ngat dong), gom khoang trang
  # bo ca the khoi {{#HE}} {{/HE}} de quy tac sau van khop
  return ((($s -replace '\{\{[#/][^}]*\}\}', '') -replace '[\r\a\v\f]', ' ') -replace '\s+', ' ').Trim().Normalize([Text.NormalizationForm]::FormC)
}

function To-Hop([string]$s) {
  # kieu Unicode to hop (Unikey): chu co mu/rau dung san, dau thanh (huyen, sac, hoi, nga, nang) tach rieng
  $thanh = @(0x300, 0x301, 0x303, 0x309, 0x323)
  $d = $s.Normalize([Text.NormalizationForm]::FormD)
  $kq = New-Object System.Text.StringBuilder
  $goc = ''; $dau = ''
  foreach ($ch in $d.ToCharArray()) {
    $cat = [Globalization.CharUnicodeInfo]::GetUnicodeCategory($ch)
    if ($cat -eq 'NonSpacingMark') {
      if ($thanh -contains [int]$ch) { $dau += $ch } else { $goc += $ch }
    } else {
      [void]$kq.Append($goc.Normalize([Text.NormalizationForm]::FormC) + $dau)
      $goc = [string]$ch; $dau = ''
    }
  }
  [void]$kq.Append($goc.Normalize([Text.NormalizationForm]::FormC) + $dau)
  return $kq.ToString()
}

function Khop([string]$text, [string]$mau) {
  $t = Chuan-Hoa $text
  if ($mau.StartsWith('=')) { return $t -eq (Chuan-Hoa $mau.Substring(1)) }
  return $t.StartsWith((Chuan-Hoa $mau))
}

function Doc-Doan($doc) {
  # danh sach chu cua moi doan, chi so tu 1 nhu Word
  $ds = New-Object System.Collections.Generic.List[string]
  $ds.Add('')
  foreach ($p in $doc.Paragraphs) { $ds.Add([string]$p.Range.Text) }
  return $ds
}

function Than-Doan($p) {
  # range doan bo dau ket doan / dau cuoi o
  $r = $p.Range
  $t = [string]$r.Text
  if ($t.EndsWith("`r`a")) { [void]$r.MoveEnd(1, -1) }
  elseif ($t.EndsWith("`r") -or $t.EndsWith("`a")) { [void]$r.MoveEnd(1, -1) }
  return $r
}

function Thay-Het($doc, [string]$tu, [string]$thanh, [bool]$wild = $false) {
  # van ban go bang ca 2 kieu Unicode (dung san / to hop): tim ca hai
  $cac = @($tu.Normalize([Text.NormalizationForm]::FormC))
  $th = To-Hop $tu; if (-not [string]::Equals($th, $cac[0], [StringComparison]::Ordinal)) { $cac += $th }  # -ne coi 2 kieu Unicode la bang nhau
  foreach ($tim in $cac) { Thay-Mot $doc $tim $thanh $wild }
}

function Thay-Mot($doc, [string]$tu, [string]$thanh, [bool]$wild) {
  foreach ($st in $doc.StoryRanges) {
    $r = $st
    while ($r) {
      $f = $r.Find
      $f.ClearFormatting(); $f.Replacement.ClearFormatting()
      # FindText, MatchCase, WholeWord, Wildcards, SoundsLike, AllForms, Forward, Wrap=0, Format, ReplaceWith, Replace=2 (all)
      [void]$f.Execute($tu, (-not $wild), $false, $wild, $false, $false, $true, 0, $false, $thanh, 2)
      $r = $r.NextStoryRange
    }
  }
}

function Dung-San($doc) {
  # doi chu go kieu to hop (nguyen am + dau thanh rieng) ve dung san, de tim / thay khop (van ban goc hay tron 2 kieu trong 1 cum)
  foreach ($nguyen in 'a', [string][char]0x103, [string][char]0xE2, 'e', [string][char]0xEA, 'i', 'o', [string][char]0xF4, [string][char]0x1A1, 'u', [string][char]0x1B0, 'y') {
    foreach ($ch in $nguyen, $nguyen.ToUpper()) {
      foreach ($dau in 0x300, 0x301, 0x303, 0x309, 0x323) {
        $th = $ch + [char]$dau
        Thay-Mot $doc $th $th.Normalize([Text.NormalizationForm]::FormC) $false
      }
    }
  }
}

function Mo-Word {
  $w = New-Object -ComObject Word.Application
  $w.Visible = $false
  $w.DisplayAlerts = 0
  return $w
}
