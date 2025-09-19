# Created: 2019-06-05

# Copyright (c) 2019-2021 OPEN CASCADE SAS

# This file is part of commercial software by OPEN CASCADE SAS.

# This software is furnished in accordance with the terms and conditions
# of the contract and with the inclusion of this copyright notice.
# This software or any other copy thereof may not be provided or otherwise
# be made available to any third party.

# No ownership title to the software is transferred hereby.

# OPEN CASCADE SAS makes no representation or warranties with respect to the
# performance of this software, and specifically disclaims any responsibility
# for any damages, special or consequential, connected with its use.

cmake_minimum_required (VERSION 3.13.0 FATAL_ERROR)

project (OCCCSharp)

# Version number. To be updated manually.
set   (VERSION_MAJOR       7)
set   (VERSION_MINOR       9)
set   (VERSION_MAINTENANCE 1)
set   (VERSION_CORRECTION  0)
set   (PRODUCT_NAME        ${PROJECT_NAME})
set   (COM_VISIBLE         false)
set   (WPF_THEME_INFO_TMPL "[assembly: System.Windows.ThemeInfo (System.Windows.ResourceDictionaryLocation.None, System.Windows.ResourceDictionaryLocation.SourceAssembly)]")
string(TIMESTAMP YEAR "%Y")

list(APPEND CMAKE_MODULE_PATH "${CMAKE_SOURCE_DIR}/cmake")
list(APPEND CMAKE_MODULE_PATH "${CMAKE_SOURCE_DIR}/../../adm/cmake")
set (CMAKE_CONFIGURATION_TYPES Release Debug RelWithDebInfo MinSizeRel CACHE INTERNAL "" FORCE)

# Get all used variables: OS_WITH_BIT, COMPILER
include(occt_defs_flags)
include(occt_macros)

OCCT_MAKE_OS_WITH_BITNESS()
OCCT_MAKE_COMPILER_SHORT_NAME()

if (OS_WITH_BIT STREQUAL "win32")
  set(TARGET_PLATFORM "x86")
else()
  set(TARGET_PLATFORM "x64")
endif()

# =========================================================
# Choose sub-projects
# =========================================================
if (NOT DEFINED WRAP_PRODUCTS)
  set(WRAP_PRODUCTS OFF CACHE BOOL "WRAP products")
endif()
# =========================================================

# NuGet package generation option (available on all platforms)
if (NOT DEFINED BUILD_NUGET_PACKAGE)
  set(BUILD_NUGET_PACKAGE OFF CACHE BOOL "Enable NuGet package generation")
endif()

# NuGet package dependencies paths
if (NOT DEFINED NUGET_3RDPARTY_DIRS)
  set(NUGET_3RDPARTY_DIRS "" CACHE STRING "List of paths to 3rd-party libraries directories (semicolon-separated)")
endif()

if (NOT DEFINED NUGET_OCCT_BIN_DIRS)
  set(NUGET_OCCT_BIN_DIRS "" CACHE STRING "List of paths to OpenCASCADE binary directories (semicolon-separated)")
endif()

if(WIN32)
  if (NOT DEFINED BUILD_DEMO)
    set(BUILD_DEMO OFF CACHE BOOL "Build evaluation package for CSharp wrapper")
  endif()
endif()

find_package(SWIG REQUIRED)
find_package(TCL  REQUIRED)

if (NOT EXISTS "${TCL_TCLSH}")
  message (FATAL_ERROR "could not find tclsh, please set TCL_TCLSH variable" )
else()
  message (STATUS "Using tclsh from \"${TCL_TCLSH}\"" )
endif()

