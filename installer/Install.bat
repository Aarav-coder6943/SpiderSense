@echo off
echo ============================================
echo    SpiderSense Screensaver Installer
echo ============================================
echo.

:: Check for administrator privileges
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: This installer requires administrator privileges.
    echo Right-click and select "Run as administrator"
    echo.
    pause
    exit /b 1
)

set SCR_DIR=%WINDIR%\System32
set SCR_NAME=SpiderSense.scr
set BUILD_DIR=%~dp0build\publish

echo Checking for built screensaver...
if not exist "%BUILD_DIR%\%SCR_NAME%" (
    echo ERROR: %SCR_NAME% not found in build\publish directory.
    echo Please build the project first using build.bat
    echo.
    pause
    exit /b 1
)

echo.
echo Installing SpiderSense.scr to %SCR_DIR%...
copy /Y "%BUILD_DIR%\%SCR_NAME%" "%SCR_DIR%\%SCR_NAME%"
if %errorLevel% neq 0 (
    echo ERROR: Failed to copy file. Make sure you're running as administrator.
    pause
    exit /b 1
)

echo.
echo Setting screensaver in registry...
reg add "HKCU\Control Panel\Desktop" /v ScreenSaveActive /t REG_SZ /d 1 /f >nul 2>&1
reg add "HKCU\Control Panel\Desktop" /v ScreenSaveTimeOut /t REG_SZ /d 300 /f >nul 2>&1
reg add "HKCU\Control Panel\Desktop" /v SCRNSAVE.EXE /t REG_SZ /d "%SCR_DIR%\%SCR_NAME%" /f >nul 2>&1

echo.
echo ============================================
echo    Installation Complete!
echo ============================================
echo.
echo SpiderSense has been installed as a Windows screensaver.
echo.
echo To configure:
echo   1. Right-click on Desktop ^> Personalize
echo   2. Go to Lock Screen ^> Screen saver settings
echo   3. Select "SpiderSense" from the dropdown
echo   4. Click "Settings" to configure
echo.
echo Or run: %SCR_DIR%\%SCR_NAME% /c
echo.
pause
