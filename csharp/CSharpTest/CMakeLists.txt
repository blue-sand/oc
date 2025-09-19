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
  project (CSharpTest LANGUAGES CSharp)
  include (CSharpUtilities)
  set(CMAKE_CSharp_FLAGS "/platform:${TARGET_PLATFORM} /win32icon:${CMAKE_CURRENT_SOURCE_DIR}\\res\\App.ico")
else()
  project (CSharpTest NONE)
endif()

if (WIN32)
  configure_file("${CMAKE_SOURCE_DIR}/cmake/AssemblyInfo.cs.in" "AssemblyInfo.cs" @ONLY)

  set (PropertyFiles
    AssemblyInfo.cs
  )

  file(GLOB SourceFiles "${CMAKE_CURRENT_SOURCE_DIR}/*.cs")
  file(GLOB Resources   "res/*")

  if (BUILD_UseNETCore)
    add_executable(${PROJECT_NAME}
      ${SourceFiles}
      ${Resources}
    )
  else()
    add_executable(${PROJECT_NAME}
      ${PropertyFiles}
      ${SourceFiles}
      ${Resources}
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
    ${DEPENDENCIES_LIST}
  )

  csharp_set_designer_cs_properties(${PropertyFiles} ${Resources})
  set_source_files_properties(${Resources} PROPERTIES VS_TOOL_OVERRIDE "Resource")
else()
  configure_file("${CMAKE_CURRENT_SOURCE_DIR}/Test.cs" "${CMAKE_CURRENT_BINARY_DIR}/Test.cs" COPYONLY)

  add_custom_command(OUTPUT ${PROJECT_NAME}.dll
                    COMMAND dotnet new console --force -n ${PROJECT_NAME} -o ${CMAKE_CURRENT_BINARY_DIR} -f ${BUILD_dotNetTargetVer}
                    COMMAND dotnet add reference "${CMAKE_BINARY_DIR}/Wrappers/OCCCSharp.csproj"
                    COMMAND "${CMAKE_COMMAND}" -E remove -f "Program.cs"
                    COMMAND dotnet build -c ${CMAKE_BUILD_TYPE}
                    DEPENDS OCCwrapCSharp
                    WORKING_DIRECTORY ${CMAKE_CURRENT_BINARY_DIR}
                   )
  add_custom_target (${PROJECT_NAME} ALL DEPENDS ${PROJECT_NAME}.dll)
endif()

set (DEPENDENCIES_LIST OCCCSharp)
add_dependencies(${PROJECT_NAME} ${DEPENDENCIES_LIST})

if(WIN32)
  configure_file("${CMAKE_SOURCE_DIR}/cmake/run.bat.in" "${CMAKE_BINARY_DIR}/${PROJECT_NAME}.bat" @ONLY)
else()
  configure_file("${CMAKE_SOURCE_DIR}/cmake/run.sh.in" "${CMAKE_BINARY_DIR}/${PROJECT_NAME}.sh" @ONLY)
endif()
configure_file("${CMAKE_CURRENT_SOURCE_DIR}/res/test_image.png" "${CMAKE_BINARY_DIR}/res/test_image.png" COPYONLY)

if(WIN32)
  if (BUILD_UseNETCore)
    install(FILES   "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.exe"                CONFIGURATIONS Release DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE}")
    install(FILES   "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.dll"                CONFIGURATIONS Release DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE}")
    install(FILES   "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.runtimeconfig.json" CONFIGURATIONS Release DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE}")
    install(FILES   "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.deps.json"          CONFIGURATIONS Release DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE}")
    install(FILES   "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.exe"                  CONFIGURATIONS Debug   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
    install(FILES   "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.dll"                  CONFIGURATIONS Debug   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
    install(FILES   "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.runtimeconfig.json"   CONFIGURATIONS Debug   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
    install(FILES   "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.deps.json"            CONFIGURATIONS Debug   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
    install(FILES   "${CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.pdb"                  CONFIGURATIONS Debug   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
  else()
    install(FILES $<TARGET_PDB_FILE:${PROJECT_NAME}> CONFIGURATIONS Debug                   DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}" OPTIONAL)
    install(TARGETS ${PROJECT_NAME}                  CONFIGURATIONS Debug   RUNTIME         DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_DEBUG}")
    install(TARGETS ${PROJECT_NAME}                  CONFIGURATIONS Release RUNTIME         DESTINATION "${CMAKE_RUNTIME_INSTALL_DIRECTORY_RELEASE}")
  endif()
  install(FILES     "${CMAKE_BINARY_DIR}/${PROJECT_NAME}.bat"                               DESTINATION "${CMAKE_INSTALL_PREFIX}")
  install(DIRECTORY "${CMAKE_CURRENT_SOURCE_DIR}/res"                                       DESTINATION "${CMAKE_INSTALL_PREFIX}")
else()
  install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}"                    CONFIGURATIONS Release DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_RELEASE}")
  install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.dll"                CONFIGURATIONS Release DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_RELEASE}")
  install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.runtimeconfig.json" CONFIGURATIONS Release DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_RELEASE}")
  install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.deps.json"          CONFIGURATIONS Release DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_RELEASE}")
  install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}"                    CONFIGURATIONS Debug DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG}")
  install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.dll"                CONFIGURATIONS Debug DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG}")
  install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.runtimeconfig.json" CONFIGURATIONS Debug DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG}")
  install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.deps.json"          CONFIGURATIONS Debug DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG}")
  install(FILES   "${CMAKE_CURRENT_BINARY_DIR}/bin/${CMAKE_BUILD_TYPE}/${BUILD_dotNetTargetVer}/${PROJECT_NAME}.pdb"                CONFIGURATIONS Debug DESTINATION "${CMAKE_LIBRARY_INSTALL_DIRECTORY_DEBUG}")
  install(FILES   "${CMAKE_BINARY_DIR}/${PROJECT_NAME}.sh"                                DESTINATION "${CMAKE_INSTALL_PREFIX}")
endif()
