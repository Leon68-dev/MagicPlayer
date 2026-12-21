@echo off
setlocal enabledelayedexpansion

:: Navigate to the deck project directory where this script resides
cd /d "%~dp0"
set "PROJECT_DIR=%~dp0"

:: 1. Auto-discover the project csproj in the current directory
for %%F in (*.csproj) do (
    set "PROJECT_FILE=%%F"
    set "PROJECT_NAME=%%~nF"
)

if not defined PROJECT_FILE (
    echo [ERROR] No .csproj file found in %PROJECT_DIR%
    pause
    exit /b 1
)

echo =======================================================
echo   RetroPlayer Publishing ^& Obfuscation: %PROJECT_NAME%
echo =======================================================
echo.

:: 2. Define absolute paths
set "RAW_DIR=%PROJECT_DIR%bin\Release\publish_raw"
set "OUT_DIR=%PROJECT_DIR%bin\Release\Publish"
set "CONFIG_PATH=%PROJECT_DIR%bin\Release\obfuscar.generated.xml"

:: 3. Ensure Obfuscar global tool is installed and up-to-date
echo [1/4] Checking Obfuscar tool...
dotnet tool update -g Obfuscar.GlobalTool >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo [INFO] Installing Obfuscar tool globally...
    dotnet tool install -g Obfuscar.GlobalTool
)

:: 4. Clean previous publish artifacts
echo [2/4] Cleaning previous publish artifacts...
if exist "%RAW_DIR%" rd /s /q "%RAW_DIR%"
if exist "%OUT_DIR%" rd /s /q "%OUT_DIR%"
mkdir "%RAW_DIR%"
mkdir "%OUT_DIR%"

:: 5. Publish self-contained Windows x64 release
echo [3/4] Publishing self-contained release (win-x64)...
dotnet publish "%PROJECT_FILE%" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o "%RAW_DIR%"
if %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Dotnet publish failed!
    pause
    exit /b %ERRORLEVEL%
)

:: 6. Copy runtime dependencies and native assets (including libSkiaSharp.dll)
echo [4/4] Preparing runtime package and running Obfuscar...
robocopy "%RAW_DIR%" "%OUT_DIR%" /E /NFL /NDL /NJH /NJS /nc /ns /np >nul

:: 7. Dynamically generate Obfuscar config protecting the active deck and shared libraries
(
echo ^<?xml version="1.0" encoding="utf-8"?^>
echo ^<Obfuscator^>
echo   ^<Var name="InPath" value="%RAW_DIR%" /^>
echo   ^<Var name="OutPath" value="%OUT_DIR%" /^>
echo   ^<Var name="KeepPublicApi" value="true" /^>
echo   ^<Var name="HidePrivateApi" value="true" /^>
echo   ^<Var name="RenameProperties" value="false" /^>
echo   ^<Var name="RenameEvents" value="false" /^>
echo   ^<Var name="RenameFields" value="true" /^>
echo   ^<Var name="UseUnicodeNames" value="false" /^>
echo   ^<Var name="HideStrings" value="true" /^>
echo   ^<Var name="OptimizeMethods" value="true" /^>
echo   ^<Var name="SuppressIldasm" value="true" /^>
echo   ^<Module file="%RAW_DIR%\%PROJECT_NAME%.dll" /^>
echo   ^<Module file="%RAW_DIR%\RetroPlayer.Base.dll" /^>
echo   ^<Module file="%RAW_DIR%\RetroPlayer.Elements.dll" /^>
echo   ^<Module file="%RAW_DIR%\RetroPlayer.Audio.dll" /^>
echo ^</Obfuscator^>
) > "%CONFIG_PATH%"

:: 8. Execute Obfuscar with absolute paths
obfuscar.console "%CONFIG_PATH%"
if %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Obfuscar processing failed!
    pause
    exit /b %ERRORLEVEL%
)

:: 9. Clean temporary raw folder and generated xml config
if exist "%RAW_DIR%" rd /s /q "%RAW_DIR%"
if exist "%CONFIG_PATH%" del /f /q "%CONFIG_PATH%"

del /f /q "%OUT_DIR%\*.pdb" >nul 2>&1
del /f /q "%OUT_DIR%\Mapping.txt" >nul 2>&1

echo.
echo =======================================================
echo   SUCCESS! Protected build ready at:
echo   %OUT_DIR%
echo =======================================================
echo.
pause