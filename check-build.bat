@echo off
cd /d D:\Applications\Tpgm\Api
dotnet build --no-restore > build-output.txt 2>&1
type build-output.txt
