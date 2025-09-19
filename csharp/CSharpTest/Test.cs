// Created: 2006-06-22
//
// Copyright (c) 2006-2021 OPEN CASCADE SAS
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

using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using OCC;
using OCC.Adaptor2d;
using OCC.Adaptor3d;
using OCC.AIS;
using OCC.AppDef;
using OCC.AppParCurves;
using OCC.Approx;
using OCC.AppStdL;
using OCC.Aspect;
using OCC.BinDrivers;
using OCC.BinLDrivers;
using OCC.BinTools;
using OCC.BinXCAFDrivers;
using OCC.Bnd;
using OCC.BndLib;
using OCC.BOPAlgo;
using OCC.BOPDS;
using OCC.BRep;
using OCC.BRepAdaptor;
using OCC.BRepAlgo;
using OCC.BRepAlgoAPI;
using OCC.BRepBndLib;
using OCC.BRepBuilderAPI;
using OCC.BRepCheck;
using OCC.BRepClass3d;
using OCC.BRepExtrema;
using OCC.BRepFeat;
using OCC.BRepFill;
using OCC.BRepFilletAPI;
using OCC.BRepGProp;
using OCC.BRepLib;
using OCC.BRepMesh;
using OCC.BRepOffset;
using OCC.BRepOffsetAPI;
using OCC.BRepPrim;
using OCC.BRepPrimAPI;
using OCC.BRepProj;
using OCC.BRepSweep;
using OCC.BRepTools;
using OCC.CDF;
using OCC.CDM;
using OCC.ChFi2d;
using OCC.ChFi3d;
using OCC.ChFiDS;
using OCC.Convert;
using OCC.DE;
using OCC.DEBREP;
using OCC.DEGLTF;
using OCC.DEIGES;
using OCC.DEOBJ;
using OCC.DEPLY;
using OCC.DESTEP;
using OCC.DESTL;
using OCC.DEVRML;
using OCC.DEXCAF;
using OCC.Draft;
using OCC.ElCLib;
using OCC.ElSLib;
using OCC.Expr;
using OCC.ExprIntrp;
using OCC.Extrema;
using OCC.Font;
using OCC.GC;
using OCC.GccAna;
using OCC.GccEnt;
using OCC.gce;
using OCC.GCE2d;
using OCC.GCPnts;
using OCC.Geom;
using OCC.Geom2d;
using OCC.Geom2dAdaptor;
using OCC.Geom2dAPI;
using OCC.Geom2dConvert;
using OCC.Geom2dGcc;
using OCC.Geom2dLProp;
using OCC.GeomAbs;
using OCC.GeomAdaptor;
using OCC.GeomAPI;
using OCC.GeomConvert;
using OCC.GeomFill;
using OCC.GeomLProp;
using OCC.GeomPlate;
using OCC.gp;
using OCC.GProp;
using OCC.Graphic3d;
using OCC.HLRAlgo;
using OCC.IFSelect;
using OCC.IGESCAFControl;
using OCC.IGESControl;
using OCC.IGESData;
using OCC.Image;
using OCC.IMeshData;
using OCC.IMeshTools;
using OCC.IntAna;
using OCC.IntCurvesFace;
using OCC.IntCurveSurface;
using OCC.Interface;
using OCC.IntRes2d;
using OCC.IntTools;
using OCC.Law;
using OCC.LProp;
using OCC.math;
using OCC.Media;
using OCC.Message;
using OCC.MoniTool;
using OCC.NCollection;
using OCC.OpenGl;
using OCC.OSD;
using OCC.PCDM;
using OCC.Plate;
using OCC.Plugin;
using OCC.Poly;
using OCC.Precision;
using OCC.Prs3d;
using OCC.PrsDim;
using OCC.PrsMgr;
using OCC.Quantity;
using OCC.Resource;
using OCC.RWGltf;
using OCC.RWMesh;
using OCC.RWObj;
using OCC.RWPly;
using OCC.Select3D;
using OCC.SelectBasics;
using OCC.SelectMgr;
using OCC.ShaderVariableList;
using OCC.ShapeAnalysis;
using OCC.ShapeBuild;
using OCC.ShapeConstruct;
using OCC.ShapeCustom;
using OCC.ShapeExtend;
using OCC.ShapeFix;
using OCC.ShapeProcess;
using OCC.ShapeProcessAPI;
using OCC.ShapeUpgrade;
using OCC.Standard;
using OCC.StdFail;
using OCC.StdPrs;
using OCC.StdSelect;
using OCC.StepBasic;
using OCC.STEPCAFControl;
using OCC.STEPControl;
using OCC.StepData;
using OCC.StepDimTol;
using OCC.StepGeom;
using OCC.StepRepr;
using OCC.StepShape;
using OCC.StepToGeom;
using OCC.StepToTopoDS;
using OCC.StepVisual;
using OCC.StlAPI;
using OCC.Storage;
using OCC.SWIG;
using OCC.TColGeom;
using OCC.TColGeom2d;
using OCC.TColgp;
using OCC.TCollection;
using OCC.TColStd;
using OCC.TDataStd;
using OCC.TDataXtd;
using OCC.TDF;
using OCC.TDocStd;
using OCC.TNaming;
using OCC.TObj;
using OCC.TopAbs;
using OCC.TopExp;
using OCC.TopLoc;
using OCC.TopoDS;
using OCC.TopOpeBRepTool;
using OCC.TopTools;
using OCC.Transfer;
using OCC.TShort;
using OCC.Units;
using OCC.UnitsAPI;
using OCC.UnitsMethods;
using OCC.V3d;
using OCC.Vrml;
using OCC.VrmlAPI;
using OCC.WNT;
using OCC.XCAFApp;
using OCC.XCAFDoc;
using OCC.XCAFPrs;
using OCC.XSControl;
using static OCC.Graphic3d.Graphic3d_ShaderObject;

namespace CSharpTest
{
  /// <summary>
  /// Test cases for OCC wrapping to CSharp
  /// </summary>
  class Test
  {
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
      TestIntRef();
      TestEnumOut();
      TestVersion();
      TestDownCast();
      TestReference();
      TestNullHandle();
      TestMathVector();
      TestXYZOperators();
      TestDispose();
      TestMMGR();
      TestLoadImage();
      TestCreateCircle();
      TestNestedIterator();
      TestErrorHandling();
      TestPrinter();
      TestTopoDS();
      TestInteractiveContext();
      TestBSplineCurve();
      TestOffsetShape();
      TestBFuseBlend();
      TestBuildVol();
      TestBlendComplex();
      TestBlendSimple();
      TestBCommonSimple();
      TestBCutSimple();
      TestBopSection();
      TestBooleanCells();
      Test2dBezierCurve();
      Test2dBsplineCurve();
      Test2dPolygon();
      TestCirc2d3Tan();
      TestEllipse();
      TestHyperbola();
      TestLine();
      TestParabola();
      Test2dProjection();
      Test2dApprox();
      TestMakeFace();
      TestMakePrism();
      Test2dBoundingBox();
      Test3dPointTransformation();
      Test3dLineDistance();
      Test3dVectorNormalization();
      Test3dBoundingBox();
      TestExportBoxToBREP();
      TestExportSphereToSTEP();
      TestExportAndReloadCylinderBREP();
      TestExportConeToSTEP();
      TestExportAndReloadTorusBREP();
      TestAISShapeColor();
      TestAISShapeTransparency();
      TestAISShapeMaterial();
      TestAISShapeDisplayMode();
      TestAISShapeEdgeWidth();
      TestAISShapeShadingAspect();
      TestAISShapeLocalTransformation();
      TestAdaptor3dCurveEvaluation();
      TestAdaptor3dSurfaceNormal();
      TestAdaptor2dCurve2dEvaluation();
      TestAdaptor2dCurve2dDerivative();
      TestApproxCurve3d();
      TestIntAna();
      TestIntCurvesFace();
      TestIntRes2d();
      TestBRepCheckShape();
      TestBRepClass3dPointInShape();
      TestBRepExtremaDistShapeShape();
      TestBRepFillSurface();
      TestSelect3DSensitiveSegment();
      TestSelectBasicsPickResult();
      TestSelectMgrSelection();
      TestShaderVariableList();
      TestShapeAnalysisSurface();
      TestTShortArray();
      TestUnitsConversion();
      TestUnitsAPI();
      TestUnitsMethods();
      if (Environment.OSVersion.Platform == PlatformID.Win32NT)
      {
        TestUnicode();
        TestStringMemory();
      }

      // this test should be last one -- if it fails, the system will go down
      TestGC();

      if (myNbErr > 0)
        Console.WriteLine("*** Total number of tests FAILED: " + myNbErr);
      else
        Console.WriteLine("*** ALL TESTS COMPLETED");
      Thread.Sleep(3000);
    }

    /// <summary>
    /// Report error if condition is true
    /// </summary>
    private static bool CheckError(bool error, string msg)
    {
      if (error)
      {
        myNbErr++;
        Console.WriteLine("*** TEST FAILED: " + msg);
      }
      else
        Console.WriteLine("*** TEST OK: " + msg);
      return error;
    }

    /// <summary>
    /// Test displaying and manipulation of interactive objects in AIS_InteractiveContext.
    /// </summary>
    private static void TestInteractiveContext()
    {
      try
      {
        Aspect_DisplayConnection anAspectDisplayConn = new Aspect_DisplayConnection();
        OpenGl_GraphicDriver aDriver = new OpenGl_GraphicDriver(anAspectDisplayConn, false);
        CheckError(!aDriver.InitContext(), "TestInteractiveContext: Initialize OpenGL context.");
        V3d_Viewer aViewer = new V3d_Viewer(aDriver);
        AIS_InteractiveContext anInteractiveContext = new AIS_InteractiveContext(aViewer);
        AIS_Manipulator aManipulator = new AIS_Manipulator();
        anInteractiveContext.Display(aManipulator, 0, 0, true, PrsMgr_DisplayStatus.AIS_DS_Displayed);
        AIS_ListOfInteractive aList = new AIS_ListOfInteractive();
        anInteractiveContext.DisplayedObjects(aList);
        CheckError(aList.Size() != 1, "TestInteractiveContext: Check displayed objects.");
        aList.Clear();

        PrsMgr_DisplayStatus aDisplayStatus = anInteractiveContext.DisplayStatus(aManipulator);
        CheckError(aDisplayStatus != PrsMgr_DisplayStatus.AIS_DS_Displayed,
          "TestInteractiveContext: check object display status.");

        anInteractiveContext.EraseAll(true);
        anInteractiveContext.DisplayedObjects(aList);
        CheckError(aList.Size() != 0, "TestInteractiveContext: check if object is not displayed anymore.");

        aList.Clear();
        anInteractiveContext.ErasedObjects(aList);
        CheckError(aList.Size() != 1, "TestInteractiveContext: check if object is marked as erased.");
      }
      catch (Exception e)
      {
        CheckError(true, "TestInteractiveContext: Exception caught while displaying interactive objects in AIS_InteractiveContext.");
      }
    }

    /// <summary>
    /// Test loading image from file and checking its properties.
    /// </summary>
    private static void TestLoadImage()
    {
      Image_Texture aTexture = new Image_Texture(new TCollection_AsciiString("res/test_image.png"));
      Image_SupportedFormats aSupportedFormats = new Image_SupportedFormats();
      aSupportedFormats.Add(Image_Format.Image_Format_RGB);
      aSupportedFormats.Add(Image_Format.Image_Format_RGBA);
      aSupportedFormats.Add(Image_Format.Image_Format_RGB32);
      Image_PixMap aPixMap = aTexture.ReadImage(aSupportedFormats);
      CheckError(aPixMap == null, "TestLoadImage: Load pixmap from file.");
      if (aPixMap != null)
      {
        CheckError(aPixMap.Width() != 256 || aPixMap.Height() != 256, "TestLoadImage: Check loaded image size.");
        Quantity_Color aColor = aPixMap.PixelColor(128, 128).GetRGB();
        CheckError(Math.Abs(aColor.red - 1.0) > Precision.Confusion()
                   || Math.Abs(aColor.green - 0.6823529601097107) > Precision.Confusion()
                   || Math.Abs(aColor.blue - 0.7882353067398071) > Precision.Confusion(),
          "TestLoadImage: check image color values.");
      }
    }

