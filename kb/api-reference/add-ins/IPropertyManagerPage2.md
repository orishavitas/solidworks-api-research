---
title: "IPropertyManagerPage2"
type: api-card
layer: B
interface: IPropertyManagerPage2
tasks: [property-manager-page2, manager-page2, add-ins, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IPropertyManagerPage2

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** COM interface (created through callbacks)
**Category:** Add-ins

## Overview

`IPropertyManagerPage2` is the interface for creating custom UI panels in the SOLIDWORKS PropertyManager pane (the panel that appears on the right side of the SOLIDWORKS window). PropertyManager pages provide custom controls like text boxes, checkboxes, dropdowns, and buttons, allowing add-ins to build UI without external windows. This is a key tool for creating native-looking custom tools integrated directly into SOLIDWORKS.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| AddControl | (various return types) | Adds controls to the page (text boxes, checkboxes, dropdowns, buttons) |
| GetInputs | (varies) | Retrieves current values from page controls |
| SetControlValue | bool | Sets a control's value programmatically |
| GetControlValue | object | Gets a control's current value |
| Show | int | Displays the PropertyManager page |
| Close | int | Closes the PropertyManager page |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (not documented in baseline — requires official API reference) | | | Query SOLIDWORKS API Help for property details |

## Code Example

```csharp
// Create a PropertyManager page in an add-in
public void CreatePropertyManagerPage(SldWorks swApp)
{
    // Typical pattern (details not documented in baseline)
    // IPropertyManagerPage2 page = swApp.CreatePropertyManagerPage(...);

    // Add controls to the page
    // page.AddControl("TextBox", "Enter value:");
    // page.AddControl("CheckBox", "Enable option");
    // page.AddControl("Button", "Execute");

    // Show the page
    // page.Show();

    // Handle events and retrieve values when user interacts with controls
}
```

## Important Notes

- PropertyManager pages are custom UI panels that integrate seamlessly with SOLIDWORKS
- Controls are added programmatically and can be text boxes, checkboxes, radio buttons, dropdowns, sliders, lists, and buttons
- PropertyManager pages are preferred over external WinForms/WPF windows for native UI integration
- (not documented in baseline — requires official API reference for specific control types and event handling)
- Event handling for user interactions (button clicks, value changes) is event-based
- PropertyManager pages are cleaner than WPF task panes for simpler custom tools

## Related Classes

- [ISwAddin](./ISwAddin.md) — Add-in interface that creates PropertyManager pages
- [ICommandManager](./ICommandManager.md) — Menu integration for launching PropertyManager pages

## See Also

- SOLIDWORKS API Help — PropertyManagerPage2 Object
- Phase 2 Baseline — Add-in Development & Custom User Interfaces category
- Frameworks — xCAD.NET, SwEx Framework for simplified PropertyManager page creation
