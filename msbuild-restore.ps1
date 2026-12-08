& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" -t:Restore -p:RestorePackagesConfig=false -v:detailed 2>&1
Write-Host "Exit code: $LASTEXITCODE"
