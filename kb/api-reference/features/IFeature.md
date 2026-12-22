---
title: "IFeature"
type: api-card
layer: B
interface: IFeature
tasks: [feature, features, api-card]
confidence: high
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IFeature

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Feature base object (COM)
**Category:** Features

## Overview

`IFeature` represents a single feature in the SOLIDWORKS Feature Manager tree. Features are the building blocks of models (extrusions, cuts, sketches, etc.). The feature interface provides navigation through the tree (first → next pattern) and access to feature-specific data through `GetDefinition()`, which returns feature-specific data objects like `IExtrudeFeatureData2` or `ISketch`.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| GetNextFeature | IFeature | Returns the next feature in the Feature Manager tree |
| GetTypeName2 | string | Returns the feature type as a string (e.g., "Extrude", "Sketch") |
| GetDefinition | object | Returns the feature-specific data object (e.g., IExtrudeFeatureData2, ISketch) |
| GetID | int | Returns the feature's unique ID |
| GetName | string | Returns the feature name |
| SetName | void | Sets the feature name |
| Select | bool | Selects the feature in the model tree |
| GetErrorCode | int | Returns any error codes associated with the feature |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| Name | string | Read/Write | Feature name as displayed in Feature Manager |

## Code Example

```csharp
// Iterate features in Feature Manager tree
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

IFeature swFeat = swDoc.FirstFeature;
while (swFeat != null)
{
    string featType = swFeat.GetTypeName2();
    string featName = swFeat.GetName();
    Console.WriteLine($"Feature: {featName} (Type: {featType})");

    // Access feature-specific data
    object featData = swFeat.GetDefinition();

    if (featType == "Extrude")
    {
        IExtrudeFeatureData2 extrudeData = (IExtrudeFeatureData2)featData;
        // Access extrude-specific parameters...
    }
    else if (featType == "Sketch")
    {
        ISketch sketch = (ISketch)featData;
        // Access sketch-specific properties...
    }

    swFeat = swFeat.GetNextFeature();
}
```

## Important Notes

- Features are accessed sequentially through FirstFeature (on IModelDoc2) and GetNextFeature (chain pattern), not as an array
- Feature type is determined via `GetTypeName2()` — returns string names like "Extrude", "Cut", "Sketch", "Fillet", etc.
- Feature-specific data is accessed through `GetDefinition()` which returns a COM object that must be cast to the appropriate data interface type
- Feature names can be modified via `SetName()` but should be done carefully to avoid breaking downstream dependencies
- GetErrorCode can indicate warnings or errors in the feature
- This architecture follows the "split" pattern: Specific Feature Object (IFeature) + Feature Data Object (contains parameters)

## Related Classes

- [IModelDoc2](../document-management/IModelDoc2.md) — Document containing features (FirstFeature property)
- [IExtrudeFeatureData2](./IExtrudeFeatureData2.md) — Extrude feature data
- [ISketch](./ISketch.md) — Sketch feature data

## See Also

- SOLIDWORKS API Help — Feature Object
- Phase 2 Baseline — Features & Sketches category
- Pattern reference — Feature Manager Tree Iteration