set(BUILD_UsedFramework ".NET Framework v4.0" CACHE STRING ".NET Framework version to be used")
if(WIN32)
  set_property(CACHE BUILD_UsedFramework PROPERTY STRINGS ".NET Framework v3.5" ".NET Framework v4.0" ".NET Framework v4.5" ".NET Framework v4.5.1" ".NET Framework v4.5.2" ".NET Framework v4.6" ".NET Framework v4.6.1" ".NET Framework v4.6.2" ".NET Framework v4.7" ".NET Framework v4.7.1" ".NET Framework v4.7.2" ".NET Framework v4.8" ".NET 6.0" ".NET 7.0" ".NET 8.0")
else()
  set_property(CACHE BUILD_UsedFramework PROPERTY STRINGS ".NET 6.0" ".NET 7.0" ".NET 8.0")
endif()
if (BUILD_UsedFramework STREQUAL "")
  message (FATAL_ERROR "Version of .Net Framework is not specified, please set BUILD_UsedFramework variable" )
else()
  message (STATUS "Using ${BUILD_UsedFramework}" )
endif()

if (${BUILD_UsedFramework} MATCHES "Framework")
  set(BUILD_UseNETCore FALSE)
  set(BUILD_dotNetTargetVer "")
  string(SUBSTRING "${BUILD_UsedFramework}" 15 -1 BUILD_dotNetTargetVer)
else()
  set(BUILD_UseNETCore TRUE)
  set(BUILD_dotNetCoreVer "")
  set(BUILD_dotNetTargetVer "")
  string(SUBSTRING "${BUILD_UsedFramework}" 5 -1 BUILD_dotNetCoreVer)
  string(CONCAT BUILD_dotNetTargetVer "net" "${BUILD_dotNetCoreVer}")
endif()


# Find OCCT root dir
find_package(OpenCASCADE REQUIRED)
if (NOT OpenCASCADE_FOUND)
  message (FATAL_ERROR "could not find OpenCASCADE, please set OpenCASCADE_DIR variable" )
else()
  message (STATUS "Using OpenCASCADE from \"${OpenCASCADE_INSTALL_PREFIX}\"" )
endif()

# Set flag to build wrapper with enabled COM interface 
set (USE_CSHARP2COM FALSE CACHE BOOL "Flag to build wrapper with enabled COM interface")

if (USE_CSHARP2COM)
  set (USED_CSHARP2COM "1")
endif()

if (WRAP_PRODUCTS)
  # =========================================================
  # Choose components
  # =========================================================
  if (NOT DEFINED USE_OCC_LICENSE)
    set(USE_OCC_LICENSE OFF CACHE BOOL "Use OCCLicense to protect wrapper")
  endif()

  if (NOT DEFINED USE_FNP_LICENSE)
    set(USE_FNP_LICENSE OFF CACHE BOOL "USE FNP to protect wrapper")
  endif()

  if (NOT DEFINED WRAP_TKDEJT)
    set(WRAP_TKDEJT OFF CACHE BOOL "WRAP TKDEJT component")
  endif()
  
  if (NOT DEFINED OCCLICENSE_FILE)
    set(OCCLICENSE_FILE "" CACHE FILEPATH "Path to OCCT products license file")
  endif()

  find_package(PRODUCTS QUIET PATHS "${PRODUCTS_DIR}" "${PRODUCTS_INSTALL_PREFIX}" NO_DEFAULT_PATH)
  if (NOT PRODUCTS_FOUND)
    message (FATAL_ERROR "could not find OpenCASCADE Products, please set PRODUCTS_DIR variable" )
  else()
    set (PRODUCTS_DIR "${PRODUCTS_INSTALL_PREFIX}" CACHE PATH "OpenCASCADE Products directory" FORCE)
    message (STATUS "Using OpenCASCADE Products from \"${PRODUCTS_DIR}\"" )
  endif()
endif()

if(WIN32)
  set(BUILD_DIR "${CMAKE_BINARY_DIR}/${OS_WITH_BIT}/${COMPILER}")
  set(CMAKE_BINARY_INSTALL_DIRECTORY "${CMAKE_INSTALL_PREFIX}/${OS_WITH_BIT}/${COMPILER}")
  set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE "${BUILD_DIR}/bin")
  set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG   "${BUILD_DIR}/bind")
  set(CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE "${CMAKE_BINARY_INSTALL_DIRECTORY}/bin")
  set(CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG   "${CMAKE_BINARY_INSTALL_DIRECTORY}/bind")
