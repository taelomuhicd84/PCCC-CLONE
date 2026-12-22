@echo off
setlocal
for %%p in ("C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\.claude\worktrees\tinh-toan-pccc\07_CAD\" "C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\07_CAD\" "C:\Users\HP\AppData\Local\Temp\tkpccc_x\07_CAD\" "C:\Users\HP\OneDrive\1_Claude\1_TKPCCC\.claude\worktrees\abc\07_CAD\" "D:\Templates\TKPCCC\07_CAD\" "D:\temp\TKPCCC\07_CAD\" "C:\x\aclaude\worktrees\07_CAD\" "C:\x\Xclaude\worktrees\07_CAD\") do call :t %%p
exit /b 0
:t
set "P=%~1"
echo %P%| findstr /I /C:"\\.claude\\worktrees\\" /C:"\\Temp\\" >nul && (echo NEW MATCH   %P%) || (echo NEW NOMATCH %P%)
echo %P%| findstr /I /C:"\.claude\worktrees\" /C:"\Temp\" >nul && (echo OLD MATCH   %P%) || (echo OLD NOMATCH %P%)
exit /b 0
