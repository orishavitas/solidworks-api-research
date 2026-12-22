---
title: "IPartDoc"
type: api-card
layer: B
interface: IPartDoc
tasks: [part-doc, document-management, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IPartDoc

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** IModelDoc2
**Category:** Document Management

## Overview

`IPartDoc` is a specialized document interface for part files (.SLDPRT). It inherits from `IModelDoc2` and provides part-specific operations such as accessing solid bodies, sheets, and part-specific feature manipulations. Part documents represent single solid models with features like extrusions, cuts, and sketches.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| GetBodies | object[] | Returns all solid bodies in the part |
| GetSheetBodies | object[] | Returns all sheet metal bodies in the part |
| GetSurfaceBodies | object[] | Returns all surface bodies in the part |
| GetBodyCount | int | Returns the number of bodies in the part |
| CreateFeature | IFeature | Creates a new feature in the part (not documented in baseline — requires official API reference) |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (Inherited from IModelDoc2) | | | All IModelDoc2 properties apply |

## Code Example

```csharp
// Cast document to IPartDoc
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

if (swDoc.GetType() == (int)swDocumentTypes_e.swDocPART)
{
    IPartDoc partDoc = (IPartDoc)swDoc;

    // Get bodies
    object[] bodies = (object[])partDoc.GetBodies();
    if (bodies != null)
    {
        foreach (object bodyObj in bodies)
        {
            IBody2 body = (IBody2)bodyObj;
            // Process body...
        }
    }

    // Rebuild the part
    partDoc.Rebuild((int)swRebuildOptions_e.swRebuildAll);

    // Save
    partDoc.Save();
}
```

## Important Notes

- Part documents may contain multiple bodies (multi-body parts)
- Use `GetBodies()` to access all solid bodies; check for null and use array iteration
- Bodies can be solid, surface, or sheet metal types — query appropriately
- Feature operations on parts use the inherited `FirstFeature` property and Feature Manager tree patterns from `IModelDoc2`
- (not documented in baseline — requires official API reference for advanced body manipulation)

## Related Classes

- [IModelDoc2](./IModelDoc2.md) — Parent document interface
- [ISldWorks](./ISldWorks.md) — Application-level object
- [IFeature](../features/IFeature.md) — Feature objects accessible through FirstFeature

## See Also

- SOLIDWORKS API Help — PartDoc Object
- Phase 2 Baseline — Document Management category
