---
title: "IModelDoc2"
type: api-card
layer: B
interface: IModelDoc2
tasks: [model-doc2, document-management, api-card]
confidence: high
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IModelDoc2

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Root object (COM)
**Category:** Document Management

## Overview

`IModelDoc2` is the document-level object representing an open SOLIDWORKS document. It governs document-level actions such as rebuilding, managing custom properties, adding configurations, and provides access to the feature manager tree and document metadata. This interface is inherited by specialized document types (`IPartDoc`, `IAssemblyDoc`, `IDrawingDoc`).

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| Rebuild | bool | Rebuilds the entire document |
| Save | bool | Saves the document to disk |
| SaveAs | bool | Saves the document with a new name or path |
| GetType | int | Returns the document type (swDocPART, swDocASSEMBLY, swDocDRAWING) |
| GetFirstFeature | IFeature | Returns the first feature in the Feature Manager tree |
| FirstFeature | IFeature | (Property) Accesses the first feature in the Feature Manager tree |
| GetCustomPropertyManager | ICustomPropertyManager | Accesses custom properties for the document |
| GetTitle | string | Returns the document title (filename without path) |
| GetPathName | string | Returns the full file path of the document |
| AddConfiguration | string | Adds a new configuration to the document |
| GetConfigurationCount | int | Returns the number of configurations in the document |
| GetConfigurationNames | string[] | Returns all configuration names |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| Title | string | Read | Document title (filename) |
| PathName | string | Read | Full file path of the document |
| Modified | bool | Read | Whether document has unsaved changes |
| IsModified | bool | Read | (Not documented in baseline — requires official API reference) |

## Key Events (if any)

| Event | Description |
|-------|-------------|
| OnSave | Triggered before document save |
| OnSaveAs | Triggered before Save As operation |
| OnLoadCompleted | Triggered when document finishes loading |

## Code Example

```csharp
// Get active document and perform operations
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

if (swDoc != null)
{
    // Determine document type
    int docType = swDoc.GetType();

    // Rebuild document
    swDoc.Rebuild((int)swRebuildOptions_e.swRebuildAll);

    // Get custom properties
    ICustomPropertyManager custPropMgr = swDoc.GetCustomPropertyManager("");

    // Iterate features
    IFeature swFeat = swDoc.FirstFeature;
    while (swFeat != null)
    {
        string featType = swFeat.GetTypeName2();
        swFeat = swFeat.GetNextFeature();
    }

    // Save document
    swDoc.Save();
}
```

## Important Notes

- `IModelDoc2` is accessed through `ISldWorks.ActiveDoc` or via `OpenDoc6`
- Cast to specific document type (`IPartDoc`, `IAssemblyDoc`, `IDrawingDoc`) for type-specific operations
- The Feature Manager tree is accessed sequentially (FirstFeature → NextFeature pattern), not as an array
- Custom properties are accessed through a dedicated interface (`ICustomPropertyManager`) obtained from the document
- Rebuild is computationally expensive — batch operations should minimize rebuild calls
- Always check for null when accessing document references

## Related Classes

- [ISldWorks](./ISldWorks.md) — Application-level object
- [IPartDoc](./IPartDoc.md) — Part document specialization
- [IAssemblyDoc](./IAssemblyDoc.md) — Assembly document specialization
- [IDrawingDoc](./IDrawingDoc.md) — Drawing document specialization
- [IModelDocExtension](./IModelDocExtension.md) — Extended document functionality (300+ additional members)
- [ICustomPropertyManager](../custom-properties/ICustomPropertyManager.md) — Custom property management
- [IFeature](../features/IFeature.md) — Feature Manager tree objects

## See Also

- SOLIDWORKS API Help — ModelDoc2 Object
- Phase 2 Baseline — Document Management category
