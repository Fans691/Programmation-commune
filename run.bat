@echo off
rem Lance l'application Commune (ASP.NET Core) construite sur le framework APJ-CSharp.
rem Usage : run.bat            -> http://localhost:5080/app/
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

rem Moteur d'affichage : pages TypeScript du dossier CommuneWeb, compilees dans CommuneApp\wwwroot\app
echo === Compilation du moteur d'affichage TypeScript : CommuneWeb vers CommuneApp\wwwroot\app ===
where npm >nul 2>&1
if errorlevel 1 goto sansnode
pushd CommuneWeb
if not exist node_modules (
    call npm install --no-audit --no-fund
    if errorlevel 1 goto erreurnpm
)
call npm run build
if errorlevel 1 goto erreurnpm
popd
goto dotnet

:sansnode
if not exist "CommuneApp\wwwroot\app\index.html" (
    echo [ERREUR] Node.js est introuvable et le moteur d affichage n est pas compile. Installez Node.js 22.18 ou plus : https://nodejs.org
    exit /b 1
)
echo [INFO] Node.js introuvable : utilisation du moteur d affichage deja compile dans CommuneApp\wwwroot\app.
goto dotnet

:erreurnpm
popd
echo [ERREUR] La compilation du moteur d affichage TypeScript a echoue.
exit /b 1

:dotnet
echo.
echo === Compilation de APJ-CSharp + CommuneApp ===
dotnet build "CommuneApp\CommuneApp.csproj" -c Debug -nologo -v q
if errorlevel 1 (
    echo [ERREUR] La compilation a echoue.
    exit /b 1
)

echo.
echo === Demarrage sur http://localhost:%PORT%/app/  (Ctrl+C pour arreter) ===
if not defined NOBROWSER start "" "http://localhost:%PORT%/app/"
dotnet run --project "CommuneApp\CommuneApp.csproj" --no-build --no-launch-profile --urls "http://localhost:%PORT%"
endlocal
