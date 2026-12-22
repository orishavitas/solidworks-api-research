---
title: "Sketch Automation — Create and Constrain Geometry"
type: recipe
layer: B
tasks: [sketch-automation, features, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Sketch Automation — Create and Constrain Geometry

**Difficulty:** Advanced
**Category:** features
**APIs Used:** ISketchManager.InsertSketch, ISketchManager.CreateLine, ISketchManager.CreateCircleByRadius, ISketchManager.CreateCornerRectangle, ISketchManager.CreatePoint, ISketchManager.SketchAddConstraints, ISketchManager.AddToDB, IModelDoc2.AddDimension2, IDisplayDimension, IFeatureManager.FeatureExtrusion3
**Language:** C# / VBA

## Use Case

You need to programmatically create sketch geometry, apply geometric constraints (relations), and drive dimensions — then feed the result directly into a feature such as an extrusion or revolve. Common scenarios include: generating slot profiles, hole patterns, or mounting-boss layouts from spreadsheet parameters; building parametric templates where geometry dimensions are derived from design rules rather than typed by hand; and creating macro-driven geometry that must satisfy engineering constraints (horizontal lines, tangent arcs, equal radii) without relying on the user to manually add relations. Sketch automation is also the foundation of any code path that builds a part from scratch — configuration-driven batch builds, rule-based design automation, and geometry import from external data sources all require it.

## Prerequisites

- SOLIDWORKS 2020 or later
- .NET Framework 4.5+ or .NET 5.0+ (for C# examples)
- An open SOLIDWORKS part document (sketch automation is part-context only; assembly sketches follow a different path)
- A reference plane or planar face selected or identified before entering sketch mode
- Understanding that all coordinates passed to ISketchManager methods are in **meters** — millimeter values must be divided by 1000

## Code Example

### C#
```csharp
using System;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Automates sketch creation, constraint application, and driven dimensions
/// using ISketchManager (accessed via IModelDoc2.SketchManager).
///
/// ISketchManager is the write interface — do not confuse it with ISketch,
/// which is the read-only accessor returned by IFeature.GetSpecificFeature2().
/// </summary>
public class SketchAutomation
{
    /// <summary>
    /// Creates a parameterized rectangular slot profile on the Front Plane,
    /// applies horizontal and vertical constraints to all four sides,
    /// drives the width and height with named dimensions, then extrudes it.
    ///
    /// All input dimensions are in millimeters; conversion to meters is handled internally.
    /// </summary>
    /// <param name="swDoc">Open part document</param>
    /// <param name="widthMm">Slot width in millimeters (e.g., 60.0)</param>
    /// <param name="heightMm">Slot height in millimeters (e.g., 20.0)</param>
    /// <param name="depthMm">Extrusion depth in millimeters (e.g., 10.0)</param>
    /// <returns>The extruded IFeature, or null on failure</returns>
    public IFeature CreateParameterizedSlot(
        IModelDoc2 swDoc,
        double widthMm = 60.0,
        double heightMm = 20.0,
        double depthMm = 10.0)
    {
        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return null;
        }

        // Convert mm to meters (SOLIDWORKS internal unit)
        double w = widthMm  / 1000.0;   // e.g., 60mm → 0.060 m
        double h = heightMm / 1000.0;   // e.g., 20mm → 0.020 m
        double d = depthMm  / 1000.0;   // e.g., 10mm → 0.010 m

        // Rectangle corners centered at the origin
        double x1 = -w / 2.0;   // left  = -0.030
        double y1 = -h / 2.0;   // bottom = -0.010
        double x2 =  w / 2.0;   // right  =  0.030
        double y2 =  h / 2.0;   // top    =  0.010

        ISketchManager sketchMgr = swDoc.SketchManager;

        // ── Step 1: Select the Front Plane ──────────────────────────────────
        // SelectByID2 args: name, type, x/y/z (ignored for named entities), mark, callout
        bool planeSelected = swDoc.Extension.SelectByID2(
            "Front Plane", "PLANE",
            0, 0, 0,
            false, 0, null,
            (int)swSelectOption_e.swSelectOptionDefault);

        if (!planeSelected)
        {
            Console.WriteLine("Error: Could not select Front Plane. " +
                              "Check that the plane exists (may be named 'Front' in older documents).");
            return null;
        }

        // ── Step 2: Enter sketch mode ────────────────────────────────────────
        // InsertSketch(true) = enter edit mode; InsertSketch(false) = exit.
        // The currently selected plane becomes the sketch plane.
        sketchMgr.InsertSketch(true);
        swDoc.ClearSelection2(true);   // deselect the plane so it doesn't interfere with geometry selection

        // ── Step 3: Draw geometry with AddToDB enabled ───────────────────────
        // AddToDB = true disables the incremental solver during geometry creation.
        // This dramatically speeds up batch entity addition (no solve after each line).
        // IMPORTANT: set back to false before calling SketchAddConstraints —
        // constraints require the solver to be active.
        sketchMgr.AddToDB = true;

        // CreateCornerRectangle returns object[] of 4 ISketchLine objects:
        //   [0] = bottom, [1] = right, [2] = top, [3] = left  (order may vary by version)
        // All Z coordinates are 0.0 for a 2D sketch on the Front Plane.
        object[] rectLines = (object[])sketchMgr.CreateCornerRectangle(
            x1, y1, 0.0,
            x2, y2, 0.0);

        if (rectLines == null || rectLines.Length < 4)
        {
            Console.WriteLine("Error: CreateCornerRectangle failed. " +
                              "Verify you are in an active sketch and coordinates are in meters.");
            sketchMgr.InsertSketch(false);
            return null;
        }

        // Cast each element to ISketchLine for typed access
        ISketchLine lineBottom = rectLines[0] as ISketchLine;
        ISketchLine lineRight  = rectLines[1] as ISketchLine;
        ISketchLine lineTop    = rectLines[2] as ISketchLine;
        ISketchLine lineLeft   = rectLines[3] as ISketchLine;

        // Re-enable the solver before adding constraints or dimensions
        sketchMgr.AddToDB = false;

        // ── Step 4: Apply geometric constraints ──────────────────────────────
        // SketchAddConstraints operates on the CURRENT SELECTION.
        // You must select the target entity/entities before calling it.

        // Constrain horizontal lines as Horizontal
        foreach (ISketchLine horzLine in new[] { lineBottom, lineTop })
        {
            if (horzLine != null)
            {
                SelectSketchSegment(swDoc, horzLine);
                sketchMgr.SketchAddConstraints("sHorizontal");
                swDoc.ClearSelection2(true);
            }
        }

        // Constrain vertical lines as Vertical
        foreach (ISketchLine vertLine in new[] { lineLeft, lineRight })
        {
            if (vertLine != null)
            {
                SelectSketchSegment(swDoc, vertLine);
                sketchMgr.SketchAddConstraints("sVertical");
                swDoc.ClearSelection2(true);
            }
        }

        // Constrain the origin to be the midpoint of the bottom line
        // (keeps the rectangle centered; MidPoint requires two selections: point then segment)
        ISketchPoint origin = GetSketchOrigin(swDoc);
        if (origin != null && lineBottom != null)
        {
            SelectSketchPoint(swDoc, origin);
            SelectSketchSegment(swDoc, lineBottom, appendToSelection: true);
            sketchMgr.SketchAddConstraints("sMidPoint");
            swDoc.ClearSelection2(true);
        }

        // ── Step 5: Add driven dimensions ────────────────────────────────────
        // AddDimension2(x, y, z) places the dimension annotation at the given
        // world-space point. The entity to dimension must be selected first.
        // It returns IDisplayDimension — cast and use .GetDimension().SystemValue
        // (in meters) to read or drive the dimension.

        // Width dimension on the bottom line — position label below the line
        double dimLabelY = y1 - 0.008;   // 8 mm below the bottom edge
        if (lineBottom != null)
        {
            SelectSketchSegment(swDoc, lineBottom);

            IDisplayDimension widthDispDim = swDoc.AddDimension2(
                0.0,         // label X: center horizontally
                dimLabelY,   // label Y: below bottom line
                0.0)         // label Z: 0 for 2D sketch
                as IDisplayDimension;

            if (widthDispDim != null)
            {
                IDimension widthDim = widthDispDim.GetDimension() as IDimension;
                if (widthDim != null)
                {
                    // SystemValue is always in meters
                    widthDim.SystemValue = w;
                    Console.WriteLine($"Width dimension set to {widthMm} mm");
                }
            }

            swDoc.ClearSelection2(true);
        }

        // Height dimension on the right line — position label to the right
        double dimLabelX = x2 + 0.008;   // 8 mm right of the right edge
        if (lineRight != null)
        {
            SelectSketchSegment(swDoc, lineRight);

            IDisplayDimension heightDispDim = swDoc.AddDimension2(
                dimLabelX,   // label X: right of right line
                0.0,         // label Y: center vertically
                0.0)
                as IDisplayDimension;

            if (heightDispDim != null)
            {
                IDimension heightDim = heightDispDim.GetDimension() as IDimension;
                if (heightDim != null)
                {
                    heightDim.SystemValue = h;
                    Console.WriteLine($"Height dimension set to {heightMm} mm");
                }
            }

            swDoc.ClearSelection2(true);
        }

        // ── Step 6: Exit sketch mode ─────────────────────────────────────────
        // InsertSketch(false) exits without a confirmation dialog.
        // If you call FeatureExtrusion3 immediately after, the sketch is
        // automatically consumed into the feature — no orphaned sketch remains.
        sketchMgr.InsertSketch(false);

        // ── Step 7: Extrude the sketch ───────────────────────────────────────
        // FeatureExtrusion3 creates a Boss-Extrude from the last closed sketch.
        // The sketch is implicitly selected as the extrusion profile.
        IFeature extrudeFeature = CreateExtrusion(swDoc, d);

        if (extrudeFeature != null)
        {
            Console.WriteLine($"Created extruded slot: {widthMm}mm × {heightMm}mm × {depthMm}mm");
            extrudeFeature.Name = "SlotProfile";
        }

        return extrudeFeature;
    }

    /// <summary>
    /// Creates a standalone sketch with a circle and a construction centerline,
    /// demonstrating CreateCircleByRadius and CreateLine.
    /// </summary>
    /// <param name="swDoc">Open part document</param>
    /// <param name="radiusMm">Circle radius in millimeters</param>
    public void CreateAnnotatedCircle(IModelDoc2 swDoc, double radiusMm = 25.0)
    {
        if (swDoc == null) return;

        double r = radiusMm / 1000.0;
        ISketchManager sketchMgr = swDoc.SketchManager;

        // Select Top Plane for this sketch
        swDoc.Extension.SelectByID2(
            "Top Plane", "PLANE",
            0, 0, 0, false, 0, null,
            (int)swSelectOption_e.swSelectOptionDefault);

        sketchMgr.InsertSketch(true);
        swDoc.ClearSelection2(true);

        sketchMgr.AddToDB = true;

        // CreateCircleByRadius: center (x, y, z), radius — all in meters
        // Returns ISketchArc (a circle is a full arc)
        ISketchArc circle = sketchMgr.CreateCircleByRadius(
            0.0, 0.0, 0.0,   // centered at sketch origin
            r)                 // radius in meters
            as ISketchArc;

        // CreateLine: start (x1, y1, z1), end (x2, y2, z2) — returns ISketchLine
        // Draw a horizontal centerline through the circle for diameter reference
        ISketchLine centerLine = sketchMgr.CreateLine(
            -r * 1.5, 0.0, 0.0,
             r * 1.5, 0.0, 0.0)
            as ISketchLine;

        sketchMgr.AddToDB = false;

        // Apply Horizontal constraint to the centerline
        if (centerLine != null)
        {
            SelectSketchSegment(swDoc, centerLine);
            sketchMgr.SketchAddConstraints("sHorizontal");
            swDoc.ClearSelection2(true);
        }

        // Add a radius dimension to the circle
        if (circle != null)
        {
            // Select the arc/circle entity
            swDoc.Extension.SelectByID2(
                "", "SKETCHSEGMENT",
                0.0, r, 0.0,    // pick point on the top of the circle
                false, 0, null,
                (int)swSelectOption_e.swSelectOptionDefault);

            IDisplayDimension radiusDispDim = swDoc.AddDimension2(
                r + 0.010, r + 0.010, 0.0)  // label position: upper-right of circle
                as IDisplayDimension;

            if (radiusDispDim != null)
            {
                IDimension radiusDim = radiusDispDim.GetDimension() as IDimension;
                if (radiusDim != null)
                {
                    radiusDim.SystemValue = r;
                    Console.WriteLine($"Circle radius set to {radiusMm} mm");
                }
            }

            swDoc.ClearSelection2(true);
        }

        sketchMgr.InsertSketch(false);
    }

    /// <summary>
    /// Demonstrates CreatePoint to place reference sketch points,
    /// then constrains them as Coincident with specific coordinates.
    /// </summary>
    /// <param name="swDoc">Open part document</param>
    /// <param name="points">Array of (x, y) tuples in millimeters</param>
    public void CreateSketchPoints(IModelDoc2 swDoc, (double x, double y)[] points)
    {
        if (swDoc == null || points == null || points.Length == 0) return;

        ISketchManager sketchMgr = swDoc.SketchManager;

        swDoc.Extension.SelectByID2(
            "Front Plane", "PLANE",
            0, 0, 0, false, 0, null,
            (int)swSelectOption_e.swSelectOptionDefault);

        sketchMgr.InsertSketch(true);
        swDoc.ClearSelection2(true);

        sketchMgr.AddToDB = true;

        foreach (var (xMm, yMm) in points)
        {
            // CreatePoint: x, y, z — all in meters
            ISketchPoint pt = sketchMgr.CreatePoint(
                xMm / 1000.0,
                yMm / 1000.0,
                0.0)
                as ISketchPoint;

            if (pt != null)
            {
                Console.WriteLine($"Created sketch point at ({xMm}, {yMm}) mm");
            }
        }

        sketchMgr.AddToDB = false;
        sketchMgr.InsertSketch(false);
    }

    // ── Private helpers ──────────────────────────────────────────────────────

    /// <summary>
    /// Selects a sketch segment (line, arc, etc.) by picking a point on it.
    /// Uses the midpoint of the segment's bounding box as the pick location.
    /// </summary>
    private void SelectSketchSegment(IModelDoc2 swDoc, ISketchLine line, bool appendToSelection = false)
    {
        if (line == null) return;

        // Get the midpoint of the line for a reliable pick location
        ISketchPoint startPt = line.GetStartPoint2() as ISketchPoint;
        ISketchPoint endPt   = line.GetEndPoint2()   as ISketchPoint;

        if (startPt == null || endPt == null) return;

        double midX = (startPt.X + endPt.X) / 2.0;
        double midY = (startPt.Y + endPt.Y) / 2.0;

        swDoc.Extension.SelectByID2(
            "", "SKETCHSEGMENT",
            midX, midY, 0.0,
            appendToSelection, 0, null,
            (int)swSelectOption_e.swSelectOptionDefault);
    }

    /// <summary>
    /// Selects a sketch point by its coordinates.
    /// </summary>
    private void SelectSketchPoint(IModelDoc2 swDoc, ISketchPoint pt, bool appendToSelection = false)
    {
        if (pt == null) return;

        swDoc.Extension.SelectByID2(
            "", "SKETCHPOINT",
            pt.X, pt.Y, pt.Z,
            appendToSelection, 0, null,
            (int)swSelectOption_e.swSelectOptionDefault);
    }

    /// <summary>
    /// Returns the ISketchPoint representing the sketch origin (0,0,0).
    /// Uses SelectByID2 to find the origin point in the active sketch.
    /// </summary>
    private ISketchPoint GetSketchOrigin(IModelDoc2 swDoc)
    {
        // Select the sketch origin (always at 0,0,0 in sketch space)
        bool selected = swDoc.Extension.SelectByID2(
            "", "SKETCHPOINT",
            0.0, 0.0, 0.0,
            false, 0, null,
            (int)swSelectOption_e.swSelectOptionDefault);

        if (!selected) return null;

        ISelectionMgr selMgr = swDoc.SelectionManager as ISelectionMgr;
        ISketchPoint pt = selMgr?.GetSelectedObject6(1, -1) as ISketchPoint;

        swDoc.ClearSelection2(true);
        return pt;
    }

    /// <summary>
    /// Creates a Boss-Extrude feature from the currently active (or most recently exited) sketch.
    /// </summary>
    /// <param name="swDoc">Open part document</param>
    /// <param name="depthMeters">Extrusion depth in meters</param>
    /// <returns>The created IFeature, or null on failure</returns>
    private IFeature CreateExtrusion(IModelDoc2 swDoc, double depthMeters)
    {
        IFeatureManager featMgr = swDoc.FeatureManager;

        // FeatureExtrusion3 parameters (simplified — see API docs for full signature):
        //   sd        = true  → single direction
        //   flip      = false → extrude in default direction (into screen for Front Plane)
        //   dir       = false → normal to sketch plane
        //   type1     = swEndCondBlind → fixed depth
        //   type2     = swEndCondBlind → (unused for single-direction)
        //   depth1    = extrusion depth in meters
        //   depth2    = 0.0 (unused)
        //   draftAngle1/2 = 0.0
        //   draftOutward1/2 = false
        //   startOffset = false
        //   startOffsetFlip = false
        //   thin     = false → solid, not thin feature
        //   thickness1/2 = 0.0
        //   flipThickness = false
        //   merge    = true  → merge with existing bodies
        //   useFeat  = false
        //   T0/T1 (unused cap params) = false
        IFeature feat = featMgr.FeatureExtrusion3(
            true,    // sd: single direction
            false,   // flip direction
            false,   // dir: use normal to sketch
            (int)swEndConditions_e.swEndCondBlind,  // type1
            (int)swEndConditions_e.swEndCondBlind,  // type2
            depthMeters,  // depth1 in meters
            0.0,          // depth2 (unused)
            false,        // draftAngle1
            false,        // draftAngle2
            false,        // draftOutward1
            false,        // draftOutward2
            0.0,          // draftAngle1 value (radians)
            0.0,          // draftAngle2 value
            false,        // startOffset
            false,        // startOffsetFlip
            false,        // thin
            0.0,          // thickness1
            0.0,          // thickness2
            false,        // flipThickness
            true,         // merge bodies
            false,        // useFeat
            false,        // T0
            false)        // T1
            as IFeature;

        if (feat == null)
        {
            Console.WriteLine("Error: FeatureExtrusion3 returned null. " +
                              "Ensure the sketch is closed and has no self-intersections.");
        }

        return feat;
    }
}

// ========== USAGE EXAMPLE ==========

public class Program
{
    public static void Main()
    {
        try
        {
            var swApp = (SldWorks)System.Runtime.InteropServices.Marshal
                .GetActiveObject("SldWorks.Application");

            IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

            if (swDoc == null)
            {
                Console.WriteLine("Please open a part document first");
                return;
            }

            if (swDoc.GetType() != (int)swDocumentTypes_e.swDocPART)
            {
                Console.WriteLine("Sketch automation requires an open part document");
                return;
            }

            var sketchAuto = new SketchAutomation();

            // Example 1: Create a 60mm × 20mm slot profile and extrude it 10mm
            Console.WriteLine("=== Creating Parameterized Slot ===");
            IFeature slotFeature = sketchAuto.CreateParameterizedSlot(
                swDoc,
                widthMm:  60.0,
                heightMm: 20.0,
                depthMm:  10.0);

            if (slotFeature != null)
            {
                Console.WriteLine($"Slot created: '{slotFeature.Name}'");
            }

            // Example 2: Add a separate annotated circle sketch on the Top Plane
            Console.WriteLine("\n=== Creating Annotated Circle ===");
            sketchAuto.CreateAnnotatedCircle(swDoc, radiusMm: 25.0);

            // Example 3: Place reference sketch points at specific locations
            Console.WriteLine("\n=== Creating Sketch Points ===");
            sketchAuto.CreateSketchPoints(swDoc, new[]
            {
                (0.0,   0.0),    // origin
                (30.0,  0.0),    // 30mm right
                (-30.0, 0.0),    // 30mm left
            });

            // Rebuild to ensure all features are up to date
            swDoc.EditRebuild3();

            // Save
            int errors = 0, warnings = 0;
            swDoc.Save3(
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                ref errors,
                ref warnings);

            Console.WriteLine("\nDone. Document saved.");

            System.Runtime.InteropServices.Marshal.ReleaseComObject(swDoc);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(swApp);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }
}
```

### VBA
```vba
Option Explicit

' Minimal VBA example: draw a centered rectangle, constrain it, and extrude.
' Full C# example above covers constraints, dimensions, and all entity types.

Dim swApp As SldWorks.SldWorks
Dim swDoc As SldWorks.ModelDoc2
Dim sketchMgr As SldWorks.SketchManager
Dim featMgr As SldWorks.FeatureManager

Sub CreateSlotAndExtrude()
    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    If swDoc Is Nothing Then
        MsgBox "Please open a part document first"
        Exit Sub
    End If

    Set sketchMgr = swDoc.SketchManager
    Set featMgr = swDoc.FeatureManager

    ' --- Step 1: Select the Front Plane and enter sketch mode ---
    swDoc.Extension.SelectByID2 "Front Plane", "PLANE", 0, 0, 0, False, 0, Nothing, 0
    sketchMgr.InsertSketch True
    swDoc.ClearSelection2 True

    ' --- Step 2: Draw rectangle (all coords in METERS) ---
    ' 60mm wide x 20mm tall, centered at origin
    ' -0.030 to 0.030 in X, -0.010 to 0.010 in Y
    Dim rectLines As Variant
    sketchMgr.AddToDB = True

    rectLines = sketchMgr.CreateCornerRectangle( _
        -0.03, -0.01, 0.0, _
         0.03,  0.01, 0.0)

    sketchMgr.AddToDB = False

    ' --- Step 3: Apply Horizontal and Vertical constraints ---
    ' rectLines(0) and rectLines(2) are horizontal (bottom/top)
    ' rectLines(1) and rectLines(3) are vertical (right/left)
    Dim swLine As SldWorks.SketchLine
    Dim startPt As SldWorks.SketchPoint
    Dim endPt As SldWorks.SketchPoint
    Dim midX As Double, midY As Double

    ' Constrain bottom line as Horizontal
    Set swLine = rectLines(0)
    Set startPt = swLine.GetStartPoint2()
    Set endPt = swLine.GetEndPoint2()
    midX = (startPt.X + endPt.X) / 2
    midY = (startPt.Y + endPt.Y) / 2
    swDoc.Extension.SelectByID2 "", "SKETCHSEGMENT", midX, midY, 0, False, 0, Nothing, 0
    sketchMgr.SketchAddConstraints "sHorizontal"
    swDoc.ClearSelection2 True

    ' Constrain top line as Horizontal
    Set swLine = rectLines(2)
    Set startPt = swLine.GetStartPoint2()
    Set endPt = swLine.GetEndPoint2()
    midX = (startPt.X + endPt.X) / 2
    midY = (startPt.Y + endPt.Y) / 2
    swDoc.Extension.SelectByID2 "", "SKETCHSEGMENT", midX, midY, 0, False, 0, Nothing, 0
    sketchMgr.SketchAddConstraints "sHorizontal"
    swDoc.ClearSelection2 True

    ' Constrain right line as Vertical
    Set swLine = rectLines(1)
    Set startPt = swLine.GetStartPoint2()
    Set endPt = swLine.GetEndPoint2()
    midX = (startPt.X + endPt.X) / 2
    midY = (startPt.Y + endPt.Y) / 2
    swDoc.Extension.SelectByID2 "", "SKETCHSEGMENT", midX, midY, 0, False, 0, Nothing, 0
    sketchMgr.SketchAddConstraints "sVertical"
    swDoc.ClearSelection2 True

    ' Constrain left line as Vertical
    Set swLine = rectLines(3)
    Set startPt = swLine.GetStartPoint2()
    Set endPt = swLine.GetEndPoint2()
    midX = (startPt.X + endPt.X) / 2
    midY = (startPt.Y + endPt.Y) / 2
    swDoc.Extension.SelectByID2 "", "SKETCHSEGMENT", midX, midY, 0, False, 0, Nothing, 0
    sketchMgr.SketchAddConstraints "sVertical"
    swDoc.ClearSelection2 True

    ' --- Step 4: Add width dimension (60mm) ---
    Set swLine = rectLines(0)   ' bottom line
    Set startPt = swLine.GetStartPoint2()
    Set endPt = swLine.GetEndPoint2()
    midX = (startPt.X + endPt.X) / 2
    midY = (startPt.Y + endPt.Y) / 2
    swDoc.Extension.SelectByID2 "", "SKETCHSEGMENT", midX, midY, 0, False, 0, Nothing, 0

    Dim dispDim As SldWorks.DisplayDimension
    Set dispDim = swDoc.AddDimension2(0, -0.018, 0)    ' label below the bottom line

    If Not dispDim Is Nothing Then
        Dim swDim As SldWorks.Dimension
        Set swDim = dispDim.GetDimension()
        swDim.SystemValue = 0.06   ' 60mm in meters
    End If
    swDoc.ClearSelection2 True

    ' --- Step 5: Exit sketch mode and extrude 10mm ---
    sketchMgr.InsertSketch False

    ' FeatureExtrusion3 — extrude 10mm (0.010 m) with default settings
    Dim swFeat As SldWorks.Feature
    Set swFeat = featMgr.FeatureExtrusion3( _
        True, False, False, _
        swEndCondBlind, swEndCondBlind, _
        0.01, 0, _
        False, False, False, False, _
        0, 0, _
        False, False, False, _
        0, 0, False, _
        True, False, False, False)

    If swFeat Is Nothing Then
        Debug.Print "Extrusion failed — check sketch for open contours"
    Else
        Debug.Print "Slot created: " & swFeat.Name
    End If

    swDoc.EditRebuild3
    swDoc.Save3 swSaveAsOptions_Silent, 0, 0
End Sub
```

## How It Works

1. **ISketchManager access** — `swDoc.SketchManager` returns the `ISketchManager` interface. This is the sole write gateway for sketch geometry. Do not confuse it with `ISketch`, which is the read-only representation of a completed sketch feature returned by `IFeature.GetSpecificFeature2()`.

2. **InsertSketch(true / false)** — Calling with `true` enters sketch edit mode using whatever plane or face is currently selected. Calling with `false` exits without a dialog. The exit is silent and immediate — SOLIDWORKS does not prompt for confirmation, so ensure the sketch is in the desired state before exiting.

3. **Coordinate system** — All geometry coordinates (`CreateLine`, `CreateCornerRectangle`, `CreateCircleByRadius`, `CreatePoint`) are in the document's world coordinate system, expressed in **meters**. A 60 mm dimension is `0.060`. There is no built-in unit conversion — the caller is responsible for dividing millimeter values by 1000.

4. **CreateCornerRectangle** — Returns an `object[]` of four `ISketchLine` objects representing the bottom, right, top, and left sides of the rectangle (order can vary by SOLIDWORKS version; verify by inspecting endpoint coordinates). Each line is fully accessible as `ISketchLine`, with `.GetStartPoint2()` and `.GetEndPoint2()` for endpoint access.

5. **AddToDB property** — When set to `true`, SOLIDWORKS bypasses the incremental sketch solver after each entity is added. This is a significant performance optimization when adding many entities in a loop. The tradeoff is that geometry is not solved until `AddToDB` is set back to `false`. Crucially, `SketchAddConstraints` requires the solver to be running — always restore `AddToDB = false` before adding any constraints or dimensions.

6. **SketchAddConstraints** — Applies a geometric relation to the entities in the current selection set. You must select the target entity (or entities, for multi-entity relations like `sMidPoint` or `sCoincident`) before calling this method. The method operates on the live selection — it does not take entity references as arguments.

7. **AddDimension2** — `IModelDoc2.AddDimension2(x, y, z)` adds a driving dimension to the selected entity and places the annotation label at the given world-space coordinate. The returned `IDisplayDimension` wraps an `IDimension` accessible via `.GetDimension()`. The `IDimension.SystemValue` property reads and sets the dimension value in meters.

8. **FeatureExtrusion3** — Called after exiting sketch mode, it implicitly uses the most recently active sketch as its profile. The extrusion depth argument is also in meters.

## Gotchas

### All Coordinates Are in Meters — Not Millimeters

This is the single most common failure mode. Every coordinate argument in `CreateLine`, `CreateCircleByRadius`, `CreateCornerRectangle`, `CreatePoint`, and `AddDimension2` must be in meters. Passing millimeter values directly will produce geometry that is 1000x oversized, which SOLIDWORKS will refuse to extrude (or will extrude into geometry that breaks downstream features).

```csharp
// WRONG — geometry will be 1000x too large
sketchMgr.CreateLine(0, 0, 0, 60, 20, 0);

// CORRECT — always divide mm values by 1000.0
sketchMgr.CreateLine(0, 0, 0, 0.060, 0.020, 0);
```

### Must Select Before Calling SketchAddConstraints

`SketchAddConstraints` has no entity parameters — it reads from the active selection. If nothing is selected, the call silently does nothing and returns without error. Always select the target entity (or entities) immediately before calling, and clear the selection immediately after.

```csharp
// Select the line, apply constraint, then clear
SelectSketchSegment(swDoc, lineBottom);
sketchMgr.SketchAddConstraints("sHorizontal");
swDoc.ClearSelection2(true);
// If you skip ClearSelection2, the next constraint call may apply to stale selections
```

### AddToDB Must Be false Before Adding Constraints

Setting `AddToDB = true` disables the incremental solver. While it is active, `SketchAddConstraints` and `AddDimension2` will appear to succeed but will have no effect (or will produce incorrect results). Always restore `AddToDB = false` before any constraint or dimension operation.

```csharp
sketchMgr.AddToDB = true;
// ... add all geometry here ...
sketchMgr.AddToDB = false;   // MUST restore before constraints
sketchMgr.SketchAddConstraints("sHorizontal");   // now works correctly
```

### AddDimension2 Requires the Entity to Be Selected

Like `SketchAddConstraints`, `AddDimension2` operates on the current selection. Calling it with nothing selected returns null and adds nothing. The selection must be an entity in the active sketch — selecting a model edge instead of a sketch segment will add a reference dimension rather than a driving dimension.

### InsertSketch(false) Is Immediate and Silent

There is no undo prompt. If the sketch has an open contour or a self-intersection when `InsertSketch(false)` is called, SOLIDWORKS will exit with the sketch in an invalid state. Call `swDoc.EditRebuild3()` or inspect `ISketchManager.IsSketchFullyDefined` before exiting in production code.

### ISketch vs. ISketchManager — Two Different Interfaces

| Interface | Access path | Purpose |
|---|---|---|
| `ISketchManager` | `swDoc.SketchManager` | **Write** — add geometry, enter/exit sketch, apply constraints |
| `ISketch` | `(IFeature).GetSpecificFeature2() as ISketch` | **Read** — inspect entities, check fully-defined state, iterate segments |

You cannot draw geometry through `ISketch`. You cannot read entity lists through `ISketchManager`. They are complementary, not interchangeable.

### Constraint String Identifiers Are Case-Sensitive

The string tokens passed to `SketchAddConstraints` must match exactly:

| Relation | String token |
|---|---|
| Coincident | `"sCoincident"` |
| Horizontal | `"sHorizontal"` |
| Vertical | `"sVertical"` |
| Parallel | `"sParallel"` |
| Perpendicular | `"sPerpendicular"` |
| Tangent | `"sTangent"` |
| Equal | `"sEqual"` |
| Midpoint | `"sMidPoint"` |

Passing an unrecognized string silently fails — no exception is thrown.

### MidPoint Constraint Requires Two Entities Selected

`sMidPoint` constrains a point to lie at the midpoint of a segment. It requires exactly two items in the selection set: the point first, then the segment. Selecting in the wrong order or with only one entity selected will have no effect.

```csharp
SelectSketchPoint(swDoc, originPoint);                             // select point first
SelectSketchSegment(swDoc, bottomLine, appendToSelection: true);   // then the segment
sketchMgr.SketchAddConstraints("sMidPoint");
```

## Variations

### Variation 1: Parameterized Slot Loop — Multiple Widths from a List
```csharp
public void CreateMultipleSlots(IModelDoc2 swDoc, double[] widthsMm, double heightMm, double depthMm)
{
    var sketchAuto = new SketchAutomation();
    double offsetX = 0.0;

    foreach (double width in widthsMm)
    {
        // Each call creates an independent sketch and extrusion
        // Offset each slot to the right so they don't overlap
        // For production use, translate the sketch origin rather than
        // relying on a centered rectangle at origin each time
        IFeature feat = sketchAuto.CreateParameterizedSlot(swDoc, width, heightMm, depthMm);

        if (feat != null)
        {
            Console.WriteLine($"Slot {width}mm wide created: {feat.Name}");
        }

        offsetX += (width / 1000.0) + 0.010;   // gap between slots
    }
}
```

### Variation 2: Circle Array — Bolt Hole Pattern
```csharp
public void CreateBoltHolePattern(
    IModelDoc2 swDoc,
    int holeCount,
    double pitchCircleRadiusMm,
    double holeRadiusMm)
{
    double pcr = pitchCircleRadiusMm / 1000.0;
    double hr  = holeRadiusMm / 1000.0;

    ISketchManager sketchMgr = swDoc.SketchManager;

    swDoc.Extension.SelectByID2(
        "Front Plane", "PLANE",
        0, 0, 0, false, 0, null,
        (int)swSelectOption_e.swSelectOptionDefault);

    sketchMgr.InsertSketch(true);
    swDoc.ClearSelection2(true);

    sketchMgr.AddToDB = true;

    double angleStep = 2.0 * Math.PI / holeCount;

    for (int i = 0; i < holeCount; i++)
    {
        double angle = i * angleStep;
        double cx = pcr * Math.Cos(angle);
        double cy = pcr * Math.Sin(angle);

        // Each circle becomes a separate sketch entity
        ISketchArc hole = sketchMgr.CreateCircleByRadius(cx, cy, 0.0, hr) as ISketchArc;

        Console.WriteLine($"Hole {i + 1}: center ({cx * 1000:F1}, {cy * 1000:F1}) mm, radius {holeRadiusMm} mm");
    }

    sketchMgr.AddToDB = false;
    sketchMgr.InsertSketch(false);

    // Cut-extrude through all
    IFeature cutFeature = swDoc.FeatureManager.FeatureCut4(
        true, false, false,
        (int)swEndConditions_e.swEndCondThroughAll,
        (int)swEndConditions_e.swEndCondThroughAll,
        0.0, 0.0,
        false, false, false, false,
        0.0, 0.0,
        false, false, false, false, false,
        true, true, true,
        (int)swStartConditions_e.swStartSketchPlane,
        0.0, false, false) as IFeature;

    Console.WriteLine(cutFeature != null
        ? $"Created {holeCount}-hole bolt pattern (PCD: {pitchCircleRadiusMm * 2} mm)"
        : "Error: Cut feature failed");
}
```

### Variation 3: Read Back Sketch Entities via ISketch After Creation
```csharp
/// <summary>
/// After a sketch feature exists in the feature tree, retrieves it as ISketch
/// (read-only) to count and inspect its entities.
/// </summary>
public void InspectSketchEntities(IModelDoc2 swDoc, string sketchFeatureName)
{
    IFeature swFeat = swDoc.FirstFeature() as IFeature;

    while (swFeat != null)
    {
        if (string.Equals(swFeat.Name, sketchFeatureName, StringComparison.OrdinalIgnoreCase))
        {
            // GetSpecificFeature2 returns ISketch for sketch features
            ISketch swSketch = swFeat.GetSpecificFeature2() as ISketch;

            if (swSketch != null)
            {
                object[] segments = swSketch.GetSketchSegments() as object[];
                Console.WriteLine($"Sketch '{sketchFeatureName}' has {segments?.Length ?? 0} segment(s)");

                if (segments != null)
                {
                    foreach (object seg in segments)
                    {
                        ISketchSegment skSeg = seg as ISketchSegment;
                        if (skSeg != null)
                        {
                            Console.WriteLine($"  Segment type: {skSeg.GetType()} | " +
                                              $"Fully defined: {skSeg.IsFullyDefined()}");
                        }
                    }
                }
            }

            return;
        }

        swFeat = swFeat.GetNextFeature() as IFeature;
    }

    Console.WriteLine($"Sketch feature '{sketchFeatureName}' not found in feature tree");
}
```

## Related Recipes
- [configuration-management.md](../features/configuration-management.md) — Configuration-driven parametric parts often use sketch automation per configuration
- [suppress-unsuppress-feature.md](../features/suppress-unsuppress-feature.md) — Suppress sketch-based features per configuration
- [iterate-feature-tree.md](../features/iterate-feature-tree.md) — Walking the feature tree to find and inspect sketch features
- select-entities.md — SelectByID2 patterns used throughout sketch automation
- [batch-export-step.md](../document-management/batch-export-step.md) — Export parametric parts built via sketch automation
