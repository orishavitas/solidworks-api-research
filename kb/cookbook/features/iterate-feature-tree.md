---
title: "Iterate Through Feature Tree"
type: recipe
layer: B
tasks: [iterate-feature-tree, feature-tree, features, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Iterate Through Feature Tree

**Difficulty:** Basic
**Category:** features
**APIs Used:** IModelDoc2.FirstFeature, IFeature.GetNextFeature, IFeature.GetTypeName2
**Language:** C# / VBA

## Use Case
You need to walk through all features in a SOLIDWORKS part or assembly, examining their names, types, and properties. This is the foundation for feature analysis, bulk modifications, and understanding model structure. Common scenarios include finding specific feature types, disabling features conditionally, or extracting design information.

## Prerequisites
- SOLIDWORKS 2020 or later
- .NET Framework 4.5+ or .NET 5.0+ (for C# examples)
- Connection to SOLIDWORKS with an open part or assembly
- Understanding of SOLIDWORKS feature types (Sketch, Extrude, Hole, Fillet, etc.)

## Code Example

### C#
```csharp
using System;
using System.Collections.Generic;
using System.Text;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Provides methods for navigating and analyzing SOLIDWORKS feature trees
/// </summary>
public class FeatureTreeAnalyzer
{
    /// <summary>
    /// Gets all features in a document as a flat list.
    /// </summary>
    /// <param name="swDoc">The SOLIDWORKS document (part or assembly)</param>
    /// <returns>List of features in order</returns>
    public List<IFeature> GetAllFeatures(IModelDoc2 swDoc)
    {
        var features = new List<IFeature>();

        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return features;
        }

        try
        {
            // Start from the first feature
            IFeature swFeat = swDoc.FirstFeature();

            // Traverse the feature tree
            while (swFeat != null)
            {
                features.Add(swFeat);
                swFeat = swFeat.GetNextFeature();
            }

            Console.WriteLine($"Found {features.Count} features");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error iterating features: {ex.Message}");
        }

        return features;
    }

    /// <summary>
    /// Prints all features with their names and types to console.
    /// </summary>
    public void PrintFeatureTree(IModelDoc2 swDoc)
    {
        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return;
        }

        Console.WriteLine($"\n=== Feature Tree for {swDoc.GetTitle()} ===\n");

        try
        {
            IFeature swFeat = swDoc.FirstFeature();
            int index = 1;

            while (swFeat != null)
            {
                string name = swFeat.Name;
                string type = swFeat.GetTypeName2();
                bool suppressed = swFeat.IsSuppressed();

                // Format output
                string suppressedStr = suppressed ? "[SUPPRESSED]" : "";
                Console.WriteLine($"{index:D3}. {name} ({type}) {suppressedStr}");

                swFeat = swFeat.GetNextFeature();
                index++;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error printing feature tree: {ex.Message}");
        }
    }

    /// <summary>
    /// Finds all features of a specific type.
    /// </summary>
    /// <param name="swDoc">The document to search</param>
    /// <param name="featureType">Type name to search for (e.g., "Extrusion", "Fillet")</param>
    /// <returns>List of matching features</returns>
    public List<IFeature> FindFeaturesByType(IModelDoc2 swDoc, string featureType)
    {
        var matchingFeatures = new List<IFeature>();

        if (swDoc == null)
        {
            return matchingFeatures;
        }

        try
        {
            IFeature swFeat = swDoc.FirstFeature();

            while (swFeat != null)
            {
                if (swFeat.GetTypeName2() == featureType)
                {
                    matchingFeatures.Add(swFeat);
                    Console.WriteLine($"Found: {swFeat.Name} ({featureType})");
                }

                swFeat = swFeat.GetNextFeature();
            }

            Console.WriteLine($"Total {featureType} features found: {matchingFeatures.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error searching for features: {ex.Message}");
        }

        return matchingFeatures;
    }

    /// <summary>
    /// Finds a feature by exact name.
    /// </summary>
    /// <param name="swDoc">The document to search</param>
    /// <param name="featureName">Exact feature name</param>
    /// <returns>The feature, or null if not found</returns>
    public IFeature FindFeatureByName(IModelDoc2 swDoc, string featureName)
    {
        if (swDoc == null || string.IsNullOrEmpty(featureName))
        {
            return null;
        }

        try
        {
            IFeature swFeat = swDoc.FirstFeature();

            while (swFeat != null)
            {
                if (swFeat.Name == featureName)
                {
                    Console.WriteLine($"Found feature: {featureName}");
                    return swFeat;
                }

                swFeat = swFeat.GetNextFeature();
            }

            Console.WriteLine($"Feature not found: {featureName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error finding feature: {ex.Message}");
        }

        return null;
    }

    /// <summary>
    /// Gets statistics about the feature tree.
    /// </summary>
    public void PrintFeatureStatistics(IModelDoc2 swDoc)
    {
        if (swDoc == null)
            return;

        var typeCount = new Dictionary<string, int>();
        int totalFeatures = 0;
        int suppressedCount = 0;

        try
        {
            IFeature swFeat = swDoc.FirstFeature();

            while (swFeat != null)
            {
                string type = swFeat.GetTypeName2();

                if (!typeCount.ContainsKey(type))
                    typeCount[type] = 0;

                typeCount[type]++;
                totalFeatures++;

                if (swFeat.IsSuppressed())
                    suppressedCount++;

                swFeat = swFeat.GetNextFeature();
            }

            // Print statistics
            Console.WriteLine($"\n=== Feature Statistics ===");
            Console.WriteLine($"Total features: {totalFeatures}");
            Console.WriteLine($"Suppressed features: {suppressedCount}");
            Console.WriteLine($"Feature types: {typeCount.Count}\n");

            Console.WriteLine("Feature type distribution:");
            foreach (var kvp in typeCount.OrderByDescending(x => x.Value))
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting statistics: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets the parent feature (if any) of a given feature.
    /// </summary>
    /// <param name="swFeat">The feature to analyze</param>
    /// <returns>Parent feature or null if no parent</returns>
    public IFeature GetParentFeature(IFeature swFeat)
    {
        if (swFeat == null)
            return null;

        try
        {
            // Try to get parent feature (some features like sketches have parents)
            IFeature parent = swFeat.GetBaseFeature();
            return parent;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Recursively prints feature tree with indentation (for nested features like sketches).
    /// </summary>
    public void PrintDetailedFeatureTree(IModelDoc2 swDoc)
    {
        if (swDoc == null)
            return;

        Console.WriteLine($"\n=== Detailed Feature Tree ===\n");

        try
        {
            IFeature swFeat = swDoc.FirstFeature();
            PrintFeatureDetails(swFeat, 0);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void PrintFeatureDetails(IFeature swFeat, int indent)
    {
        while (swFeat != null)
        {
            string indentStr = new string(' ', indent * 2);
            string name = swFeat.Name;
            string type = swFeat.GetTypeName2();
            bool suppressed = swFeat.IsSuppressed();

            string suppressedStr = suppressed ? " [SUPPRESSED]" : "";
            Console.WriteLine($"{indentStr}- {name} ({type}){suppressedStr}");

            swFeat = swFeat.GetNextFeature();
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
                Console.WriteLine("Please open a document first");
                return;
            }

            var analyzer = new FeatureTreeAnalyzer();

            // Example 1: Print all features
            Console.WriteLine("Example 1: All Features");
            analyzer.PrintFeatureTree(swDoc);

            // Example 2: Find specific feature type
            Console.WriteLine("\nExample 2: Find All Extrusions");
            var extrusions = analyzer.FindFeaturesByType(swDoc, "Extrusion");

            // Example 3: Find feature by name
            Console.WriteLine("\nExample 3: Find Feature by Name");
            var sketch = analyzer.FindFeatureByName(swDoc, "Sketch1");

            // Example 4: Get statistics
            Console.WriteLine("\nExample 4: Feature Statistics");
            analyzer.PrintFeatureStatistics(swDoc);

            // Example 5: Get all features as list
            var allFeatures = analyzer.GetAllFeatures(swDoc);
            Console.WriteLine($"\nTotal features in list: {allFeatures.Count}");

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
        MsgBox "Please open a document first"
        Exit Sub
    End If

    ' Print all features
    PrintFeatureTree

    ' Find specific feature type
    FindFeaturesByType "Extrusion"

    ' Find by name
    Dim swFeat As SldWorks.Feature
    Set swFeat = FindFeatureByName("Sketch1")

    ' Get statistics
    PrintFeatureStatistics
End Sub

' Prints all features in the document
Sub PrintFeatureTree()
    Dim swFeat As SldWorks.Feature
    Dim index As Integer

    Debug.Print "=== Feature Tree ==="

    Set swFeat = swDoc.FirstFeature()
    index = 1

    While Not swFeat Is Nothing
        Dim suppressed As String
        suppressed = ""
        If swFeat.IsSuppressed() Then
            suppressed = " [SUPPRESSED]"
        End If

        Debug.Print CStr(index) & ". " & swFeat.Name & " (" & swFeat.GetTypeName2 & ")" & suppressed

        Set swFeat = swFeat.GetNextFeature()
        index = index + 1
    Wend
End Sub

' Finds all features of a specific type
Sub FindFeaturesByType(featureType As String)
    Dim swFeat As SldWorks.Feature
    Dim count As Integer

    count = 0
    Set swFeat = swDoc.FirstFeature()

    Debug.Print "Finding all " & featureType & " features..."

    While Not swFeat Is Nothing
        If swFeat.GetTypeName2() = featureType Then
            Debug.Print "Found: " & swFeat.Name
            count = count + 1
        End If
        Set swFeat = swFeat.GetNextFeature()
    Wend

    Debug.Print "Total found: " & count
End Sub

' Finds a feature by exact name
Function FindFeatureByName(featureName As String) As SldWorks.Feature
    Dim swFeat As SldWorks.Feature

    Set swFeat = swDoc.FirstFeature()

    While Not swFeat Is Nothing
        If swFeat.Name = featureName Then
            Debug.Print "Found: " & featureName
            Set FindFeatureByName = swFeat
            Exit Function
        End If
        Set swFeat = swFeat.GetNextFeature()
    Wend

    Debug.Print "Feature not found: " & featureName
    Set FindFeatureByName = Nothing
End Function

' Prints statistics about the feature tree
Sub PrintFeatureStatistics()
    Dim swFeat As SldWorks.Feature
    Dim totalFeatures As Integer
    Dim suppressedCount As Integer

    totalFeatures = 0
    suppressedCount = 0

    Set swFeat = swDoc.FirstFeature()

    While Not swFeat Is Nothing
        totalFeatures = totalFeatures + 1
        If swFeat.IsSuppressed() Then
            suppressedCount = suppressedCount + 1
        End If
        Set swFeat = swFeat.GetNextFeature()
    Wend

    Debug.Print "=== Feature Statistics ==="
    Debug.Print "Total features: " & totalFeatures
    Debug.Print "Suppressed: " & suppressedCount
End Sub
```

## How It Works

1. **FirstFeature()** — Gets the first feature in the model's feature tree
2. **GetNextFeature()** — Moves to the next sequential feature
3. **Null Check** — Loop continues until `GetNextFeature()` returns null
4. **GetTypeName2()** — Returns the feature type as a string (e.g., "Extrusion", "Fillet")
5. **Name Property** — Every feature has a name (may be auto-generated like "Extrude1")
6. **IsSuppressed()** — Checks if a feature is currently suppressed/hidden

## Common Pitfalls

- **Problem:** FirstFeature() returns null on a valid part
  - **Fix:** Some documents may be empty or corrupted. Check that the document actually contains features with `swDoc.GetFeaturesCount() > 0`.

- **Problem:** Feature names keep changing (appear as "Extrude1", "Extrude2", etc.)
  - **Fix:** This is normal — SOLIDWORKS auto-renames features. Use feature type matching instead of name matching when possible.

- **Problem:** Cannot modify or suppress features found in the tree
  - **Fix:** Some features (like body features) cannot be suppressed. Check `IFeature.CanBeSupressed()` before attempting modifications.

- **Problem:** Sketches don't appear in the feature tree iteration
  - **Fix:** Sketches are often subnodes of features. Use specialized methods to access sketch features.

## Variations

### Variation 1: Find All Features and Get Their Parameters
```csharp
public void GetFeatureParameters(IModelDoc2 swDoc)
{
    IFeature swFeat = swDoc.FirstFeature();
    while (swFeat != null)
    {
        string type = swFeat.GetTypeName2();
        if (type == "Extrusion")
        {
            IExtrudeFeatureData2 extData = swFeat.GetDefinition() as IExtrudeFeatureData2;
            if (extData != null)
            {
                extData.AccessSelections(swDoc, null);
                double depth = extData.GetDepth(true);
                extData.ReleaseSelectionAccess();
                Console.WriteLine($"  Depth: {depth}");
            }
        }
        swFeat = swFeat.GetNextFeature();
    }
}
```

### Variation 2: Get Feature Count
```csharp
public int GetFeatureCount(IModelDoc2 swDoc)
{
    int count = 0;
    IFeature swFeat = swDoc.FirstFeature();
    while (swFeat != null)
    {
        count++;
        swFeat = swFeat.GetNextFeature();
    }
    return count;
}
```

## Related Recipes
- [read-extrude-parameters.md](../features/read-extrude-parameters.md) — Get parameters from specific features
- [suppress-unsuppress-feature.md](../features/suppress-unsuppress-feature.md) — Toggle feature visibility