    /// <summary>
    /// Test memory deallocation by garbage collector.
    /// </summary>
    private static void TestGC()
    {
      Console.WriteLine("Final test of garbage collector: if it fails, the system may go down!");

      long VMSize0 = Process.GetCurrentProcess().VirtualMemorySize64 / (1024 * 1024);
      //      Console.WriteLine( "Allocating arrays for garbage collector to free; watch memory!" );
      Console.WriteLine("Virtual memory occupied at start: " + VMSize0 + " Mb");

      // Run multiple allocation - deallocation cycles, each time calling GC.Collect()
      // explicitly; the number of calls is selected so that in case of memory leak
      // it dies due to overallocation (~100 Gb of VRAM)
      for (int k = 1; k < 100; k++)
      {
        // cycle allocating ~1 Gb (not more, otherwise it will die prematurely on 32-bit system)
        for (int i = 1; i < 1000; i++)
        {
          //          Console.WriteLine( "Cycle " + i );
          TColStd_HArray1OfReal anArr = new TColStd_HArray1OfReal(1, 100000); // ~1 Mb
          anArr.SetValue(1, 10);
        }
        //        long VMSize1 = Process.GetCurrentProcess().VirtualMemorySize64 / (1024 * 1024);
        //        Thread.Sleep (5000);
        //        Console.WriteLine("Virtual memory occupied: " + VMSize1 + " Mb; now calling GC.Collect() :-)");
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
      }
      Thread.Sleep(2000); // needed for system to release virtual memory
      long VMSize2 = Process.GetCurrentProcess().VirtualMemorySize64 / (1024 * 1024);
      Console.WriteLine("Virtual memory occupied after playing with ~100 Gb of memory: " + VMSize2 + " Mb");
      // we expect that at least 300 Mb of memory shall be occupied and then released by GC
      CheckError(VMSize2 - VMSize0 > 10000, // we are Ok in any case if arrived here
                   "TestGC: memory deallocation by garbage collector");
      //      Thread.Sleep (5000);
    }

    /// <summary>
    /// Test OCCT memory manager for concurrent allocation / deallocation (by garbage collector)
    /// </summary>
    private static void TestMMGR()
    {
      bool ok = true;
      try
      {
        for (int i = 1; i < 100000; i++)
        {
          TColStd_HArray1OfReal anArr = new TColStd_HArray1OfReal(1, 100);
          anArr.SetValue(1, 10);
        }
      }
      catch (Exception e)
      {
        Console.WriteLine("TestMMGR: Exception " + e.Message);
        ok = false;
      }
      CheckError(!ok, "TestMMGR: OCCT memory manager in concurrent environment");
    }

    /// <summary>
    /// Test forced memory deallocation with automatic scope ("using" statement).
    /// </summary>
    private static void TestDispose()
    {
      //      Console.WriteLine( "Allocating arrays with local scope; watch memory!" );
      long VMSize0 = Process.GetCurrentProcess().VirtualMemorySize64 / (1024 * 1024);
      for (int i = 1; i < 20000; i++)
      {
        //        Console.WriteLine( "Cycle " + i );
        using (TColStd_HArray1OfReal anArr = new TColStd_HArray1OfReal(1, 100000))
        {
          anArr.SetValue(i, 10);
        }
      }
      long VMSize1 = Process.GetCurrentProcess().VirtualMemorySize64 / (1024 * 1024);
      //      Thread.Sleep (1000);
      //      Console.WriteLine( "Virtual memory occupied: " + VMSize0 + " Mb; now calling GC.Collect() :-)" );
      System.GC.Collect();
      System.GC.WaitForPendingFinalizers();
      //      Thread.Sleep (5000); // give chance to the system to release virtual memory
      long VMSize2 = Process.GetCurrentProcess().VirtualMemorySize64 / (1024 * 1024);
      //      Console.WriteLine( "Virtual memory occupied after garbage collector: " + VMSize1 + " Mb" );
      // we do not expect any noticeable difference in memory 
      CheckError(VMSize1 - VMSize0 > 2 || VMSize1 - VMSize2 > 2,
                   "TestDispose: automatic deallocation of memory");
      //      Thread.Sleep (2000);
    }

    /// <summary>
    /// Test access to OCC objects by reference
    /// </summary>
    private static void TestReference()
    {
      //      Console.WriteLine( "Testing access by reference" );
      gp_Pnt p_ref;
      {
        TColgp_Array1OfPnt anArr = new TColgp_Array1OfPnt(1, 1);
        p_ref = anArr.ChangeValue(1).AsReference();
        p_ref.SetCoord(1, 2, 3);
        //        Console.WriteLine( "Modified point: {" + anArr.Value(1).X() + ", " + anArr.Value(1).Y() + ", " + anArr.Value(1).Z() + "}" );
        gp_Pnt p_check = anArr.Value(1);
        CheckError(p_check.X() != 1 || p_check.Y() != 2 || p_check.Z() != 3,
                    "TestReference: accessing gp_Pnt in array by reference");

        double x = 0, y = 0, z = 0;
        p_check.Coord(ref x, ref y, ref z);
        //        Console.WriteLine( "Coordinates extracted by ref: {" + x + ", " + y + ", " + z + "}" );
        CheckError(x != 1 || y != 2 || z != 3, "TestReference: coordinates returned by reference");
      }
      System.GC.Collect();
      System.GC.WaitForPendingFinalizers();
      CheckError(p_ref == null || p_ref.Distance(new gp_Pnt(1, 2, 3)) > Precision.Confusion(),
                   "TestReference: get reference to element of array (gp_Pnt)");

      // check case when reference to handle is returned in C++
      Standard_Transient anItem;
      {
        TColStd_Array1OfTransient anArrT = new TColStd_Array1OfTransient(1, 1);
        Standard_Transient aPnt = new Geom_CartesianPoint(p_ref);
        anArrT.SetValue(1, aPnt);
        anItem = anArrT.ChangeValue(1);
      }
      System.GC.Collect();
      System.GC.WaitForPendingFinalizers();
      CheckError(anItem.IsNull() || !anItem.IsKind(Geom_CartesianPoint.TypeOf()) ||
                   Geom_CartesianPoint.DownCast(anItem).Pnt().Distance(p_ref) > Precision.Confusion(),
                   "TestReference: get element of array (Handle)");

      //      TColStd_Array1OfReal anArrR = new TColStd_Array1OfReal ( 1, 1, 0 );
      //      anArrR.ChangeValue(1) = 5;
      //      Console.WriteLine( "Modified value: " + anArrR.Value(1) );

      //      Thread.Sleep (2000);
    }

    /// <summary>
    /// Test downcasting
    /// </summary>
    private static void TestDownCast()
    {
      //      Console.WriteLine( "Testing downcasting" );
      gp_Pnt p = new gp_Pnt(1, 2, 3);
      gp_Ax2 ax = new gp_Ax2(p, new gp_Dir(1, 0, 0));
      Geom_Curve c = new Geom_Circle(ax, 10);
      CheckError(!(c is Geom_Conic), "TestDownCast: using 'is' on derived type in C#");

      TColStd_Array1OfTransient anArr = new TColStd_Array1OfTransient(1, 1);
      anArr.SetValue(1, c);
      if (anArr.Value(1) is Geom_Conic)
        Console.WriteLine("ERROR: Circle in array IS a Curve! Very strange!");
      else
        Console.WriteLine("OK: Circle in array of transients IS NOT a Curve in C#");

      CheckError(!anArr.Value(1).IsKind(Geom_Circle.TypeOf()),
                   "TestDownCast: using IsKind() on C++ derived type");

      Thread.Sleep(2000);
    }

    /// <summary>
    /// Test passing enumeration as output argument to a function
    /// </summary>
    private static void TestEnumOut()
    {
      //      Console.WriteLine( "Testing enumeration out" );

      OSD_SingleProtection User = OSD_SingleProtection.OSD_None;
      OSD_SingleProtection Sys = OSD_SingleProtection.OSD_None;
      OSD_SingleProtection Group = OSD_SingleProtection.OSD_None;
      OSD_SingleProtection World = OSD_SingleProtection.OSD_None;
      OSD_Protection aP = new OSD_Protection();
      aP.Values(ref User, ref Sys, ref Group, ref World);
      //      Console.WriteLine( "Default protection values: user = " + User + ", system = " + Sys +
      //                         ", group = " + Group + ", world = " + World );
      if (Environment.OSVersion.Platform == PlatformID.Win32NT)
      {
        CheckError(User != OSD_SingleProtection.OSD_RWXD ||
                     Sys != OSD_SingleProtection.OSD_RWXD ||
                     Group != OSD_SingleProtection.OSD_RX ||
                     World != OSD_SingleProtection.OSD_RX,
                     "TestEnumOut: passing enumeration as output argument");
      }
      else
      {
        CheckError(User != OSD_SingleProtection.OSD_R ||
                     Sys != OSD_SingleProtection.OSD_RWD ||
                     Group != OSD_SingleProtection.OSD_R ||
                     World != OSD_SingleProtection.OSD_R,
                     "TestEnumOut: passing enumeration as output argument");
      }

      //      Thread.Sleep (2000);
    }

    /// <summary>
    /// Test returning non-const reference to integer or enum
    /// (incompatibility: reference mapped as by value)
    /// </summary>
    private static void TestIntRef()
    {
      //      Console.WriteLine( "Testing enumeration out" );
      TColStd_ListOfInteger aList = new TColStd_ListOfInteger();
      aList.Append(1);
      aList.Append(2);
      //      aList.First() = 5; // has no effect

      //      Console.WriteLine( "Default protection values: user = " + User + ", system = " + Sys +
      //                         ", group = " + Group + ", world = " + World );
      CheckError(aList.First() != 1 || aList.Last() != 2,
        "TestIntRef: returning integer by reference - mapped to value");

      //      Thread.Sleep (2000);
    }

    /// <summary>
    /// Test null handles
    /// </summary>
    private static void TestNullHandle()
    {
      //      Console.WriteLine( "Testing null handles" );

      TColStd_Array1OfTransient anArr = new TColStd_Array1OfTransient(1, 2);
      gp_Pnt p = new gp_Pnt(1, 2, 3);
      gp_Ax2 ax = new gp_Ax2(p, new gp_Dir(1, 0, 0));
      Geom_Curve c = new Geom_Circle(ax, 10);
      anArr.SetValue(1, c);

      Standard_Transient c1 = anArr.ChangeValue(1);
      Standard_Transient c1x = anArr.ChangeValue(1);
      Standard_Transient c2 = anArr.ChangeValue(2);
      //      if ( c1 == null || c1.IsNull() ) 
      //        Console.WriteLine( "ERROR: First element is null!" );
      CheckError(c1 == null || c1.IsNull(), "TestNullHandle: non-null value of array item");

      if (c2 != null)
        Console.WriteLine("OK: Second element might be expected to be null, but C# wrapper is not a null object");
      else
        Console.WriteLine("Wow: second element is Null in C#!? Magic!");

      //      if ( c2.IsNull() ) 
      //        Console.WriteLine( "Well, it is Null actually..." );
      //      else 
      //        Console.WriteLine( "ERROR: IsNull() is expected to return True!!" );
      CheckError(!c2.IsNull(), "TestNullHandle: null value of array item");

      //      Thread.Sleep (2000);
    }

    /// <summary>
    /// Test math_VectorBase wrapping
    /// </summary>
    private static void TestMathVector()
    {
      //      Console.WriteLine( "Testing math_VectorBase" );
      math_Vector aVec = new math_Vector(1, 10, 10);
      math_Vector aVec2 = new math_Vector(1, 5, 20);
      aVec.Set(1, 5, aVec2);
      aVec.Multiply(2);

      bool isCorrect = true;
      for (int index = 1; index <= 10; index++)
      {
        if (index <= 5)
        {
          if (aVec.Value(index) != 40)
          {
            isCorrect = false;
            break;
          }
        }
        else
        {
          if (aVec.Value(index) != 20)
          {
            isCorrect = false;
            break;
          }
        }
      }
      CheckError(!isCorrect,
        "TestMathVector: math_Vector operations");

      math_Vector aResultVector = new math_Vector(1, 10, 1.5);
      math_Matrix aMat = new math_Matrix(1, 10, 1, 10);
      aMat.Init(0);
      aMat.SetDiag(1);

      aResultVector.Multiply(aMat, aVec);
      isCorrect = true;
      for (int index = 1; index <= 10; index++)
      {
        if (index <= 5)
        {
          if (aResultVector.Value(index) != 40)
          {
            isCorrect = false;
            break;
          }
        }
        else
        {
          if (aResultVector.Value(index) != 20)
          {
            isCorrect = false;
            break;
          }
        }
      }
      CheckError(!isCorrect,
        "TestMathVector: math_Vector operations with math_Matrix");
    }

