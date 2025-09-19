// Created: 2014-07-10
//
// Copyright (c) 2014-2021 OPEN CASCADE SAS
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

// Definitions for wrapping Open CASCADE classes from TKG2d toolkit to CSharp using SWIG.
// This file is to be %included into SWIG interface definition files that wrap OCC classes
// after %include occtypes.i

// Define list of necessary libraries to link with
%{
#ifdef _MSC_VER
#pragma comment(lib, "TKFeat.lib")
#endif
%}

// BRepFeat enums
WRAP_AS_ENUM_INCLUDE(BRepFeat_PerfSelection)
WRAP_AS_ENUM_INCLUDE(BRepFeat_Status)
WRAP_AS_ENUM_INCLUDE(BRepFeat_StatusError)

// BRepFeat classes
%ignore BRepFeat::IsInOut; // not implemented
WRAP_AS_PACKAGE(BRepFeat)
WRAP_AS_CLASS_INCLUDE(BRepFeat_Builder)
WRAP_AS_CLASS_INCLUDE(BRepFeat_Form)
WRAP_AS_CLASS_INCLUDE(BRepFeat_Gluer)
WRAP_AS_CLASS_INCLUDE(BRepFeat_MakeCylindricalHole)
WRAP_AS_CLASS_INCLUDE(BRepFeat_MakeDPrism)
WRAP_AS_CLASS_INCLUDE(BRepFeat_RibSlot)
%ignore BRepFeat_MakeLinearForm::TransformShapeFU; // not implemented
WRAP_AS_CLASS_INCLUDE(BRepFeat_MakeLinearForm)
WRAP_AS_CLASS_INCLUDE(BRepFeat_MakePipe)
WRAP_AS_CLASS_INCLUDE(BRepFeat_MakePrism)
WRAP_AS_CLASS_INCLUDE(BRepFeat_MakeRevol)
WRAP_AS_CLASS_INCLUDE(BRepFeat_MakeRevolutionForm)
WRAP_AS_CLASS_INCLUDE(BRepFeat_SplitShape)
