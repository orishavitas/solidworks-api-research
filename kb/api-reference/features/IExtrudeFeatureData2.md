---
title: "IExtrudeFeatureData2"
type: api-card
layer: B
interface: IExtrudeFeatureData2
tasks: [extrude-feature-data2, feature-data2, features, api-card]
confidence: high
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IExtrudeFeatureData2

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Feature data object (COM)
**Category:** Features

## Overview

`IExtrudeFeatureData2` represents the parameter data for an extrude feature. It is accessed through `IFeature.GetDefinition()` when the feature type is "Extrude". This interface provides access to extrusion parameters such as depth, direction, sketch selection, and symmetry options. Extrusions are among the most common features in part modeling.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| GetSketch | ISketch | Returns the sketch used for the extrusion |
| SetSketch | bool | Sets the sketch for the extrusion |
| GetDepth | double | Returns the extrusion depth |
| SetDepth | bool | Sets the extrusion depth |
| GetDirection | object | Returns the direction vector for the extrusion (not documented in baseline — requires official API reference) |
| GetSymmetric | bool | Returns whether the extrusion is symmetric |
| SetSymmetric | bool | Sets symmetric extrusion |
| GetTwoDirectionDepth | double | Returns the second direction depth (for 2-way extrusions) |
| GetDraft | double | Returns any draft angle applied |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| Depth | double | Read/Write | Extrusion depth value |
| Sketch | ISketch | Read/Write | The sketch used for extrusion |

## Code Example

```csharp
// Access extrude feature data
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

IFeature swFeat = swDoc.FirstFeature;
while (swFeat != null)
{
    if (swFeat.GetTypeName2() == "Extrude")
    {
        IExtrudeFeatureData2 extrudeData = (IExtrudeFeatureData2)swFeat.GetDefinition();

        // Read parameters
        double depth = extrudeData.GetDepth();
        bool isSymmetric = extrudeData.GetSymmetric();
        ISketch sketch = extrudeData.GetSketch();

        Console.WriteLine($"Extrude depth: {depth}");
        Console.WriteLine($"Symmetric: {isSymmetric}");

        // Modify parameters (example)
        extrudeData.SetDepth(depth * 1.5);
        extrudeData.SetSymmetric(!isSymmetric);

        // Rebuild to apply changes
        swDoc.Rebuild((int)swRebuildOptions_e.swRebuildAll);
    }

    swFeat = swFeat.GetNextFeature();
}
```

## Important Notes

- `IExtrudeFeatureData2` is accessed through `IFeature.GetDefinition()` only when the feature type is "Extrude"
- Always verify feature type with `GetTypeName2()` before casting to `IExtrudeFeatureData2`
- Modifying feature data requires calling `IModelDoc2.Rebuild()` to apply changes to the model
- Extrusion depth is a critical parameter; changing it programmatically allows batch feature updates
- (not documented in baseline — requires official API reference for direction and draft angle details)

## Related Classes

- [IFeature](./IFeature.md) — Feature wrapper object (accessed via GetDefinition)
- [ISketch](./ISketch.md) — Sketch used for extrusion profile
- [IModelDoc2](../document-management/IModelDoc2.md) — Parent document

## See Also

- SOLIDWORKS API Help — ExtrudeFeatureData2 Object
- Phase 2 Baseline — Features & Sketches category
- Pattern reference — Feature Manager Tree Iteration, Feature Data Access
