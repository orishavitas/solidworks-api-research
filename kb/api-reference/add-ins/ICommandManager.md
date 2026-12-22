---
title: "ICommandManager"
type: api-card
layer: B
interface: ICommandManager
tasks: [command-manager, add-ins, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# ICommandManager

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** COM interface (created through callbacks)
**Category:** Add-ins

## Overview

`ICommandManager` provides programmatic control over SOLIDWORKS menus, toolbars, and command buttons. It allows add-ins to register custom commands that appear in the SOLIDWORKS menu system and toolbar, enabling users to launch add-in functionality from the familiar SOLIDWORKS UI. Command Manager is essential for creating production-grade add-ins with proper UI integration.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| AddMenu | (varies) | Creates a new custom menu (not documented in baseline — requires official API reference) |
| AddToolbar | (varies) | Creates a new custom toolbar (not documented in baseline — requires official API reference) |
| AddCommand | bool | Registers a custom command that appears in menus/toolbars |
| RemoveCommand | bool | Removes a registered command |
| SetToolbarState | bool | Shows/hides a toolbar |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (not documented in baseline — requires official API reference) | | | Query SOLIDWORKS API Help for property details |

## Code Example

```csharp
// Register a custom command in an add-in
public void RegisterCustomCommand(SldWorks swApp)
{
    ICommandManager cmdMgr = swApp.GetCommandManager(addinCookie);

    // (Detailed command registration not documented in baseline)
    // Typical pattern:
    // - Create menu group or toolbar
    // - Register command with unique ID
    // - Set icon, tooltip, callback handler
    // - Command callback invokes add-in functionality when user clicks
}
```

## Important Notes

- Command Manager is accessed through `ISldWorks.GetCommandManager()` in the add-in's ConnectToSW method
- Custom commands appear in menus and can be added to toolbars
- Each command must have a unique ID within the add-in
- Command icons, tooltips, and callback handlers are configured during registration
- (not documented in baseline — requires official API reference for complete command registration details)
- Commands are the standard way to launch PropertyManager pages, execute macros, or trigger add-in functionality
- Removing commands in DisconnectFromSW is important for clean uninstallation

## Related Classes

- [ISwAddin](./ISwAddin.md) — Add-in interface that uses Command Manager
- [IPropertyManagerPage2](./IPropertyManagerPage2.md) — UI launched via commands

## See Also

- SOLIDWORKS API Help — CommandManager Object
- Phase 2 Baseline — Add-in Development & Custom User Interfaces category
- Frameworks — xCAD.NET, SwEx Framework for simplified command registration