    /// <summary>
    /// Test arithmetic operators
    /// </summary>
    private static void TestXYZOperators()
    {
      //      Console.WriteLine( "Testing arithmetic operators" );

      gp_XYZ x = new gp_XYZ(1, 0, 0);
      gp_XYZ y = new gp_XYZ(0, 1, 0);
      gp_XYZ z = x ^ y;
      //      Console.WriteLine( "Z = {" + z.X() + ", " + z.Y() + ", " + z.Z() + "}" );
      CheckError(z.X() != 0 || z.Y() != 0 || z.Z() != 1, "TestXYZOperators: cross-product of gp_XYZ vectors");
      //      Thread.Sleep (2000);
    }

    /// <summary>
    /// Test OCC version number
    /// </summary>
    private static void TestVersion()
    {
      //      Console.WriteLine( "Testing OCC version" );
      //      Console.WriteLine( "OCC " + Standard_Version.Major() + "." + Standard_Version.Minor() + 
      //                         "." + Standard_Version.Maintenance() + " = " + Standard_Version.Number() +
      //                         " = " + Standard_Version.String() );
      CheckError(Standard_Version.Number() < 6.1 ||
                 Standard_Version.Number() != double.Parse(Standard_Version.String(), CultureInfo.InvariantCulture),
                 "TestVersion: OCC version number (" + Standard_Version.Number().ToString(CultureInfo.InvariantCulture) + ")");
      //      Thread.Sleep (2000);
    }

    /// <summary>
    /// Test creation of circle
    /// </summary>
    private static void TestCreateCircle()
    {
      double radius = 10;
      gp_Pnt p1 = new gp_Pnt(0, 0, 0);
      gp_Dir cNorm = new gp_Dir(0, 0, 1);
      gp_Ax2 coordSystem = new gp_Ax2(p1, cNorm);

      Geom_Circle circle = new Geom_Circle(coordSystem, radius);

      TopoDS_Edge edge = (new BRepBuilderAPI_MakeEdge(circle)).Edge();

      System.GC.Collect();
      System.GC.WaitForPendingFinalizers();

      CheckError(edge.IsNull() || TopExp.FirstVertex(edge).IsNull(),
                   "TestCreateCircle: creation of circular edge");
    }

    /// <summary>
    /// Test work with instantiations of template NCollection classes
    /// </summary>
    private static void TestNestedIterator()
    {
      //      Console.WriteLine( "Testing collections" );

      // create list of integers
      TColStd_ListOfInteger aList = new TColStd_ListOfInteger();
      aList.Append(1);
      aList.Append(2);
      aList.Append(3);
      CheckError(aList.Size() != 3,
        "TestNestedIterator: initialization of TColStd_ListOfInteger");

      // use iterator to remove element in the middle
      TColStd_ListOfInteger_Iterator anIt = new TColStd_ListOfInteger_Iterator(aList);
      for (; anIt.More(); anIt.Next())
      {
        if (anIt.Value() == 2)
          aList.Remove(anIt);
      }
      CheckError(aList.First() != 1 || aList.Last() != 3 || aList.Size() != 2,
        "TestNestedIterator: removal of element from the list using iterator");
    }

    /// <summary>
    /// Class inheriting Message_Printer and redefining its method
    /// </summary>
    class Printer : Message_Printer
    {
      protected override void send(TCollection_AsciiString theString, Message_Gravity theGravity)
      {
        myMessage += theString;
      }

      public string myMessage;
    };

    /// <summary>
    /// Test triggers VectorWithNullMagnitude Exception and catches it
    /// </summary>
    private static void TestErrorHandling()
    {
      gp_Vec2d aVec1 = new gp_Vec2d(0, 1);
      gp_Vec2d aVec2 = new gp_Vec2d(0, 0);
      try
      {
        aVec1.Angle(aVec2);
      }
      catch (gp_VectorWithNullMagnitude)
      {
        CheckError(false, "TestErrorHandling: Exception was caught at C# level");
        return;
      }
      catch (Exception e)
      {
        CheckError(true, "TestErrorHandling: Wrong Exception " + e.Message + " was caught at C# level");
        return;
      }
      CheckError(true, "TestErrorHandling: Exception was not caught at C# level");
    }

    /// <summary>
    /// Test subclassing of C++ class with SWIG directors
    /// </summary>
    private static void TestPrinter()
    {
      //      Console.WriteLine( "Testing subclassing" );
      Printer aPrinter = new Printer();
      Message_Messenger aMess = Message.DefaultMessenger();
      aMess.AddPrinter(aPrinter);

      string aTestString = "test string: \u6709\u7528"; // Traditional Chinese "it works"
      aMess.Send(aTestString);
      aMess.RemovePrinter(aPrinter);

      CheckError(aPrinter.myMessage != aTestString,
        "TestPrinter: message capturing");
    }

    /// <summary>
    /// Test subclassing of C++ class with SWIG directors
    /// </summary>
    private static void TestTopoDS()
    {
      TopoDS_Shape aShape = new BRepPrimAPI_MakeBox(200.0, 300.0, 150.0).Shape();

      TopExp_Explorer anExplorer = new TopExp_Explorer(aShape, TopAbs_ShapeEnum.TopAbs_FACE);
      int aFacesNb = 0;
      for (; anExplorer.More(); anExplorer.Next())
      {
        TopoDS_Face aFace = TopoDS.ToFace(anExplorer.Current());
        aFacesNb++;
      }

      anExplorer.Init(aShape, TopAbs_ShapeEnum.TopAbs_EDGE);
      int anEdgeNb = 0;
      for (; anExplorer.More(); anExplorer.Next())
      {
        TopoDS_Edge anEdge = TopoDS.ToEdge(anExplorer.Current());
        anEdgeNb++;
      }

      anExplorer.Init(aShape, TopAbs_ShapeEnum.TopAbs_VERTEX);
      int aVertexNb = 0;
      for (; anExplorer.More(); anExplorer.Next())
      {
        TopoDS_Vertex aVertex = TopoDS.ToVertex(anExplorer.Current());
        aVertexNb++;
      }

      CheckError(aFacesNb != 6, "TestTopoDS: Check number of faces");
      CheckError(anEdgeNb != 24, "TestTopoDS: Check number of edges");
      CheckError(aVertexNb != 48, "TestTopoDS: Check number of vertices");
    }

    /// <summary>
    /// Test passing Unicode strings to and from OCCT
    /// </summary>
    private static void TestUnicode()
    {
      // Probe string with text "test file" converted to Japanese
      string aProbeText = "\u30C6\u30B9\u30C8\u30D5\u30A1\u30A4\u30EB";

      // Test conversion of strings
      TCollection_AsciiString aStr = new TCollection_AsciiString(aProbeText);
      TCollection_ExtendedString anExtStr = new TCollection_ExtendedString(aStr);
      CheckError(anExtStr.ToString() != aProbeText, "TestUnicode: string conversion - test 1");
      CheckError(aStr.ToString() != aProbeText, "TestUnicode: string conversion - test 2");

      // Test writing and reading a BREP file
      string aBRepFile = aProbeText + ".brep";
      if (System.IO.File.Exists(aBRepFile))
        System.IO.File.Delete(aBRepFile);
      TopoDS_Shape aBox = new BRepPrimAPI_MakeBox(10, 20, 30).Shape();
      CheckError(!BRepTools.Write(aBox, aBRepFile), "TestUnicode: writing BRep file");
      TopoDS_Shape aBox2 = new TopoDS_Shape();
      BRep_Builder aB = new BRep_Builder();
      CheckError(!BRepTools.Read(ref aBox2, aBRepFile, aB), "TestUnicode: reading BRep file");

      // Test writing and reading a STEP file
      string aSTEPFile = aProbeText + ".stp";
      if (System.IO.File.Exists(aSTEPFile))
        System.IO.File.Delete(aSTEPFile);
      STEPControl_Writer aSTEPWriter = new STEPControl_Writer();
      aSTEPWriter.Transfer(aBox, STEPControl_StepModelType.STEPControl_AsIs);
      CheckError(aSTEPWriter.Write(aSTEPFile) != IFSelect_ReturnStatus.IFSelect_RetDone, "TestUnicode: writing STEP file");
      STEPControl_Reader aSTEPReader = new STEPControl_Reader();
      CheckError(aSTEPReader.ReadFile(aSTEPFile) != IFSelect_ReturnStatus.IFSelect_RetDone, "TestUnicode: reading STEP file");

      // Remove files created by test
      System.IO.File.Delete(aBRepFile);
      System.IO.File.Delete(aSTEPFile);
    }

    /// <summary>
    /// Test possible memory leaks in passing strings to and from OCCT
    /// </summary>
    private static void TestStringMemory()
    {
      long VMSize0 = Process.GetCurrentProcess().VirtualMemorySize64 / (1024 * 1024);
      Console.WriteLine("Virtual memory occupied at start: " + VMSize0 + " Mb");

      // create string with 5000 *s
      string aTestStr = new string('*', 5000);

      // Run multiple cycles, each time calling GC.Collect() explicitly
      for (int k = 1; k < 100; k++)
      {
        // cycle allocating 
        for (int i = 1; i < 1000; i++)
        {
          TCollection_ExtendedString aStr = new TCollection_ExtendedString(aTestStr);
          if (aStr.ToString() != aTestStr)
          {
            CheckError(true, "Error: strings are not equal!");
            k = 10000;
            break;
          }
        }
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
      }
      Thread.Sleep(2000); // needed for system to release virtual memory
      long VMSize2 = Process.GetCurrentProcess().VirtualMemorySize64 / (1024 * 1024);
      Console.WriteLine("Virtual memory occupied at end: " + VMSize2 + " Mb");
      // around 500 Mb of memory shall be allocated and released during this test
      CheckError(VMSize2 - VMSize0 > 1, "TestStringMemory: memory used by string conversion operations");
    }

    /// <summary>
    /// TestBSplineCurve method creates and manipulates a B-spline curve.
    /// </summary>
    private static void TestBSplineCurve()
    {
      TColStd_Array1OfReal knots = new TColStd_Array1OfReal(1, 2);
      TColStd_Array1OfInteger mults = new TColStd_Array1OfInteger(1, 2);

      knots.SetValue(1, -1.0);
      mults.SetValue(1, 4);

      knots.SetValue(2, 1.0);
      mults.SetValue(2, 4);

      TColgp_Array1OfPnt poles = new TColgp_Array1OfPnt(1, 4);
      TColStd_Array1OfReal weights = new TColStd_Array1OfReal(1, 4);
      for (int i = 1; i <= 4; i++)
      {
        poles.SetValue(i, new gp_Pnt(i - 1, 0.0, 0.0));
        weights.SetValue(i, 1.0);
      }
      Geom_BSplineCurve aCurve = new Geom_BSplineCurve(poles, weights, knots, mults, 3, false);
      aCurve.IncreaseDegree(11);

      gp_Trsf aTrsf = new gp_Trsf();
      gp_Vec aVec = new gp_Vec(0.0, -4.0, 0.0);
      aTrsf.SetTranslation(aVec);
      aCurve.Transform(aTrsf);

      GeomAdaptor_Curve anAdaptor = new GeomAdaptor_Curve(aCurve);
      double aLen = GCPnts_AbscissaPoint.Length(anAdaptor, 1.0e-4);

      CheckError(Math.Abs(aLen - 3.0) > Precision.Confusion(), "TestBSplineCurve: check BSpline length");
    }

