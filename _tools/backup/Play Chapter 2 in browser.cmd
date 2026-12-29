@echo off
title WizWorld web version (close this window to stop it)
cd /d "%~dp0"
if not exist "Build\Web\index.html" ( echo The web version is not built yet. & pause & exit /b )
where node >nul 2>nul || ( echo Node.js is needed for this. & pause & exit /b )
echo WizWorld opens in your browser at Chapter 2. Keep this window open while you play, and close it afterwards.
start "" /b cmd /c "timeout /t 2 /nobreak >nul & start "" http://localhost:8130/#go=chapter2"
node "_tools\web\serve.js" "Build\Web" 8130
echo Could not start. Is another WizWorld window already open?
pause
