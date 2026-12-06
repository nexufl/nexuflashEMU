@echo off
setlocal
where dotnet >nul 2>nul
if errorlevel 1 (
  echo .NET 10 SDK is missing.
  echo Install the .NET 10 SDK for Windows, then run this file again.
  pause
  exit /b 1
)
dotnet publish NexuFlash\NexuFlash.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
if errorlevel 1 (
  echo Build failed.
  pause
  exit /b 1
)
echo.
echo Build complete: publish\NexuFlash.exe
pause
