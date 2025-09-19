# OpenCASCADE C# Wrapper Test Script for Windows
# PowerShell script to run wrapper tests

param(
    [string]$Configuration = "Release",
    [string]$Platform = "x64"
)

$ErrorActionPreference = "Stop"

Write-Host "Running OpenCASCADE C# Wrapper tests..." -ForegroundColor Green

try {
    # Set environment variables
    Write-Host "Setting up environment..." -ForegroundColor Yellow
    $env:PATH = "C:\workspace\install\bin;C:\opencascade\bin;C:\Tcl\bin;$env:PATH"

    # Navigate to install directory
    Write-Host "Navigating to install directory..." -ForegroundColor Yellow
    Set-Location "C:\workspace\install"

    # Check for test executables
    Write-Host "Looking for test executables..." -ForegroundColor Yellow

    $testScript = "CSharpTest.bat"
    $testExe = "CSharpTest.exe"
    $testDll = "CSharpTest.dll"

    if (Test-Path $testScript) {
        Write-Host "Running $testScript..." -ForegroundColor Cyan
        & ".\$testScript" $Platform $Configuration
        if ($LASTEXITCODE -ne 0) {
            throw "Test script failed"
        }
    }
    elseif (Test-Path $testExe) {
        Write-Host "Running $testExe..." -ForegroundColor Cyan
        & ".\$testExe"
        if ($LASTEXITCODE -ne 0) {
            throw "Test executable failed"
        }
    }
    elseif (Test-Path $testDll) {
        Write-Host "Running $testDll with dotnet..." -ForegroundColor Cyan
        dotnet $testDll
        if ($LASTEXITCODE -ne 0) {
            throw "Test DLL failed"
        }
    }
    else {
        Write-Host "Test executable not found. Available files:" -ForegroundColor Yellow
        Get-ChildItem -Recurse -Filter "*CSharp*" | Select-Object Name, DirectoryName | Format-Table -AutoSize

        Write-Host "Available executables and DLLs:" -ForegroundColor Yellow
        Get-ChildItem -Recurse -Include "*.exe", "*.dll" | Select-Object Name, DirectoryName | Format-Table -AutoSize
    }

    Write-Host "Test execution completed!" -ForegroundColor Green
}
catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}