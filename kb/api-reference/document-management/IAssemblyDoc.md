---
title: "IAssemblyDoc"
type: api-card
layer: B
interface: IAssemblyDoc
tasks: [assembly-doc, document-management, api-card]
confidence: high
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IAssemblyDoc

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** IModelDoc2
**Category:** Document Management

## Overview

`IAssemblyDoc` is a specialized document interface for assembly files (.SLDASM). It inherits from `IModelDoc2` and provides assembly-specific operations such as component manipulation, assembly tree navigation, and performance optimization for large assemblies. Assembly documents contain multiple component references organized in a hierarchical tree structure.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| GetComponents | object[] | Returns array of components in the assembly (top-level or all) |
| GetComponentCount | int | Returns the total number of components |
| GetConfigurationNames | string[] | Returns configuration names in the assembly |
| Rebuild | bool | (Inherited) Rebuilds the entire assembly |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (Inherited from IModelDoc2) | | | All IModelDoc2 properties apply |

## Code Example

```csharp
// Cast document to IAssemblyDoc
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

if (swDoc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY)
{
    IAssemblyDoc asmDoc = (IAssemblyDoc)swDoc;

    // Get top-level components only (false = top-level only)
    object[] components = (object[])asmDoc.GetComponents(false);

    if (components != null)
    {
        foreach (object compObj in components)
        {
            IComponent2 comp = (IComponent2)compObj;
            string compName = comp.Name2;
            // Process component...
        }
    }

    // For all components recursively, use true
    object[] allComponents = (object[])asmDoc.GetComponents(true);

    // Rebuild assembly
    asmDoc.Rebuild((int)swRebuildOptions_e.swRebuildAll);

    // Save assembly
    asmDoc.Save();
}
```

## Important Notes

- Use `GetComponents(false)` for top-level components only
- Use `GetComponents(true)` for all components recursively
- Always check for null when accessing component arrays
- Component iteration uses array pattern (unlike Feature Manager which uses sequential next pattern)
- Assembly rebuild is computationally expensive, especially for large assemblies — minimize rebuild calls during batch operations
- For large assembly performance optimization, suppress screen redraws using `ISldWorks.SetUserPreferenceIntegerValue`

## Related Classes

- [IModelDoc2](./IModelDoc2.md) — Parent document interface
- [ISldWorks](./ISldWorks.md) — Application-level object
- [IComponent2](../assemblies/IComponent2.md) — Component objects in assemblies
- [IFeature](../features/IFeature.md) — Feature objects accessible through FirstFeature

## See Also

- SOLIDWORKS API Help — AssemblyDoc Object
- Phase 2 Baseline — Assemblies category
- Pattern reference — Assembly Component Iteration
