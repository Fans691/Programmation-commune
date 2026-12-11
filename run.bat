@echo off
rem Lance l'application Commune (ASP.NET Core) construite sur le framework APJ-CSharp.
rem Usage : run.bat            -> http://localhost:5080
rem         run.bat 8080       -> http://localhost:8080
setlocal
chcp 65001 >nul
cd /d "%~dp0"

rem Dans le terminal de VS Code, l extension C# Dev Kit injecte dans la compilation une tache qui exige .NET 10
rem (erreur MSB4062 avec le SDK 8) : on retire ses variables, uniquement pour ce script.
set "CustomAfterMicrosoftCommonTargets="
set "CustomAfterMicrosoftCommonCrossTargetingTargets="
set "EnableProjectDataOnBuild="

set PORT=%1
if "%PORT%"=="" set PORT=5080

where dotnet >nul 2>&1
if errorlevel 1 (
    echo [ERREUR] Le SDK .NET 8 est introuvable. Installez-le : https://dotnet.microsoft.com/download/dotnet/8.0
    exit /b 1
)

echo === Compilation de APJ-CSharp + CommuneApp ===
dotnet build "CommuneApp\CommuneApp.csproj" -c Debug -nologo -v q
if errorlevel 1 (
    echo [ERREUR] La compilation a echoue.
    exit /b 1
)

echo.
echo === Demarrage sur http://localhost:%PORT%/index.jsp  (Ctrl+C pour arreter) ===
if not defined NOBROWSER start "" "http://localhost:%PORT%/index.jsp"
dotnet run --project "CommuneApp\CommuneApp.csproj" --no-build --no-launch-profile --urls "http://localhost:%PORT%"
endlocal
