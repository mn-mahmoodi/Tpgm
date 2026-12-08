@echo off
cd /d D:\Applications\Tpgm\Api
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" Tpgm.Api.csproj /t:Build /p:Configuration=Debug /v:normal
