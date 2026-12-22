---
title: "Configuration Management"
type: recipe
layer: B
tasks: [configuration-management, features, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Configuration Management

**Difficulty:** Intermediate
**Category:** features
**APIs Used:** IModelDoc2.GetConfigurationNames, IModelDoc2.GetActiveConfiguration, IModelDoc2.ShowConfiguration2, IConfigurationMgr.AddConfiguration, ICustomPropertyManager (config-scoped), IConfiguration
**Language:** C# / VBA

## Use Case
You need to enumerate, activate, create, and inspect SOLIDWORKS configurations programmatically. Common scenarios include exporting one file per configuration, stamping configuration-specific custom properties (e.g., a part number variant per size), suppressing features selectively per configuration, and creating new design variants without manual UI interaction. Configuration management is a prerequisite for any batch workflow that must handle multi-configuration parts or assemblies.

## Prerequisites
- SOLIDWORKS 2020 or later
- .NET Framework 4.5+ or .NET 5.0+ (for C# examples)
- An open SOLIDWORKS part or assembly with at least one configuration (every document has "Default" by default)
- Understanding that switching the active configuration triggers a model rebuild — this has measurable performance cost in batch operations (see Gotchas)

## Code Example

### C#
```csharp
using System;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Manages configurations on a SOLIDWORKS part or assembly document.
/// </summary>
public class ConfigurationManager
{
    /// <summary>
    /// Returns the names of all configurations in the document.
    /// </summary>
    /// <param name="swDoc">The open SOLIDWORKS document</param>
    /// <returns>Array of configuration name strings, or empty array on failure</returns>
    public string[] GetAllConfigurationNames(IModelDoc2 swDoc)
    {
        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return new string[0];
        }

        try
        {
            // GetConfigurationNames returns object[] that must be cast to string[]
            object rawNames = swDoc.GetConfigurationNames();

            if (rawNames == null)
            {
                Console.WriteLine("No configurations found (document may be corrupt)");
                return new string[0];
            }

            string[] names = (string[])rawNames;
            Console.WriteLine($"Found {names.Length} configuration(s):");
            foreach (string name in names)
            {
                Console.WriteLine($"  - {name}");
            }

            return names;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting configuration names: {ex.Message}");
            return new string[0];
        }
    }

    /// <summary>
    /// Returns the IConfiguration object for the currently active configuration.
    /// </summary>
    /// <param name="swDoc">The open SOLIDWORKS document</param>
    /// <returns>Active IConfiguration, or null on failure</returns>
    public IConfiguration GetActiveConfiguration(IModelDoc2 swDoc)
    {
        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return null;
        }

        try
        {
            IConfiguration swConfig = swDoc.GetActiveConfiguration() as IConfiguration;

            if (swConfig == null)
            {
                Console.WriteLine("Could not retrieve active configuration");
                return null;
            }

            Console.WriteLine($"Active configuration: {swConfig.Name}");

            if (!string.IsNullOrEmpty(swConfig.Comment))
            {
                Console.WriteLine($"  Comment: {swConfig.Comment}");
            }

            return swConfig;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting active configuration: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Activates (switches to) a named configuration.
    /// WARNING: This triggers a full model rebuild. Avoid calling in tight loops — see Gotchas.
    /// </summary>
    /// <param name="swDoc">The open SOLIDWORKS document</param>
    /// <param name="configName">Exact configuration name (case-sensitive)</param>
    /// <returns>True if successfully activated</returns>
    public bool ActivateConfiguration(IModelDoc2 swDoc, string configName)
    {
        if (swDoc == null || string.IsNullOrEmpty(configName))
        {
            Console.WriteLine("Error: Document or config name is null/empty");
            return false;
        }

        try
        {
            // ShowConfiguration2 returns true on success
            bool success = swDoc.ShowConfiguration2(configName);

            if (success)
            {
                Console.WriteLine($"Activated configuration: {configName}");
            }
            else
            {
                Console.WriteLine($"Failed to activate configuration: '{configName}'");
                Console.WriteLine("  (Check that the name is exact and the document is not read-only)");
            }

            return success;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error activating configuration '{configName}': {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Reads a custom property scoped to a specific configuration.
    /// Configuration-scoped properties are separate from document-level properties.
    /// </summary>
    /// <param name="swDoc">The open SOLIDWORKS document</param>
    /// <param name="configName">Configuration name, or empty string for document-level properties</param>
    /// <param name="propertyName">Property name to read</param>
    /// <returns>Property value string, or empty string if not found</returns>
    public string GetConfigurationProperty(IModelDoc2 swDoc, string configName, string propertyName)
    {
        if (swDoc == null || string.IsNullOrEmpty(propertyName))
        {
            return "";
        }

        try
        {
            // Pass configName to CustomPropertyManager indexer to scope to that configuration.
            // Empty string "" targets document-level (general) properties instead.
            ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[configName];

            if (propMgr == null)
            {
                Console.WriteLine($"Could not access property manager for config '{configName}'");
                return "";
            }

            string value = "";
            string resolvedValue = "";

            // Get4 second param: false = get raw expression, true = get evaluated/resolved value
            bool exists = propMgr.Get4(propertyName, false, out value, out resolvedValue);

            return exists ? (value ?? "") : "";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading config property '{propertyName}': {ex.Message}");
            return "";
        }
    }

    /// <summary>
    /// Sets a custom property scoped to a specific configuration.
    /// </summary>
    /// <param name="swDoc">The open SOLIDWORKS document</param>
    /// <param name="configName">Configuration name</param>
    /// <param name="propertyName">Property name</param>
    /// <param name="value">Value to set</param>
    /// <returns>True if successful</returns>
    public bool SetConfigurationProperty(IModelDoc2 swDoc, string configName, string propertyName, string value)
    {
        if (swDoc == null || string.IsNullOrEmpty(configName) || string.IsNullOrEmpty(propertyName))
        {
            Console.WriteLine("Error: Invalid arguments");
            return false;
        }

        try
        {
            ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[configName];

            if (propMgr == null)
            {
                Console.WriteLine($"Could not access property manager for config '{configName}'");
                return false;
            }

            // Set2 returns 0 on success
            int result = propMgr.Set2(propertyName, value ?? "");

            if (result == 0)
            {
                Console.WriteLine($"Set [{configName}] '{propertyName}' = '{value}'");
                return true;
            }
            else
            {
                Console.WriteLine($"Failed to set [{configName}] '{propertyName}'. Error code: {result}");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error setting config property: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Suppresses a named feature in the currently active configuration only.
    /// The feature suppression state is stored per-configuration.
    /// You must activate the target configuration before calling this method.
    /// </summary>
    /// <param name="swDoc">The open SOLIDWORKS document</param>
    /// <param name="featureName">Exact feature name</param>
    /// <returns>True if the feature was found and suppressed</returns>
    public bool SuppressFeatureInActiveConfig(IModelDoc2 swDoc, string featureName)
    {
        if (swDoc == null || string.IsNullOrEmpty(featureName))
        {
            return false;
        }

        try
        {
            IFeature swFeat = swDoc.FirstFeature() as IFeature;

            while (swFeat != null)
            {
                if (string.Equals(swFeat.Name, featureName, StringComparison.OrdinalIgnoreCase))
                {
                    bool success = swFeat.SetSuppressed(true);
                    Console.WriteLine(success
                        ? $"Suppressed '{featureName}' in config '{(swDoc.GetActiveConfiguration() as IConfiguration)?.Name}'"
                        : $"Failed to suppress '{featureName}'");
                    return success;
                }

                swFeat = swFeat.GetNextFeature() as IFeature;
            }

            Console.WriteLine($"Feature not found: '{featureName}'");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error suppressing feature: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Creates a new configuration programmatically.
    /// Uses IConfigurationMgr (accessed via IModelDoc2.ConfigurationManager).
    /// </summary>
    /// <param name="swDoc">The open SOLIDWORKS document</param>
    /// <param name="newConfigName">Name for the new configuration</param>
    /// <param name="comment">Optional comment/description</param>
    /// <param name="copyFromConfig">
    ///     Name of existing configuration to copy settings from.
    ///     Pass empty string to derive from the current active configuration.
    /// </param>
    /// <returns>The newly created IConfiguration, or null on failure</returns>
    public IConfiguration CreateConfiguration(
        IModelDoc2 swDoc,
        string newConfigName,
        string comment = "",
        string copyFromConfig = "")
    {
        if (swDoc == null || string.IsNullOrEmpty(newConfigName))
        {
            Console.WriteLine("Error: Document or name is null/empty");
            return null;
        }

        try
        {
            // Access the configuration manager through the document
            IConfigurationMgr configMgr = swDoc.ConfigurationManager;

            if (configMgr == null)
            {
                Console.WriteLine("Could not access ConfigurationManager");
                return null;
            }

            // AddConfiguration parameters:
            //   configName  — new configuration name
            //   comment     — optional description
            //   altPartNum  — alternate part number (can be empty)
            //   options     — swConfigurationOptions2_e flags (0 = default)
            IConfiguration newConfig = configMgr.AddConfiguration(
                newConfigName,
                comment ?? "",
                "",
                (int)swConfigurationOptions2_e.swConfigOption_DontActivate,
                copyFromConfig ?? "",
                "") as IConfiguration;

            if (newConfig == null)
            {
                Console.WriteLine($"Failed to create configuration '{newConfigName}'");
                Console.WriteLine("  (Name may already exist, or document may be read-only)");
                return null;
            }

            Console.WriteLine($"Created configuration: '{newConfigName}'");
            return newConfig;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating configuration '{newConfigName}': {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Iterates all configurations and executes a callback for each one.
    /// This is the recommended pattern for batch operations across configurations.
    ///
    /// PERFORMANCE NOTE: Each ActivateConfiguration call triggers a rebuild.
    /// For read-only operations (e.g., reading custom properties), prefer
    /// accessing properties via ICustomPropertyManager[configName] directly
    /// WITHOUT switching the active configuration — this avoids rebuilds entirely.
    /// Only switch configs when you need geometry, mass properties, or feature state.
    /// </summary>
    /// <param name="swDoc">The open SOLIDWORKS document</param>
    /// <param name="action">Callback invoked with (swDoc, configName) for each configuration</param>
    /// <param name="restoreOriginal">If true, restores the original active config after iteration</param>
    public void ForEachConfiguration(
        IModelDoc2 swDoc,
        Action<IModelDoc2, string> action,
        bool restoreOriginal = true)
    {
        if (swDoc == null || action == null)
        {
            return;
        }

        // Remember which configuration was active before we start
        string originalConfigName = (swDoc.GetActiveConfiguration() as IConfiguration)?.Name ?? "";

        try
        {
            string[] configNames = GetAllConfigurationNames(swDoc);

            Console.WriteLine($"\nBatch processing {configNames.Length} configuration(s)...");

            foreach (string configName in configNames)
            {
                Console.WriteLine($"\n--- Config: {configName} ---");

                // Activate this configuration (triggers rebuild each time)
                if (!ActivateConfiguration(swDoc, configName))
                {
                    Console.WriteLine($"  Skipping '{configName}' — could not activate");
                    continue;
                }

                // Execute the caller's action for this configuration
                try
                {
                    action(swDoc, configName);
                }
                catch (Exception actionEx)
                {
                    Console.WriteLine($"  Error in action for '{configName}': {actionEx.Message}");
                    // Continue to next config rather than aborting the whole loop
                }
            }

            Console.WriteLine($"\nBatch processing complete.");
        }
        finally
        {
            // Always restore original configuration, even if an exception occurred
            if (restoreOriginal && !string.IsNullOrEmpty(originalConfigName))
            {
                Console.WriteLine($"\nRestoring original configuration: '{originalConfigName}'");
                ActivateConfiguration(swDoc, originalConfigName);
            }
        }
    }

    /// <summary>
    /// Reads a property from all configurations WITHOUT switching the active config.
    /// This is the fast path — no rebuild triggered, safe for large files.
    /// </summary>
    /// <param name="swDoc">The open SOLIDWORKS document</param>
    /// <param name="propertyName">Property to read from each configuration</param>
    /// <returns>Dictionary mapping config name to property value</returns>
    public Dictionary<string, string> ReadPropertyAcrossAllConfigs(IModelDoc2 swDoc, string propertyName)
    {
        var results = new Dictionary<string, string>();

        if (swDoc == null || string.IsNullOrEmpty(propertyName))
        {
            return results;
        }

        try
        {
            string[] configNames = (string[])swDoc.GetConfigurationNames();

            foreach (string configName in configNames)
            {
                // Access config-scoped properties directly — NO config switch needed
                string value = GetConfigurationProperty(swDoc, configName, propertyName);
                results[configName] = value;
                Console.WriteLine($"  [{configName}] {propertyName} = '{value}'");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading property across configs: {ex.Message}");
        }

        return results;
    }
}

// ========== USAGE EXAMPLE ==========

public class Program
{
    public static void Main()
    {
        try
        {
            var swApp = (SldWorks)System.Runtime.InteropServices.Marshal
                .GetActiveObject("SldWorks.Application");

            IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

            if (swDoc == null)
            {
                Console.WriteLine("Please open a part or assembly first");
                return;
            }

            var configMgr = new ConfigurationManager();

            // Example 1: List all configurations
            Console.WriteLine("=== All Configurations ===");
            string[] allConfigs = configMgr.GetAllConfigurationNames(swDoc);

            // Example 2: Get the active configuration
            Console.WriteLine("\n=== Active Configuration ===");
            IConfiguration activeConfig = configMgr.GetActiveConfiguration(swDoc);
            Console.WriteLine($"Active: {activeConfig?.Name}, Comment: {activeConfig?.Comment}");

            // Example 3: Switch to a specific configuration
            Console.WriteLine("\n=== Activate Configuration ===");
            if (allConfigs.Length > 1)
            {
                configMgr.ActivateConfiguration(swDoc, allConfigs[1]);
            }

            // Example 4: Read a config-scoped property (no config switch required)
            Console.WriteLine("\n=== Config-Scoped Property Read (fast, no rebuild) ===");
            var partNumbers = configMgr.ReadPropertyAcrossAllConfigs(swDoc, "PartNumber");

            // Example 5: Write a config-scoped property
            Console.WriteLine("\n=== Set Config-Scoped Property ===");
            configMgr.SetConfigurationProperty(swDoc, allConfigs[0], "PartNumber", "PART-001-A");
            if (allConfigs.Length > 1)
            {
                configMgr.SetConfigurationProperty(swDoc, allConfigs[1], "PartNumber", "PART-001-B");
            }

            // Example 6: Create a new configuration
            Console.WriteLine("\n=== Create Configuration ===");
            IConfiguration newConfig = configMgr.CreateConfiguration(
                swDoc,
                "Lightweight",
                "Reduced-mass variant for simulation",
                allConfigs[0]);  // Copy feature states from first config

            // Example 7: Suppress a feature in a specific configuration
            // Must activate the target config first, then suppress
            Console.WriteLine("\n=== Suppress Feature in Configuration ===");
            configMgr.ActivateConfiguration(swDoc, "Lightweight");
            configMgr.SuppressFeatureInActiveConfig(swDoc, "Fillet1");
            swDoc.EditRebuild3();

            // Example 8: Batch process all configurations
            Console.WriteLine("\n=== Batch Process All Configurations ===");
            configMgr.ForEachConfiguration(swDoc, (doc, configName) =>
            {
                // Example: stamp a "LastProcessed" property on each config
                configMgr.SetConfigurationProperty(doc, configName, "LastProcessed",
                    DateTime.Now.ToString("yyyy-MM-dd"));

                Console.WriteLine($"  Stamped 'LastProcessed' on '{configName}'");
            }, restoreOriginal: true);

            // Save all changes
            swDoc.Save3(
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                ref int.Zero,
                ref int.Zero);

            System.Runtime.InteropServices.Marshal.ReleaseComObject(swDoc);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(swApp);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}
```

### VBA
```vba
Option Explicit

Dim swApp As SldWorks.SldWorks
Dim swDoc As SldWorks.ModelDoc2

Sub Main()
    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    If swDoc Is Nothing Then
        MsgBox "Please open a part or assembly first"
        Exit Sub
    End If

    ' Example 1: List all configurations
    ListAllConfigurations

    ' Example 2: Get and display the active configuration
    GetActiveConfigInfo

    ' Example 3: Read a config-scoped property across all configs (no switch, fast)
    ReadPropertyAcrossAllConfigs "PartNumber"

    ' Example 4: Create a new configuration
    CreateNewConfiguration "LightweightVariant", "Reduced mass for simulation"

    ' Example 5: Suppress a feature in a specific configuration
    ' Activate first, then suppress
    swDoc.ShowConfiguration2 "LightweightVariant"
    SuppressFeatureInActiveConfig "Fillet1"
    swDoc.EditRebuild3

    ' Example 6: Batch-stamp a property across all configurations
    BatchStampProperty "LastProcessed", "2026-03-26"

    ' Save
    swDoc.Save3 swSaveAsOptions_Silent, 0, 0
End Sub

' Lists all configurations in the document
Sub ListAllConfigurations()
    Dim configNames As Variant
    Dim i As Integer

    configNames = swDoc.GetConfigurationNames()

    If IsEmpty(configNames) Then
        Debug.Print "No configurations found"
        Exit Sub
    End If

    Debug.Print "=== Configurations ==="
    For i = 0 To UBound(configNames)
        Debug.Print "  " & configNames(i)
    Next i
    Debug.Print "Total: " & (UBound(configNames) + 1)
End Sub

' Gets the active configuration name and comment
Sub GetActiveConfigInfo()
    Dim swConfig As SldWorks.Configuration

    Set swConfig = swDoc.GetActiveConfiguration()

    If swConfig Is Nothing Then
        Debug.Print "Could not retrieve active configuration"
        Exit Sub
    End If

    Debug.Print "Active configuration: " & swConfig.Name
    If Len(swConfig.Comment) > 0 Then
        Debug.Print "  Comment: " & swConfig.Comment
    End If
End Sub

' Reads a property from every configuration without switching (no rebuild triggered)
Sub ReadPropertyAcrossAllConfigs(propName As String)
    Dim configNames As Variant
    Dim custPropMgr As SldWorks.CustomPropertyManager
    Dim i As Integer
    Dim value As String
    Dim resolvedValue As String

    configNames = swDoc.GetConfigurationNames()
    Debug.Print "=== Property '" & propName & "' by configuration ==="

    For i = 0 To UBound(configNames)
        ' Pass config name directly — no ShowConfiguration2 needed for property reads
        Set custPropMgr = swDoc.Extension.CustomPropertyManager(configNames(i))

        If Not custPropMgr Is Nothing Then
            custPropMgr.Get4 propName, False, value, resolvedValue
            Debug.Print "  [" & configNames(i) & "] " & propName & " = " & value
        End If
    Next i
End Sub

' Creates a new configuration derived from the current active one
Sub CreateNewConfiguration(newName As String, comment As String)
    Dim configMgr As SldWorks.ConfigurationManager
    Dim newConfig As SldWorks.Configuration

    Set configMgr = swDoc.ConfigurationManager

    If configMgr Is Nothing Then
        Debug.Print "Could not access ConfigurationManager"
        Exit Sub
    End If

    ' AddConfiguration: name, comment, altPartNum, options, copyFromConfig, propertiesSource
    Set newConfig = configMgr.AddConfiguration( _
        newName, _
        comment, _
        "", _
        swConfigOption_DontActivate, _
        "", _
        "")

    If newConfig Is Nothing Then
        Debug.Print "Failed to create configuration '" & newName & "'"
    Else
        Debug.Print "Created configuration: '" & newName & "'"
    End If
End Sub

' Suppresses a named feature in the currently active configuration
Sub SuppressFeatureInActiveConfig(featureName As String)
    Dim swFeat As SldWorks.Feature

    Set swFeat = swDoc.FirstFeature()

    Do While Not swFeat Is Nothing
        If swFeat.Name = featureName Then
            If swFeat.SetSuppressed(True) Then
                Debug.Print "Suppressed '" & featureName & "' in config '" & _
                    swDoc.GetActiveConfiguration().Name & "'"
            Else
                Debug.Print "Failed to suppress '" & featureName & "'"
            End If
            Exit Sub
        End If
        Set swFeat = swFeat.GetNextFeature()
    Loop

    Debug.Print "Feature not found: '" & featureName & "'"
End Sub

' Stamps a config-scoped property on every configuration
' NOTE: Uses ShowConfiguration2 per config — triggers a rebuild each iteration
Sub BatchStampProperty(propName As String, value As String)
    Dim configNames As Variant
    Dim custPropMgr As SldWorks.CustomPropertyManager
    Dim originalConfig As String
    Dim i As Integer

    ' Save current config so we can restore it
    originalConfig = swDoc.GetActiveConfiguration().Name
    configNames = swDoc.GetConfigurationNames()

    Debug.Print "=== Batch stamping '" & propName & "' ==="

    For i = 0 To UBound(configNames)
        Set custPropMgr = swDoc.Extension.CustomPropertyManager(configNames(i))
        If Not custPropMgr Is Nothing Then
            custPropMgr.Set2 propName, value
            Debug.Print "  [" & configNames(i) & "] " & propName & " = " & value
        End If
    Next i

    ' Restore original configuration
    swDoc.ShowConfiguration2 originalConfig
    Debug.Print "Restored configuration: " & originalConfig
End Sub
```

## How It Works

1. **GetConfigurationNames()** — Returns an `object` (C#) / `Variant` (VBA) that must be cast to a string array. The result includes all configurations regardless of which is active.
2. **GetActiveConfiguration()** — Returns the currently displayed `IConfiguration`. Use `.Name` and `.Comment` to inspect it.
3. **ShowConfiguration2(name)** — Activates a named configuration by switching the model view and running a rebuild. Returns `true` on success.
4. **IConfiguration** — Exposes `.Name`, `.Comment`, and `.IsSuppressed()` for checking whether the configuration itself is suppressed (rare, but possible in assemblies).
5. **IConfigurationMgr.AddConfiguration()** — Creates a new configuration. Accessed via `swDoc.ConfigurationManager`. The `swConfigOption_DontActivate` flag prevents an automatic switch to the new config after creation.
6. **ICustomPropertyManager[configName]** — Scopes property reads and writes to a single configuration without activating it. Empty string `""` targets the document-level (general) property tab instead.

## Gotchas

### Configuration Switching Triggers a Full Rebuild — Performance Impact

`ShowConfiguration2()` causes SOLIDWORKS to rebuild the model geometry for the target configuration. In a document with complex features or many configurations, this is slow:

- A part with 10 configurations and 200 features may take 1–3 seconds per switch
- An assembly with mated components multiplies that cost per component
- Looping over all configurations in a tight loop without caching will trigger N rebuilds

**Mitigation strategies:**

1. **Read custom properties without switching** — `ICustomPropertyManager[configName]` works on any configuration by name without activating it. Use `ReadPropertyAcrossAllConfigs()` for property-only batch work. This costs zero rebuilds.

2. **Batch mutations on the same configuration together** — If you need to activate a config and do multiple things (suppress features, set properties, export), do all operations for that config before moving to the next one. Avoid activating the same config twice.

3. **Use `swConfigOption_DontActivate` when creating configurations** — Prevents an unwanted activation + rebuild when `AddConfiguration` is called.

4. **Save only once after all configs are processed** — `swDoc.Save3()` is expensive. Call it once at the end, not once per configuration loop iteration.

5. **Suppress UI updates during batch processing** — Wrapping batch operations in `swApp.UserControlBackground(true)` reduces screen refresh overhead, though it does not eliminate rebuild cost.

```csharp
// Fast: no rebuild triggered
var partNumbers = configMgr.ReadPropertyAcrossAllConfigs(swDoc, "PartNumber");

// Slow: triggers one rebuild per configuration
configMgr.ForEachConfiguration(swDoc, (doc, name) =>
{
    // only use this when you genuinely need geometry/features for each config
});
```

### Case Sensitivity in Configuration Names

`ShowConfiguration2()` is **case-sensitive** on some SOLIDWORKS versions. Always retrieve names from `GetConfigurationNames()` rather than hard-coding them, and use the returned strings exactly.

### The "Default" Configuration Cannot Be Deleted

Every SOLIDWORKS part ships with a "Default" configuration that cannot be removed through the API. Calling `DeleteConfiguration("Default")` will return an error. Work around this by renaming it first if needed.

### Configuration-Specific vs. Document-Level Properties

The SOLIDWORKS custom properties dialog has two tabs: a general (document-level) tab and one tab per configuration. These are accessed differently:

| Scope | C# accessor | VBA accessor |
|---|---|---|
| Document (general tab) | `swDoc.Extension.CustomPropertyManager[""]` | `swDoc.Extension.CustomPropertyManager("")` |
| Configuration-specific | `swDoc.Extension.CustomPropertyManager["ConfigName"]` | `swDoc.Extension.CustomPropertyManager("ConfigName")` |

Reading from `""` will NOT return configuration-scoped properties, and vice versa.

## Variations

### Variation 1: Export Each Configuration as a Separate STEP File
```csharp
public void ExportAllConfigsAsStep(IModelDoc2 swDoc, SldWorks swApp, string outputFolder)
{
    var configMgr = new ConfigurationManager();

    configMgr.ForEachConfiguration(swDoc, (doc, configName) =>
    {
        string safeName = configName.Replace(" ", "_").Replace("/", "-");
        string stepPath = System.IO.Path.Combine(outputFolder, $"{safeName}.step");

        int errors = 0, warnings = 0;
        bool saved = doc.Extension.SaveAs(
            stepPath,
            (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
            (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
            null,
            ref errors,
            ref warnings);

        Console.WriteLine(saved
            ? $"Exported '{configName}' -> {stepPath}"
            : $"Failed to export '{configName}' (errors: {errors})");
    }, restoreOriginal: true);
}
```

### Variation 2: Clone an Existing Configuration with Renamed Properties
```csharp
public IConfiguration CloneConfiguration(IModelDoc2 swDoc, string sourceConfigName, string newConfigName)
{
    var configMgr = new ConfigurationManager();

    // Create new config derived from source
    IConfiguration newConfig = configMgr.CreateConfiguration(
        swDoc, newConfigName, $"Clone of {sourceConfigName}", sourceConfigName);

    if (newConfig == null) return null;

    // Copy all config-scoped properties from source to new config
    ICustomPropertyManager srcMgr = swDoc.Extension.CustomPropertyManager[sourceConfigName];
    ICustomPropertyManager dstMgr = swDoc.Extension.CustomPropertyManager[newConfigName];

    object rawNames = null;
    srcMgr.GetPropertyNames2(out rawNames);

    if (rawNames != null)
    {
        foreach (string propName in (string[])rawNames)
        {
            string value = "", resolved = "";
            srcMgr.Get4(propName, false, out value, out resolved);
            dstMgr.Set2(propName, value);
        }
    }

    Console.WriteLine($"Cloned '{sourceConfigName}' -> '{newConfigName}' with properties");
    return newConfig;
}
```

### Variation 3: Report Configuration Summary to Console
```csharp
public void PrintConfigurationReport(IModelDoc2 swDoc)
{
    var configMgr = new ConfigurationManager();
    string[] configNames = configMgr.GetAllConfigurationNames(swDoc);

    Console.WriteLine($"\n{'=',-60}");
    Console.WriteLine($"Configuration Report: {swDoc.GetTitle()}");
    Console.WriteLine($"{'=',-60}");
    Console.WriteLine($"Total configurations: {configNames.Length}");
    Console.WriteLine($"Active configuration: {(swDoc.GetActiveConfiguration() as IConfiguration)?.Name}");
    Console.WriteLine();

    foreach (string configName in configNames)
    {
        // Read properties without switching configs
        string partNumber = configMgr.GetConfigurationProperty(swDoc, configName, "PartNumber");
        string description = configMgr.GetConfigurationProperty(swDoc, configName, "Description");

        Console.WriteLine($"  [{configName}]");
        Console.WriteLine($"    PartNumber  : {(string.IsNullOrEmpty(partNumber) ? "(not set)" : partNumber)}");
        Console.WriteLine($"    Description : {(string.IsNullOrEmpty(description) ? "(not set)" : description)}");
    }
}
```

## Related Recipes
- [suppress-unsuppress-feature.md](../features/suppress-unsuppress-feature.md) — Suppressing features (per-config context)
- [get-set-custom-properties.md](../document-management/get-set-custom-properties.md) — Document-level custom properties
- [iterate-feature-tree.md](../features/iterate-feature-tree.md) — Walking the feature tree to find suppressible features
- [batch-export-step.md](../document-management/batch-export-step.md) — Exporting documents in bulk
