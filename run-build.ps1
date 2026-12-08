Set-Location "D:\Applications\Tpgm\Api"
Write-Host "Starting build..."
$dotnet = "C:\Program Files\dotnet\dotnet.exe"
& $dotnet build --no-restore > build-log.txt 2>&1
$exitCode = $LASTEXITCODE
Get-Content build-log.txt
Write-Host "`n=== BUILD SUMMARY ==="
Write-Host "Exit code: $exitCode"
if ($exitCode -eq 0) {
    Write-Host "Build succeeded!" -ForegroundColor Green
} else {
    Write-Host "Build failed!" -ForegroundColor Red
}
exit $exitCode
