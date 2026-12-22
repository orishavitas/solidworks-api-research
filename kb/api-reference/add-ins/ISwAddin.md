---
title: "ISwAddin"
type: api-card
layer: B
interface: ISwAddin
tasks: [sw-addin, add-ins, api-card]
confidence: high
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# ISwAddin

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** COM interface (must be implemented by add-in DLLs)
**Category:** Add-ins

## Overview

`ISwAddin` is the core interface that all SOLIDWORKS add-ins must implement. Add-ins are persistent COM-based DLL modules that load with SOLIDWORKS and provide extended functionality. Implementing this interface allows registration as a SOLIDWORKS add-in, with event hooks for startup (ConnectToSW) and shutdown (DisconnectFromSW). Add-ins are the preferred development model for production tools and custom UI integration.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| ConnectToSW | bool | Called when add-in is loaded; receives ISldWorks instance |
| DisconnectFromSW | bool | Called when add-in is unloaded; perform cleanup here |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (not standard COM properties) | | | Use methods for lifecycle management |

## Code Example

```csharp
// Minimal add-in implementation
[ComVisible(true)]
[Guid("YOUR-GUID-HERE")]
public class MyAddIn : ISwAddin
{
    private SldWorks swApp;

    public bool ConnectToSW(object thisISW, int cookie)
    {
        swApp = (SldWorks)thisISW;
        swApp.SendMsgToUser("My Add-in Loaded");

        // Initialize custom UI, event listeners, etc.
        // Setup PropertyManager pages, toolbars, etc.

        return true;
    }

    public bool DisconnectFromSW()
    {
        // Cleanup: unregister event handlers, save state
        swApp = null;
        return true;
    }
}
```

## Add-in Registration

Add-ins require registry entries:
```
HKEY_LOCAL_MACHINE\SOFTWARE\SolidWorks\AddIns\{GUID}
  - Title: "My Custom Tool"
  - Description: "Description of my add-in"
```

## Important Notes

- All SOLIDWORKS add-ins must implement `ISwAddin`
- The `ConnectToSW()` method receives the `ISldWorks` instance — this is the entry point to the API
- The `cookie` parameter is used internally by SOLIDWORKS and should be stored
- Add-ins are in-process (same memory space as SOLIDWORKS) — critical for performance-sensitive geometry operations
- Add-ins must be registered via Windows registry with a unique GUID
- COM type library conflicts can occur when multiple add-ins use mismatched COM interop versions — use Primary Interop Assemblies (PIA) and set "Embed Interop Types" to False
- Event subscription typically happens in ConnectToSW
- Cleanup (event unsubscription) must happen in DisconnectFromSW

## Related Classes

- [ISldWorks](../document-management/ISldWorks.md) — Application object passed to ConnectToSW
- [IPropertyManagerPage2](./IPropertyManagerPage2.md) — Custom UI implementation
- [ICommandManager](./ICommandManager.md) — Menu and toolbar management

## See Also

- SOLIDWORKS API Help — ISwAddin Interface
- Phase 2 Baseline — Add-in Development & Custom User Interfaces category
- Best practices — COM type library configuration, PIA usage
