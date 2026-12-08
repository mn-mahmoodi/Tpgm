# Download latest NuGet.exe
$nugetUrl = "https://dist.nuget.org/win-x86-commandline/latest/nuget.exe"
$nugetPath = ".\nuget.exe"
Write-Host "Downloading NuGet.exe..."
Invoke-WebRequest -Uri $nugetUrl -OutFile $nugetPath
Write-Host "Downloaded NuGet.exe"
.\nuget.exe restore -NonInteractive
Write-Host "Exit code: $LASTEXITCODE"
