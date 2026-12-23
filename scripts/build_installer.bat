@echo off
setlocal
cd /d "%~dp0.."

echo ==========================================
echo             LocalForge Build
echo ==========================================

where dotnet >nul 2>nul
if errorlevel 1 (
    echo [ERROR] .NET 8 SDK not found.
    echo Install the .NET 8 SDK and try again.
    exit /b 1
)

if not exist "dist" mkdir "dist"
if exist "publish" rmdir /s /q "publish"

echo [1/2] Publishing LocalForge...
dotnet publish "src\LocalForge\LocalForge.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "publish"
if errorlevel 1 (
    echo [ERROR] dotnet publish failed.
    exit /b 1
)

set "ISCC="
for %%P in ("%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe" "%ProgramFiles%\Inno Setup 6\ISCC.exe") do (
    if exist "%%~P" set "ISCC=%%~P"
)
if "%ISCC%"=="" (
    for /f "delims=" %%I in ('where ISCC.exe 2^>nul') do set "ISCC=%%I"
)
if "%ISCC%"=="" (
    echo [ERROR] Inno Setup 6 not found. Install it or add ISCC.exe to PATH.
    exit /b 1
)

echo [2/2] Building Setup.exe...
"%ISCC%" "installer\LocalForge.iss"
if errorlevel 1 (
    echo [ERROR] Inno Setup compilation failed.
    exit /b 1
)

echo.
echo [OK] Installer: dist\Setup.exe
endlocal
