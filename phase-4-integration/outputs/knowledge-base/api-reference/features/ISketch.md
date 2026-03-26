# ISketch

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Sketch feature object (COM)
**Category:** Features

## Overview

`ISketch` represents a sketch feature in the Feature Manager tree. Sketches are 2D profiles that form the basis for extrusions, cuts, and other 3D features. The sketch interface provides access to sketch properties, entities (lines, circles, arcs), relations, and sketch editing capabilities. Sketches can be accessed either as features (through IFeature.GetDefinition()) or as the definition of extrude/cut features.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| GetEntityCount | int | Returns the number of sketch entities |
| GetEntity | object | Returns a sketch entity by index |
| GetSketchPoints | object[] | Returns all sketch points |
| GetSketchLines | object[] | Returns all sketch lines |
| GetSketchArcs | object[] | Returns all sketch arcs |
| GetSketchCircles | object[] | Returns all sketch circles |
| Edit | bool | Enters sketch edit mode |
| ExitEdit | bool | Exits sketch edit mode |
| GetConstraints | object[] | Returns all constraints in the sketch (not documented in baseline — requires official API reference) |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (not documented in baseline — requires official API reference) | | | Query SOLIDWORKS API Help for complete property list |

## Code Example

```csharp
// Access sketch through extrude feature
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

IFeature swFeat = swDoc.FirstFeature;
while (swFeat != null)
{
    if (swFeat.GetTypeName2() == "Extrude")
    {
        IExtrudeFeatureData2 extrudeData = (IExtrudeFeatureData2)swFeat.GetDefinition();
        ISketch sketch = extrudeData.GetSketch();

        if (sketch != null)
        {
            int entityCount = sketch.GetEntityCount();
            Console.WriteLine($"Sketch has {entityCount} entities");

            // Access sketch entities
            object[] points = (object[])sketch.GetSketchPoints();
            object[] lines = (object[])sketch.GetSketchLines();
            object[] circles = (object[])sketch.GetSketchCircles();

            // (Iteration and entity processing would follow...)
        }
    }

    swFeat = swFeat.GetNextFeature();
}
```

## Important Notes

- Sketches are fundamental to 3D modeling and are accessed through features that use them (extrude, cut, pad, etc.)
- Sketch entities include points, lines, arcs, circles, and other geometric elements
- Edit mode must be entered via `Edit()` before modifying sketch entities
- Exit edit mode via `ExitEdit()` after modifications
- (not documented in baseline — requires official API reference for detailed entity manipulation and constraint handling)
- Sketch-based automation enables parametric design workflows

## Related Classes

- [IFeature](./IFeature.md) — Sketch as a feature in the Feature Manager
- [IExtrudeFeatureData2](./IExtrudeFeatureData2.md) — Extrude feature that uses sketches
- [IModelDoc2](../document-management/IModelDoc2.md) — Parent document

## See Also

- SOLIDWORKS API Help — Sketch Object
- Phase 2 Baseline — Features & Sketches category
- Use cases — Parametric design automation, sketch constraint programming
