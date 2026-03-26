# IComponent2

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** COM interface (accessed through assemblies)
**Category:** Assemblies

## Overview

`IComponent2` represents a single component (part instance) within an assembly. Components are references to part or sub-assembly documents placed in an assembly with position and orientation constraints. The component interface provides access to component properties (name, path, configuration), manipulation (transform, visibility), and hierarchical relationships (subassemblies). Component iteration and manipulation are essential for assembly automation.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| GetName2 | string | Returns the component name with path notation |
| GetPathName | string | Returns the full file path of the referenced document |
| GetVisibility | int | Returns component visibility state |
| SetVisibility | int | Sets component visibility (show/hide) |
| GetTransform | MathTransform | Returns the component's position and orientation (not documented in baseline — requires official API reference) |
| GetChildren | object[] | Returns child components (for subassemblies) |
| GetConfigurationName | string | Returns the active configuration name for this component |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| Name2 | string | Read | Component name with path notation (e.g., "Part-1") |
| PathName | string | Read | Full file path of the referenced document |

## Code Example

```csharp
// Navigate and manipulate assembly components
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

if (swDoc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY)
{
    IAssemblyDoc asmDoc = (IAssemblyDoc)swDoc;

    // Get top-level components
    object[] components = (object[])asmDoc.GetComponents(false);

    foreach (object compObj in components)
    {
        IComponent2 comp = (IComponent2)compObj;

        string compName = comp.Name2;
        string compPath = comp.GetPathName();
        int visibility = comp.GetVisibility();

        Console.WriteLine($"Component: {compName}");
        Console.WriteLine($"Path: {compPath}");
        Console.WriteLine($"Visible: {visibility == 0}");

        // Get child components (for subassemblies)
        object[] children = (object[])comp.GetChildren();
        if (children != null)
        {
            foreach (object childObj in children)
            {
                IComponent2 child = (IComponent2)childObj;
                Console.WriteLine($"  Child: {child.Name2}");
            }
        }

        // Change visibility
        comp.SetVisibility(0); // Hide component
    }

    // Rebuild assembly after changes
    asmDoc.Rebuild((int)swRebuildOptions_e.swRebuildAll);
}
```

## Important Notes

- Components are accessed through `IAssemblyDoc.GetComponents()` as an array (not sequential)
- Use `GetComponents(false)` for top-level components, `GetComponents(true)` for all components recursively
- Component names use path notation (e.g., "Part-1", "Subasm-1/Part-2") for hierarchy visibility
- Components are references to part/assembly documents — the actual geometry is in the referenced file
- Visibility changes are useful for selective component display and performance optimization
- GetChildren provides access to components within subassemblies
- (not documented in baseline — requires official API reference for transformation and constraint details)
- Large assembly performance optimization often involves selective component visibility

## Related Classes

- [IAssemblyDoc](../document-management/IAssemblyDoc.md) — Assembly containing components
- [IModelDoc2](../document-management/IModelDoc2.md) — Referenced document (part or subassembly)

## See Also

- SOLIDWORKS API Help — Component2 Object
- Phase 2 Baseline — Assemblies category
- Pattern reference — Assembly Component Iteration
