@echo off
echo ============================================
echo    SpiderSense Build Script
echo ============================================
echo.

:: Check for dotnet
where dotnet >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: .NET SDK not found.
    echo Please install .NET 8 SDK from https://dotnet.microsoft.com/download
    echo.
    pause
    exit /b 1
)

echo Building SpiderSense...
echo.

:: Create build directory
if not exist "build\publish" mkdir "build\publish"

:: Build the screensaver
echo [1/3] Building screensaver executable...
dotnet publish src\SpiderSense\SpiderSense.csproj -c Release -r win-x64 --self-contained false -o build\publish /p:PublishSingleFile=true /p:AssemblyName=SpiderSense
if %errorLevel% neq 0 (
    echo ERROR: Build failed!
    pause
    exit /b 1
)

:: Rename to .scr
echo [2/3] Renaming to .scr format...
if exist "build\publish\SpiderSense.exe" (
    ren "build\publish\SpiderSense.exe" "SpiderSense.scr"
)

:: Build config tool
echo [3/3] Building configuration tool...
dotnet publish src\SpiderSense.Config\SpiderSense.Config.csproj -c Release -r win-x64 --self-contained false -o build\publish-config /p:PublishSingleFile=true
if %errorLevel% neq 0 (
    echo WARNING: Config tool build failed, but screensaver was built successfully.
)

echo.
echo ============================================
echo    Build Complete!
echo ============================================
echo.
echo Output files:
if exist "build\publish\SpiderSense.scr" (
    echo   build\publish\SpiderSense.scr
)
if exist "build\publish-config\SpiderSense.Config.exe" (
    echo   build\publish-config\SpiderSense.Config.exe
)
echo.
echo To install: Right-click installer\Install.bat - Run as administrator
echo To test: build\publish\SpiderSense.scr /d
echo.
pause
