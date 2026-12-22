---
title: "ISketch"
type: api-card
layer: B
interface: ISketch
tasks: [sketch, features, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# ISketch

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Sketch feature object (COM)
**Category:** Features
**Confidence:** MEDIUM — entity access and editing confirmed from community sources; constraint API details require official API Help

## Overview

`ISketch` represents a 2D sketch in the SOLIDWORKS FeatureManager tree. Sketches are the profile basis for extruded, revolved, swept, and lofted features. Access a sketch either through `IFeature.GetDefinition()` (when the feature IS a sketch) or through `IExtrudeFeatureData2.GetSketch()` (the sketch driving an extrusion).

For **creating** sketch geometry programmatically, use `ISketchManager` (accessed via `IModelDoc2.SketchManager`). `ISketch` is for **reading and inspecting** existing sketch content.

## Access Pattern

```csharp
// Pattern 1: Get sketch from a feature that IS a sketch
IFeature swFeat = swDoc.FirstFeature();
while (swFeat != null)
{
    if (swFeat.GetTypeName2() == "ProfileFeature")  // standalone sketch
    {
        ISketch sketch = (ISketch)swFeat.GetDefinition();
        // use sketch...
    }
    swFeat = swFeat.GetNextFeature();
}

// Pattern 2: Get sketch from an extrude feature
IExtrudeFeatureData2 extData = (IExtrudeFeatureData2)swFeat.GetDefinition();
extData.AccessSelections(swDoc, null);
ISketch sketch = extData.GetSketch();
extData.ReleaseSelectionAccess();

// Pattern 3: Get the active sketch (currently being edited)
ISketch activeSketch = (ISketch)swDoc.GetActiveSketch2();
```

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| `GetSketchPoints2(int which)` | object[] | Returns sketch points. `which`: 0=user-created, 1=all |
| `GetSketchSegments()` | object[] | Returns all sketch segments (lines, arcs, circles, splines) |
| `GetSketchBlockInstances()` | object[] | Returns all block instances in the sketch |
| `GetConstraints(int ConstraintType)` | object[] | Returns constraints by type (pass `0` for all) |
| `GetSketchHatches()` | object[] | Returns hatch regions (filled areas) |
| `IGetEntityCount()` | int | Returns count of all sketch entities |
| `RelationCount` | int | Property — number of geometric relations |
| `Is3D()` | bool | Returns true if this is a 3D sketch |
| `GetName()` | string | Returns sketch name as shown in FeatureManager |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| `RelationCount` | int | Read | Number of geometric relations (coincident, parallel, etc.) |
| `Is3D` | bool | Read | Whether this is a 3D sketch (vs standard 2D) |
| `Name` | string | Read | Sketch name |

## Code Examples

### List All Sketch Segments
```csharp
IFeature swFeat = swDoc.FirstFeature();
while (swFeat != null)
{
    if (swFeat.GetTypeName2() == "ProfileFeature")
    {
        ISketch sketch = (ISketch)swFeat.GetDefinition();
        if (sketch == null) { swFeat = swFeat.GetNextFeature(); continue; }

        Console.WriteLine($"\nSketch: {swFeat.Name}");

        object[] segments = (object[])sketch.GetSketchSegments();
        if (segments == null) { swFeat = swFeat.GetNextFeature(); continue; }

        foreach (object seg in segments)
        {
            ISketchSegment skSeg = (ISketchSegment)seg;
            // SegmentType: 0=line, 1=arc, 2=ellipse, 3=spline, 4=circle, 5=parabola
            Console.WriteLine($"  Segment type: {skSeg.GetType()} | Construction: {skSeg.ConstructionGeometry}");
        }
    }
    swFeat = swFeat.GetNextFeature();
}
```

### Read Sketch Points
```csharp
ISketch sketch = (ISketch)swDoc.GetActiveSketch2();
if (sketch == null) { Console.WriteLine("No active sketch."); return; }

// GetSketchPoints2(0) = user-created points only
// GetSketchPoints2(1) = all points including endpoint intersections
object[] points = (object[])sketch.GetSketchPoints2(0);
if (points == null) { Console.WriteLine("No points."); return; }

foreach (object pt in points)
{
    ISketchPoint skPt = (ISketchPoint)pt;
    // Coordinates in meters (SOLIDWORKS internal units)
    Console.WriteLine($"  Point: ({skPt.X*1000:F3}, {skPt.Y*1000:F3}) mm | Fixed: {skPt.IsFixed()}");
}
```

### Get Sketch Relations/Constraints
```csharp
ISketch sketch = (ISketch)swDoc.GetActiveSketch2();

// GetConstraints(0) = all constraint types
object[] constraints = (object[])sketch.GetConstraints(0);
int count = constraints?.Length ?? 0;
Console.WriteLine($"Sketch has {count} constraints");
Console.WriteLine($"Relation count: {sketch.RelationCount}");
```

### Add Geometry Programmatically via ISketchManager
```csharp
// NOTE: Creating sketch geometry uses ISketchManager, not ISketch
// ISketch is for reading; ISketchManager (via doc.SketchManager) is for writing

ISketchManager skMgr = swDoc.SketchManager;

// Enter sketch edit mode (select a plane/face first, or use InsertSketch)
skMgr.InsertSketch(true);  // true = edit immediately

// Draw a 100mm x 50mm rectangle centered at origin
// Coordinates in meters
skMgr.CreateCornerRectangle(-0.05, -0.025, 0, 0.05, 0.025, 0);

// Add a circle at origin, radius 20mm
skMgr.CreateCircle(0, 0, 0, 0.020, 0, 0);

// Close sketch
skMgr.InsertSketch(false);
```

### Check Sketch Fully Defined vs Under-Defined
```csharp
ISketch sketch = (ISketch)swDoc.GetActiveSketch2();

// A fully-defined sketch has no free degrees of freedom
// Check via relation count relative to entity count
int entities = sketch.IGetEntityCount();
int relations = sketch.RelationCount;
Console.WriteLine($"Entities: {entities}, Relations: {relations}");

// Check each segment's status
object[] segs = (object[])sketch.GetSketchSegments();
if (segs != null)
{
    foreach (ISketchSegment seg in segs)
    {
        // Status: swSketchSegmentStatus_e
        // swSketchSegStatusFullyDefined = 0
        // swSketchSegStatusUnderDefined = 8 (under-constrained)
        // swSketchSegStatusOverDefined = 64 (over-constrained)
        Console.WriteLine($"  Segment status: {seg.Status}");
    }
}
```

## ISketch vs ISketchManager

| Operation | Interface |
|---|---|
| Read sketch geometry (existing) | `ISketch` |
| Read sketch points, segments | `ISketch` |
| Check constraint status | `ISketch` |
| Create new lines, circles, arcs | `ISketchManager` (`swDoc.SketchManager`) |
| Add dimensions | `ISketchManager.CreateDimension` |
| Add relations (coincident, parallel) | `ISketchManager.SketchAddConstraints` |
| Enter/exit sketch edit mode | `ISketchManager.InsertSketch()` |

## Common Pitfalls

- **Problem:** `GetSketchSegments()` returns null
  - **Fix:** The sketch must have geometry. Also check you're accessing the right feature — `GetTypeName2()` should return `"ProfileFeature"` for a standalone sketch. Sketches absorbed into features return their type name differently.

- **Problem:** Coordinates from sketch points seem wrong scale
  - **Fix:** All SOLIDWORKS sketch coordinates are in **meters**. Multiply by 1000 to convert to mm, by 39.3701 for inches.

- **Problem:** `GetActiveSketch2()` returns null
  - **Fix:** No sketch is currently open for editing. Either activate a sketch via `IFeature.Select()` then enter edit mode, or use `IFeatureManager.InsertSketch2()`.

- **Problem:** Modifying sketch entities has no effect
  - **Fix:** The sketch must be in edit mode (the pencil cursor state in SOLIDWORKS). Use `ISketchManager.InsertSketch(true)` to enter edit mode before any modifications.

## Related Classes

- [IFeature](./IFeature.md) — Sketch as a feature in the FeatureManager
- [IExtrudeFeatureData2](./IExtrudeFeatureData2.md) — Extrude feature with `GetSketch()`
- [IFeatureManager](./IFeatureManager.md) — `InsertSketch2()` to create new sketches
- [IModelDoc2](../document-management/IModelDoc2.md) — `SketchManager` property, `GetActiveSketch2()`

## See Also

- SOLIDWORKS API Help — Sketch Object, SketchManager Object
- Cookbook: [read-extrude-parameters](../../cookbook/features/read-extrude-parameters.md)
- Cookbook: [iterate-feature-tree](../../cookbook/features/iterate-feature-tree.md)