    /// <summary>
    /// TestOffsetShape method creates an offset shape from a box and checks its volume.
    /// </summary>
    private static void TestOffsetShape()
    {
      TopoDS_Shape aBox = new BRepPrimAPI_MakeBox(100.0, 100.0, 100.0).Shape();

      TopTools_ListOfShape aList = new TopTools_ListOfShape();
      TopExp_Explorer anExp = new TopExp_Explorer(aBox, TopAbs_ShapeEnum.TopAbs_FACE);
      for (; anExp.More(); anExp.Next())
      {
        aList.Append(anExp.Current());
      }

      BRepOffset_MakeOffset anOffset = new BRepOffset_MakeOffset();
      anOffset.Initialize(aBox, -10.0, Precision.Confusion(), BRepOffset_Mode.BRepOffset_Skin,
                          false, false, GeomAbs_JoinType.GeomAbs_Arc);

      TopoDS_Face aFace = TopoDS.ToFace(aList.First().Ptr);
      anOffset.AddFace(aFace);
      anOffset.MakeThickSolid();

      TopoDS_Shape aRes = anOffset.Shape();

      GProp_GProps G = new GProp_GProps();
      BRepGProp.VolumeProperties(aRes, ref G);

      CheckError(Math.Abs(G.Mass() - 424000) > Precision.Confusion(), "TestOffsetShape: check result shape size");
    }

    /// <summary>
    /// TestBFuseBlend method creates a fused shape from a box and a torus, and performs boolean operations.
    /// </summary>
    private static void TestBFuseBlend()
    {
      TopoDS_Shape aBox = new BRepPrimAPI_MakeBox(new gp_Pnt(0.0, -30.0, -10.0), 20.0, 20.0, 20.0).Shape();
      TopoDS_Shape aTorus = new BRepPrimAPI_MakeTorus(20.0, 5.0, 270.0 * (Math.PI / 180.0)).Shape();

      gp_Trsf aTrsf = new gp_Trsf();
      aTrsf.SetScale(new gp_Pnt(0.0, 0.0, 0.0), 10.0);
      BRepBuilderAPI_Transform aBrepTrsf = new BRepBuilderAPI_Transform(aTrsf);

      aBrepTrsf.Perform(aBox);
      aBox = aBrepTrsf.Shape();

      aBrepTrsf.Perform(aTorus);
      aTorus = aBrepTrsf.Shape();

      BOPAlgo_PaveFiller theDSFiller = new BOPAlgo_PaveFiller();
      TopTools_ListOfShape aLS = new TopTools_ListOfShape();
      aLS.Append(aTorus);
      aLS.Append(aBox);
      theDSFiller.SetArguments(aLS);

      theDSFiller.Perform();
      CheckError(theDSFiller.HasErrors(), "TestBFuseBlend: check types of the arguments");

      BRepAlgoAPI_Fuse aFuseB = new BRepAlgoAPI_Fuse(aTorus, aBox, theDSFiller);
      CheckError(!aFuseB.IsDone(), "TestBFuseBlend: check boolean operation errors");
      TopoDS_Shape ResultOfBop = aFuseB.Shape();

      BRepAlgoAPI_Section aSectionB = new BRepAlgoAPI_Section(aTorus, aBox, theDSFiller);
      TopoDS_Shape aSection = aSectionB.Shape();

      TopoDS_Compound aResult = new TopoDS_Compound();
      BRep_Builder BB = new BRep_Builder();
      BB.MakeCompound(ref aResult);

      TopExp_Explorer Explo = new TopExp_Explorer(ResultOfBop, TopAbs_ShapeEnum.TopAbs_SOLID);
      for (; Explo.More(); Explo.Next())
      {
        TopoDS_Shape aSolid = Explo.Current();
        BRepFilletAPI_MakeFillet aBlender = new BRepFilletAPI_MakeFillet(aSolid);
        TopExp_Explorer expsec = new TopExp_Explorer(aSection, TopAbs_ShapeEnum.TopAbs_EDGE);
        for (; expsec.More(); expsec.Next())
        {
          TopoDS_Edge anEdge = TopoDS.ToEdge(expsec.Current());
          aBlender.Add(10.0, anEdge);
        }

        aBlender.Build();
        CheckError(!aBlender.IsDone(), "TestBFuseBlend: check blender done status");
        TopoDS_Shape aResultRef = aResult;
        BB.Add(ref aResultRef, aBlender.Shape());
      }

      GProp_GProps G = new GProp_GProps();
      BRepGProp.SurfaceProperties(aResult, ref G);

      double aCompVal = 534772;
      CheckError(Math.Abs(G.Mass() - aCompVal) > 0.001 * aCompVal, "TestBFuseBlend: check result shape area");
    }

    /// <summary>
    /// TestBuildVol method calculates the volume of a transformed cylinder with fillets.
    /// </summary>
    private static void TestBuildVol()
    {
      TopoDS_Shape aCylinder = new BRepPrimAPI_MakeCylinder(50, 100, 90 * (Math.PI / 180.0)).Shape();

      gp_Trsf aTrsf = new gp_Trsf();
      aTrsf.SetRotation(new gp_Ax1(new gp_Pnt(0, 0, 0), new gp_Dir(0, 0, 1)), 270 * (Math.PI / 180.0));

      BRepBuilderAPI_Transform aBrepTrsf = new BRepBuilderAPI_Transform(aTrsf);
      aBrepTrsf.Perform(aCylinder);
      CheckError(!aBrepTrsf.IsDone(), "TestBuildVol: check transformation done");
      aCylinder = aBrepTrsf.Shape();

      TopExp_Explorer anExp = new TopExp_Explorer(aCylinder, TopAbs_ShapeEnum.TopAbs_EDGE);
      TopoDS_Edge anEdge = TopoDS.ToEdge(anExp.Current());

      BRepFilletAPI_MakeFillet aMakeFillet = new BRepFilletAPI_MakeFillet(aCylinder);

      TColgp_Array1OfPnt2d aUandR = new TColgp_Array1OfPnt2d(1, 3);
      aUandR.SetValue(1, new gp_Pnt2d(0, 10));
      aUandR.SetValue(2, new gp_Pnt2d(1, 20));
      aUandR.SetValue(3, new gp_Pnt2d(2, 10));
      aMakeFillet.Add(aUandR, anEdge);

      aMakeFillet.Build();
      CheckError(!aMakeFillet.IsDone(), "TestBuildVol: check fillet is done");
      TopoDS_Shape aResult = aMakeFillet.Shape();

      GProp_GProps G = new GProp_GProps();
      BRepGProp.SurfaceProperties(aResult, ref G);

      double aCompVal = 21188.6;
      CheckError(Math.Abs(G.Mass() - aCompVal) > 0.001 * aCompVal, "TestBFuseBlend: check result shape area");
    }

    /// <summary>
    /// TestBlendComplex method creates a complex shape by blending edges and adding fillets.
    /// </summary>
    private static void TestBlendComplex()
    {
      TopoDS_Vertex va = new BRepBuilderAPI_MakeVertex(new gp_Pnt(0, 0, 0)).Vertex();
      TopoDS_Vertex vb = new BRepBuilderAPI_MakeVertex(new gp_Pnt(8, 0, 0)).Vertex();
      TopoDS_Vertex vc = new BRepBuilderAPI_MakeVertex(new gp_Pnt(8, 4, 0)).Vertex();
      TopoDS_Vertex vd = new BRepBuilderAPI_MakeVertex(new gp_Pnt(4, 4, 0)).Vertex();
      TopoDS_Vertex ve = new BRepBuilderAPI_MakeVertex(new gp_Pnt(4, 8, 0)).Vertex();
      TopoDS_Vertex vf = new BRepBuilderAPI_MakeVertex(new gp_Pnt(0, 8, 0)).Vertex();

      TopoDS_Edge e1 = new BRepBuilderAPI_MakeEdge(va, vb).Edge();
      TopoDS_Edge e2 = new BRepBuilderAPI_MakeEdge(vb, vc).Edge();
      TopoDS_Edge e3 = new BRepBuilderAPI_MakeEdge(vc, vd).Edge();
      TopoDS_Edge e4 = new BRepBuilderAPI_MakeEdge(vd, ve).Edge();
      TopoDS_Edge e5 = new BRepBuilderAPI_MakeEdge(ve, vf).Edge();

      BRepBuilderAPI_MakeWire aMW = new BRepBuilderAPI_MakeWire();
      aMW.Add(e1);
      aMW.Add(e2);
      aMW.Add(e3);
      aMW.Add(e4);
      aMW.Add(e5);

      CheckError(!aMW.IsDone(), "TestBlendComplex: check make wire is done");
      TopoDS_Wire aWire = aMW.Wire();

      gp_Ax1 anAx = new gp_Ax1(new gp_Pnt(0, 0, 0), new gp_Dir(0, 1, 0));
      double anAngle = 360 * (Math.PI / 180.0);
      BRepPrimAPI_MakeRevol Revol = new BRepPrimAPI_MakeRevol(aWire, anAx, anAngle, false);

      CheckError(!Revol.IsDone(), "TestBlendComplex: check make revol is done");
      TopoDS_Shape aRevolRes = Revol.Shape();

      TopTools_SequenceOfShape aSequence = new TopTools_SequenceOfShape();
      TopExp_Explorer anExp = new TopExp_Explorer(aRevolRes, TopAbs_ShapeEnum.TopAbs_EDGE);
      for (; anExp.More(); anExp.Next())
      {
        aSequence.Append(anExp.Current());
      }

      BRepFilletAPI_MakeFillet aFillet = new BRepFilletAPI_MakeFillet(aRevolRes, ChFi3d_FilletShape.ChFi3d_Rational);
      aFillet.Add(1.5, TopoDS.ToEdge(aSequence.Value(3)));
      aFillet.Add(1.5, TopoDS.ToEdge(aSequence.Value(4)));

      aFillet.Build();
      CheckError(!aFillet.IsDone(), "TestBlendComplex: check build fillet is done");
      TopoDS_Shape aResult = aFillet.Shape();

      GProp_GProps G = new GProp_GProps();
      BRepGProp.SurfaceProperties(aResult, ref G);

      double aCompVal = 671.356;
      CheckError(Math.Abs(G.Mass() - aCompVal) > 0.01 * aCompVal, "TestBlendComplex: check result shape area");
    }

    /// <summary>
    /// TestBlendSimple method creates a simple shape by adding fillets to a box.
    /// </summary>
    private static void TestBlendSimple()
    {
      TopoDS_Shape aBox = new BRepPrimAPI_MakeBox(100, 100, 100).Shape();

      TopTools_SequenceOfShape aSequence = new TopTools_SequenceOfShape();
      TopExp_Explorer anExp = new TopExp_Explorer(aBox, TopAbs_ShapeEnum.TopAbs_EDGE);
      for (; anExp.More(); anExp.Next())
      {
        aSequence.Append(anExp.Current());
      }

      BRepFilletAPI_MakeFillet aFillet = new BRepFilletAPI_MakeFillet(aBox, ChFi3d_FilletShape.ChFi3d_Rational);
      aFillet.Add(10, TopoDS.ToEdge(aSequence.Value(5)));
      aFillet.Build();

      CheckError(!aFillet.IsDone(), "TestBlendSimple: check build fillet is done");
      TopoDS_Shape aResult = aFillet.Shape();

      GProp_GProps G = new GProp_GProps();
      BRepGProp.SurfaceProperties(aResult, ref G);

      double aCompVal = 59527.9;
      CheckError(Math.Abs(G.Mass() - aCompVal) > 0.001 * aCompVal, "TestBlendSimple: check result shape area");
    }

    /// <summary>
    /// TestBCommonSimple method performs a common operation between a sphere and a box.
    /// </summary>
    private static void TestBCommonSimple()
    {
      TopoDS_Shape aSphere = new BRepPrimAPI_MakeSphere(1.0).Shape();
      TopoDS_Shape aBox = new BRepPrimAPI_MakeBox(100, 100, 100).Shape();

      NCollection_BaseAllocator anAL = NCollection_BaseAllocator.CommonBaseAllocator();
      BOPAlgo_BOP aBOP = new BOPAlgo_BOP(anAL);
      aBOP.AddArgument(aSphere);
      aBOP.AddTool(aBox);
      aBOP.SetOperation(BOPAlgo_Operation.BOPAlgo_COMMON);

      aBOP.Perform();
      CheckError(aBOP.HasErrors(), "TestBCommonSimple: check that BOP algo does not have errors");

      TopoDS_Shape aRes = aBOP.Shape();
      CheckError(aRes.IsNull(), "TestBCommonSimple: check that result shape is not null");

      GProp_GProps G = new GProp_GProps();
      BRepGProp.SurfaceProperties(aRes, ref G);

      double aCompVal = 3.92699;
      CheckError(Math.Abs(G.Mass() - aCompVal) > 0.001 * aCompVal, "TestBCommonSimple: check result shape area");
    }

