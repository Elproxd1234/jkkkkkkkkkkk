@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0publish.ps1"
if errorlevel 1 (
  echo.
  echo Error al compilar Ignis Optimizer.
  pause
  exit /b 1
)
echo.
echo EXE creado en la carpeta dist.
pause
