@echo off
echo Building DSH Tray...

:: Create dist directory
if not exist "dist" mkdir "dist"

:: Find CSC compiler
set CSC_PATH=
for /f "tokens=*" %%i in ('dir /s /b "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe" 2^>nul') do set CSC_PATH=%%i

if "%CSC_PATH%"=="" (
    for /f "tokens=*" %%i in ('dir /s /b "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" 2^>nul') do set CSC_PATH=%%i
)

if "%CSC_PATH%"=="" (
    echo Error: Could not find C# compiler (csc.exe)
    echo Please install .NET Framework 4.0 or later
    pause
    exit /b 1
)

echo Using compiler: %CSC_PATH%

:: Compile the application
"%CSC_PATH%" /target:winexe /out:"dist\DSHTray.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll Program.cs

if errorlevel 1 (
    echo Build failed!
    pause
    exit /b 1
)

:: Copy config files
if exist "config.txt" copy "config.txt" "dist\" >nul
if exist "icon.ico" copy "icon.ico" "dist\" >nul

echo Build successful!
echo Output: dist\DSHTray.exe
pause
