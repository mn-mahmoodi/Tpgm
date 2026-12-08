$output = & "C:\Program Files\dotnet\dotnet.exe" restore --verbosity detailed 2>&1
$output | Out-String
