& "C:\Program Files\dotnet\dotnet.exe" restore
if ($LASTEXITCODE -eq 0) {
    Write-Host "Restore completed successfully"
} else {
    Write-Host "Restore failed with exit code $LASTEXITCODE"
    exit $LASTEXITCODE
}
