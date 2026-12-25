@echo off
setlocal

:: Navigate to the solution root directory
cd /d "%~dp0"
set "ROOT_DIR=%~dp0"
set "DEST_ROOT=D:\!!!Publish\RetroPlayer"
set "COMMON_RAW=%ROOT_DIR%_publish_common_raw"
set "COMMON_OUT=%ROOT_DIR%_publish_common_out"
set "COMMON_CFG=%ROOT_DIR%_obfuscar_common.generated.xml"
set "NATIVE_PROJ=%ROOT_DIR%RetroPlayer.Audio.Native\RetroPlayer.Audio.Native.vcxproj"
set "NATIVE_DLL=%ROOT_DIR%RetroPlayer.Audio.Native\bin\Release\x64\RetroPlayer.Audio.Native.dll"
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"

echo ===============================================================
echo   RetroPlayer Batch Publish ^& Obfuscation (All Deck Projects)
echo   Destination: %DEST_ROOT%
echo ===============================================================
echo.

:: 1. Ensure Obfuscar global tool is installed and up-to-date once before loop
echo [1/4] Checking Obfuscar tool...
dotnet tool update -g Obfuscar.GlobalTool >nul 2>&1
if errorlevel 1 (
    echo [INFO] Installing Obfuscar tool globally...
    dotnet tool install -g Obfuscar.GlobalTool
)

if not exist "%DEST_ROOT%" mkdir "%DEST_ROOT%"
if exist "%COMMON_RAW%" rd /s /q "%COMMON_RAW%"
if exist "%COMMON_OUT%" rd /s /q "%COMMON_OUT%"
if exist "%COMMON_CFG%" del /f /q "%COMMON_CFG%"
mkdir "%COMMON_RAW%"
mkdir "%COMMON_OUT%"

:: 2. Build native C++ audio engine (Release|x64)
echo.
echo [2/4] Building RetroPlayer.Audio.Native (Release^|x64)...

if not exist "%NATIVE_PROJ%" (
    echo [ERROR] Native project not found: %NATIVE_PROJ%
    pause
    exit /b 1
)

set "MSBUILD_EXE="
if exist "%VSWHERE%" (
    for /f "usebackq tokens=*" %%I in (`"%VSWHERE%" -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -find MSBuild\**\Bin\MSBuild.exe`) do (
        set "MSBUILD_EXE=%%I"
        goto :MsbuildFound
    )
)

for /f "tokens=*" %%I in ('where msbuild.exe 2^>nul') do (
    set "MSBUILD_EXE=%%I"
    goto :MsbuildFound
)

:MsbuildFound
if "%MSBUILD_EXE%"=="" (
    echo [ERROR] MSBuild.exe with C++ x64 tools not found!
    pause
    exit /b 1
)

echo [INFO] Using MSBuild: %MSBUILD_EXE%
"%MSBUILD_EXE%" "%NATIVE_PROJ%" /t:Rebuild /p:Configuration=Release /p:Platform=x64 /v:minimal /m
if errorlevel 1 (
    echo [ERROR] Native C++ build failed!
    pause
    exit /b 1
)

if not exist "%NATIVE_DLL%" (
    echo [ERROR] Expected native DLL not found: %NATIVE_DLL%
    pause
    exit /b 1
)

echo [OK] Native audio engine built: %NATIVE_DLL%
echo.

:: 3. Publish and obfuscate each deck assembly individually, staging shared runtime files once
echo [3/4] Publishing deck executables...
echo.

set "TOTAL_COUNT=0"
set "FAILED_COUNT=0"

for /d %%D in ("%ROOT_DIR%RetroPlayer.*") do (
    for %%F in ("%%~fD\*.csproj") do (
        findstr /I /C:"<OutputType>WinExe</OutputType>" "%%~fF" >nul 2>&1
        if not errorlevel 1 (
            call :PublishDeck "%%~fD" "%%~nxF" "%%~nF"
        )
    )
)

:: 4. Obfuscate shared RetroPlayer libraries and copy all common files (including libSkiaSharp.dll) once at the end
echo.
echo [4/4] Obfuscating shared libraries and copying common files once...

if "%TOTAL_COUNT%"=="0" goto :CleanupCommon

robocopy "%COMMON_RAW%" "%COMMON_OUT%" /E /NFL /NDL /NJH /NJS /nc /ns /np >nul
if errorlevel 8 (
    echo [ERROR] Staging common runtime files failed!
    set /a FAILED_COUNT+=1
    goto :CleanupCommon
)

(
echo ^<?xml version="1.0" encoding="utf-8"?^>
echo ^<Obfuscator^>
echo   ^<Var name="InPath" value="%COMMON_RAW%" /^>
echo   ^<Var name="OutPath" value="%COMMON_OUT%" /^>
echo   ^<Var name="KeepPublicApi" value="true" /^>
echo   ^<Var name="HidePrivateApi" value="true" /^>
echo   ^<Var name="RenameProperties" value="false" /^>
echo   ^<Var name="RenameEvents" value="false" /^>
echo   ^<Var name="RenameFields" value="true" /^>
echo   ^<Var name="UseUnicodeNames" value="false" /^>
echo   ^<Var name="HideStrings" value="true" /^>
echo   ^<Var name="OptimizeMethods" value="true" /^>
echo   ^<Var name="SuppressIldasm" value="true" /^>
if exist "%COMMON_RAW%\RetroPlayer.Base.dll" echo   ^<Module file="%COMMON_RAW%\RetroPlayer.Base.dll" /^>
if exist "%COMMON_RAW%\RetroPlayer.Elements.dll" echo   ^<Module file="%COMMON_RAW%\RetroPlayer.Elements.dll" /^>
if exist "%COMMON_RAW%\RetroPlayer.Audio.dll" echo   ^<Module file="%COMMON_RAW%\RetroPlayer.Audio.dll" /^>
echo ^</Obfuscator^>
) > "%COMMON_CFG%"

