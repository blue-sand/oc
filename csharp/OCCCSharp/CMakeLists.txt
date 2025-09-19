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

if (WIN32)
  project (OCCCSharp LANGUAGES CSharp)
  include (CSharpUtilities)
else()
  project (OCCCSharp NONE)
endif()

set(DOC_FILE "obj/${PROJECT_NAME}.xml")
set(CMAKE_CSharp_FLAGS "/platform:${TARGET_PLATFORM} -nowarn:1591 -doc${DOC_FILE}")

set(COM_VISIBLE_TMP ${COM_VISIBLE})
set(COM_VISIBLE true)
configure_file("${CMAKE_SOURCE_DIR}/cmake/AssemblyInfo.cs.in" "AssemblyInfo.cs" @ONLY)
set(COM_VISIBLE ${COM_VISIBLE_TMP})

set (PropertyFiles
  AssemblyInfo.cs
)

set(WRAPPERS_DIR "${CMAKE_BINARY_DIR}/Wrappers")
if(NOT EXISTS "${WRAPPERS_DIR}")
  file(MAKE_DIRECTORY "${WRAPPERS_DIR}")
endif()

file(GLOB SourceFiles "${WRAPPERS_DIR}/*.cs")

if (WIN32)
  if (BUILD_UseNETCore)
    add_library(${PROJECT_NAME} SHARED
      ${SourceFiles}
    )
  else()
    add_library(${PROJECT_NAME} SHARED
      ${PropertyFiles}
      ${SourceFiles}
    )
  endif()

  if (BUILD_UseNETCore)
    set_property(TARGET ${PROJECT_NAME} PROPERTY DOTNET_SDK "Microsoft.NET.Sdk")
    set_property(TARGET ${PROJECT_NAME} PROPERTY DOTNET_TARGET_FRAMEWORK "${BUILD_dotNetTargetVer}")
  else()
    set_property(TARGET ${PROJECT_NAME} PROPERTY VS_DOTNET_TARGET_FRAMEWORK_VERSION "${BUILD_dotNetTargetVer}")
  endif()

  set_property(TARGET ${PROJECT_NAME} PROPERTY WIN32_EXECUTABLE FALSE)
  set_property(TARGET ${PROJECT_NAME} PROPERTY VS_GLOBAL_ROOTNAMESPACE ${PROJECT_NAME})
  set_property(TARGET ${PROJECT_NAME} PROPERTY VS_DOTNET_REFERENCES
    System
  )
else()
  add_custom_command(OUTPUT ${PROJECT_NAME}.dll
                     COMMAND dotnet new classlib --force -n ${PROJECT_NAME} -o ${WRAPPERS_DIR} -f ${BUILD_dotNetTargetVer}
                     COMMAND "${CMAKE_COMMAND}" -E remove -f "Class1.cs"
                     COMMAND dotnet build -c ${CMAKE_BUILD_TYPE}
                     WORKING_DIRECTORY ${WRAPPERS_DIR}
                    )
  add_custom_target (${PROJECT_NAME} ALL DEPENDS ${PROJECT_NAME}.dll)
endif()

set (DEPENDENCIES_LIST OCCwrapCSharp)
add_dependencies(${PROJECT_NAME} ${DEPENDENCIES_LIST})

if (WIN32)
  if (BUILD_UseNETCore)
    install(FILES "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.dll"       CONFIGURATIONS Release DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE}")
    install(FILES "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.deps.json" CONFIGURATIONS Release DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE}")
    install(FILES "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.dll"         CONFIGURATIONS Debug   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
    install(FILES "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.deps.json"   CONFIGURATIONS Debug   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
    install(FILES "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.pdb"         CONFIGURATIONS Debug   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
  else()
    install(FILES $<TARGET_PDB_FILE:${PROJECT_NAME}>          CONFIGURATIONS Debug                   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}" OPTIONAL)
    install(TARGETS ${PROJECT_NAME}                           CONFIGURATIONS Debug   RUNTIME         DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
    install(TARGETS ${PROJECT_NAME}                           CONFIGURATIONS Release RUNTIME         DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE}")
    install(TARGETS ${PROJECT_NAME}                           CONFIGURATIONS Debug   LIBRARY ARCHIVE DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG}")
    install(TARGETS ${PROJECT_NAME}                           CONFIGURATIONS Release LIBRARY ARCHIVE DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_RELEASE}")
    install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/${DOC_FILE}" CONFIGURATIONS Debug                   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
    install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/${DOC_FILE}" CONFIGURATIONS Release                 DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE}")
  endif()
else()
  install(FILES "${CMAKE_BINARY_DIR}/Wrappers/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.dll" CONFIGURATIONS Release DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_RELEASE}")
  install(FILES "${CMAKE_BINARY_DIR}/Wrappers/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.deps.json" CONFIGURATIONS Release DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_RELEASE}")
  install(FILES "${CMAKE_BINARY_DIR}/Wrappers/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.dll" CONFIGURATIONS Debug DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG}")
  install(FILES "${CMAKE_BINARY_DIR}/Wrappers/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.deps.json" CONFIGURATIONS Debug DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG}")
  install(FILES "${CMAKE_BINARY_DIR}/Wrappers/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.pdb" CONFIGURATIONS Debug DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG}")
endif()

# NuGet package generation (moved to main CMakeLists.txt to avoid C# project context issues)
if(BUILD_NUGET_PACKAGE)
  message(STATUS "NuGet package generation will be configured in main CMakeLists.txt")
  message(STATUS "  - 3rd-party dirs: ${NUGET_3RDPARTY_DIRS}")
  message(STATUS "  - OCCT bin dirs: ${NUGET_OCCT_BIN_DIRS}")
endif()