    /// <summary>
    /// TestBCutSimple method performs a cut operation between a sphere and a box.
    /// </summary>
    private static void TestBCutSimple()
    {
      TopoDS_Shape aSphere = new BRepPrimAPI_MakeSphere(1.0).Shape();
      TopoDS_Shape aBox = new BRepPrimAPI_MakeBox(1.0, 1.0, 1.0).Shape();

      NCollection_BaseAllocator anAL = NCollection_BaseAllocator.CommonBaseAllocator();
      BOPAlgo_BOP aBOP = new BOPAlgo_BOP(anAL);
      aBOP.AddArgument(aSphere);
      aBOP.AddTool(aBox);
      aBOP.SetOperation(BOPAlgo_Operation.BOPAlgo_CUT);

      aBOP.Perform();
      CheckError(aBOP.HasErrors(), "TestBCutSimple: check that BOP algo does not have errors");

      TopoDS_Shape aRes = aBOP.Shape();
      CheckError(aRes.IsNull(), "TestBCutSimple: check that result shape is not null");

      GProp_GProps G = new GProp_GProps();
      BRepGProp.SurfaceProperties(aRes, ref G);

      double aCompVal = 13.3518;
      CheckError(Math.Abs(G.Mass() - aCompVal) > 0.001 * aCompVal, "TestBCutSimple: check result shape area");
    }

    /// <summary>
    /// TestBopSection method performs a section operation between a cylinder and a prism.
    /// </summary>
    private static void TestBopSection()
    {
      TopoDS_Shape aCylinder = new BRepPrimAPI_MakeCylinder(1.0, 4.0).Shape();

      TopoDS_Vertex va = new BRepBuilderAPI_MakeVertex(new gp_Pnt(0, -1, 0)).Vertex();
      TopoDS_Vertex vb = new BRepBuilderAPI_MakeVertex(new gp_Pnt(0, 1, 0)).Vertex();
      TopoDS_Vertex vc = new BRepBuilderAPI_MakeVertex(new gp_Pnt(0, 1, 2)).Vertex();
      TopoDS_Vertex vd = new BRepBuilderAPI_MakeVertex(new gp_Pnt(0, -1, 2)).Vertex();

      TopoDS_Edge e1 = new BRepBuilderAPI_MakeEdge(va, vb).Edge();
      TopoDS_Edge e2 = new BRepBuilderAPI_MakeEdge(vb, vc).Edge();
      TopoDS_Edge e3 = new BRepBuilderAPI_MakeEdge(vc, vd).Edge();
      TopoDS_Edge e4 = new BRepBuilderAPI_MakeEdge(vd, va).Edge();

      BRepBuilderAPI_MakeWire aMW = new BRepBuilderAPI_MakeWire();
      aMW.Add(e1);
      aMW.Add(e2);
      aMW.Add(e3);
      aMW.Add(e4);

      CheckError(!aMW.IsDone(), "TestBopSection: check make wire is done");
      TopoDS_Wire aWire = aMW.Wire();

      BRepBuilderAPI_MakeFace aMF = new BRepBuilderAPI_MakeFace(aWire, true);
      CheckError(aMF.Error() != BRepBuilderAPI_FaceError.BRepBuilderAPI_FaceDone,
          "TestBopSection: check that face is made without errors");
      TopoDS_Shape aFace = aMF.Face();

      BRepPrimAPI_MakePrism aMKPrism = new BRepPrimAPI_MakePrism(aFace, new gp_Vec(1, 0, 0), false);
      CheckError(!aMKPrism.IsDone(), "TestBopSection: check make prism is done");
      TopoDS_Shape aPrism = aMKPrism.Shape();

      TopTools_ListOfShape aLC = new TopTools_ListOfShape();
      aLC.Append(aPrism);
      aLC.Append(aCylinder);

      NCollection_BaseAllocator anAL = NCollection_BaseAllocator.CommonBaseAllocator();
      BOPAlgo_PaveFiller aPF = new BOPAlgo_PaveFiller(anAL);
      aPF.SetArguments(aLC);
      aPF.Perform();

      CheckError(aPF.HasErrors(), "TestBopSection: check PaveFiller has been done");

      BOPAlgo_Section aBOP = new BOPAlgo_Section();
      aBOP.AddArgument(aPrism);
      aBOP.AddArgument(aCylinder);
      aBOP.PerformWithFiller(aPF);
      CheckError(aBOP.HasErrors(), "TestBopSection: check BOPAlgo_Section has not errors");

      TopoDS_Shape aRes = aBOP.Shape();
      CheckError(aRes.IsNull(), "TestBopSection: check that result shape is not null");

      GProp_GProps G = new GProp_GProps();
      BRepGProp.LinearProperties(aRes, ref G);

      double aCompVal = 14.2832;
      CheckError(Math.Abs(G.Mass() - aCompVal) > 0.001 * aCompVal, "TestBopSection: check result length");
    }

    /// <summary>
    /// Boolean operations: keep desired cells and boundaries in the result
    /// </summary>
    private static void TestBooleanCells()
    {
      TopoDS_Shape aBox = new BRepPrimAPI_MakeBox(10, 10, 10).Shape();
      TopoDS_Shape aSphere = new BRepPrimAPI_MakeSphere(12).Shape();
      TopoDS_Shape aCylinder = new BRepPrimAPI_MakeCylinder(10, 20).Shape();
      TopoDS_Shape aCone = new BRepPrimAPI_MakeCone(10, 0, 30).Shape();

      TopTools_ListOfShape aLS = new TopTools_ListOfShape();
      aLS.Append(aBox);
      aLS.Append(aSphere);
      aLS.Append(aCylinder);
      aLS.Append(aCone);

      BOPAlgo_PaveFiller aPF = new BOPAlgo_PaveFiller(NCollection_BaseAllocator.CommonBaseAllocator());
      aPF.SetArguments(aLS);
      aPF.Perform();
      CheckError(aPF.HasErrors(), "TestBooleanCells: check that BOPAlgo_PaveFiller has not errors");

      BOPAlgo_CellsBuilder aCBuilder = new BOPAlgo_CellsBuilder(NCollection_BaseAllocator.CommonBaseAllocator());
      aCBuilder.AddArgument(aBox);
      aCBuilder.AddArgument(aSphere);
      aCBuilder.AddArgument(aCylinder);
      aCBuilder.AddArgument(aCone);

      aCBuilder.PerformWithFiller(aPF);
      CheckError(aCBuilder.HasErrors(), "TestBooleanCells: check that BOPAlgo_CellsBuilder has not errors");

      TopoDS_Shape aRes = aCBuilder.GetAllParts();
      CheckError(aRes.IsNull(), "TestBooleanCells: check that result shape is not null");

      GProp_GProps G = new GProp_GProps();
      BRepGProp.SurfaceProperties(aRes, ref G);

      double aCompVal = 7729.72;
      CheckError(Math.Abs(G.Mass() - aCompVal) > 0.001 * aCompVal, "TestBooleanCells: check result length");
    }

    /// <summary>
    /// Test 2D Bezier curve creation and length calculation.
    /// </summary>
    private static void Test2dBezierCurve()
    {
      TColgp_Array1OfPnt2d poles = new TColgp_Array1OfPnt2d(1, 8);
      poles.SetValue(1, new gp_Pnt2d(0, 0));
      poles.SetValue(2, new gp_Pnt2d(0, 1));
      poles.SetValue(3, new gp_Pnt2d(-2, 1));
      poles.SetValue(4, new gp_Pnt2d(-2, -3));
      poles.SetValue(5, new gp_Pnt2d(4, -3));
      poles.SetValue(6, new gp_Pnt2d(4, 5));
      poles.SetValue(7, new gp_Pnt2d(-6, 5));
      poles.SetValue(8, new gp_Pnt2d(-6, -4));

      Geom2d_BezierCurve aCurve = new Geom2d_BezierCurve(poles);
      aCurve.Reverse();

      double aTol = Precision.Confusion();
      Geom2dAdaptor_Curve AC = new Geom2dAdaptor_Curve(aCurve);
      double aLen = GCPnts_AbscissaPoint.Length(AC, aTol);

      double aCompVal = 14.9099636989139;
      CheckError(Math.Abs(aLen - aCompVal) > aTol, "Test2dBezierCurve: check result length");
    }

    /// <summary>
    /// Test 2D B-spline curve creation and length calculation.
    /// </summary>
    private static void Test2dBsplineCurve()
    {
      TColStd_Array1OfReal knots = new TColStd_Array1OfReal(1, 2);
      TColStd_Array1OfInteger mults = new TColStd_Array1OfInteger(1, 2);
      knots.SetValue(1, 0);
      mults.SetValue(1, 5);
      knots.SetValue(2, 1);
      mults.SetValue(2, 5);

      TColgp_Array1OfPnt2d poles = new TColgp_Array1OfPnt2d(1, 5);
      TColStd_Array1OfReal weights = new TColStd_Array1OfReal(1, 5);

      poles.SetValue(1, new gp_Pnt2d(-0.5, -0.5));
      poles.SetValue(2, new gp_Pnt2d(-0.25, 0.5));
      poles.SetValue(3, new gp_Pnt2d(0.0, -0.5));
      poles.SetValue(4, new gp_Pnt2d(0.25, -0.5));
      poles.SetValue(5, new gp_Pnt2d(0.5, -0.5));

      weights.SetValue(1, 1);
      weights.SetValue(2, 1);
      weights.SetValue(3, 1);
      weights.SetValue(4, 1);
      weights.SetValue(5, 1);

      Geom2d_BSplineCurve aCurve = new Geom2d_BSplineCurve(poles, weights, knots, mults, 4, false);
      aCurve.IncreaseDegree(8);

      double aTol = Precision.Confusion();
      Geom2dAdaptor_Curve AC = new Geom2dAdaptor_Curve(aCurve);
      double aLen = GCPnts_AbscissaPoint.Length(AC, aTol);

      double aCompVal = 1.4087044221398224;
      CheckError(Math.Abs(aLen - aCompVal) > aTol, "Test2dBsplineCurve: check result length");
    }

    /// <summary>
    /// Test 2D polygon properties calculation.
    /// </summary>
    private static void Test2dPolygon()
    {
      TColgp_Array1OfPnt2d aNodes = new TColgp_Array1OfPnt2d(1, 3);
      aNodes.SetValue(1, new gp_Pnt2d(0, 0));
      aNodes.SetValue(2, new gp_Pnt2d(1, 0));
      aNodes.SetValue(3, new gp_Pnt2d(0, 1));

      Poly_Polygon2D aPolygon2d = new Poly_Polygon2D(aNodes);

      double anArea = 0.0;
      double aPerimeter = 0.0;
      Poly.PolygonProperties(aPolygon2d.Nodes(), ref anArea, ref aPerimeter);

      double aCompArea = 0.5;
      CheckError(Math.Abs(anArea - aCompArea) > Precision.Confusion(), "Test2dPolygon: check area");

      double aCompPerimeter = 3.41421356237309;
      CheckError(Math.Abs(aPerimeter - aCompPerimeter) > Precision.Confusion(), "Test2dPolygon: check perimeter");
    }

