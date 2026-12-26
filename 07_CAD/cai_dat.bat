@echo off
rem Cai TKPCCC vao AutoCAD 2021-2024 de KHONG phai go NETLOAD. File nay chi dung chu ASCII.
rem   cai_dat.bat       tao / TRO LAI lien ket (junction) 3 bundle (PCCC, Bot chat, YouTube) trong %APPDATA%\Autodesk\ApplicationPlugins
rem                     ve thu muc chua file nay -> AutoCAD tu nap moi lan mo; dat bien moi truong TKPCCC_DLL cho 05_NEN_TANG\lisp\TKPCCC.lsp.
rem   cai_dat.bat /lai  chi tro lai cac lien ket DA CO (build.bat goi): khong cai them bundle nguoi dung chua cai.
rem   cai_dat.bat /go   go lien ket va bien moi truong (khong xoa gi trong repo).
rem Nguoi dung 26/11: doi ten / doi cho thu muc du an thi lien ket cu tro ve ban cu (AutoCAD nap plugin cu). Chay lai file nay o cho moi
rem (hoac build.bat) la xong: lien ket cu (ke ca dang tro sang thu muc khac) bi go va tao lai ve day.
rem Nguoi dung 26/12: du an nam tren Google Drive thi .dll hay mang dau "tai tu Internet" (Zone.Identifier ZoneId=3), .NET khong cho AutoCAD nap
rem qua lien ket -> CHEP goi sang (cai_dat.ps1) thay cho lien ket; /lai chep lai ban chep lay tu chinh thu muc nay, nen build xong la co ban moi.
setlocal
set LOI=
set "GOC=%~dp0"
set "PLG=%APPDATA%\Autodesk\ApplicationPlugins"
rem Nhan Google Drive bang luong user.drive.id: file nao tren do cung co, ke ca vua tao. Dau Internet khong dung de nhan duoc: DLL vua build chua co.
set CHEP=
2>nul (findstr "." <"%~f0:user.drive.id" >nul && set CHEP=1)
if /i "%~1"=="/go" goto go

if not exist "%GOC%TKPCCC.bundle\Contents\TKPCCC.Cad.dll" (
  echo [TKPCCC] Chua co DLL: chay build.bat truoc.
  exit /b 1
)
if not exist "%PLG%" mkdir "%PLG%"
rem Plugin + Bot chat tim repo (danh muc vat tu, 07_CAD\.mcp.json) theo file nay, ban chep nho no lay tu dau: ghi lai theo cho moi, truoc khi chep.
rem Ghi UTF-8 (chcp): cua so cmd thuong (bang ma 437) ghi hong chu Viet trong duong dan.
for /f "tokens=2 delims=:." %%c in ('chcp') do set "BANG_MA=%%c"
chcp 65001 >nul
for %%b in (TKPCCC.bundle TKPCCC_BotChat.bundle TKPCCC_YouTube.bundle) do if exist "%GOC%%%b\Contents" echo %GOC%..\03_DU_LIEU\vat_tu.json>"%GOC%%%b\Contents\nguon_vat_tu.txt"
chcp %BANG_MA% >nul
for %%b in (TKPCCC.bundle TKPCCC_BotChat.bundle TKPCCC_YouTube.bundle) do call :lien_ket %%b "%~1"
set "DLL=%GOC%TKPCCC.bundle\Contents\TKPCCC.Cad.dll"
if defined CHEP set "DLL=%PLG%\TKPCCC.bundle\Contents\TKPCCC.Cad.dll"
if /i not "%~1"=="/lai" setx TKPCCC_DLL "%DLL%" >nul
if defined LOI (echo [TKPCCC] CHUA XONG: chay lai file nay trong cmd / PowerShell thuong. & exit /b 1)
echo [TKPCCC] Xong. Tat han AutoCAD roi mo lai.
exit /b 0

:lien_ket
set "SRC=%GOC%%~1"
set "DST=%PLG%\%~1"
if not exist "%SRC%\Contents" goto :eof
rem thu_gui.ps1 cat tam ban chep thanh *.bundle.tam: lan thu bi ngat giua chung thi tra ten lai o day; /lai (build.bat goi)
rem ma AutoCAD con mo thi thoi: co the lan thu dang chay.
if exist "%DST%.tam" if not exist "%DST%" if /i "%~2"=="/lai" (tasklist | findstr /I "acad.exe" >nul || ren "%DST%.tam" "%~1") else ren "%DST%.tam" "%~1"
dir /AL /B "%PLG%" 2>nul | findstr /X /I /C:"%~1" >nul
if not errorlevel 1 (
  rmdir "%DST%" || (echo [TKPCCC] Khong go duoc lien ket cu "%DST%". & set LOI=1 & goto :eof)
) else if exist "%DST%" (
  if defined CHEP goto chep
  echo [TKPCCC] "%DST%" la thu muc that, khong phai lien ket: giu nguyen. Xoa tay roi chay lai neu muon dung ban o day.
  goto :eof
) else if /i "%~2"=="/lai" (
  goto :eof
)
if defined CHEP goto chep
mklink /J "%DST%" "%SRC%" >nul || (echo [TKPCCC] Khong tao duoc lien ket "%DST%". & set LOI=1 & goto :eof)
echo [TKPCCC] Lien ket "%DST%" -^> "%SRC%"
goto :eof

:chep
powershell -NoProfile -ExecutionPolicy Bypass -File "%GOC%cai_dat.ps1" "%GOC%%~1" "%PLG%\%~1" %~2 || set LOI=1
goto :eof

:go
for %%b in (TKPCCC.bundle TKPCCC_BotChat.bundle TKPCCC_YouTube.bundle) do if exist "%PLG%\%%b" call :go_mot %%b /go
reg delete "HKCU\Environment" /v TKPCCC_DLL /f >nul 2>&1
if defined LOI (echo [TKPCCC] CHUA GO HET: tat han AutoCAD roi chay lai cai_dat.bat /go. & exit /b 1)
echo [TKPCCC] Da go. Mo lai AutoCAD de het tu nap.
exit /b 0

:go_mot
dir /AL /B "%PLG%" 2>nul | findstr /X /I /C:"%~1" >nul
if errorlevel 1 if defined CHEP goto chep
rem rmdir khong /s: chi go lien ket; neu la thu muc that co file thi bao loi va giu nguyen.
rmdir "%PLG%\%~1" && echo [TKPCCC] Da go lien ket "%PLG%\%~1".
goto :eof
