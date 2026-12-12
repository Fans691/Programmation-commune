@echo off
rem ============================================================
rem Installation de la base du projet Commune (Oracle 11g) sur une autre machine.
rem
rem Usage (depuis n'importe ou) :
rem   installer.bat UTILISATEUR MOTDEPASSE                 -> migrations + donnees de test
rem   installer.bat UTILISATEUR MOTDEPASSE C:\...\base.dmp -> importe d'abord la base du framework (Cinema)
rem
rem Connexion : localhost:1521, SID ORCL (modifier HOTE / PORT / SID ci-dessous si besoin).
rem Cree aussi CommuneApp\apj.properties s'il n'existe pas (connexion de l'application).
rem ============================================================
setlocal
cd /d "%~dp0"

set HOTE=localhost
set PORT=1521
set SID=ORCL

set U=%~1
set P=%~2
set DMP=%~3
if "%U%"=="" goto usage
if "%P%"=="" goto usage

where sqlplus >nul 2>&1
if errorlevel 1 (
    echo [ERREUR] sqlplus introuvable : ajoutez le dossier BIN d'Oracle au PATH.
    exit /b 1
)

if not "%DMP%"=="" (
    if not exist "%DMP%" (
        echo [ERREUR] Fichier introuvable : %DMP%
        exit /b 1
    )
    echo === Import de la base du framework : %DMP% ===
    imp %U%/%P%@%HOTE%:%PORT%/%SID% file="%DMP%" fromuser=MAZOK touser=%U% ignore=y log=import-base.log
)

echo === Migrations + donnees de test ===
sqlplus -s -L %U%/%P%@%HOTE%:%PORT%/%SID% @installer.sql < nul
if errorlevel 1 (
    echo [ERREUR] Connexion ou script en echec : voir installer.log
    exit /b 1
)

if not exist "CommuneApp\apj.properties" (
    echo === Creation de CommuneApp\apj.properties ===
    > "CommuneApp\apj.properties" (
        echo apj.connection.url=jdbc:oracle:thin:@%HOTE%:%PORT%:%SID%
        echo apj.connection.user=%U%
        echo apj.connection.password=%P%
        echo apj.debug=false
    )
)

echo.
echo Termine. Lancez l'application : run.bat  puis  http://localhost:5080/index.jsp  (login admin / test)
endlocal
exit /b 0

:usage
echo Usage : installer.bat UTILISATEUR MOTDEPASSE [chemin\base.dmp]
exit /b 1
