# Xuat chu cua moi file .docx trong 1 thu muc ra .txt (soat mau / ket qua). Dung: doc_chu.ps1 -Vao <thu muc> -Ra <thu muc txt>
param([Parameter(Mandatory = $true)][string]$Vao, [Parameter(Mandatory = $true)][string]$Ra)
$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force $Ra | Out-Null
$w = New-Object -ComObject Word.Application
$w.Visible = $false; $w.DisplayAlerts = 0
try {
  foreach ($f in @(Get-ChildItem -LiteralPath $Vao -Recurse -Filter *.docx)) {
    $d = $w.Documents.Open([string]$f.FullName, $false, $true, $false)
    $t = ([string]$d.Content.Text).Normalize([Text.NormalizationForm]::FormC) -replace "`r", "`n" -replace "\x07", " | "
    $ten = ($f.FullName.Substring($Vao.TrimEnd('\').Length + 1) -replace '[\\/]', '__') + '.txt'
    [IO.File]::WriteAllText([string](Join-Path $Ra $ten), $t, [Text.Encoding]::UTF8)
    $d.Close(0)
  }
} finally { $w.Quit() }
