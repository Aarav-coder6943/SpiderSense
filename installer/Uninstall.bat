@echo off
echo ============================================
echo    SpiderSense Screensaver Uninstaller
echo ============================================
echo.

:: Check for administrator privileges
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: This uninstaller requires administrator privileges.
    echo Right-click and select "Run as administrator"
    echo.
    pause
    exit /b 1
)

set SCR_DIR=%WINDIR%\System32
set SCR_NAME=SpiderSense.scr

echo.
echo Removing SpiderSense from registry...
reg delete "HKCU\Control Panel\Desktop" /v ScreenSaveActive /f >nul 2>&1
reg delete "HKCU\Control Panel\Desktop" /v ScreenSaveTimeOut /f >nul 2>&1
reg delete "HKCU\Control Panel\Desktop" /v SCRNSAVE.EXE /f >nul 2>&1

echo Removing screensaver file...
if exist "%SCR_DIR%\%SCR_NAME%" (
    del /f "%SCR_DIR%\%SCR_NAME%"
    if %errorLevel% equ 0 (
        echo Successfully removed %SCR_NAME%
    ) else (
        echo WARNING: Could not remove %SCR_NAME%
    )
) else (
    echo %SCR_NAME% not found in system directory
)

echo.
echo ============================================
echo    Uninstallation Complete!
echo ============================================
echo.
echo SpiderSense screensaver has been removed.
echo.
pause
