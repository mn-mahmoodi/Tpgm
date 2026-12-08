@echo off
echo ====================================
echo Building TPGM API Project
echo ====================================
echo.

echo [1/3] Restoring NuGet packages...
dotnet restore
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Package restore failed
    exit /b %ERRORLEVEL%
)
echo.

echo [2/3] Building solution...
dotnet build --no-restore
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Build failed
    exit /b %ERRORLEVEL%
)
echo.

echo [3/3] Build completed successfully!
echo.
pause
