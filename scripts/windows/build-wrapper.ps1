# OpenCASCADE C# Wrapper Build Script for Windows
# PowerShell script to build the wrapper with .NET 8.0

param(
    [string]$Configuration = "Release",
    [string]$Platform = "x64"
)

$ErrorActionPreference = "Stop"

Write-Host "Building OpenCASCADE C# Wrapper with .NET 8.0..." -ForegroundColor Green
Write-Host "Configuration: $Configuration" -ForegroundColor Cyan
Write-Host "Platform: $Platform" -ForegroundColor Cyan

try {
    # Navigate to source directory
    Write-Host "Navigating to source directory..." -ForegroundColor Yellow
    Set-Location "C:\workspace\csharp"

    # Create build directory
    Write-Host "Creating build directory..." -ForegroundColor Yellow
    if (Test-Path "build") {
        Remove-Item "build" -Recurse -Force
    }
    New-Item -ItemType Directory -Path "build" -Force | Out-Null
    Set-Location "build"

    # Configure with CMake
    Write-Host "Configuring build with CMake..." -ForegroundColor Yellow
    $cmakeArgs = @(
        ".."
        "-G", "Visual Studio 17 2022"
        "-A", $Platform
        "-DCMAKE_BUILD_TYPE=$Configuration"
        "-DCMAKE_INSTALL_PREFIX=C:\workspace\install"
        "-DOpenCASCADE_DIR=C:\opencascade\lib\cmake\opencascade"
        "-DSWIG_EXECUTABLE=C:\tools\swigwin-4.2.1\swig.exe"
        "-DBUILD_UsedFramework=`".NET 8.0`""
        "-DTCL_INCLUDE_PATH=C:\Tcl\include"
        "-DTCL_LIBRARY=C:\Tcl\lib\tcl86.lib"
        "-DTK_LIBRARY=C:\Tcl\lib\tk86.lib"
        "-DTCL_TCLSH=C:\Tcl\bin\tclsh86.exe"
    )

    & "C:\Program Files\CMake\bin\cmake.exe" @cmakeArgs
    if ($LASTEXITCODE -ne 0) {
        throw "CMake configuration failed"
    }

    # Build
    Write-Host "Building..." -ForegroundColor Yellow
    & "C:\Program Files\CMake\bin\cmake.exe" --build . --config $Configuration --parallel
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed"
    }

    # Install
    Write-Host "Installing..." -ForegroundColor Yellow
    & "C:\Program Files\CMake\bin\cmake.exe" --install . --config $Configuration
    if ($LASTEXITCODE -ne 0) {
        throw "Installation failed"
    }

    Write-Host "Build completed successfully!" -ForegroundColor Green
    Write-Host "Binaries are available in C:\workspace\install" -ForegroundColor Green

    # List build artifacts
    Write-Host "`nBuild artifacts:" -ForegroundColor Cyan
    if (Test-Path "C:\workspace\install") {
        Get-ChildItem "C:\workspace\install" -Recurse -File | Select-Object Name, DirectoryName | Format-Table -AutoSize
    }
}
catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}