obfuscar.console "%COMMON_CFG%"
if errorlevel 1 (
    echo [ERROR] Obfuscar failed for shared RetroPlayer libraries!
    set /a FAILED_COUNT+=1
    goto :CleanupCommon
)

del /f /q "%COMMON_OUT%\*.pdb" >nul 2>&1
del /f /q "%COMMON_OUT%\Mapping.txt" >nul 2>&1

robocopy "%COMMON_OUT%" "%DEST_ROOT%" /E /MOVE /IS /IT /NFL /NDL /NJH /NJS /nc /ns /np >nul
if errorlevel 8 (
    echo [ERROR] Copying common files to %DEST_ROOT% failed!
    set /a FAILED_COUNT+=1
)

:CleanupCommon
if exist "%COMMON_RAW%" rd /s /q "%COMMON_RAW%"
if exist "%COMMON_OUT%" rd /s /q "%COMMON_OUT%"
if exist "%COMMON_CFG%" del /f /q "%COMMON_CFG%"

echo.
echo ===============================================================
if "%FAILED_COUNT%"=="0" (
    echo   SUCCESS! Published %TOTAL_COUNT% deck project^(s^) and common runtime to:
    echo   %DEST_ROOT%
) else (
    echo   COMPLETED WITH %FAILED_COUNT% ERROR^(S^) out of %TOTAL_COUNT% project^(s^).
)
echo ===============================================================
echo.
pause
if not "%FAILED_COUNT%"=="0" exit /b 1
exit /b 0

:PublishDeck
set /a TOTAL_COUNT+=1
set "PROJECT_DIR=%~1"
set "PROJECT_FILE=%~2"
set "PROJECT_NAME=%~3"

set "RAW_DIR=%PROJECT_DIR%\bin\Release\publish_raw"
set "OUT_DIR=%PROJECT_DIR%\bin\Release\Publish"
set "CONFIG_PATH=%PROJECT_DIR%\bin\Release\obfuscar.generated.xml"

echo ---------------------------------------------------------------
echo   [%TOTAL_COUNT%] Processing: %PROJECT_NAME%
echo ---------------------------------------------------------------

if exist "%RAW_DIR%" rd /s /q "%RAW_DIR%"
if exist "%OUT_DIR%" rd /s /q "%OUT_DIR%"
mkdir "%RAW_DIR%"
mkdir "%OUT_DIR%"

pushd "%PROJECT_DIR%"

dotnet publish "%PROJECT_FILE%" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o "%RAW_DIR%"
if errorlevel 1 (
    echo [ERROR] Dotnet publish failed for %PROJECT_NAME%!
    goto :DeckFailed
)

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
echo ^</Obfuscator^>
) > "%CONFIG_PATH%"

obfuscar.console "%CONFIG_PATH%"
if errorlevel 1 (
    echo [ERROR] Obfuscar processing failed for %PROJECT_NAME%!
    goto :DeckFailed
)

:: Copy only this deck's executable, metadata, and obfuscated DLL into DEST_ROOT
robocopy "%RAW_DIR%" "%DEST_ROOT%" "%PROJECT_NAME%.*" /XF *.pdb "%PROJECT_NAME%.dll" /IS /IT /NFL /NDL /NJH /NJS /nc /ns /np >nul
if errorlevel 8 (
    echo [ERROR] Copying %PROJECT_NAME% executable files failed!
    goto :DeckFailed
)

robocopy "%OUT_DIR%" "%DEST_ROOT%" "%PROJECT_NAME%.dll" /IS /IT /NFL /NDL /NJH /NJS /nc /ns /np >nul
if errorlevel 8 (
    echo [ERROR] Copying obfuscated %PROJECT_NAME%.dll failed!
    goto :DeckFailed
)

:: Stage common files once (skipping already-staged files and deck-specific files)
robocopy "%RAW_DIR%" "%COMMON_RAW%" /E /XC /XN /XO /XF "%PROJECT_NAME%.*" *.pdb /NFL /NDL /NJH /NJS /nc /ns /np >nul
if errorlevel 8 (
    echo [ERROR] Staging common dependencies from %PROJECT_NAME% failed!
    goto :DeckFailed
)

if exist "%RAW_DIR%" rd /s /q "%RAW_DIR%"
if exist "%OUT_DIR%" rd /s /q "%OUT_DIR%"
if exist "%CONFIG_PATH%" del /f /q "%CONFIG_PATH%"
popd
echo [OK] %PROJECT_NAME% moved to %DEST_ROOT%
goto :eof

:DeckFailed
if exist "%RAW_DIR%" rd /s /q "%RAW_DIR%"
if exist "%OUT_DIR%" rd /s /q "%OUT_DIR%"
if exist "%CONFIG_PATH%" del /f /q "%CONFIG_PATH%"
popd
set /a FAILED_COUNT+=1
goto :eof