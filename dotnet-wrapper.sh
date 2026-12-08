#!/bin/bash
# Wrapper script to run dotnet commands with proper Windows environment variables

export PROGRAMDATA='C:\ProgramData'
export LOCALAPPDATA='C:\Users\Administrator.IT00\AppData\Local'
export APPDATA='C:\Users\Administrator.IT00\AppData\Roaming'
export USERPROFILE='C:\Users\Administrator.IT00'

# Run dotnet with all arguments passed to this script
"/c/Program Files/dotnet/dotnet" "$@"
