---
title: "Suppress and Unsuppress Features"
type: recipe
layer: B
tasks: [suppress-unsuppress-feature, unsuppress-feature, features, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Suppress and Unsuppress Features

**Difficulty:** Basic
**Category:** features
**APIs Used:** IFeature.SetSuppressed, IFeature.IsSuppressed
**Language:** C# / VBA

## Use Case
You need to programmatically hide or show features in a SOLIDWORKS part to create design variations or configure assemblies conditionally. Suppressing features is common in parametric design workflows and assembly configuration management.

## Prerequisites
- SOLIDWORKS 2020 or later
- .NET Framework 4.5+ or .NET 5.0+ (for C# examples)
- An open SOLIDWORKS part or assembly
- Understanding of feature dependencies (suppressing a base feature may suppress dependent features)

## Code Example

### C#
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Manages feature suppression and visibility
/// </summary>
public class FeatureSuppression
{
    /// <summary>
    /// Checks if a feature is currently suppressed.
    /// </summary>
    /// <param name="swFeat">The feature to check</param>
    /// <returns>True if suppressed, false if visible</returns>
    public bool IsFeatureSuppressed(IFeature swFeat)
    {
        if (swFeat == null)
        {
            return false;
        }

        try
        {
            return swFeat.IsSuppressed();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error checking suppression: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Suppresses (hides) a feature.
    /// </summary>
    /// <param name="swFeat">The feature to suppress</param>
    /// <returns>True if successful</returns>
    public bool SuppressFeature(IFeature swFeat)
    {
        if (swFeat == null)
        {
            Console.WriteLine("Error: Feature is null");
            return false;
        }

        try
        {
            // SetSuppressed takes a boolean: true = suppress, false = unsuppress
            bool success = swFeat.SetSuppressed(true);

            if (success)
            {
                Console.WriteLine($"Suppressed feature: {swFeat.Name}");
            }
            else
            {
                Console.WriteLine($"Failed to suppress feature: {swFeat.Name}");
                Console.WriteLine("  (Feature may not be suppressible)");
            }

            return success;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception suppressing feature: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Unsuppresses (shows) a feature.
    /// </summary>
    /// <param name="swFeat">The feature to unsuppress</param>
    /// <returns>True if successful</returns>
    public bool UnsuppressFeature(IFeature swFeat)
    {
        if (swFeat == null)
        {
            Console.WriteLine("Error: Feature is null");
            return false;
        }

        try
        {
            // SetSuppressed(false) to show the feature
            bool success = swFeat.SetSuppressed(false);

            if (success)
            {
                Console.WriteLine($"Unsuppressed feature: {swFeat.Name}");
            }
            else
            {
                Console.WriteLine($"Failed to unsuppress feature: {swFeat.Name}");
            }

            return success;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception unsuppressing feature: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Toggles the suppression state of a feature.
    /// </summary>
    /// <param name="swFeat">The feature to toggle</param>
    /// <returns>New suppression state (true = now suppressed)</returns>
    public bool ToggleFeatureSuppression(IFeature swFeat)
    {
        if (swFeat == null)
        {
            return false;
        }

        try
        {
            bool currentState = swFeat.IsSuppressed();
            bool newState = !currentState;

            bool success = swFeat.SetSuppressed(newState);

            if (success)
            {
                string action = newState ? "Suppressed" : "Unsuppressed";
                Console.WriteLine($"{action} feature: {swFeat.Name}");
            }

            return newState;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error toggling feature: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Suppresses all features of a specific type.
    /// </summary>
    /// <param name="swDoc">The document containing features</param>
    /// <param name="featureType">Type name (e.g., "Fillet", "Hole")</param>
    /// <returns>Number of features suppressed</returns>
    public int SuppressFeaturesByType(IModelDoc2 swDoc, string featureType)
    {
        if (swDoc == null || string.IsNullOrEmpty(featureType))
        {
            return 0;
        }

        int suppressedCount = 0;

        try
        {
            IFeature swFeat = swDoc.FirstFeature();

            while (swFeat != null)
            {
                if (swFeat.GetTypeName2() == featureType && !swFeat.IsSuppressed())
                {
                    if (SuppressFeature(swFeat))
                    {
                        suppressedCount++;
                    }
                }

                swFeat = swFeat.GetNextFeature();
            }

            Console.WriteLine($"Suppressed {suppressedCount} features of type '{featureType}'");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error suppressing features: {ex.Message}");
        }

        return suppressedCount;
    }

    /// <summary>
    /// Unsuppresses all features of a specific type.
    /// </summary>
    /// <param name="swDoc">The document containing features</param>
    /// <param name="featureType">Type name (e.g., "Fillet", "Hole")</param>
    /// <returns>Number of features unsuppressed</returns>
    public int UnsuppressFeaturesByType(IModelDoc2 swDoc, string featureType)
    {
        if (swDoc == null || string.IsNullOrEmpty(featureType))
        {
            return 0;
        }

        int unsuppressedCount = 0;

        try
        {
            IFeature swFeat = swDoc.FirstFeature();

            while (swFeat != null)
            {
                if (swFeat.GetTypeName2() == featureType && swFeat.IsSuppressed())
                {
                    if (UnsuppressFeature(swFeat))
                    {
                        unsuppressedCount++;
                    }
                }

                swFeat = swFeat.GetNextFeature();
            }

            Console.WriteLine($"Unsuppressed {unsuppressedCount} features of type '{featureType}'");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error unsuppressing features: {ex.Message}");
        }

        return unsuppressedCount;
    }

    /// <summary>
    /// Finds a feature by name and suppresses it.
    /// </summary>
    /// <param name="swDoc">The document</param>
    /// <param name="featureName">Exact feature name</param>
    /// <returns>True if suppressed</returns>
    public bool SuppressFeatureByName(IModelDoc2 swDoc, string featureName)
    {
        if (swDoc == null || string.IsNullOrEmpty(featureName))
        {
            return false;
        }

        try
        {
            IFeature swFeat = swDoc.FirstFeature();

            while (swFeat != null)
            {
                if (swFeat.Name == featureName)
                {
                    return SuppressFeature(swFeat);
                }

                swFeat = swFeat.GetNextFeature();
            }

            Console.WriteLine($"Feature not found: {featureName}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Gets a list of all suppressed features in the document.
    /// </summary>
    /// <param name="swDoc">The document</param>
    /// <returns>List of suppressed feature names</returns>
    public List<string> GetSuppressedFeatures(IModelDoc2 swDoc)
    {
        var suppressedList = new List<string>();

        if (swDoc == null)
        {
            return suppressedList;
        }

        try
        {
            IFeature swFeat = swDoc.FirstFeature();

            while (swFeat != null)
            {
                if (swFeat.IsSuppressed())
                {
                    suppressedList.Add(swFeat.Name);
                }

                swFeat = swFeat.GetNextFeature();
            }

            Console.WriteLine($"Found {suppressedList.Count} suppressed features:");
            foreach (var featName in suppressedList)
            {
                Console.WriteLine($"  - {featName}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting suppressed features: {ex.Message}");
        }

        return suppressedList;
    }

    /// <summary>
    /// Prints all features with their suppression status.
    /// </summary>
    public void PrintFeatureSuppression(IModelDoc2 swDoc)
    {
        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return;
        }

        Console.WriteLine($"\n=== Feature Suppression Status ===\n");

        try
        {
            IFeature swFeat = swDoc.FirstFeature();
            int index = 1;
            int suppressedCount = 0;

            while (swFeat != null)
            {
                bool isSuppressed = swFeat.IsSuppressed();
                string status = isSuppressed ? "[SUPPRESSED]" : "[VISIBLE]";

                Console.WriteLine($"{index}. {swFeat.Name} ({swFeat.GetTypeName2()}) {status}");

                if (isSuppressed)
                    suppressedCount++;

                swFeat = swFeat.GetNextFeature();
                index++;
            }

            Console.WriteLine($"\nTotal: {index - 1} features, {suppressedCount} suppressed");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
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
                Console.WriteLine("Please open a document");
                return;
            }

            var suppressMgr = new FeatureSuppression();

            // Example 1: Print feature suppression status
            suppressMgr.PrintFeatureSuppression(swDoc);

            // Example 2: Suppress all fillets
            Console.WriteLine("\nExample 2: Suppress All Fillets");
            int suppressed = suppressMgr.SuppressFeaturesByType(swDoc, "Fillet");

            // Example 3: Suppress a specific feature by name
            Console.WriteLine("\nExample 3: Suppress Feature by Name");
            suppressMgr.SuppressFeatureByName(swDoc, "Sketch1");

            // Example 4: Get suppressed features
            Console.WriteLine("\nExample 4: Get Suppressed Features");
            var suppressedFeatures = suppressMgr.GetSuppressedFeatures(swDoc);

            // Example 5: Unsuppress features
            Console.WriteLine("\nExample 5: Unsuppress All Fillets");
            int unsuppressed = suppressMgr.UnsuppressFeaturesByType(swDoc, "Fillet");

            // Example 6: Toggle individual feature
            if (swDoc.FirstFeature() != null)
            {
                Console.WriteLine("\nExample 6: Toggle First Feature");
                suppressMgr.ToggleFeatureSuppression(swDoc.FirstFeature());
            }

            // Rebuild and save
            Console.WriteLine("\nRebuilding model...");
            swDoc.EditRebuild3();
            swDoc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref int.Zero, ref int.Zero);

            System.Runtime.InteropServices.Marshal.ReleaseComObject(swDoc);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(swApp);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
```

### VBA
```vba
Option Explicit

Dim swApp As SldWorks.SldWorks
Dim swDoc As SldWorks.ModelDoc2

Sub main()
    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    If swDoc Is Nothing Then
        MsgBox "Please open a document"
        Exit Sub
    End If

    ' Print suppression status
    PrintFeatureSuppression

    ' Suppress all fillets
    SuppressFeaturesByType "Fillet"

    ' Suppress specific feature
    SuppressFeatureByName "Sketch1"

    ' Get suppressed features
    GetSuppressedFeatures

    ' Unsuppress
    UnsuppressFeaturesByType "Fillet"

    ' Rebuild and save
    swDoc.EditRebuild3
    swDoc.Save3 swSaveAsOptions_Silent, 0, 0
End Sub

' Suppresses a feature
Sub SuppressFeature(swFeat As SldWorks.Feature)
    If swFeat.SetSuppressed(True) Then
        Debug.Print "Suppressed: " & swFeat.Name
    Else
        Debug.Print "Failed to suppress: " & swFeat.Name
    End If
End Sub

' Unsuppresses a feature
Sub UnsuppressFeature(swFeat As SldWorks.Feature)
    If swFeat.SetSuppressed(False) Then
        Debug.Print "Unsuppressed: " & swFeat.Name
    Else
        Debug.Print "Failed to unsuppress: " & swFeat.Name
    End If
End Sub

' Suppresses all features of a type
Sub SuppressFeaturesByType(featureType As String)
    Dim swFeat As SldWorks.Feature
    Dim count As Integer

    count = 0
    Set swFeat = swDoc.FirstFeature()

    While Not swFeat Is Nothing
        If swFeat.GetTypeName2() = featureType Then
            If swFeat.SetSuppressed(True) Then
                count = count + 1
            End If
        End If
        Set swFeat = swFeat.GetNextFeature()
    Wend

    Debug.Print "Suppressed " & count & " features of type: " & featureType
End Sub

' Unsuppresses all features of a type
Sub UnsuppressFeaturesByType(featureType As String)
    Dim swFeat As SldWorks.Feature
    Dim count As Integer

    count = 0
    Set swFeat = swDoc.FirstFeature()

    While Not swFeat Is Nothing
        If swFeat.GetTypeName2() = featureType Then
            If swFeat.IsSuppressed() Then
                If swFeat.SetSuppressed(False) Then
                    count = count + 1
                End If
            End If
        End If
        Set swFeat = swFeat.GetNextFeature()
    Wend

    Debug.Print "Unsuppressed " & count & " features"
End Sub

' Suppresses a feature by name
Sub SuppressFeatureByName(featureName As String)
    Dim swFeat As SldWorks.Feature
    Set swFeat = swDoc.FirstFeature()

    While Not swFeat Is Nothing
        If swFeat.Name = featureName Then
            swFeat.SetSuppressed True
            Debug.Print "Suppressed: " & featureName
            Exit Sub
        End If
        Set swFeat = swFeat.GetNextFeature()
    Wend

    Debug.Print "Feature not found: " & featureName
End Sub

' Gets all suppressed features
Sub GetSuppressedFeatures()
    Dim swFeat As SldWorks.Feature
    Dim count As Integer

    count = 0
    Set swFeat = swDoc.FirstFeature()

    Debug.Print "Suppressed features:"

    While Not swFeat Is Nothing
        If swFeat.IsSuppressed() Then
            Debug.Print "  - " & swFeat.Name
            count = count + 1
        End If
        Set swFeat = swFeat.GetNextFeature()
    Wend

    Debug.Print "Total suppressed: " & count
End Sub

' Prints feature suppression status
Sub PrintFeatureSuppression()
    Dim swFeat As SldWorks.Feature
    Dim index As Integer
    Dim suppressedCount As Integer

    Debug.Print "=== Feature Suppression Status ==="

    index = 1
    suppressedCount = 0
    Set swFeat = swDoc.FirstFeature()

    While Not swFeat Is Nothing
        Dim status As String
        status = "[VISIBLE]"
        If swFeat.IsSuppressed() Then
            status = "[SUPPRESSED]"
            suppressedCount = suppressedCount + 1
        End If

        Debug.Print CStr(index) & ". " & swFeat.Name & " " & status

        Set swFeat = swFeat.GetNextFeature()
        index = index + 1
    Wend

    Debug.Print ""
    Debug.Print "Total: " & (index - 1) & " features, " & suppressedCount & " suppressed"
End Sub
```

## How It Works

1. **SetSuppressed(true)** — Hides the feature and removes it from the model
2. **SetSuppressed(false)** — Shows a previously suppressed feature
3. **IsSuppressed()** — Returns true if the feature is currently hidden
4. **Rebuild** — After suppressing/unsuppressing, call `EditRebuild3()` to update the model

## Common Pitfalls

- **Problem:** "Cannot suppress feature" even though suppression returns true
  - **Fix:** Some features (like the first sketch or body feature) cannot be suppressed. Check `CanBeSupressed()` first.

- **Problem:** Suppressing a feature breaks the model (dependent features fail)
  - **Fix:** This is expected behavior. Suppressing a base feature may suppress dependent features automatically.

- **Problem:** Changes aren't visible until rebuild
  - **Fix:** Call `swDoc.EditRebuild3()` to force a model rebuild. The UI may lag.

- **Problem:** Feature remains suppressed after calling SetSuppressed(false)
  - **Fix:** Ensure rebuild is called. Also check that no dependent suppressed features are blocking the restore.

## Variations

### Variation 1: Create a Configuration with Suppressed Features
```csharp
public string CreateConfigurationWithSuppressed(IModelDoc2 swDoc, string configName, List<string> featuresToSuppress)
{
    // Rename active configuration and create a new one
    swDoc.DeleteConfiguration(configName); // Clean up if exists
    swDoc.AddConfiguration(configName);

    // Suppress specified features
    foreach (var featName in featuresToSuppress)
    {
        SuppressFeatureByName(swDoc, featName);
    }

    swDoc.EditRebuild3();
    return configName;
}
```

### Variation 2: Mass Export with Features Suppressed
```csharp
public void ExportVariantsWithSuppression(IModelDoc2 swDoc, Dictionary<string, List<string>> variants)
{
    foreach (var variant in variants)
    {
        // Suppress features for this variant
        foreach (var feat in variant.Value)
        {
            SuppressFeatureByName(swDoc, feat);
        }

        swDoc.EditRebuild3();
        // Export...
    }
}
```

## Related Recipes
- [iterate-feature-tree.md](../features/iterate-feature-tree.md) — Find features to suppress
- [read-extrude-parameters.md](../features/read-extrude-parameters.md) — Modify feature parameters