    /// <summary>
    /// This method tests the functionality of finding circles tangent to two other circles and passing through a given point in 2D space.
    /// </summary>
    private static void TestCirc2d3Tan()
    {
      Geom2d_Circle aCirc1 = new Geom2d_Circle(new gp_Ax22d(new gp_Pnt2d(0, 0), new gp_Dir2d(1, 0)), 10);
      Geom2d_Circle aCirc2 = new Geom2d_Circle(new gp_Ax22d(new gp_Pnt2d(30, 0), new gp_Dir2d(1, 0)), 20);
      gp_Pnt2d aPoint = new gp_Pnt2d(10, 10);

      double aTolerance = Precision.Confusion();

      Geom2dAdaptor_Curve anAdaptorCurve1 = new Geom2dAdaptor_Curve(aCirc1);
      Geom2dAdaptor_Curve anAdaptorCurve2 = new Geom2dAdaptor_Curve(aCirc2);

      GccEnt_QualifiedCirc aQualifiedCircle1 = new GccEnt_QualifiedCirc(aCirc1.Circ2d(), GccEnt_Position.GccEnt_unqualified);
      GccEnt_QualifiedCirc aQualifiedCircle2 = new GccEnt_QualifiedCirc(aCirc2.Circ2d(), GccEnt_Position.GccEnt_unqualified);
      GccAna_Circ2d3Tan aCircBuilder = new GccAna_Circ2d3Tan(aQualifiedCircle1, aQualifiedCircle2, aPoint, aTolerance);

      CheckError(aCircBuilder.NbSolutions() != 2, "TestCirc2d3Tan: test number of solutions");

      Geom2d_Circle aSolution1 = new Geom2d_Circle(aCircBuilder.ThisSolution(1));
      Geom2d_Circle aSolution2 = new Geom2d_Circle(aCircBuilder.ThisSolution(2));

      Geom2dAdaptor_Curve AC = new Geom2dAdaptor_Curve(aSolution1);
      double aLen = GCPnts_AbscissaPoint.Length(AC, aTolerance);

      double aCompVal = 13.802267767659149;
      CheckError(Math.Abs(aLen - aCompVal) > aTolerance, "TestCirc2d3Tan: check first solution");

      AC = new Geom2dAdaptor_Curve(aSolution2);
      aLen = GCPnts_AbscissaPoint.Length(AC, aTolerance);

      aCompVal = 80.445511840034683;
      CheckError(Math.Abs(aLen - aCompVal) > aTolerance, "TestCirc2d3Tan: check second solution");
    }

    /// <summary>
    /// This method tests the functionality of creating and checking properties of an ellipse.
    /// </summary>
    private static void TestEllipse()
    {
      Geom_Curve anEllipse = new Geom_Ellipse(new gp_Ax2(gp.Origin(), gp.DZ()), 2, 1);
      Geom_Curve aTrimmed = new Geom_TrimmedCurve(anEllipse, 0, Math.PI, true);

      double aTolerance = Precision.Confusion();
      GeomAdaptor_Curve AC = new GeomAdaptor_Curve(aTrimmed);
      double aLen = GCPnts_AbscissaPoint.Length(AC, aTolerance);

      double aCompVal = 4.8442241102738386;
      CheckError(Math.Abs(aLen - aCompVal) > aTolerance, "TestEllipse: check trimmed curve length");
    }

    /// <summary>
    /// Test the functionality of creating and checking properties of a hyperbola.
    /// </summary>
    private static void TestHyperbola()
    {
      Geom_Curve aHyper = new Geom_Hyperbola(new gp_Ax2(gp.Origin(), gp.DZ()), 2, 1);
      Geom_Curve aTrimmed = new Geom_TrimmedCurve(aHyper, -1, 1, true);

      Convert_ParameterisationType Parameterisation = Convert_ParameterisationType.Convert_TgtThetaOver2;
      Geom_Curve aGC = GeomConvert.CurveToBSplineCurve(aTrimmed, Parameterisation);

      double aTolerance = Precision.Confusion();
      GeomAdaptor_Curve AC = new GeomAdaptor_Curve(aGC);
      double aLen = GCPnts_AbscissaPoint.Length(AC, aTolerance);

      double aCompVal = 3.3078924645283738;
      CheckError(Math.Abs(aLen - aCompVal) > aTolerance, "TestHyperbola: check hyperbola length");
    }

    /// <summary>
    /// Test the functionality of creating and checking properties of a line in 2D space.
    /// </summary>
    private static void TestLine()
    {
      Geom2d_Curve aLine2d = new Geom2d_Line(new gp_Pnt2d(0, 0), new gp_Dir2d(1, 0));
      Geom2d_Curve aTrimmed = new Geom2d_TrimmedCurve(aLine2d, -1, 1, true);

      Convert_ParameterisationType Parameterisation = Convert_ParameterisationType.Convert_TgtThetaOver2;
      Geom2d_Curve aG2d = Geom2dConvert.CurveToBSplineCurve(aTrimmed, Parameterisation);

      double aTolerance = Precision.Confusion();
      Geom2dAdaptor_Curve AC = new Geom2dAdaptor_Curve(aG2d);
      double aLen = GCPnts_AbscissaPoint.Length(AC, aTolerance);

      double aCompVal = 2;
      CheckError(Math.Abs(aLen - aCompVal) > aTolerance, "TestLine: check line length");
    }

    /// <summary>
    /// Test the functionality of creating and checking properties of a parabola.
    /// </summary>
    private static void TestParabola()
    {
      Geom_Curve aParabola = new Geom_Parabola(new gp_Ax2(gp.Origin(), gp.DZ()), 2);
      Geom_Curve aTrimmed = new Geom_TrimmedCurve(aParabola, -1, 1, true);

      Geom_Curve aGS = GeomConvert.CurveToBSplineCurve(aTrimmed);

      double aTolerance = Precision.Confusion();
      GeomAdaptor_Curve AC = new GeomAdaptor_Curve(aGS);
      double aLen = GCPnts_AbscissaPoint.Length(AC, aTolerance);

      double aCompVal = 2.0206422525934427;
      CheckError(Math.Abs(aLen - aCompVal) > aTolerance, "TestParabola: check parabola length");
    }

    /// <summary>
    /// Test the functionality of projecting a point onto a 2D curve.
    /// </summary>
    private static void Test2dProjection()
    {
      Geom2d_Curve aCurve = new Geom2d_Line(new gp_Pnt2d(0, 0), new gp_Dir2d(0, 1));

      gp_Pnt2d aPnt = new gp_Pnt2d(0.0, 0.0001);
      Geom2dAPI_ProjectPointOnCurve aProj =
        new Geom2dAPI_ProjectPointOnCurve(aPnt, aCurve, aCurve.FirstParameter(), aCurve.LastParameter());

      CheckError(aProj.NbPoints() != 1, "Test2dProjection: check number of points");
    }

    /// <summary>
    /// Test the functionality of approximating a 2D curve passing through given points with a B-spline curve.
    /// </summary>
    private static void Test2dApprox()
    {
      TColgp_Array1OfPnt2d aPoints = new TColgp_Array1OfPnt2d(1, 5);
      aPoints.SetValue(1, new gp_Pnt2d(0, 0));
      aPoints.SetValue(2, new gp_Pnt2d(3, 4));
      aPoints.SetValue(3, new gp_Pnt2d(-1, 4));
      aPoints.SetValue(4, new gp_Pnt2d(-4, 0));
      aPoints.SetValue(5, new gp_Pnt2d(-4, -3));

      Geom2dAPI_PointsToBSpline anApprox = new Geom2dAPI_PointsToBSpline(aPoints, 3, 8, GeomAbs_Shape.GeomAbs_C2, 1e-6);
      CheckError(!anApprox.IsDone(), "Test2dApprox: check points to bspline is done");

      Geom2d_BSplineCurve aCurve = anApprox.Curve();

      double aTolerance = Precision.Confusion();
      Geom2dAdaptor_Curve AC = new Geom2dAdaptor_Curve(aCurve);
      double aLen = GCPnts_AbscissaPoint.Length(AC, aTolerance);

      double aCompVal = 18.723980878126035;
      CheckError(Math.Abs(aLen - aCompVal) > aTolerance, "Test2dApprox: check line length");
    }

    /// <summary>
    /// Test the functionality of creating a face using a surface of revolution and offsetting it.
    /// </summary>
    private static void TestMakeFace()
    {
      Geom_Curve aLine = new Geom_Line(gp.Origin(), gp.DZ());

      gp_Dir aDir = new gp_Dir(0, 0, 1);
      gp_Pnt aPnt = new gp_Pnt(0, 10, 0);
      Geom_SurfaceOfRevolution aRsLine = new Geom_SurfaceOfRevolution(aLine, new gp_Ax1(aPnt, aDir));

      Geom_OffsetSurface anOffset = new Geom_OffsetSurface(aRsLine, 5);

      bool mkface = true;
      BRepBuilderAPI_MakeFace aMF = new BRepBuilderAPI_MakeFace(anOffset, 0, 1, 10, 50, Precision.Confusion());
      aMF.Build();
      CheckError(!aMF.IsDone(), "TestMakeFace: check make face is done");

      TopoDS_Shape aRes = aMF.Shape();
      CheckError(aRes.IsNull(), "TestMakeFace: check that result shape is not null");
    }

    /// <summary>
    /// Test the functionality of creating a prism shape based on a base shape and a direction vector.
    /// </summary>
    private static void TestMakePrism()
    {
      TopoDS_Shape aBox = new BRepPrimAPI_MakeBox(new gp_Pnt(-0.5, -0.5, -0.5), 1.0, 1.0, 1.0).Shape();

      TopTools_ListOfShape aList = new TopTools_ListOfShape();
      TopExp_Explorer anExp = new TopExp_Explorer(aBox, TopAbs_ShapeEnum.TopAbs_FACE);

      TopoDS_Shape aBase = anExp.Current();

      gp_Vec V = new gp_Vec(1, 0, 0);
      BRepPrimAPI_MakePrism aPrism = new BRepPrimAPI_MakePrism(aBase, new gp_Dir(V), false);

      TopoDS_Shape aRes = aPrism.Shape();
      CheckError(aRes.IsNull(), "TestMakePrism: check that result shape is not null");
    }

    /// <summary>
    /// Test 2D bounding box calculation.
    /// </summary>
    private static void Test2dBoundingBox()
    {
      Bnd_Box2d aBoundingBox = new Bnd_Box2d();
      aBoundingBox.Add(new gp_Pnt2d(0, 0));
      aBoundingBox.Add(new gp_Pnt2d(1, 0));
      aBoundingBox.Add(new gp_Pnt2d(0, 1));

      double aXMin = Double.MaxValue, aYMin = Double.MaxValue;
      double aXMax = Double.MinValue, aYMax = Double.MinValue;
      aBoundingBox.Get(ref aXMin, ref aYMin, ref aXMax, ref aYMax);

      CheckError(Math.Abs(aXMin - 0.0) > Precision.Confusion(), "Test2dBoundingBox: check min X");
      CheckError(Math.Abs(aYMin - 0.0) > Precision.Confusion(), "Test2dBoundingBox: check min Y");
      CheckError(Math.Abs(aXMax - 1.0) > Precision.Confusion(), "Test2dBoundingBox: check max X");
      CheckError(Math.Abs(aYMax - 1.0) > Precision.Confusion(), "Test2dBoundingBox: check max Y");
    }

    /// <summary>
    /// Test 3D point transformation.
    /// </summary>
    private static void Test3dPointTransformation()
    {
        gp_Pnt aPoint = new gp_Pnt(1, 1, 1);
        gp_Trsf aTransformation = new gp_Trsf();
        aTransformation.SetTranslation(new gp_Vec(1, 2, 3));

        gp_Pnt aTransformedPoint = aPoint.Transformed(aTransformation);

        CheckError(Math.Abs(aTransformedPoint.X() - 2.0) > Precision.Confusion(), "Test3dPointTransformation: check X");
        CheckError(Math.Abs(aTransformedPoint.Y() - 3.0) > Precision.Confusion(), "Test3dPointTransformation: check Y");
        CheckError(Math.Abs(aTransformedPoint.Z() - 4.0) > Precision.Confusion(), "Test3dPointTransformation: check Z");
    }

    /// <summary>
    /// Test 3D line creation and distance calculation.
    /// </summary>
    private static void Test3dLineDistance()
    {
        gp_Lin aLine = new gp_Lin(new gp_Pnt(0, 0, 0), new gp_Dir(1, 0, 0));
        gp_Pnt aPoint = new gp_Pnt(0, 1, 0);

        double aDistance = aLine.Distance(aPoint);

        CheckError(Math.Abs(aDistance - 1.0) > Precision.Confusion(), "Test3dLineDistance: check distance");
    }

