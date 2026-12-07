@echo off
setlocal
set "UNITY=C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe"
if not exist "%UNITY%" (
  echo Unity editor not found. Update the UNITY path in this file.
  pause
  exit /b 1
)
start "" "%UNITY%" -projectPath "%~dp0Game"
