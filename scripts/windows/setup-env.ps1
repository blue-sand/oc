# OpenCASCADE C# Wrapper Environment Setup Script for Windows
# PowerShell script to setup environment variables

Write-Host "Setting up OpenCASCADE C# Wrapper environment..." -ForegroundColor Green

# OpenCASCADE environment variables
$env:CASROOT = "C:\opencascade"
$env:PATH = "C:\opencascade\bin;$env:PATH"

# .NET environment variables
$env:DOTNET_ROOT = "C:\Program Files\dotnet"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"

# SWIG and Tcl paths
$env:PATH = "C:\tools\swigwin-4.2.1;C:\Tcl\bin;$env:PATH"
$env:TCL_LIBRARY = "C:\Tcl\lib\tcl8.6"
$env:TK_LIBRARY = "C:\Tcl\lib\tk8.6"

# Wrapper-specific paths
if (Test-Path "C:\workspace\install\bin") {
    $env:PATH = "C:\workspace\install\bin;$env:PATH"
}

Write-Host "Environment variables set:" -ForegroundColor Cyan
Write-Host "  CASROOT: $env:CASROOT" -ForegroundColor White
Write-Host "  DOTNET_ROOT: $env:DOTNET_ROOT" -ForegroundColor White
Write-Host "  TCL_LIBRARY: $env:TCL_LIBRARY" -ForegroundColor White
Write-Host "  TK_LIBRARY: $env:TK_LIBRARY" -ForegroundColor White

Write-Host "`nPATH includes:" -ForegroundColor Cyan
$env:PATH -split ';' | Where-Object { $_ -match 'opencascade|dotnet|swig|tcl|workspace' } | ForEach-Object {
    Write-Host "  $_" -ForegroundColor White
}

Write-Host "`nEnvironment setup completed!" -ForegroundColor Green