    /// <summary>
    /// Test 3D vector normalization.
    /// </summary>
    private static void Test3dVectorNormalization()
    {
        gp_Vec aVector = new gp_Vec(3, 4, 0);
        aVector.Normalize();

        CheckError(Math.Abs(aVector.Magnitude() - 1.0) > Precision.Confusion(), "Test3dVectorNormalization: check magnitude");
    }

    /// <summary>
    /// Test 3D bounding box calculation.
    /// </summary>
    private static void Test3dBoundingBox()
    {
        Bnd_Box aBoundingBox = new Bnd_Box();
        aBoundingBox.Add(new gp_Pnt(0, 0, 0));
        aBoundingBox.Add(new gp_Pnt(1, 1, 1));

        gp_Pnt aMin = aBoundingBox.CornerMin();
        gp_Pnt aMax = aBoundingBox.CornerMax();

        CheckError(Math.Abs(aMin.X() - 0.0) > Precision.Confusion(), "Test3dBoundingBox: check min X");
        CheckError(Math.Abs(aMin.Y() - 0.0) > Precision.Confusion(), "Test3dBoundingBox: check min Y");
        CheckError(Math.Abs(aMin.Z() - 0.0) > Precision.Confusion(), "Test3dBoundingBox: check min Z");
        CheckError(Math.Abs(aMax.X() - 1.0) > Precision.Confusion(), "Test3dBoundingBox: check max X");
        CheckError(Math.Abs(aMax.Y() - 1.0) > Precision.Confusion(), "Test3dBoundingBox: check max Y");
        CheckError(Math.Abs(aMax.Z() - 1.0) > Precision.Confusion(), "Test3dBoundingBox: check max Z");
    }

    /// <summary>
    /// Test exporting a box shape to a BREP file.
    /// </summary>
    private static void TestExportBoxToBREP()
    {
      BRepPrimAPI_MakeBox boxMaker = new BRepPrimAPI_MakeBox(10, 20, 30);
      TopoDS_Shape box = boxMaker.Shape();

      string filePath = "box.brep";
      BRepTools.Write(box, filePath);

      CheckError(!File.Exists(filePath), "TestExportBoxToBREP: BREP file was not created");

      System.IO.File.Delete(filePath);
    }

    /// <summary>
    /// Test exporting a sphere shape to a STEP file.
    /// </summary>
    private static void TestExportSphereToSTEP()
    {
      BRepPrimAPI_MakeSphere sphereMaker = new BRepPrimAPI_MakeSphere(15);
      TopoDS_Shape sphere = sphereMaker.Shape();

      string filePath = "sphere.step";
      STEPControl_Writer stepWriter = new STEPControl_Writer();
      stepWriter.Transfer(sphere, STEPControl_StepModelType.STEPControl_AsIs);
      stepWriter.Write(filePath);

      CheckError(!File.Exists(filePath), "TestExportSphereToSTEP: STEP file was not created");

      System.IO.File.Delete(filePath);
    }

    /// <summary>
    /// Test exporting a cylinder shape to a BREP file and reloading it.
    /// </summary>
    private static void TestExportAndReloadCylinderBREP()
    {
      BRepPrimAPI_MakeCylinder cylinderMaker = new BRepPrimAPI_MakeCylinder(10, 50);
      TopoDS_Shape cylinder = cylinderMaker.Shape();

      string filePath = "cylinder.brep";
      BRepTools.Write(cylinder, filePath);

      CheckError(!File.Exists(filePath), "TestExportAndReloadCylinderBREP: BREP file was not created");

      TopoDS_Shape reloadedCylinder = new TopoDS_Shape();
      BRep_Builder builder = new BRep_Builder();
      BRepTools.Read(ref reloadedCylinder, filePath, builder);

      CheckError(reloadedCylinder.IsNull(), "TestExportAndReloadCylinderBREP: Reloaded shape is null");

      System.IO.File.Delete(filePath);
    }

    /// <summary>
    /// Test exporting a cone shape to a STEP file and verifying its size.
    /// </summary>
    private static void TestExportConeToSTEP()
    {
      BRepPrimAPI_MakeCone coneMaker = new BRepPrimAPI_MakeCone(10, 5, 30);
      TopoDS_Shape cone = coneMaker.Shape();

      string filePath = "cone.step";
      STEPControl_Writer stepWriter = new STEPControl_Writer();
      stepWriter.Transfer(cone, STEPControl_StepModelType.STEPControl_AsIs);
      stepWriter.Write(filePath);

      CheckError(!File.Exists(filePath), "TestExportConeToSTEP: STEP file was not created");

      System.IO.File.Delete(filePath);
    }

    /// <summary>
    /// Test exporting a torus shape to a BREP file and verifying its reload.
    /// </summary>
    private static void TestExportAndReloadTorusBREP()
    {
      BRepPrimAPI_MakeTorus torusMaker = new BRepPrimAPI_MakeTorus(20, 5);
      TopoDS_Shape torus = torusMaker.Shape();

      string filePath = "torus.brep";
      BRepTools.Write(torus, filePath);

      CheckError(!File.Exists(filePath), "TestExportAndReloadTorusBREP: BREP file was not created");

      TopoDS_Shape reloadedTorus = new TopoDS_Shape();
      BRep_Builder builder = new BRep_Builder();
      BRepTools.Read(ref reloadedTorus, filePath, builder);

      CheckError(reloadedTorus.IsNull(), "TestExportAndReloadTorusBREP: Reloaded shape is null");

      System.IO.File.Delete(filePath);
    }

    /// <summary>
    /// Test creating an AIS_Shape and setting its color.
    /// </summary>
    private static void TestAISShapeColor()
    {
      TopoDS_Shape box = new BRepPrimAPI_MakeBox(new gp_Pnt(0, 0, 0), new gp_Pnt(10, 10, 10)).Shape();

      AIS_Shape aisShape = new AIS_Shape(box);

      Quantity_Color color = new Quantity_Color(Quantity_NameOfColor.Quantity_NOC_RED);
      aisShape.SetColor(color);

      CheckError(!aisShape.HasColor(), "TestAISShapeColor: AIS_Shape should have a color.");
      Quantity_Color resColor = new Quantity_Color();
      aisShape.Color(ref resColor);
      CheckError(resColor.IsDifferent(color), "TestAISShapeColor: AIS_Shape color mismatch.");
    }

    /// <summary>
    /// Test setting transparency for an AIS_Shape.
    /// </summary>
    private static void TestAISShapeTransparency()
    {
      TopoDS_Shape box = new BRepPrimAPI_MakeBox(new gp_Pnt(0, 0, 0), new gp_Pnt(10, 10, 10)).Shape();
      AIS_Shape aisShape = new AIS_Shape(box);

      aisShape.SetTransparency(0.5f);

      CheckError(Math.Abs(aisShape.Transparency() - 0.5f) > Precision.Confusion(), "TestAISShapeTransparency: Transparency mismatch.");
    }

    /// <summary>
    /// Test setting material for an AIS_Shape.
    /// </summary>
    private static void TestAISShapeMaterial()
    {
      TopoDS_Shape box = new BRepPrimAPI_MakeBox(new gp_Pnt(0, 0, 0), new gp_Pnt(10, 10, 10)).Shape();
      AIS_Shape aisShape = new AIS_Shape(box);

      Graphic3d_NameOfMaterial material = Graphic3d_NameOfMaterial.Graphic3d_NOM_GOLD;
      Graphic3d_MaterialAspect anAspect = new Graphic3d_MaterialAspect(material);
      aisShape.SetMaterial(anAspect);

      CheckError(aisShape.Material() != material, "TestAISShapeMaterial: Material mismatch.");
    }

    /// <summary>
    /// Test setting display mode for an AIS_Shape.
    /// </summary>
    private static void TestAISShapeDisplayMode()
    {
      TopoDS_Shape box = new BRepPrimAPI_MakeBox(new gp_Pnt(0, 0, 0), new gp_Pnt(10, 10, 10)).Shape();
      AIS_Shape aisShape = new AIS_Shape(box);

      int displayMode = 1; // Wireframe mode
      aisShape.SetDisplayMode(displayMode);

      CheckError(aisShape.DisplayMode() != displayMode, "TestAISShapeDisplayMode: Display mode mismatch.");
    }

    /// <summary>
    /// Test setting and verifying the width of edges in an AIS_Shape.
    /// </summary>
    private static void TestAISShapeEdgeWidth()
    {
      TopoDS_Shape box = new BRepPrimAPI_MakeBox(new gp_Pnt(0, 0, 0), new gp_Pnt(10, 10, 10)).Shape();
      AIS_Shape aisShape = new AIS_Shape(box);

      float edgeWidth = 2.5f;
      aisShape.SetWidth(edgeWidth);

      CheckError(Math.Abs(aisShape.Width() - edgeWidth) > Precision.Confusion(), "TestAISShapeEdgeWidth: Edge width mismatch.");
    }

    /// <summary>
    /// Test setting and verifying the shading aspect of an AIS_Shape.
    /// </summary>
    private static void TestAISShapeShadingAspect()
    {
      TopoDS_Shape box = new BRepPrimAPI_MakeBox(new gp_Pnt(0, 0, 0), new gp_Pnt(10, 10, 10)).Shape();
      AIS_Shape aisShape = new AIS_Shape(box);

      Prs3d_ShadingAspect shadingAspect = new Prs3d_ShadingAspect();
      shadingAspect.SetColor(new Quantity_Color(Quantity_NameOfColor.Quantity_NOC_GREEN));
      aisShape.Attributes().SetShadingAspect(shadingAspect);

      CheckError(aisShape.Attributes().ShadingAspect() == null, "TestAISShapeShadingAspect: Shading aspect should not be null.");
      CheckError(aisShape.Attributes().ShadingAspect().Aspect().Color().IsDifferent(shadingAspect.Aspect().Color()), "TestAISShapeShadingAspect: Shading color mismatch.");
    }

    /// <summary>
    /// Test setting and verifying the local transformation of an AIS_Shape.
    /// </summary>
    private static void TestAISShapeLocalTransformation()
    {
      TopoDS_Shape box = new BRepPrimAPI_MakeBox(new gp_Pnt(0, 0, 0), new gp_Pnt(10, 10, 10)).Shape();
      AIS_Shape aisShape = new AIS_Shape(box);

      gp_Trsf transformation = new gp_Trsf();
      transformation.SetTranslation(new gp_Vec(5, 5, 5));
      aisShape.SetLocalTransformation(transformation);

      CheckError(!aisShape.HasTransformation(), "TestAISShapeLocalTransformation: AIS_Shape should have a transformation.");
      CheckError(!aisShape.LocalTransformation().TranslationPart().IsEqual(transformation.TranslationPart(), Precision.Confusion()),
        "TestAISShapeLocalTransformation: Transformation mismatch.");
    }

    /// <summary>
    /// Test evaluating a point on an Adaptor3d_Curve.
    /// </summary>
    private static void TestAdaptor3dCurveEvaluation()
    {
      gp_Circ circle = new gp_Circ(new gp_Ax2(new gp_Pnt(0, 0, 0), new gp_Dir(0, 0, 1)), 10);
      Geom_Circle geomCircle = new Geom_Circle(circle);
      Adaptor3d_Curve adaptorCurve = new GeomAdaptor_Curve(geomCircle);

      double u = Math.PI / 2;
      gp_Pnt point = new gp_Pnt();
      adaptorCurve.D0(u, ref point);

      CheckError(Math.Abs(point.X() - 0) > Precision.Confusion(), "TestAdaptor3dCurveEvaluation: X coordinate mismatch.");
      CheckError(Math.Abs(point.Y() - 10) > Precision.Confusion(), "TestAdaptor3dCurveEvaluation: Y coordinate mismatch.");
      CheckError(Math.Abs(point.Z() - 0) > Precision.Confusion(), "TestAdaptor3dCurveEvaluation: Z coordinate mismatch.");
    }

