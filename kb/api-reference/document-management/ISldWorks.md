---
title: "ISldWorks"
type: api-card
layer: B
interface: ISldWorks
tasks: [sldworks, document-management, api-card]
confidence: high
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# ISldWorks

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Root object (COM)
**Category:** Document Management

## Overview

`ISldWorks` is the root application object representing the SOLIDWORKS application itself. It provides application-level functionality including opening, closing, and creating documents, managing add-ins, manipulating toolbars, and arranging windows. All API interactions begin by obtaining a reference to this object.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| OpenDoc6 | IModelDoc2 | Opens a document file and returns the document object |
| CreateDocument | IModelDoc2 | Creates a new document (part, assembly, or drawing) |
| CloseDoc | bool | Closes a document |
| GetActiveDoc | IModelDoc2 | Returns the currently active document |
| GetFirstDocument | IModelDoc2 | Returns the first open document |
| GetNextDocument | IModelDoc2 | Returns the next open document in the collection |
| SetUserPreferenceIntegerValue | bool | Sets user preference integer values (performance, UI options) |
| GetUserPreferenceIntegerValue | int | Retrieves user preference integer values |
| RunCommand | int | Executes menu commands |
| GetVersion | int | Returns the SOLIDWORKS version number |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| ActiveDoc | IModelDoc2 | Read | Gets the currently active document |
| Visible | bool | Read/Write | Controls visibility of the SOLIDWORKS window |

## Important Notes

- `ISldWorks` is the starting point for all API code. Obtain it through connection patterns (ROT, Activator.CreateInstance, Marshal.GetActiveObject)
- The application object remains valid as long as SOLIDWORKS is running
- Document collections are accessed sequentially (first → next pattern), not as arrays
- User preference settings via `SetUserPreferenceIntegerValue` are critical for performance optimization during batch operations

## Connection Patterns

### VBA (Built-in)
```vba
Set swApp = Application.SldWorks
```

### C# — ROT (Recommended for Production)
```csharp
// See CodeStack ROT examples for full implementation
SldWorks swApp = GetSolidWorksInstanceViaROT(processId);
```

### C# — Activator.CreateInstance (Quick Prototype)
```csharp
Type swType = Type.GetTypeFromProgID("SldWorks.Application");
SldWorks swApp = (SldWorks)Activator.CreateInstance(swType);
swApp.Visible = true;
```

### C# — Marshal.GetActiveObject (Strict)
```csharp
SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
```

## Related Classes

- [IModelDoc2](./IModelDoc2.md) — Document-level operations
- [IPartDoc](./IPartDoc.md) — Part-specific operations
- [IAssemblyDoc](./IAssemblyDoc.md) — Assembly-specific operations
- [IDrawingDoc](./IDrawingDoc.md) — Drawing-specific operations

## See Also

- SOLIDWORKS API Help — Application Object
- CodeStack ROT Examples — Multi-session management
