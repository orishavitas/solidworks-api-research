---
title: "IConfigurationMgr"
type: api-card
layer: B
interface: IConfigurationMgr
tasks: [configuration-mgr, document-management, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IConfigurationMgr

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** ConfigurationMgr base object (COM)
**Category:** Document Management
**Confidence:** MEDIUM — validate against official API Help

## Overview

`IConfigurationMgr` is the manager object for a SOLIDWORKS document's configurations. It provides methods to create, delete, activate, and count configurations. It is accessed via the `ConfigurationManager` property on `IModelDoc2`. For read-only property access (e.g., custom properties) across multiple configurations, prefer direct property manager indexing over calling `ShowConfiguration2`, which triggers an expensive full rebuild.

## Access

```csharp
IConfigurationMgr swConfigMgr = swDoc.ConfigurationManager;
```

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| AddConfiguration(configName, comment, altName, options, description) | IConfiguration | Creates a new configuration; returns the new IConfiguration object |
| DeleteConfiguration(configName) | bool | Deletes the named configuration; returns false if name is "Default" or not found |
| GetConfigurationCount | int | Returns the total number of configurations in the document |
| ShowConfiguration2(configName) | void | Activates (switches to) the named configuration — triggers a full model rebuild |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| ActiveConfiguration | IConfiguration | Read | Returns the currently active configuration (equivalent to `IModelDoc2.GetActiveConfiguration()`) |

## swConfigOption_e Enum

Used as the `options` parameter in `AddConfiguration()`.

| Value | Meaning |
|-------|---------|
| swConfigOption_InheritAll | New config inherits all properties from the active configuration |
| swConfigOption_DontActivate | Creates the configuration without switching to it — active config remains unchanged |

## Code Example

```csharp
// Create a new derived configuration and set a config-specific custom property
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = (IModelDoc2)swApp.ActiveDoc;
IConfigurationMgr swConfigMgr = swDoc.ConfigurationManager;

// Create a new child configuration without activating it
int options = (int)(swConfigOption_e.swConfigOption_InheritAll |
                    swConfigOption_e.swConfigOption_DontActivate);

IConfiguration newConfig = swConfigMgr.AddConfiguration(
    "HighStrength",       // configName
    "High-strength variant", // comment
    "",                   // altName (used in drawings)
    options,
    "High-strength material configuration" // description
);

if (newConfig != null)
{
    Console.WriteLine($"Created config: {newConfig.Name}");

    // Set a config-specific custom property WITHOUT activating the config
    // Use the CustomPropertyManager indexer with the config name
    ICustomPropertyManager cpMgr = swDoc.Extension.CustomPropertyManager[newConfig.Name];
    cpMgr.Set2("Material", "Custom", "4140 Steel");
}

// Count all configurations
int configCount = swConfigMgr.GetConfigurationCount();
Console.WriteLine($"Total configurations: {configCount}");

// Delete a configuration (cannot delete "Default")
bool deleted = swConfigMgr.DeleteConfiguration("OldVariant");
Console.WriteLine($"Deletion succeeded: {deleted}");
```

## Important Notes

- `ShowConfiguration2()` activates a configuration and triggers a **full model rebuild**. In batch operations that loop over many configurations, calling this repeatedly is expensive. Use `swDoc.Extension.CustomPropertyManager[configName]` to read config-specific custom properties without activating the configuration.
- `DeleteConfiguration()` will return false and silently fail when the target is the document's "Default" configuration — SOLIDWORKS requires at least one configuration to always exist.
- `AddConfiguration()` with `swConfigOption_DontActivate` is the preferred approach when creating multiple configurations in a loop, as it avoids repeated rebuilds.
- `ActiveConfiguration` on `IConfigurationMgr` and `IModelDoc2.GetActiveConfiguration()` return the same object — either access point is valid.
- The `altName` parameter in `AddConfiguration()` is used for alternate configuration names in drawing views; pass an empty string if not needed.

## Related Classes

- [IConfiguration](./IConfiguration.md) — Individual configuration object returned by AddConfiguration and ActiveConfiguration
- [IModelDoc2](./IModelDoc2.md) — Parent document; exposes `ConfigurationManager`, `GetConfigurationNames()`, `GetConfigurationByName()`
- ICustomPropertyManager — Access config-specific properties via `swDoc.Extension.CustomPropertyManager[configName]`

## See Also

- SOLIDWORKS API Help — IConfigurationMgr Object
- Phase 2 Baseline — Document Management / Configurations category
- `swConfigOption_e` enumeration reference
