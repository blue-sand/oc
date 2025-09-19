// Copyright (c) 2025 OPEN CASCADE SAS
//
// This file is part of commercial software by OPEN CASCADE SAS.
//
// This software is furnished in accordance with the terms and conditions
// of the contract and with the inclusion of this copyright notice.
// This software or any other copy thereof may not be provided or otherwise
// be made available to any third party.
//
// No ownership title to the software is transferred hereby.
//
// OPEN CASCADE SAS makes no representation or warranties with respect to the
// performance of this software, and specifically disclaims any responsibility
// for any damages, special or consequential, connected with its use.

// Definition of macros for wrapping namespaces with static methods to CSharp using SWIG.

// Macro for wrapping namespaces with static methods
%define WRAP_NAMESPACE(Namespace)
  // Create a static class in C# that will contain the namespace methods
  %pragma(csharp) modulecode=%{
    /// <summary>
    /// Wrapper for C++ namespace Namespace methods
    /// </summary>
    public static class Namespace {
      // Methods will be added implicitly by SWIG
    }
  %}
  
  // Process all methods in the namespace
  %rename("%(camelcase)s") Namespace::*;
  
  // Ensure namespace functions are wrapped as static methods in the C# class
  %feature("flatnested");
%enddef

// Macro for wrapping namespaces with static methods (includes the header)
%define WRAP_NAMESPACE_INCLUDE(Namespace)
  WRAP_NAMESPACE(Namespace)
  WRAP_INCLUDE(Namespace)
%enddef

// Macro for explicitly wrapping a namespace method with custom handling
%define WRAP_NAMESPACE_METHOD(Namespace, MethodName, ReturnType, ArgType)
  %rename(MethodName) Namespace_##MethodName;
  %inline %{
    ReturnType Namespace_##MethodName(ArgType theArg) {
      return Namespace::MethodName(theArg);
    }
  %}
  
  // Add the method to the static C# class
  %pragma(csharp) modulecode=%{
    public static ReturnType MethodName(ArgType arg) {
      return NamespacePINVOKE.Namespace_##MethodName(arg);
    }
  %}
%enddef