    /// <summary>
    /// Test evaluating a normal vector on an Adaptor3d_Surface.
    /// </summary>
    private static void TestAdaptor3dSurfaceNormal()
    {
      gp_Pln plane = new gp_Pln(new gp_Ax3(new gp_Pnt(0, 0, 0), new gp_Dir(0, 0, 1)));
      Geom_Plane geomPlane = new Geom_Plane(plane);
      Adaptor3d_Surface adaptorSurface = new GeomAdaptor_Surface(geomPlane);

      double u = 0.5, v = 0.5;
      gp_Vec D1U = new gp_Vec();
      gp_Vec D1V = new gp_Vec();
      gp_Pnt point = new gp_Pnt();
      adaptorSurface.D1(u, v, ref point, ref D1U, ref D1V);

      CheckError(Math.Abs(D1V.X() - 0) > Precision.Confusion(), "TestAdaptor3dSurfaceNormal: X coordinate mismatch.");
      CheckError(Math.Abs(D1V.Y() - 1) > Precision.Confusion(), "TestAdaptor3dSurfaceNormal: Y coordinate mismatch.");
      CheckError(Math.Abs(D1V.Z() - 0) > Precision.Confusion(), "TestAdaptor3dSurfaceNormal: Z coordinate mismatch.");
    }

    /// <summary>
    /// Test evaluating a point on an Adaptor2d_Curve2d.
    /// </summary>
    private static void TestAdaptor2dCurve2dEvaluation()
    {
      gp_Circ2d circle2d = new gp_Circ2d(new gp_Ax2d(new gp_Pnt2d(0, 0), new gp_Dir2d(1, 0)), 10);
      Geom2d_Circle geomCircle2d = new Geom2d_Circle(circle2d);
      Adaptor2d_Curve2d adaptorCurve2d = new Geom2dAdaptor_Curve(geomCircle2d);

      double u = Math.PI / 2;
      gp_Pnt2d point = new gp_Pnt2d();
      adaptorCurve2d.D0(u, ref point);

      CheckError(Math.Abs(point.X() - 0) > Precision.Confusion(), "TestAdaptor2dCurve2dEvaluation: X coordinate mismatch.");
      CheckError(Math.Abs(point.Y() - 10) > Precision.Confusion(), "TestAdaptor2dCurve2dEvaluation: Y coordinate mismatch.");
    }

    /// <summary>
    /// Test evaluating the derivative of an Adaptor2d_Curve2d.
    /// </summary>
    private static void TestAdaptor2dCurve2dDerivative()
    {
      gp_Circ2d circle2d = new gp_Circ2d(new gp_Ax2d(new gp_Pnt2d(0, 0), new gp_Dir2d(1, 0)), 10);
      Geom2d_Circle geomCircle2d = new Geom2d_Circle(circle2d);
      Adaptor2d_Curve2d adaptorCurve2d = new Geom2dAdaptor_Curve(geomCircle2d);

      double u = Math.PI / 2;
      gp_Vec2d derivative = new gp_Vec2d();
      gp_Pnt2d point = new gp_Pnt2d();
      adaptorCurve2d.D1(u, ref point, ref derivative);

      CheckError(Math.Abs(derivative.X() - (-10)) > Precision.Confusion(), "TestAdaptor2dCurve2dDerivative: X derivative mismatch.");
      CheckError(Math.Abs(derivative.Y() - 0) > Precision.Confusion(), "TestAdaptor2dCurve2dDerivative: Y derivative mismatch.");
    }

    /// <summary>
    /// Test for Approx_Curve3d.
    /// </summary>
    public static void TestApproxCurve3d()
    {
      gp_Circ circle3d = new gp_Circ(new gp_Ax2(new gp_Pnt(0, 0, 0), new gp_Dir(0, 0, 1)), 10);
      Geom_Circle geomCircle3d = new Geom_Circle(circle3d);
      Approx_Curve3d approx =
        new Approx_Curve3d(new GeomAdaptor_Curve(geomCircle3d), 0.01, GeomAbs_Shape.GeomAbs_C2, 8, 100);
      CheckError(!approx.IsDone(), "TestApproxCurve3d: check approximation result.");
    }

    /// <summary>
    /// Test for IntAna_QuadQuadGeo
    /// </summary>
    public static void TestIntAna()
    {
      gp_Pln plane1 = new gp_Pln(new gp_Ax3(new gp_Pnt(0, 0, 0), new gp_Dir(0, 0, 1)));
      gp_Pln plane2 = new gp_Pln(new gp_Ax3(new gp_Pnt(0, 0, 1), new gp_Dir(0, 0, 1)));
      IntAna_QuadQuadGeo intersection =
        new IntAna_QuadQuadGeo(plane1, plane2, Precision.Angular(), Precision.Confusion());
      CheckError(!intersection.IsDone(), "TestIntAna: check intersection result.");
    }

    /// <summary>
    /// Test for IntCurvesFace_ShapeIntersector
    /// </summary>
    public static void TestIntCurvesFace()
    {
      gp_Pln plane = new gp_Pln(new gp_Ax3(new gp_Pnt(0, 0, 0), new gp_Dir(0, 0, 1)));
      Geom_Plane geomPlane = new Geom_Plane(plane);
      BRepBuilderAPI_MakeFace aMF = new BRepBuilderAPI_MakeFace(geomPlane, 0, 1, 0, 1, Precision.Confusion());
      gp_Lin line = new gp_Lin(new gp_Pnt(0, 0, -1), new gp_Dir(0, 0, 1));
      GeomAdaptor_Curve curve = new GeomAdaptor_Curve(new Geom_Line(line));
      IntCurvesFace_ShapeIntersector intersector = new IntCurvesFace_ShapeIntersector();
      intersector.Load(aMF.Shape(), 1e-6);
      intersector.Perform(curve, -10, 10);
      CheckError(intersector.NbPnt() == 0, "TestIntCurvesFace: check intersection result.");
    }

    /// <summary>
    /// Test for IntRes2d_IntersectionPoint
    /// </summary>
    public static void TestIntRes2d()
    {
      gp_Pnt2d point = new gp_Pnt2d(1, 1);
      IntRes2d_IntersectionPoint intersectionPoint =
        new IntRes2d_IntersectionPoint(point, 0.5, 1.0, new IntRes2d_Transition(), new IntRes2d_Transition(), false);
      CheckError(intersectionPoint.ParamOnFirst() != 0.5, "TestIntRes2d: check intersection result.");
    }

    /// <summary>
    /// Test checking the validity of a BRep shape.
    /// </summary>
    private static void TestBRepCheckShape()
    {
      TopoDS_Shape shape = new BRepPrimAPI_MakeCylinder(50, 100, 90 * (Math.PI / 180.0)).Shape();
      BRepCheck_Analyzer analyzer = new BRepCheck_Analyzer(shape);
      CheckError(!analyzer.IsValid(), "TestBRepCheckShape: check shape is valid.");
    }

    /// <summary>
    /// Test classifying a point in relation to a BRep shape.
    /// </summary>
    private static void TestBRepClass3dPointInShape()
    {
      TopoDS_Shape shape = new BRepPrimAPI_MakeBox(new gp_Pnt(-5, -5, -5), 10, 10, 10).Shape();
      gp_Pnt point = new gp_Pnt(0, 0, 0);
      BRepClass3d_SolidClassifier classifier = new BRepClass3d_SolidClassifier(shape, point, Precision.Confusion());
      CheckError(classifier.State() != TopAbs_State.TopAbs_IN, "TestBRepClass3dPointInShape: check that point inside the shape.");
    }

    /// <summary>
    /// Test computing extrema between two shapes.
    /// </summary>
    private static void TestBRepExtremaDistShapeShape()
    {
      TopoDS_Shape shape1 = new BRepBuilderAPI_MakeEdge(new gp_Circ(new gp_Ax2(), 10)).Edge();
      TopoDS_Shape shape2 = new BRepBuilderAPI_MakeEdge(new gp_Circ(new gp_Ax2(), 5)).Edge();
      BRepExtrema_DistShapeShape extrema = new BRepExtrema_DistShapeShape(shape1, shape2);
      extrema.Perform();
      CheckError(!extrema.IsDone(), "TestBRepExtremaDistShapeShape: chek extrema computation is not failed.");
    }

    /// <summary>
    /// Test filling a surface with BRepFill.
    /// </summary>
    private static void TestBRepFillSurface()
    {
      TopoDS_Edge edge = new BRepBuilderAPI_MakeEdge(new gp_Circ(new gp_Ax2(), 10)).Edge();
      BRepFill_Filling filling = new BRepFill_Filling();
      filling.Add(edge, GeomAbs_Shape.GeomAbs_C0);
      filling.Build();
      CheckError(!filling.IsDone(), "TestBRepFillSurface: check surface filling.");
    }

    /// <summary>
    /// Test creating and using a Select3D_SensitiveSegment.
    /// </summary>
    private static void TestSelect3DSensitiveSegment()
    {
      gp_Pnt p1 = new gp_Pnt(0, 0, 0);
      gp_Pnt p2 = new gp_Pnt(1, 1, 1);
      SelectMgr_EntityOwner owner = new SelectMgr_EntityOwner();
      Select3D_SensitiveSegment segment = new Select3D_SensitiveSegment(owner, p1, p2);
      CheckError(segment.StartPoint().Distance(segment.EndPoint()) <= 0, "TestSelect3DSensitiveSegment: check segment length.");
    }

    /// <summary>
    /// Test creating a SelectBasics_PickResult and checking its state.
    /// </summary>
    private static void TestSelectBasicsPickResult()
    {
      SelectBasics_PickResult pickResult = new SelectBasics_PickResult();
      pickResult.SetDepth(0.5);
      CheckError(Math.Abs(pickResult.Depth() - 0.5) > Precision.Confusion(), "TestSelectBasicsPickResult: Depth is not mismatch.");
    }

    /// <summary>
    /// Test managing a selection manager with SelectMgr_Selection.
    /// </summary>
    private static void TestSelectMgrSelection()
    {
      SelectMgr_Selection selection = new SelectMgr_Selection();
      CheckError(!selection.IsEmpty(), "TestSelectMgrSelection: Selection should be empty initially.");
    }

    /// <summary>
    /// Test adding and retrieving shader variables in ShaderVariableList.
    /// </summary>
    private static void TestShaderVariableList()
    {
      ShaderVariableList variableList = new ShaderVariableList();
      ShaderVariable aVar = new ShaderVariable(new TCollection_AsciiString("TestVariable"), 1);
      variableList.Append(aVar);
      CheckError(variableList.Size() == 0, "TestShaderVariableList: Check that list is not emty.");
    }

    /// <summary>
    /// Test analyzing a shape with ShapeAnalysis_Surface.
    /// </summary>
    private static void TestShapeAnalysisSurface()
    {
      Geom_Surface surface = new Geom_Plane(new gp_Pln());
      ShapeAnalysis_Surface analysis = new ShapeAnalysis_Surface(surface);
      gp_Pnt point = analysis.Value(0.5, 0.5);
      CheckError(point.IsEqual(new gp_Pnt(), Precision.Confusion()), "TestShapeAnalysisSurface: check point analysis is not failed.");
    }

    /// <summary>
    /// Test creating and using a TShort_HArray1OfShortReal.
    /// </summary>
    private static void TestTShortArray()
    {
      TShort_HArray1OfShortReal array = new TShort_HArray1OfShortReal(1, 5);
      array.SetValue(1, 3.14f);
      CheckError(Math.Abs(array.Value(1) - 3.14f) > Precision.Confusion(), "TestTShortArray: check array value mismatch.");
    }

    /// <summary>
    /// Test converting units using Units_UnitsSystem.
    /// </summary>
    private static void TestUnitsConversion()
    {
      Units_UnitsSystem unitsSystem = new Units_UnitsSystem();
      double valueInMeters = unitsSystem.ConvertUserSystemValueToSI("m", 100);
      CheckError(Math.Abs(valueInMeters - 100) > Precision.Confusion(), "TestUnitsConversion: Unit conversion failed.");
    }

    /// <summary>
    /// Test retrieving a unit from UnitsAPI.
    /// </summary>
    private static void TestUnitsAPI()
    {
      string unitName = UnitsAPI.LocalSystem().ToString();
      CheckError(string.IsNullOrEmpty(unitName), "TestUnitsAPI: check retrieve unit.");
    }

    /// <summary>
    /// Test performing a unit-related calculation using UnitsMethods.
    /// </summary>
    private static void TestUnitsMethods()
    {
      double result = UnitsMethods.GetCasCadeLengthUnit();
      CheckError(Math.Abs(result - 1.0) > Precision.Confusion(), "TestUnitsMethods: check result mismatch.");
    }

    // field
    private static int myNbErr = 0;
  }
}
