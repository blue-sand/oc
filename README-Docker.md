# OpenCASCADE C# Wrapper - Windows Container Build

This directory contains a Windows Dockerfile for building the OpenCASCADE C# Wrapper in a Windows containerized environment using Docker Desktop with Windows containers.

## Prerequisites

- **Docker Desktop** with Windows container support
- **Windows 10/11** or **Windows Server 2019/2022**
- At least **8GB** of available disk space
- At least **4GB** of RAM
- **Windows containers mode** enabled in Docker Desktop

## Quick Start

### 1. Enable Windows Containers

Ensure Docker Desktop is set to Windows container mode:
```powershell
# Switch to Windows containers (if needed)
& $Env:ProgramFiles\Docker\Docker\DockerCli.exe -SwitchDaemon
```

### 2. Build the Windows Container Image

```powershell
docker build -f WinDockerfile --no-cache -t occcsharp-builder-windows .
```

### 3. Run the Container with Source Code

```powershell
docker run -it --rm `
  -v ${PWD}:C:\workspace `
  occcsharp-builder-windows
```

### 4. Build the C# Wrapper

Inside the container (PowerShell):

```powershell
# Build the wrapper
.\build-wrapper.ps1

# Run tests (optional)
.\test-wrapper.ps1

# Check environment
.\setup-env.ps1
```

## Container Details

### Base Image
- **mcr.microsoft.com/dotnet/sdk:8.0-windowsservercore-ltsc2022** - Windows Server Core with .NET 8 SDK

### Installed Dependencies
- **.NET 8.0 SDK** - Target framework for the C# wrapper
- **Visual Studio Build Tools 2022** - C++ compiler and MSBuild
- **CMake 3.28+** - Build system
- **SWIG 4.2.1** - Interface generator for C# bindings
- **ActiveTcl 8.6** - Required by OpenCASCADE
- **OpenCASCADE 7.9.1** - Built from source with Visual Studio
- **Chocolatey** - Package manager for Windows tools

### Environment Variables
- `CASROOT=C:\opencascade` - OpenCASCADE installation path
- `DOTNET_ROOT=C:\Program Files\dotnet` - .NET SDK location
- `PATH` - Includes OpenCASCADE, SWIG, Tcl binaries
- `TCL_LIBRARY=C:\Tcl\lib\tcl8.6` - Tcl library path
- `TK_LIBRARY=C:\Tcl\lib\tk8.6` - Tk library path

### Available Scripts

#### `build-wrapper.ps1`
Builds the OpenCASCADE C# wrapper with the following configuration:
- Target: .NET 8.0
- Generator: Visual Studio 17 2022
- Platform: x64
- Build type: Release (default)
- Installation path: `C:\workspace\install`

Usage:
```powershell
.\build-wrapper.ps1 -Configuration Release -Platform x64
```

#### `test-wrapper.ps1`
Runs the CSharpTest application to validate the wrapper functionality.

Usage:
```powershell
.\test-wrapper.ps1 -Configuration Release -Platform x64
```

#### `setup-env.ps1`
Sets up and displays all required environment variables.

## Usage Examples

### Basic Build
```powershell
# Build container image
docker build -t occcsharp-builder-windows .

# Run and build wrapper
docker run -it --rm -v ${PWD}:C:\workspace occcsharp-builder-windows powershell -c ".\build-wrapper.ps1"
```

### Interactive Development
```powershell
# Start interactive session
docker run -it --rm -v ${PWD}:C:\workspace occcsharp-builder-windows

# Inside container:
.\build-wrapper.ps1          # Build the wrapper
.\test-wrapper.ps1           # Run tests
Get-ChildItem install\       # Check build artifacts
```

### CI/CD Pipeline
```powershell
# Build in non-interactive mode
docker run --rm `
  -v ${PWD}:C:\workspace `
  -v ${PWD}\artifacts:C:\workspace\install `
  occcsharp-builder-windows `
  powershell -c ".\build-wrapper.ps1; Copy-Item -Recurse install\* C:\workspace\install\"
```

## Build Artifacts

After successful build, artifacts are available in:
- `C:\workspace\install\bin\` - Native libraries (`OCCwrapCSharp.dll`)
- `C:\workspace\install\` - Managed assemblies (`OCCCSharp.dll`)
- `C:\workspace\install\` - Windows-specific UI components (`OCCWinForms.dll`, `OCCWpf.dll`)
- `C:\workspace\install\` - Test applications and samples

## OpenCASCADE Configuration

The container builds OpenCASCADE 7.9.1 with the following Windows-optimized settings:
- **Visual Studio 17 2022** compiler
- **Shared libraries** for smaller memory footprint
- **Essential modules only** (ApplicationFramework, DataExchange, etc.)
- **Disabled optional features** (FreeImage, FFmpeg, VTK) to reduce size
- **Tcl/Tk integration** for wrapper compatibility
- **x64 architecture** for modern Windows systems

## Windows-Specific Features

Unlike the Linux container, the Windows version supports:
- **WinForms controls** (`OCCWinForms.dll`)
- **WPF controls** (`OCCWpf.dll`)
- **ImportExport sample** (Windows Forms)
- **ImportExportWPF sample** (WPF with 3D viewer)
- **Full Visual Studio toolchain**
- **Windows-native OpenGL** with DirectX interop

## Troubleshooting

### Build Issues
```powershell
# Check CMake configuration
docker run -it --rm -v ${PWD}:C:\workspace occcsharp-builder-windows
Set-Location C:\workspace\csharp\build
& "C:\Program Files\CMake\bin\cmake.exe" .. -LH  # List all CMake options
```

### Runtime Issues
```powershell
# Check DLL dependencies
docker run -it --rm -v ${PWD}:C:\workspace occcsharp-builder-windows
dumpbin /dependents C:\workspace\install\bin\OCCwrapCSharp.dll
```

### Environment Check
```powershell
# Verify all dependencies
docker run -it --rm occcsharp-builder-windows powershell -c "
dotnet --version;
& 'C:\Program Files\CMake\bin\cmake.exe' --version;
& 'C:\tools\swigwin-4.2.1\swig.exe' -version;
Get-ChildItem C:\opencascade\
"
```

## Performance Tips

1. **Use build cache**: Docker will cache layers, making rebuilds faster
2. **Multi-stage builds**: For production, consider creating a smaller runtime image
3. **Parallel builds**: The container uses `--parallel` flag for faster compilation
4. **Volume persistence**: Mount a persistent volume for `C:\workspace\install` to preserve builds
5. **Memory allocation**: Increase Docker Desktop memory limit to 6GB+ for large builds

## Security Notes

- Container runs as Administrator by default (standard for Windows build environments)
- All dependencies installed from official sources (Microsoft, Chocolatey)
- No external downloads during container runtime
- Windows Defender may need exclusions for build directories

## Limitations

- **Windows containers only**: Requires Windows host with Docker Desktop
- **Large image size**: Windows base images are significantly larger than Linux
- **Build time**: Initial build takes longer due to Visual Studio installation
- **Memory usage**: Higher memory requirements compared to Linux containers

## Version Support

- **Windows Server Core LTSC 2022** base image
- **.NET 8.0** long-term support
- **Visual Studio 2022** latest build tools
- **OpenCASCADE 7.9.1** latest stable release
- **SWIG 4.2.1** latest stable release