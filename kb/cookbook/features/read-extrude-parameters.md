---
title: "Read and Set Extrude Feature Parameters"
type: recipe
layer: B
tasks: [read-extrude-parameters, extrude-parameters, features, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Read and Set Extrude Feature Parameters

**Difficulty:** Intermediate
**Category:** features
**APIs Used:** IExtrudeFeatureData2, IFeature.GetDefinition, AccessSelections
**Language:** C#

## Use Case
You need to read or modify parameters of Extrude features in a SOLIDWORKS part, such as depth, direction, and whether it's a cut or boss. This is common in parametric design automation, where you batch-modify part dimensions or create design variations.

## Prerequisites
- SOLIDWORKS 2020 or later
- .NET Framework 4.5+ or .NET 5.0+
- An open part containing Extrude features
- Understanding of SOLIDWORKS feature structure and AccessSelections pattern

## Code Example

### C#
```csharp
using System;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Manages Extrude feature parameters
/// </summary>
public class ExtrudeFeatureManager
{
    private readonly SldWorks _swApp;

    public ExtrudeFeatureManager(SldWorks swApp)
    {
        _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
    }

    /// <summary>
    /// Reads all extrude features and their parameters.
    /// </summary>
    /// <param name="swDoc">The SOLIDWORKS document</param>
    /// <returns>List of extrude feature data</returns>
    public List<ExtrudeFeatureData> GetAllExtrudeFeatures(IModelDoc2 swDoc)
    {
        var extrusionsList = new List<ExtrudeFeatureData>();

        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return extrusionsList;
        }

        try
        {
            IFeature swFeat = swDoc.FirstFeature();

            while (swFeat != null)
            {
                if (swFeat.GetTypeName2() == "Extrusion")
                {
                    // Read extrude feature parameters
                    var extrudeData = ReadExtrudeFeature(swFeat, swDoc);
                    if (extrudeData != null)
                    {
                        extrusionsList.Add(extrudeData);
                    }
                }

                swFeat = swFeat.GetNextFeature();
            }

            Console.WriteLine($"Found {extrusionsList.Count} extrude features");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading extrude features: {ex.Message}");
        }

        return extrusionsList;
    }

    /// <summary>
    /// Reads parameters of a single extrude feature.
    /// </summary>
    /// <param name="swFeat">The feature (must be of type "Extrusion")</param>
    /// <param name="swDoc">The parent document</param>
    /// <returns>Extracted extrude parameters</returns>
    public ExtrudeFeatureData ReadExtrudeFeature(IFeature swFeat, IModelDoc2 swDoc)
    {
        if (swFeat == null || swDoc == null)
        {
            return null;
        }

        var data = new ExtrudeFeatureData();
        data.FeatureName = swFeat.Name;

        try
        {
            // Get the extrude feature definition
            IExtrudeFeatureData2 extrudeData = swFeat.GetDefinition() as IExtrudeFeatureData2;

            if (extrudeData == null)
            {
                Console.WriteLine($"Could not get extrude data for {swFeat.Name}");
                return null;
            }

            // IMPORTANT: Must call AccessSelections before reading parameters
            extrudeData.AccessSelections(swDoc, null);

            // Read depth in direction 1
            data.Depth1 = extrudeData.GetDepth(true); // true = direction 1
            Console.WriteLine($"{swFeat.Name} Depth (Dir 1): {data.Depth1}");

            // Read depth in direction 2 (if it's a two-direction extrude)
            bool isTwoDirection = extrudeData.GetTwoDirections();
            data.IsTwoDirection = isTwoDirection;

            if (isTwoDirection)
            {
                data.Depth2 = extrudeData.GetDepth(false); // false = direction 2
                Console.WriteLine($"{swFeat.Name} Depth (Dir 2): {data.Depth2}");
            }

            // Read extrude type (Boss or Cut)
            int extrudeType = extrudeData.GetExtrusionType();
            data.ExtrudeType = (swExtrudeFeatTypes_e)extrudeType;
            Console.WriteLine($"{swFeat.Name} Type: {data.ExtrudeType}");

            // Read if it's a thin extrude
            bool isThin = extrudeData.GetThin();
            data.IsThinFeature = isThin;
            if (isThin)
            {
                double wallThickness = extrudeData.GetThinWallThickness();
                data.ThinWallThickness = wallThickness;
                Console.WriteLine($"{swFeat.Name} Wall Thickness: {wallThickness}");
            }

            // Read draft settings
            bool draftEnabled = extrudeData.GetDraftEnabled();
            data.DraftEnabled = draftEnabled;
            if (draftEnabled)
            {
                double draftAngle = extrudeData.GetDraftAngle();
                data.DraftAngle = draftAngle;
                Console.WriteLine($"{swFeat.Name} Draft Angle: {draftAngle} degrees");
            }

            // Release selections access (IMPORTANT)
            extrudeData.ReleaseSelectionAccess();

            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading extrude feature: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Modifies the depth of an extrude feature.
    /// </summary>
    /// <param name="swFeat">The extrude feature to modify</param>
    /// <param name="swDoc">The parent document</param>
    /// <param name="newDepth">New depth value</param>
    /// <param name="direction">1 for direction 1, 2 for direction 2</param>
    /// <returns>True if successful</returns>
    public bool SetExtrudeDepth(IFeature swFeat, IModelDoc2 swDoc, double newDepth, int direction = 1)
    {
        if (swFeat == null || swDoc == null)
        {
            Console.WriteLine("Invalid parameters");
            return false;
        }

        try
        {
            IExtrudeFeatureData2 extrudeData = swFeat.GetDefinition() as IExtrudeFeatureData2;

            if (extrudeData == null)
            {
                return false;
            }

            // Access selections before modifying
            extrudeData.AccessSelections(swDoc, null);

            // Set the new depth
            bool success = false;
            if (direction == 1)
            {
                success = extrudeData.SetDepth(true, newDepth); // true = direction 1
            }
            else if (direction == 2)
            {
                success = extrudeData.SetDepth(false, newDepth); // false = direction 2
            }

            if (success)
            {
                Console.WriteLine($"Set {swFeat.Name} depth to {newDepth}");
            }

            // Release selections
            extrudeData.ReleaseSelectionAccess();

            // Rebuild the feature
            swFeat.ModifyDefinition(extrudeData, swDoc, null);

            return success;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error modifying extrude depth: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Prints all extrude features in readable format.
    /// </summary>
    public void PrintAllExtrudeFeatures(IModelDoc2 swDoc)
    {
        Console.WriteLine("\n=== Extrude Features ===\n");

        var extrusions = GetAllExtrudeFeatures(swDoc);

        foreach (var extrusion in extrusions)
        {
            Console.WriteLine($"Feature: {extrusion.FeatureName}");
            Console.WriteLine($"  Type: {extrusion.ExtrudeType}");
            Console.WriteLine($"  Depth (Dir 1): {extrusion.Depth1} mm");

            if (extrusion.IsTwoDirection)
            {
                Console.WriteLine($"  Depth (Dir 2): {extrusion.Depth2} mm");
            }

            if (extrusion.IsThinFeature)
            {
                Console.WriteLine($"  Thin Wall Thickness: {extrusion.ThinWallThickness} mm");
            }

            if (extrusion.DraftEnabled)
            {
                Console.WriteLine($"  Draft Angle: {extrusion.DraftAngle}°");
            }

            Console.WriteLine();
        }
    }
}

/// <summary>
/// Data class for extrude feature information
/// </summary>
public class ExtrudeFeatureData
{
    public string FeatureName { get; set; }
    public double Depth1 { get; set; }
    public double Depth2 { get; set; }
    public bool IsTwoDirection { get; set; }
    public swExtrudeFeatTypes_e ExtrudeType { get; set; }
    public bool IsThinFeature { get; set; }
    public double ThinWallThickness { get; set; }
    public bool DraftEnabled { get; set; }
    public double DraftAngle { get; set; }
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
                Console.WriteLine("Please open a part document");
                return;
            }

            var extrudeMgr = new ExtrudeFeatureManager(swApp);

            // Example 1: Read all extrude features
            Console.WriteLine("Example 1: Read All Extrude Features");
            extrudeMgr.PrintAllExtrudeFeatures(swDoc);

            // Example 2: Get extrude features as data
            var extrusions = extrudeMgr.GetAllExtrudeFeatures(swDoc);

            // Example 3: Modify specific extrude depth
            if (extrusions.Count > 0)
            {
                Console.WriteLine("Example 3: Modify Extrude Depth");

                // Find first extrude feature
                IFeature firstExtrude = swDoc.FirstFeature();
                while (firstExtrude != null && firstExtrude.GetTypeName2() != "Extrusion")
                {
                    firstExtrude = firstExtrude.GetNextFeature();
                }

                if (firstExtrude != null)
                {
                    // Change depth to 50 mm
                    bool modified = extrudeMgr.SetExtrudeDepth(firstExtrude, swDoc, 50.0);

                    if (modified)
                    {
                        // Force rebuild and save
                        swDoc.EditRebuild3();
                        swDoc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref int.Zero, ref int.Zero);
                        Console.WriteLine("Document saved");
                    }
                }
            }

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

## How It Works

1. **GetDefinition()** — Retrieves the feature's parameter object (IExtrudeFeatureData2 for extrusions)
2. **AccessSelections()** — Locks the feature data for reading. **Must be called before reading any parameters**
3. **GetDepth()** — Reads extrusion depth. Parameter `true` = direction 1, `false` = direction 2
4. **GetTwoDirections()** — Checks if the extrusion extends in two directions
5. **GetExtrusionType()** — Returns whether it's a boss (add) or cut
6. **ReleaseSelectionAccess()** — **Must be called after reading** to unlock the feature
7. **SetDepth()** — Modifies the depth value
8. **ModifyDefinition()** — Commits the changes to the feature

## Common Pitfalls

- **Problem:** "Cannot read extrude parameters" or access violation
  - **Fix:** Must call `AccessSelections(swDoc, null)` **before** reading any parameters. This locks the feature data for safe access.

- **Problem:** Feature changes are not applied
  - **Fix:** Call `feature.ModifyDefinition()` after modifying parameters, then `swDoc.EditRebuild3()` to force recalculation.

- **Problem:** "Object reference not set" when accessing extrude data
  - **Fix:** Verify the feature is actually an extrusion by checking `GetTypeName2() == "Extrusion"`. Some feature types don't have extrusion data.

- **Problem:** Forgot to call ReleaseSelectionAccess()
  - **Fix:** This causes subsequent operations to fail. Always wrap modifications in try-finally to ensure cleanup:
  ```csharp
  try { extrudeData.AccessSelections(...); }
  finally { extrudeData.ReleaseSelectionAccess(); }
  ```

- **Problem:** Draft angle or thin wall values read as 0
  - **Fix:** These properties are only valid if `GetDraftEnabled()` or `GetThin()` return true.

## Variations

### Variation 1: Batch Modify Extrude Depths
```csharp
public void ScaleAllExtrudions(IModelDoc2 swDoc, double scaleFactor)
{
    var extrusions = GetAllExtrudeFeatures(swDoc);
    foreach (var extrusion in extrusions)
    {
        var feat = swDoc.FirstFeature();
        while (feat != null)
        {
            if (feat.Name == extrusion.FeatureName)
            {
                double newDepth = extrusion.Depth1 * scaleFactor;
                SetExtrudeDepth(feat, swDoc, newDepth);
                break;
            }
            feat = feat.GetNextFeature();
        }
    }
    swDoc.EditRebuild3();
}
```

### Variation 2: Toggle Extrude Type (Boss to Cut and vice versa)
```csharp
public bool ToggleExtrudeBossToCut(IFeature swFeat, IModelDoc2 swDoc)
{
    IExtrudeFeatureData2 extrudeData = swFeat.GetDefinition() as IExtrudeFeatureData2;
    if (extrudeData == null) return false;

    extrudeData.AccessSelections(swDoc, null);

    int currentType = extrudeData.GetExtrusionType();
    int newType = (currentType == (int)swExtrudeFeatTypes_e.swBoss)
        ? (int)swExtrudeFeatTypes_e.swCut
        : (int)swExtrudeFeatTypes_e.swBoss;

    bool success = extrudeData.SetExtrusionType(newType);
    extrudeData.ReleaseSelectionAccess();

    if (success)
    {
        swFeat.ModifyDefinition(extrudeData, swDoc, null);
    }

    return success;
}
```

## Related Recipes
- [iterate-feature-tree.md](../features/iterate-feature-tree.md) — Iterate through features
- [suppress-unsuppress-feature.md](../features/suppress-unsuppress-feature.md) — Control feature visibility
