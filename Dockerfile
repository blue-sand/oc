# Windows Dockerfile for OpenCASCADE C# Wrapper (.NET 8)
# Base on Windows Server Core with .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0

# Use PowerShell as default shell
SHELL ["powershell", "-Command", "$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue';"]

# Set environment variables
ENV DOTNET_ROOT="C:\Program Files\dotnet" \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=0

# Install Chocolatey package manager
RUN Set-ExecutionPolicy Bypass -Scope Process -Force; \
    [System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072; \
    iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))

# Install required tools via Chocolatey
RUN choco install -y cmake --installargs 'ADD_CMAKE_TO_PATH=System' --version=3.28.1; \
    choco install -y git; \
    choco install -y 7zip; \
    choco install -y wget; \
    choco install -y vcredist-all; \
    refreshenv

# Install Visual Studio Build Tools 2022
RUN choco install -y visualstudio2022buildtools --package-parameters "--add Microsoft.VisualStudio.Workload.VCTools --add Microsoft.VisualStudio.Component.VC.Tools.x86.x64 --add Microsoft.VisualStudio.Component.Windows11SDK.22621"

# Create working directories
RUN New-Item -ItemType Directory -Path 'C:\tools', 'C:\opencascade', 'C:\workspace', 'C:\build' -Force

# Download and install SWIG 4.2.1
RUN $swigUrl = 'http://prdownloads.sourceforge.net/swig/swigwin-4.2.1.zip'; \
    Invoke-WebRequest -Uri $swigUrl -OutFile 'C:\tools\swigwin-4.2.1.zip'; \
    Expand-Archive -Path 'C:\tools\swigwin-4.2.1.zip' -DestinationPath 'C:\tools\'; \
    Remove-Item 'C:\tools\swigwin-4.2.1.zip'

# Download and install ActiveTcl 8.6
RUN $tclUrl = 'https://downloads.activestate.com/ActiveTcl/releases/8.6.13.0/ActiveTcl-8.6.13.0-MSWin32-x64-threaded.exe'; \
    Invoke-WebRequest -Uri $tclUrl -OutFile 'C:\tools\ActiveTcl-8.6.13.0-MSWin32-x64-threaded.exe'; \
    Start-Process -FilePath 'C:\tools\ActiveTcl-8.6.13.0-MSWin32-x64-threaded.exe' -ArgumentList '/S', '/D=C:\Tcl' -Wait; \
    Remove-Item 'C:\tools\ActiveTcl-8.6.13.0-MSWin32-x64-threaded.exe'

# Download and build OpenCASCADE 7.9.1
WORKDIR C:\build
RUN $occUrl = 'https://github.com/Open-Cascade-SAS/OCCT/archive/refs/tags/V7_9_1.zip'; \
    Invoke-WebRequest -Uri $occUrl -OutFile 'OCCT-7.9.1.zip'; \
    Expand-Archive -Path 'OCCT-7.9.1.zip' -DestinationPath '.'; \
    Remove-Item 'OCCT-7.9.1.zip'

# Build OpenCASCADE
WORKDIR C:\build\OCCT-7_9_1
RUN New-Item -ItemType Directory -Path 'build' -Force; \
    Set-Location build; \
    $cmakeArgs = @( \
        '..' \
        '-G', 'Visual Studio 17 2022' \
        '-A', 'x64' \
        '-DCMAKE_BUILD_TYPE=Release' \
        '-DCMAKE_INSTALL_PREFIX=C:\opencascade' \
        '-DBUILD_LIBRARY_TYPE=Shared' \
        '-DBUILD_MODULE_ApplicationFramework=ON' \
        '-DBUILD_MODULE_DataExchange=ON' \
        '-DBUILD_MODULE_Draw=OFF' \
        '-DBUILD_MODULE_FoundationClasses=ON' \
        '-DBUILD_MODULE_ModelingAlgorithms=ON' \
        '-DBUILD_MODULE_ModelingData=ON' \
        '-DBUILD_MODULE_Visualization=ON' \
        '-DUSE_FREEIMAGE=OFF' \
        '-DUSE_FFMPEG=OFF' \
        '-DUSE_TBB=OFF' \
        '-DUSE_VTK=OFF' \
        '-D3RDPARTY_TCL_DIR=C:\Tcl' \
        '-D3RDPARTY_TK_DIR=C:\Tcl' \
    ); \
    & 'C:\Program Files\CMake\bin\cmake.exe' @cmakeArgs; \
    & 'C:\Program Files\CMake\bin\cmake.exe' --build . --config Release --parallel; \
    & 'C:\Program Files\CMake\bin\cmake.exe' --install . --config Release

# Set OpenCASCADE environment variables
ENV CASROOT="C:\opencascade" \
    PATH="C:\opencascade\bin;C:\tools\swigwin-4.2.1;C:\Tcl\bin;${PATH}" \
    TCL_LIBRARY="C:\Tcl\lib\tcl8.6" \
    TK_LIBRARY="C:\Tcl\lib\tk8.6"

# Copy Windows-specific scripts
COPY scripts/windows/ C:/scripts/

# Set working directory to workspace
WORKDIR C:\workspace

# Create volume mount point for source code
VOLUME ["C:/workspace"]

# Default command - show available commands
CMD ["powershell", "-Command", "Write-Host 'OpenCASCADE C# Wrapper Build Environment (Windows)'; Write-Host 'Commands available:'; Write-Host '  build-wrapper.ps1 - Build the C# wrapper'; Write-Host '  test-wrapper.ps1  - Run tests'; Write-Host '  setup-env.ps1     - Setup environment variables'; Write-Host ''; Write-Host 'Mount your source code to C:/workspace and run build-wrapper.ps1'; Read-Host 'Press Enter to open PowerShell'; powershell"]