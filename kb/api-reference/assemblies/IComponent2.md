---
title: "IComponent2"
type: api-card
layer: B
interface: IComponent2
tasks: [component2, assemblies, api-card]
confidence: high
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IComponent2

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** COM interface (accessed through IAssemblyDoc)
**Category:** Assemblies
**Confidence:** HIGH — core members confirmed from multiple sources and code examples

## Overview

`IComponent2` represents a single component instance within an assembly — a reference to a part or sub-assembly document placed with position and orientation constraints. One part file can appear as multiple `IComponent2` instances in the same assembly (each with its own transform).

Key distinction: `IComponent2` is the **instance** in the assembly. The underlying **document** (geometry, features, properties) is accessed via `GetModelDoc2()`.

## Access Pattern

```csharp
IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;

// true = top-level only | false = all components at every nesting level (flat)
object[] comps = (object[])swAsm.GetComponents(true);

foreach (IComponent2 comp in comps)
{
    // work with comp...
}
```

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| `GetPathName()` | string | Full absolute file path of the referenced document |
| `GetModelDoc2()` | IModelDoc2 | Opens and returns the component's document; may be null for suppressed/lightweight |
| `GetChildren()` | object[] | Child IComponent2 instances (for sub-assemblies; null for parts) |
| `GetParent()` | IComponent2 | Parent component (null if top-level) |
| `SetSuppressed2(int suppressState, int configAction, object configNames)` | bool | Suppresses or unsuppresses the component |
| `GetConfigurationName()` | string | Configuration of the referenced document used by this instance |
| `SetVisibility(int visibilityState, int configOptions, object configNames)` | void | Shows or hides the component |
| `GetVisibility()` | bool | Returns true if component is visible |
| `GetTransform2()` | MathTransform | 4×4 transform matrix giving position/orientation in assembly space |
| `GetExternalSketchRelationCount()` | int | Number of external sketch relations on the component |
| `GetReferenceComponent()` | IComponent2 | For mirrored/patterned components, returns the seed component |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| `Name2` | string | Read | Instance name with path notation: `"SubAsm-1/Part-2@1"` |
| `IsSuppressed()` | bool | Read (method) | True if component is suppressed in the active configuration |
| `IsVirtual` | bool | Read | True if component is virtual (saved inside assembly, no external file) |
| `IsPatternInstance` | bool | Read | True if created by a pattern feature |

## Code Examples

### Iterate Top-Level Components
```csharp
IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
object[] comps = (object[])swAsm.GetComponents(true);  // top-level only

if (comps == null) { Console.WriteLine("No components."); return; }

foreach (IComponent2 comp in comps)
{
    if (comp.IsSuppressed()) continue;  // skip suppressed

    Console.WriteLine($"Component: {comp.Name2}");
    Console.WriteLine($"  File: {comp.GetPathName()}");
    Console.WriteLine($"  Config: {comp.GetConfigurationName()}");
    Console.WriteLine($"  Virtual: {comp.IsVirtual}");
}
```

### Access the Component's Document
```csharp
foreach (IComponent2 comp in comps)
{
    if (comp.IsSuppressed()) continue;

    // GetModelDoc2() may return null for:
    // - Suppressed components
    // - Lightweight components (not fully resolved)
    // - Components whose file is missing
    IModelDoc2 compDoc = comp.GetModelDoc2() as IModelDoc2;
    if (compDoc == null)
    {
        Console.WriteLine($"  {comp.Name2}: document not loaded (lightweight or suppressed)");
        continue;
    }

    // Now access the document's properties, features, mass, etc.
    ICustomPropertyManager propMgr = compDoc.Extension.CustomPropertyManager[""];
    string val = "", resolved = "";
    propMgr.Get4("Description", false, out val, out resolved);
    Console.WriteLine($"  {comp.Name2}: {resolved}");
}
```