else()
  set(BUILD_DIR "${CMAKE_BINARY_DIR}/lin")
  set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE "${BUILD_DIR}/lib")
  set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG   "${BUILD_DIR}/libd")
  set(CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE "${CMAKE_INSTALL_PREFIX}/lib")
  set(CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG   "${CMAKE_INSTALL_PREFIX}/libd")
endif()

set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${BUILD_DIR}/lib")
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY_RELEASE "${BUILD_DIR}/lib")
set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY_DEBUG   "${BUILD_DIR}/libd")
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY_DEBUG   "${BUILD_DIR}/libd")

set(CMAKE_ARCHIVE_INSTALL_DIRECTORY_RELEASE "${CMAKE_BINARY_INSTALL_DIRECTORY}/lib")
set(CMAKE_LIBRARY_INSTALL_DIRECTORY_RELEASE "${CMAKE_BINARY_INSTALL_DIRECTORY}/lib")
set(CMAKE_ARCHIVE_INSTALL_DIRECTORY_DEBUG   "${CMAKE_BINARY_INSTALL_DIRECTORY}/libd")
set(CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG   "${CMAKE_BINARY_INSTALL_DIRECTORY}/libd")

if(WIN32)
  configure_file("${CMAKE_SOURCE_DIR}/cmake/env.bat.in"        "${CMAKE_BINARY_DIR}/env.bat"        @ONLY)
  configure_file("${CMAKE_SOURCE_DIR}/cmake/custom.bat.in"     "${CMAKE_BINARY_DIR}/custom.bat"     @ONLY)
  configure_file("${CMAKE_SOURCE_DIR}/cmake/listbad.bat.in"    "${CMAKE_BINARY_DIR}/listbad.bat"    @ONLY)
  configure_file("${CMAKE_SOURCE_DIR}/cmake/mkdemo.bat.in"     "${CMAKE_BINARY_DIR}/mkdemo.bat"     @ONLY)
else()
  configure_file("${CMAKE_SOURCE_DIR}/cmake/env.sh.in"        "${CMAKE_BINARY_DIR}/env.sh"        @ONLY)
  configure_file("${CMAKE_SOURCE_DIR}/cmake/custom.sh.in"     "${CMAKE_BINARY_DIR}/custom.sh"     @ONLY)
endif()

if (DEFINED BUILD_DEMO AND BUILD_DEMO)
  set(DEMO_DIR "${CMAKE_BINARY_DIR}/MakeDemo")
  if(NOT EXISTS "${DEMO_DIR}")
    file(MAKE_DIRECTORY "${DEMO_DIR}")
  endif()
  configure_file("${CMAKE_SOURCE_DIR}/cmake/CMakeLists.txt.in" "${DEMO_DIR}/CMakeLists.txt" @ONLY)
endif()

add_subdirectory(OCCwrapCSharp)
add_subdirectory(CSharpTest)
add_subdirectory(OCCCSharp)
if(WIN32 AND NOT BUILD_UseNETCore)
  add_subdirectory(OCCWinForms)
  add_subdirectory(ImportExport)
  add_subdirectory(OCCWpf)
  add_subdirectory(ImportExportWPF)
endif()

