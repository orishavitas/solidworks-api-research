---
title: "IModelDocExtension"
type: api-card
layer: B
interface: IModelDocExtension
tasks: [model-doc-extension, doc-extension, document-management, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IModelDocExtension

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Document extension (accessed through IModelDoc2)
**Category:** Document Management
**Confidence:** MEDIUM — core members documented from community sources; validate signatures against official API Help for production use

## Overview

`IModelDocExtension` extends `IModelDoc2` with 300+ additional members covering custom property management, advanced selection, geometric analysis, display states, appearance control, and mass properties. It is not a subclass of `IModelDoc2` — it is obtained by casting the document object directly.

This is the interface you use for:
- Custom property management (the preferred modern API over `IModelDoc2.CustomInfo2`)
- SelectByID2 — selecting entities by name/type for scripted operations
- Mass properties via `CreateMassProperty()`
- Display state and appearance management
- Save notifications and document events registration

## Access Pattern

```csharp
// IModelDocExtension is accessed by casting IModelDoc2 directly
IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;
IModelDocExtension docExt = swDoc.Extension;  // preferred — via property
// OR:
IModelDocExtension docExt2 = (IModelDocExtension)swDoc;  // direct cast also works
```

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| `CustomPropertyManager[string configName]` | ICustomPropertyManager | Gets property manager for doc-level ("") or config-specific properties |
| `SelectByID2(string Name, string Type, double X, double Y, double Z, bool Append, int Mark, object Callout, int SelectOption)` | bool | Selects an entity by name and type |
| `CreateMassProperty()` | IMassProperty | Creates a mass property calculator for the document |
| `GetReferenceCount()` | int | Returns count of external file references |
| `GetAllReferencedDocuments(bool bForceResolve)` | object[] | Returns all referenced document paths |
| `SaveAs3(string FileName, int version, int options, object pExportData, object pAdvExportData, ref int errors, ref int warnings)` | bool | Extended save-as with export data options |
| `GetDisplayStateName()` | string | Returns the active display state name |
| `GetDisplayStates()` | string[] | Returns all display state names |
| `ActivateDisplayState(string displayStateName)` | int | Activates a named display state |
| `GetDocumentType()` | int | Returns swDocumentTypes_e value |
| `GetConfigurationCount()` | int | Returns number of configurations |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| `CustomPropertyManager[configName]` | ICustomPropertyManager | Read | Indexer — pass "" for document-level, config name for config-specific |
| `Document` | IModelDoc2 | Read | Back-reference to the parent document |

## Code Examples

### Custom Property Access (preferred pattern)
```csharp
// Modern approach — use IModelDocExtension.CustomPropertyManager
// NOT IModelDoc2.CustomInfo2 (deprecated pattern)

IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

// Document-level properties (config name = "")
ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];

string val = "", resolvedVal = "";
int retVal = propMgr.Get4("Description", false, out val, out resolvedVal);
// resolvedVal contains the evaluated value (equations resolved)
// val contains the raw value (may contain equation string)

// Write a property
propMgr.Set2("Revision", "B");

// Configuration-specific property
ICustomPropertyManager configPropMgr = swDoc.Extension.CustomPropertyManager["Default"];
configPropMgr.Set2("Material", "1060 Alloy");
```

### SelectByID2 — Scripted Selection
```csharp
// Select a face, edge, vertex, feature, or sketch entity by name
// Type strings: "FACE", "EDGE", "VERTEX", "SOLIDBODY", "SKETCH", "COMPONENT"

// Select a feature by name
bool ok = swDoc.Extension.SelectByID2(
    "Boss-Extrude1",    // entity name
    "BODYFEATURE",      // type
    0, 0, 0,            // X, Y, Z (used for faces/edges; 0 for features)
    false,              // append to selection?
    0,                  // selection mark
    null,               // callout
    (int)swSelectOption_e.swSelectOptionDefault);

// Select a face at a specific point (X,Y,Z in meters)
bool faceOk = swDoc.Extension.SelectByID2(
    "",                 // empty name — use coordinates to identify
    "FACE",
    0.025, 0.010, 0,   // point on face in meters
    false, 0, null,
    (int)swSelectOption_e.swSelectOptionDefault);

// Append to selection (for multi-select operations)
swDoc.Extension.SelectByID2("Sketch1", "SKETCH", 0, 0, 0,
    true,  // append = true
    1, null, 0);
```

### Mass Properties
```csharp
// See also: features/mass-properties recipe for full example
IMassProperty mp = swDoc.Extension.CreateMassProperty();
if (mp != null)
{
    // All values in SI (kg, m, m², m³)
    Console.WriteLine($"Mass: {mp.Mass:F4} kg");
    Console.WriteLine($"Volume: {mp.Volume * 1e6:F2} cm³");

    double[] com = (double[])mp.CenterOfMass;
    Console.WriteLine($"CoM: ({com[0]*1000:F2}, {com[1]*1000:F2}, {com[2]*1000:F2}) mm");
}
```

### Display State Management
```csharp
// List all display states
string[] displayStates = (string[])swDoc.Extension.GetDisplayStates();
foreach (string ds in displayStates)
    Console.WriteLine($"Display state: {ds}");

// Activate a specific display state
int result = swDoc.Extension.ActivateDisplayState("Exploded");
if (result != (int)swDisplayStateError_e.swDisplayState_Success)
    Console.WriteLine("Failed to activate display state");
```

### Get All Referenced Documents
```csharp
// Get all files this document references (parts, assemblies, drawings)
object[] refs = (object[])swDoc.Extension.GetAllReferencedDocuments(false);
if (refs != null)
{
    foreach (string refPath in refs)
        Console.WriteLine($"References: {refPath}");
}
```

## IModelDocExtension vs IModelDoc2 — When to Use Which

| Operation | Use |
|---|---|
| Read/write custom properties | `swDoc.Extension.CustomPropertyManager` (IModelDocExtension) |
| Select by entity name/type | `swDoc.Extension.SelectByID2` (IModelDocExtension) |
| Mass properties | `swDoc.Extension.CreateMassProperty()` (IModelDocExtension) |
| Open/save/close documents | `swApp.OpenDoc6`, `swDoc.Save3` (ISldWorks / IModelDoc2) |
| Feature iteration | `swDoc.FirstFeature()` (IModelDoc2) |
| Document type check | `swDoc.GetType()` (IModelDoc2) |
| Rebuild model | `swDoc.EditRebuild3()` (IModelDoc2) |

## Member Categories (from official documentation)

`IModelDocExtension` groups its 300+ members into these areas:

| Category | Example Members |
|---|---|
| Custom Properties | `CustomPropertyManager`, `DeleteCustomProperty` |
| Selection | `SelectByID2`, `SelectByRay`, `MultiSelect2` |
| Mass Properties | `CreateMassProperty` |
| Display States | `GetDisplayStates`, `ActivateDisplayState`, `GetDisplayStateName` |
| Appearance | `OverrideComponentColor`, `RemoveComponentColorOverride` |
| References | `GetAllReferencedDocuments`, `GetReferenceCount` |
| Save/Export | `SaveAs3`, `ExportToDWG2`, `Print3` |
| Geometry Analysis | `GetSurfaceArea`, `EvaluateSurfaceArea` |
| Sketching | `InsertSketch`, sketch coordinate queries |
| Events Registration | `AddPmpSelectionFilterEventHandler` |
| Miscellaneous | `GetDocumentType`, `GetConfigurationCount`, `RunCommand` |

## Common Pitfalls

- **Problem:** `CustomPropertyManager[""]` returns null
  - **Fix:** The document must be fully loaded. Call after `OpenDoc6` returns and check `swDoc != null`.

- **Problem:** `SelectByID2` returns false
  - **Fix:** Entity name is case-sensitive and must match exactly as shown in the FeatureManager tree. Use the SOLIDWORKS macro recorder to capture the correct name/type combination.

- **Problem:** Coordinates in `SelectByID2` seem ignored for faces
  - **Fix:** For `"FACE"` and `"EDGE"` types, the X/Y/Z coordinates are used to disambiguate which face/edge when multiple share a name. They must be in **meters** in the document's coordinate system.

- **Problem:** `GetAllReferencedDocuments` returns null on a part file
  - **Fix:** Parts have no referenced documents unless they contain inserted parts. Pass `bForceResolve = true` if references may be unresolved (lightweight mode).

## Related Classes

- [IModelDoc2](./IModelDoc2.md) — Core document interface; IModelDocExtension extends it
- [ICustomPropertyManager](../custom-properties/ICustomPropertyManager.md) — Returned by `CustomPropertyManager[configName]`
- [IMassProperty](./IModelDoc2.md) — Returned by `CreateMassProperty()`
- [IFeature](../features/IFeature.md) — Feature objects accessed via IModelDoc2

## See Also

- SOLIDWORKS API Help — ModelDocExtension Object (complete 300+ member list)
- Cookbook: [get-set-custom-properties](../../cookbook/document-management/get-set-custom-properties.md)
- Cookbook: [mass-properties](../../cookbook/features/mass-properties.md)