### Get Transform (Position in Assembly)
```csharp
// Transform is a 4x4 matrix in meters
// Useful for computing distances, checking alignment

IMathTransform transform = (IMathTransform)comp.GetTransform2();
if (transform != null)
{
    // ArrayData returns double[16]: rotation matrix (3x3) + translation (3) + scale
    double[] data = (double[])transform.ArrayData;
    // Translation is at indices [9], [10], [11] — in meters
    double x = data[9], y = data[10], z = data[11];
    Console.WriteLine($"  Position: ({x*1000:F2}, {y*1000:F2}, {z*1000:F2}) mm");
}
```

### Recursive Assembly Tree Walk
```csharp
void WalkComponents(IComponent2 comp, int depth)
{
    string indent = new string(' ', depth * 2);
    Console.WriteLine($"{indent}{comp.Name2}");

    object[] children = (object[])comp.GetChildren();
    if (children == null) return;

    foreach (IComponent2 child in children)
        WalkComponents(child, depth + 1);
}

// Start from top level
object[] topLevel = (object[])swAsm.GetComponents(true);
foreach (IComponent2 comp in topLevel)
    WalkComponents(comp, 0);
```

### Suppress and Unsuppress
```csharp
// Suppress in active configuration only
comp.SetSuppressed2(
    (int)swComponentSuppressionState_e.swComponentSuppressed,
    (int)swComponentConfigurationOpts2_e.swComponentThisConfiguration,
    null);

// Unsuppress
comp.SetSuppressed2(
    (int)swComponentSuppressionState_e.swComponentFullyResolved,
    (int)swComponentConfigurationOpts2_e.swComponentThisConfiguration,
    null);

swDoc.EditRebuild3();
```

## GetComponents(bool) — topLevel Parameter

| Value | Returns |
|---|---|
| `true` | Top-level components only (direct children of assembly) |
| `false` | ALL components at every nesting level, as a flat array |

Use `false` for BOM generation (flat list). Use `true` + `GetChildren()` for tree traversal.

## Component Name2 Path Notation

`Name2` uses `/` to show nesting level:
- `"Part-1"` — top-level part
- `"SubAsm-1/Part-2"` — Part-2 inside SubAsm-1
- `"SubAsm-1/SubAsm-2/Part-3"` — three levels deep

When using `GetComponents(false)` (all components), you can determine depth by counting `/` in `Name2`.

## Common Pitfalls

- **Problem:** `GetModelDoc2()` returns null
  - **Fix:** Component may be suppressed (`IsSuppressed()` = true) or lightweight (not fully resolved). Call `comp.SetSuppressed2(swComponentFullyResolved, ...)` to resolve lightweight components, or check `IsSuppressed()` and skip.

- **Problem:** `GetComponents(true)` vs `GetComponents(false)` confusion
  - **Fix:** `true` = top-level only. `false` = flat list of ALL descendants. Counterintuitive naming — `true` means "top-level only", NOT "include all".

- **Problem:** `SetVisibility` has no effect
  - **Fix:** Must call `swDoc.EditRebuild3()` after visibility changes, and ensure the component is not suppressed (suppressed components can't be shown/hidden independently).

- **Problem:** Virtual components have no file path
  - **Fix:** `GetPathName()` returns the assembly path + component name for virtual components. Check `IsVirtual` before trying to open the file.

## Related Classes

- [IAssemblyDoc](../document-management/IAssemblyDoc.md) — Assembly containing components; `GetComponents()`
- [IModelDoc2](../document-management/IModelDoc2.md) — The component's underlying document
- [ICustomPropertyManager](../custom-properties/ICustomPropertyManager.md) — Properties on the component doc

## See Also

- SOLIDWORKS API Help — Component2 Object
- Cookbook: [get-components](../../cookbook/assemblies/get-components.md)
- Cookbook: [navigate-assembly-tree](../../cookbook/assemblies/navigate-assembly-tree.md)
- Cookbook: [extract-bom-to-csv](../../cookbook/assemblies/extract-bom-to-csv.md)
