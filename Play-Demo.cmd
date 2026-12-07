@echo off
setlocal
set "DEMO=%~dp0Game\Builds\Windows\GiantMoment.exe"
if not exist "%DEMO%" (
  echo Desktop build not found. Open Unity and use Giant Moment - Build Windows Desktop.
  pause
  exit /b 1
)
start "" "%DEMO%" -screen-fullscreen 0 -screen-width 1440 -screen-height 900
