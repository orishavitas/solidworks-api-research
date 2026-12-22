---
title: "IConfiguration"
type: api-card
layer: B
interface: IConfiguration
tasks: [configuration, document-management, api-card]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IConfiguration

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Configuration base object (COM)
**Category:** Document Management

## Overview

`IConfiguration` represents a single named configuration within a SOLIDWORKS document (part, assembly, or drawing). Configurations allow a single document to define multiple design variations — different dimensions, suppressed features, or component states. Each configuration has a name, optional comment, and a suppression state that controls BOM visibility. Derived configurations (child configs) can inherit properties from a parent via `GetParent()`.

## Access

```csharp
// Get the currently active configuration
IConfiguration swConfig = (IConfiguration)swDoc.GetActiveConfiguration();

// Get a configuration by name
IConfiguration swConfig = (IConfiguration)swDoc.GetConfigurationByName("HighStrength");
```

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| IsSuppressed | bool | Returns true if this configuration is suppressed (excluded from BOM output) |
| GetParent | IConfiguration | Returns the parent configuration for derived configs; null for top-level configs |
| GetChildren | IConfiguration[] | Returns all child (derived) configurations; empty array if none |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| Name | string | Read/Write | The configuration name as shown in the Configuration Manager |
| Comment | string | Read/Write | Optional comment string attached to the configuration |
| SuppressionState | swSuppressState_e | Read | Suppression state enum: `swSuppressStateUnsuppressed` or `swSuppressStateSuppressed` |
| RootComponent | IComponent2 | Read | Assembly configurations only — returns the root assembly component |
| LinkToProjectionSetting | bool | Read/Write | Whether this configuration inherits display settings from its parent config |

## swSuppressState_e Enum

| Value | Meaning |
|-------|---------|
| swSuppressStateUnsuppressed | Configuration is active and visible in BOM |
| swSuppressStateSuppressed | Configuration is suppressed — excluded from BOM tables |

## Code Example

```csharp
// Iterate all configurations, read name and suppression state
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = (IModelDoc2)swApp.ActiveDoc;

string[] configNames = (string[])swDoc.GetConfigurationNames();

foreach (string name in configNames)
{
    IConfiguration swConfig = (IConfiguration)swDoc.GetConfigurationByName(name);

    swSuppressState_e state = (swSuppressState_e)swConfig.SuppressionState;
    bool isSuppressed = (state == swSuppressState_e.swSuppressStateSuppressed);

    Console.WriteLine($"Config: {name} | Suppressed: {isSuppressed} | Comment: {swConfig.Comment}");

    // Check for derived (child) configurations
    object[] children = (object[])swConfig.GetChildren();
    if (children != null)
    {
        foreach (object child in children)
        {
            IConfiguration childConfig = (IConfiguration)child;
            Console.WriteLine($"  -> Child config: {childConfig.Name}");
        }
    }
}
```

## Important Notes

- `IsSuppressed()` on `IConfiguration` controls BOM-level suppression — a suppressed configuration is hidden from bill-of-materials tables but the document still exists and can be activated.
- This is distinct from `IComponent2.IsSuppressed()`, which controls geometry suppression of a component instance within an assembly. The two operate at different levels and are not interchangeable.
- `RootComponent` is only meaningful for assembly documents. Accessing it on a part configuration returns null.
- `GetParent()` returns null for top-level configurations; only derived (child) configs have a non-null parent.
- `LinkToProjectionSetting` applies to drawing view projection — only relevant when configurations are used with drawing sheets.
- Configuration names are case-sensitive in API calls such as `GetConfigurationByName()`.

## Related Classes

- [IConfigurationMgr](./IConfigurationMgr.md) — Manager object for creating, deleting, and switching configurations
- [IModelDoc2](./IModelDoc2.md) — `GetActiveConfiguration()`, `GetConfigurationByName()`, `GetConfigurationNames()`
- IComponent2 — Component-level suppression (separate concept from config-level suppression)

## See Also

- SOLIDWORKS API Help — IConfiguration Object
- Phase 2 Baseline — Document Management / Configurations category
- `swSuppressState_e` enumeration reference
