@echo off
echo Compiling Screenshot App natively...

:: Locate the built-in Windows C# compiler
set CSC="%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist %CSC% set CSC="%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"

:: Compile the app
%CSC% /nologo /target:winexe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /out:ScreenshotApp.exe ScreenshotApp.cs

if exist ScreenshotApp.exe (
    echo.
    echo Success! "ScreenshotApp.exe" has been created.
) else (
    echo.
    echo Compilation failed.
)
pause