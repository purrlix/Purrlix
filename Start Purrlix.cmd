@echo off
rem Opens Purrlix. If it is already open, this brings its cockpit back.
cd /d "%~dp0"
if not exist "dist\v2\PurrlixSpatial.exe" (echo Purrlix is not built yet. Run setup.ps1 first. & pause & exit /b 1)
tasklist /fi "imagename eq Purrlix.exe" | find /i "Purrlix.exe" >nul && "dist\app\purrlix-cli.exe" quit >nul
start "" "dist\v2\PurrlixSpatial.exe"
