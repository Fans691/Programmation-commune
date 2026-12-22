@echo off
rem Lance l'application Commune (ASP.NET Core) construite sur le framework APJ-CSharp.
rem Usage : run.bat            -> http://localhost:5080/app/
rem         run.bat 8080       -> http://localhost:8080
rem A lancer une seule fois : les modifications sont prises en compte toutes seules (Ctrl+C pour arreter) :
rem   - pages TypeScript (CommuneWeb\src) : recompilees, la page ouverte dans le navigateur se recharge ;
rem   - C# (CommuneApp\Metier, Web, Program.cs, Framework) : dotnet watch recompile et met a jour l'application
rem     (redemarrage automatique si la modification l'exige : il faut alors se reconnecter).
rem   - base (migration, menu) : le menu est en cache, relancer run.bat.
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

rem Moteur d'affichage : pages TypeScript du dossier CommuneWeb, compilees dans CommuneApp\wwwroot\app,
rem puis recompilees a chaque modification (node build.ts surveiller, dans cette meme fenetre)
echo === Moteur d'affichage TypeScript : CommuneWeb vers CommuneApp\wwwroot\app (surveillance des modifications) ===
where node >nul 2>&1
if errorlevel 1 goto sansnode
if not exist CommuneWeb\node_modules (
    pushd CommuneWeb
    call npm install --no-audit --no-fund
    if errorlevel 1 goto erreurnpm
    popd
)
start "" /b /d CommuneWeb node build.ts surveiller
goto dotnet

:sansnode
if not exist "CommuneApp\wwwroot\app\index.html" (
    echo [ERREUR] Node.js est introuvable et le moteur d affichage n est pas compile. Installez Node.js 22.18 ou plus : https://nodejs.org
    exit /b 1
)
echo [INFO] Node.js introuvable : moteur d affichage deja compile dans CommuneApp\wwwroot\app, sans recompilation automatique.
goto dotnet

:erreurnpm
popd
echo [ERREUR] L installation du moteur d affichage TypeScript a echoue.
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
echo === Demarrage sur http://localhost:%PORT%/app/  (modifications appliquees automatiquement, Ctrl+C pour arreter) ===
if not defined NOBROWSER start "" "http://localhost:%PORT%/app/"
set "ASPNETCORE_URLS=http://localhost:%PORT%"
rem modification non applicable a chaud (nouvelle classe, signature...) : redemarrage sans question
set "DOTNET_WATCH_RESTART_ON_RUDE_EDIT=1"
rem le navigateur est ouvert ci-dessus et recharge par le moteur d'affichage (main.ts), pas par dotnet watch
set "DOTNET_WATCH_SUPPRESS_LAUNCH_BROWSER=1"
set "DOTNET_WATCH_SUPPRESS_BROWSER_REFRESH=1"
set "DOTNET_WATCH_SUPPRESS_EMOJIS=1"
dotnet watch --project "CommuneApp\CommuneApp.csproj" --no-launch-profile --non-interactive run
endlocal
