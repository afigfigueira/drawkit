@echo off
setlocal EnableExtensions
rem DrawKit: executar a validacao PowerShell a partir de CMD ou Visual Studio.
rem Uso: Scripts\RunValidation.bat [DeliveryId] [Debug^|Release]
set "DELIVERY_ID=%~1"
if not defined DELIVERY_ID set "DELIVERY_ID=Nao indicado"
set "CONFIGURATION=%~2"
if not defined CONFIGURATION set "CONFIGURATION=Debug"
if /I not "%CONFIGURATION%"=="Debug" if /I not "%CONFIGURATION%"=="Release" (
    echo Configuracao invalida: %CONFIGURATION%. Utilize Debug ou Release. 1>&2
    exit /b 2
)
if not exist "%~dp0RunValidation.ps1" (
    echo Script RunValidation.ps1 nao encontrado na pasta Scripts. 1>&2
    exit /b 2
)
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0RunValidation.ps1" -Configuration "%CONFIGURATION%" -DeliveryId "%DELIVERY_ID%"
set "EXIT_CODE=%ERRORLEVEL%"
echo.
echo DrawKit validation exit code: %EXIT_CODE%
exit /b %EXIT_CODE%
