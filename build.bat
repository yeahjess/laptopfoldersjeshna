@echo off
cd /d "%~dp0"
set FW=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319
if not exist "%FW%\csc.exe" set FW=%WINDIR%\Microsoft.NET\Framework\v4.0.30319
"%FW%\csc.exe" /nologo /target:winexe /optimize+ /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:Microsoft.CSharp.dll /out:"Pocket Folders.exe" PocketFolders.cs
if errorlevel 1 (pause & exit /b 1)
echo Built "Pocket Folders.exe"
if not "%1"=="nopause" pause

