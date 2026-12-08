$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"

& "C:\Program Files\dotnet\dotnet.exe" build Api\Api.csproj --configuration Debug --verbosity normal