# NuGet package generation (in main CMakeLists.txt to avoid C# project context)
if(BUILD_NUGET_PACKAGE)
  # Find nuget executable
  find_program(NUGET_EXECUTABLE nuget)
  if(NOT NUGET_EXECUTABLE)
    find_program(NUGET_EXECUTABLE nuget.exe)
  endif()
  
  # Find dotnet as alternative
  if(NOT NUGET_EXECUTABLE)
    find_program(DOTNET_EXECUTABLE dotnet)
  endif()
  
  if(NUGET_EXECUTABLE OR DOTNET_EXECUTABLE)
    # Set version for NuGet package
    set(NUGET_VERSION "${VERSION_MAJOR}.${VERSION_MINOR}.${VERSION_MAINTENANCE}")
    if(VERSION_CORRECTION GREATER 0)
      set(NUGET_VERSION "${NUGET_VERSION}.${VERSION_CORRECTION}")
    endif()
    
    # Platform-specific library extensions
    if(WIN32)
      set(LIB_EXTENSIONS "*.dll")
      set(DEBUG_EXTENSIONS "*.pdb")
    elseif(APPLE)
      set(LIB_EXTENSIONS "*.dylib")
      set(DEBUG_EXTENSIONS "*.dSYM")
    else()
      set(LIB_EXTENSIONS "*.so*")
      set(DEBUG_EXTENSIONS "")
    endif()
    
    # Create directory for collecting dependencies
    set(NUGET_DEPS_DIR "${CMAKE_BINARY_DIR}/nuget-deps")
    file(MAKE_DIRECTORY "${NUGET_DEPS_DIR}")
    file(MAKE_DIRECTORY "${NUGET_DEPS_DIR}/managed")
    
    # Create platform-specific native directories
    if(WIN32)
      set(PLATFORM_NATIVE_DIR "${NUGET_DEPS_DIR}/native/win-x64")
    elseif(APPLE)
      # Detect if we're building for ARM64 or x64
      if(CMAKE_OSX_ARCHITECTURES MATCHES "arm64")
        set(PLATFORM_NATIVE_DIR "${NUGET_DEPS_DIR}/native/osx-arm64")
      else()
        set(PLATFORM_NATIVE_DIR "${NUGET_DEPS_DIR}/native/osx-x64")
      endif()
    else()
      set(PLATFORM_NATIVE_DIR "${NUGET_DEPS_DIR}/native/linux-x64")
    endif()
    file(MAKE_DIRECTORY "${PLATFORM_NATIVE_DIR}")
    
    # Create a script to copy dependencies
    set(COPY_DEPS_SCRIPT "${CMAKE_BINARY_DIR}/copy_nuget_deps.cmake")
    file(WRITE "${COPY_DEPS_SCRIPT}" "
# Script to copy dependencies for NuGet package
message(STATUS \"Copying dependencies for NuGet package...\")

# Determine platform-specific native directory
if(WIN32)
  set(PLATFORM_NATIVE_DIR \"${NUGET_DEPS_DIR}/native/win-x64\")
elseif(APPLE)
  if(CMAKE_OSX_ARCHITECTURES MATCHES \"arm64\")
    set(PLATFORM_NATIVE_DIR \"${NUGET_DEPS_DIR}/native/osx-arm64\")
  else()
    set(PLATFORM_NATIVE_DIR \"${NUGET_DEPS_DIR}/native/osx-x64\")
  endif()
else()
  set(PLATFORM_NATIVE_DIR \"${NUGET_DEPS_DIR}/native/linux-x64\")
endif()

# Ensure platform directory exists
file(MAKE_DIRECTORY \"\${PLATFORM_NATIVE_DIR}\")

# Copy main managed assembly (OCCCSharp.dll)
if(WIN32)
  if(BUILD_UseNETCore)
    set(MAIN_DLL \"\${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/OCCCSharp.dll\")
  else()
    set(MAIN_DLL \"\${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/OCCCSharp.dll\")
  endif()
else()
  set(MAIN_DLL \"\${CMAKE_BINARY_DIR}/Wrappers/bin/\${CMAKE_BUILD_TYPE}/\${BUILD_dotNetTargetVer}/OCCCSharp.dll\")
endif()

if(EXISTS \"\${MAIN_DLL}\")
  file(COPY \"\${MAIN_DLL}\" DESTINATION \"${NUGET_DEPS_DIR}/managed/\")
  message(STATUS \"  - Copied main assembly: \${MAIN_DLL}\")
else()
  message(FATAL_ERROR \"No CSharp dll was found: \${MAIN_DLL}\")
endif()

# Copy native wrapper DLL (OCCwrapCSharp.dll) - CRITICAL for functionality
if(WIN32)
  set(WRAPPER_DLL \"\${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/OCCwrapCSharp.dll\")
else()
  set(WRAPPER_DLL \"\${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/OCCwrapCSharp.so\")
endif()

if(EXISTS \"\${WRAPPER_DLL}\")
  file(COPY \"\${WRAPPER_DLL}\" DESTINATION \"\${PLATFORM_NATIVE_DIR}/\")
  message(STATUS \"  - Copied native wrapper: \${WRAPPER_DLL}\")
else()
  message(FATAL_ERROR \"Native wrapper not found: \${WRAPPER_DLL}\")
endif()

# Also copy any PDB files for the wrapper (for debugging)
if(WIN32)
  set(WRAPPER_PDB \"\${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/OCCwrapCSharp.pdb\")
  if(EXISTS \"\${WRAPPER_PDB}\")
    file(COPY \"\${WRAPPER_PDB}\" DESTINATION \"\${PLATFORM_NATIVE_DIR}/\")
    message(STATUS \"  - Copied wrapper debug symbols: \${WRAPPER_PDB}\")
  endif()
endif()
")
    
    # Add dependency copying for 3rd-party libraries
    if(NUGET_3RDPARTY_DIRS)
      message(STATUS "Collecting 3rd-party dependencies for NuGet package...")
      foreach(DEP_DIR ${NUGET_3RDPARTY_DIRS})
        if(EXISTS "${DEP_DIR}")
          message(STATUS "  - Including 3rd-party libs from: ${DEP_DIR}")
          # Normalize path for CMake script (replace backslashes with forward slashes)
          string(REPLACE "\\" "/" DEP_DIR_NORMALIZED "${DEP_DIR}")
          file(APPEND "${COPY_DEPS_SCRIPT}" "
# Copy 3rd-party dependencies from ${DEP_DIR_NORMALIZED}
message(STATUS \"Checking 3rd-party directory: ${DEP_DIR_NORMALIZED}\")
if(EXISTS \"${DEP_DIR_NORMALIZED}\")
  # Copy from root directory
  file(GLOB DEP_LIBS \"${DEP_DIR_NORMALIZED}/${LIB_EXTENSIONS}\")
  foreach(LIB_FILE \${DEP_LIBS})
    get_filename_component(LIB_NAME \"\${LIB_FILE}\" NAME)
    if(NOT LIB_NAME STREQUAL \"OCCCSharp.dll\")
      file(COPY \"\${LIB_FILE}\" DESTINATION \"\${PLATFORM_NATIVE_DIR}/\")
      message(STATUS \"  - Copied 3rd-party dependency: \${LIB_NAME}\")
    endif()
  endforeach()
  
  # Also check subdirectories recursively
  file(GLOB_RECURSE DEP_LIBS_RECURSIVE \"${DEP_DIR_NORMALIZED}/**/${LIB_EXTENSIONS}\")
  foreach(LIB_FILE \${DEP_LIBS_RECURSIVE})
    get_filename_component(LIB_NAME \"\${LIB_FILE}\" NAME)
    if(NOT LIB_NAME STREQUAL \"OCCCSharp.dll\")
      file(COPY \"\${LIB_FILE}\" DESTINATION \"\${PLATFORM_NATIVE_DIR}/\")
      message(STATUS \"  - Copied 3rd-party dependency (recursive): \${LIB_NAME}\")
    endif()
  endforeach()
else()
  message(WARNING \"3rd-party directory not found: ${DEP_DIR_NORMALIZED}\")
endif()
")
          
          # Also add debug symbols if available
          if(DEBUG_EXTENSIONS)
            file(APPEND "${COPY_DEPS_SCRIPT}" "
# Copy 3rd-party debug symbols from ${DEP_DIR_NORMALIZED}
if(EXISTS \"${DEP_DIR_NORMALIZED}\")
  file(GLOB DEBUG_FILES \"${DEP_DIR_NORMALIZED}/${DEBUG_EXTENSIONS}\")
  foreach(DEBUG_FILE \${DEBUG_FILES})
    file(COPY \"\${DEBUG_FILE}\" DESTINATION \"\${PLATFORM_NATIVE_DIR}/\")
    get_filename_component(DEBUG_NAME \"\${DEBUG_FILE}\" NAME)
    message(STATUS \"  - Copied debug symbols: \${DEBUG_NAME}\")
  endforeach()
  
  # Also check subdirectories recursively for debug symbols
  file(GLOB_RECURSE DEBUG_FILES_RECURSIVE \"${DEP_DIR_NORMALIZED}/**/${DEBUG_EXTENSIONS}\")
  foreach(DEBUG_FILE \${DEBUG_FILES_RECURSIVE})
    file(COPY \"\${DEBUG_FILE}\" DESTINATION \"\${PLATFORM_NATIVE_DIR}/\")
    get_filename_component(DEBUG_NAME \"\${DEBUG_FILE}\" NAME)
    message(STATUS \"  - Copied debug symbols (recursive): \${DEBUG_NAME}\")
  endforeach()
endif()
")
          endif()
        else()
          message(WARNING "3rd-party directory not found: ${DEP_DIR}")
        endif()
      endforeach()
    endif()
    
    # Add dependency copying for OpenCASCADE libraries
    if(NUGET_OCCT_BIN_DIRS)
      message(STATUS "Collecting OpenCASCADE dependencies for NuGet package...")
      foreach(OCCT_DIR ${NUGET_OCCT_BIN_DIRS})
        if(EXISTS "${OCCT_DIR}")
          message(STATUS "  - Including OCCT libs from: ${OCCT_DIR}")
          # Normalize path for CMake script (replace backslashes with forward slashes)
          string(REPLACE "\\" "/" OCCT_DIR_NORMALIZED "${OCCT_DIR}")
          file(APPEND "${COPY_DEPS_SCRIPT}" "
# Copy OpenCASCADE dependencies from ${OCCT_DIR_NORMALIZED}
file(GLOB OCCT_LIBS \"${OCCT_DIR_NORMALIZED}/${LIB_EXTENSIONS}\")
foreach(LIB_FILE \${OCCT_LIBS})
  get_filename_component(LIB_NAME \"\${LIB_FILE}\" NAME)
  if(NOT LIB_NAME STREQUAL \"OCCCSharp.dll\")
    file(COPY \"\${LIB_FILE}\" DESTINATION \"\${PLATFORM_NATIVE_DIR}/\")
    message(STATUS \"  - Copied OCCT dependency: \${LIB_NAME}\")
  endif()
endforeach()
")
          
          # Also add debug symbols if available
          if(DEBUG_EXTENSIONS)
            file(APPEND "${COPY_DEPS_SCRIPT}" "
# Copy OCCT debug symbols from ${OCCT_DIR_NORMALIZED}
file(GLOB DEBUG_FILES \"${OCCT_DIR_NORMALIZED}/${DEBUG_EXTENSIONS}\")
foreach(DEBUG_FILE \${DEBUG_FILES})
  file(COPY \"\${DEBUG_FILE}\" DESTINATION \"\${PLATFORM_NATIVE_DIR}/\")
  get_filename_component(DEBUG_NAME \"\${DEBUG_FILE}\" NAME)
  message(STATUS \"  - Copied debug symbols: \${DEBUG_NAME}\")
endforeach()
")
          endif()
        else()
          message(WARNING "OpenCASCADE directory not found: ${OCCT_DIR}")
        endif()
      endforeach()
    endif()
    
    # Add targets file copy to the dependency script
    file(APPEND "${COPY_DEPS_SCRIPT}" "
# Copy MSBuild targets file for automatic native library copying
file(COPY \"${CMAKE_BINARY_DIR}/OCCCSharp.targets\" DESTINATION \"${CMAKE_BINARY_DIR}/\")
message(STATUS \"  - Copied MSBuild targets file: OCCCSharp.targets\")
")
    
    # Create a custom target to copy dependencies
    add_custom_target(copy_nuget_dependencies
      COMMAND ${CMAKE_COMMAND} 
        -DCMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE="${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}"
        -DCMAKE_BINARY_DIR="${CMAKE_BINARY_DIR}"
        -DBUILD_UseNETCore="${BUILD_UseNETCore}"
        -DBUILD_dotNetTargetVer="${BUILD_dotNetTargetVer}"
        -DCMAKE_BUILD_TYPE="${CMAKE_BUILD_TYPE}"
        -P "${COPY_DEPS_SCRIPT}"
      DEPENDS OCCCSharp
      COMMENT "Copying dependencies for NuGet package..."
    )
    
    # Generate platform-specific nuspec file
    set(NUSPEC_CONTENT "<?xml version=\"1.0\" encoding=\"utf-8\"?>
<package xmlns=\"http://schemas.microsoft.com/packaging/2010/07/nuspec.xsd\">
  <metadata>
    <id>OpenCASCADE.CSharp</id>
    <version>${NUGET_VERSION}</version>
    <title>OpenCASCADE C# Wrapper</title>
    <authors>Open CASCADE SAS</authors>
    <description>C# wrapper for OpenCASCADE Technology (OCCT) - a full-featured CAD kernel for applications dealing with 3D CAD data. This package contains the managed .NET assembly and native libraries for Windows, Linux, and macOS.</description>
    <projectUrl>https://www.opencascade.com/</projectUrl>
    <license type=\"expression\">Commercial</license>
    <copyright>Copyright © 2025 Open CASCADE SAS</copyright>
    <tags>CAD 3D OpenCASCADE OCCT geometry modeling engineering</tags>
    <dependencies>
      <group targetFramework=\"${BUILD_dotNetTargetVer}\">
        <!-- No additional dependencies for ${BUILD_dotNetTargetVer} -->
      </group>
    </dependencies>
  </metadata>
  <files>
    <!-- Main managed assembly from collected dependencies -->
    <file src=\"nuget-deps\\managed\\OCCCSharp.dll\" target=\"lib\\${BUILD_dotNetTargetVer}\\OCCCSharp.dll\" />
    
    <!-- MSBuild targets file for automatic native library copying -->
    <file src=\"OCCCSharp.targets\" target=\"build\\OpenCASCADE.CSharp.targets\" />")
    
    # Add platform-specific file entries based on what exists
    if(WIN32)
      set(NUSPEC_CONTENT "${NUSPEC_CONTENT}
    
    <!-- Native dependencies for Windows (x64) -->
    <file src=\"nuget-deps\\native\\win-x64\\*.*\" target=\"runtimes\\win-x64\\native\\\" />")
    elseif(APPLE)
      if(CMAKE_OSX_ARCHITECTURES MATCHES "arm64")
        set(NUSPEC_CONTENT "${NUSPEC_CONTENT}
    
    <!-- Native dependencies for macOS (ARM64) -->
    <file src=\"nuget-deps\\native\\osx-arm64\\*.*\" target=\"runtimes\\osx-arm64\\native\\\" />")
      else()
        set(NUSPEC_CONTENT "${NUSPEC_CONTENT}
    
    <!-- Native dependencies for macOS (x64) -->
    <file src=\"nuget-deps\\native\\osx-x64\\*.*\" target=\"runtimes\\osx-x64\\native\\\" />")
      endif()
    else()
      set(NUSPEC_CONTENT "${NUSPEC_CONTENT}
    
    <!-- Native dependencies for Linux (x64) -->
    <file src=\"nuget-deps\\native\\linux-x64\\*.*\" target=\"runtimes\\linux-x64\\native\\\" />")
    endif()
    
    set(NUSPEC_CONTENT "${NUSPEC_CONTENT}
  </files>
</package>")
    
    # Write the platform-specific nuspec file
    file(WRITE "${CMAKE_BINARY_DIR}/OCCCSharp.nuspec" "${NUSPEC_CONTENT}")
    
    # Create packages directory
    file(MAKE_DIRECTORY "${CMAKE_BINARY_DIR}/packages")
    
    # Custom target to generate NuGet package
    if(NUGET_EXECUTABLE)
      add_custom_target(nuget_package
        COMMAND ${CMAKE_COMMAND} -E echo "Creating NuGet package with nuget.exe..."
        COMMAND ${NUGET_EXECUTABLE} pack "${CMAKE_BINARY_DIR}/OCCCSharp.nuspec" -OutputDirectory "${CMAKE_BINARY_DIR}/packages" -NonInteractive
        DEPENDS copy_nuget_dependencies
        WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
        COMMENT "Creating NuGet package..."
      )
      
    elseif(DOTNET_EXECUTABLE)
      # Since dotnet pack doesn't work with .nuspec files directly, we'll download and use NuGet CLI
      add_custom_target(nuget_package
        COMMAND ${CMAKE_COMMAND} -E echo "Downloading NuGet CLI to create package..."
        COMMAND powershell -Command "if (-not (Test-Path '${CMAKE_BINARY_DIR}/nuget.exe')) { Invoke-WebRequest -Uri 'https://dist.nuget.org/win-x86-commandline/latest/nuget.exe' -OutFile '${CMAKE_BINARY_DIR}/nuget.exe' }"
        COMMAND ${CMAKE_COMMAND} -E echo "Creating NuGet package with downloaded NuGet CLI..."
        COMMAND "${CMAKE_BINARY_DIR}/nuget.exe" pack "${CMAKE_BINARY_DIR}/OCCCSharp.nuspec" -OutputDirectory "${CMAKE_BINARY_DIR}/packages" -NonInteractive
        DEPENDS copy_nuget_dependencies
        WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
        COMMENT "Creating NuGet package with downloaded NuGet CLI..."
      )
    endif()
    
    message(STATUS "NuGet package generation enabled.")
    message(STATUS "  - Use 'cmake --build . --target nuget_package' to create package")
    message(STATUS "  - 3rd-party dirs: ${NUGET_3RDPARTY_DIRS}")
    message(STATUS "  - OCCT bin dirs: ${NUGET_OCCT_BIN_DIRS}")
  else()
    message(WARNING "Neither nuget.exe nor dotnet found. NuGet package generation disabled.")
    message(STATUS "  - Install NuGet CLI or .NET SDK to enable package generation")
  endif()
endif()

if(WIN32)
  install(FILES "${CMAKE_BINARY_DIR}/env.bat"    DESTINATION "${CMAKE_INSTALL_PREFIX}")
  install(FILES "${CMAKE_BINARY_DIR}/custom.bat" DESTINATION "${CMAKE_INSTALL_PREFIX}")
else()
  install(FILES "${CMAKE_BINARY_DIR}/env.sh"    DESTINATION "${CMAKE_INSTALL_PREFIX}")
  install(FILES "${CMAKE_BINARY_DIR}/custom.sh" DESTINATION "${CMAKE_INSTALL_PREFIX}")
endif()

if (DEFINED BUILD_DEMO AND BUILD_DEMO)
  install(FILES "${CMAKE_BINARY_DIR}/mkdemo.bat" DESTINATION "${CMAKE_INSTALL_PREFIX}")
  install(FILES "${DEMO_DIR}/CMakeLists.txt"     DESTINATION "${CMAKE_INSTALL_PREFIX}/MakeDemo")
endif()
