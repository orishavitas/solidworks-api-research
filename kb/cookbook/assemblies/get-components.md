---
title: "Get All Assembly Components"
type: recipe
layer: B
tasks: [get-components, assemblies, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Get All Assembly Components

**Difficulty:** Basic
**Category:** assemblies
**APIs Used:** IAssemblyDoc.GetComponents, IComponent2
**Language:** C# / VBA

## Use Case
You need to retrieve a list of all components in a SOLIDWORKS assembly and access their properties (name, file path, quantity, configuration). This is essential for BOM generation, component analysis, weight calculations, and assembly automation.

## Prerequisites
- SOLIDWORKS 2020 or later
- An open SOLIDWORKS assembly (.sldasm) document
- .NET Framework 4.5+ or .NET 5.0+ (for C# examples)
- Understanding of component references and unique components vs. instances

## Code Example

### C#
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Manages assembly component retrieval and analysis
/// </summary>
public class AssemblyComponentManager
{
    /// <summary>
    /// Gets all top-level components in an assembly.
    /// </summary>
    /// <param name="swDoc">An assembly document</param>
    /// <returns>List of IComponent2 objects</returns>
    public List<IComponent2> GetTopLevelComponents(IModelDoc2 swDoc)
    {
        var components = new List<IComponent2>();

        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return components;
        }

        // Verify this is an assembly
        if (swDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
        {
            Console.WriteLine("Error: Document is not an assembly");
            return components;
        }

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;

            // GetComponents(true) = top-level components only
            // GetComponents(false) = all components including nested
            object[] compObjects = (object[])swAsm.GetComponents(true);

            if (compObjects != null)
            {
                foreach (IComponent2 comp in compObjects)
                {
                    components.Add(comp);
                }

                Console.WriteLine($"Found {components.Count} top-level components");
            }
            else
            {
                Console.WriteLine("No components found");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting components: {ex.Message}");
        }

        return components;
    }

    /// <summary>
    /// Gets all components in an assembly, including nested components.
    /// </summary>
    /// <param name="swDoc">An assembly document</param>
    /// <returns>List of all components (nested included)</returns>
    public List<IComponent2> GetAllComponents(IModelDoc2 swDoc)
    {
        var components = new List<IComponent2>();

        if (swDoc == null)
        {
            return components;
        }

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;

            // GetComponents(false) = all components
            object[] compObjects = (object[])swAsm.GetComponents(false);

            if (compObjects != null)
            {
                foreach (IComponent2 comp in compObjects)
                {
                    components.Add(comp);
                }

                Console.WriteLine($"Found {components.Count} total components (including nested)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting all components: {ex.Message}");
        }

        return components;
    }

    /// <summary>
    /// Prints detailed information about all components.
    /// </summary>
    public void PrintComponentInfo(IModelDoc2 swDoc)
    {
        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return;
        }

        Console.WriteLine($"\n=== Assembly Components ===\n");

        var components = GetTopLevelComponents(swDoc);

        int index = 1;
        foreach (IComponent2 comp in components)
        {
            Console.WriteLine($"{index}. {comp.Name2}");
            Console.WriteLine($"   File: {comp.GetPathName()}");
            Console.WriteLine($"   Config: {comp.ReferencedConfiguration}");
            Console.WriteLine($"   Type: {(comp.IsSuppressed() ? "SUPPRESSED" : "ACTIVE")}");
            Console.WriteLine($"   Unique ID: {comp.GetID()}");

            // Get component mass if available
            try
            {
                double mass = comp.GetMass();
                Console.WriteLine($"   Mass: {mass:F4} kg");
            }
            catch
            {
                Console.WriteLine($"   Mass: N/A");
            }

            Console.WriteLine();
            index++;
        }
    }

    /// <summary>
    /// Gets component data as a structured list.
    /// </summary>
    public List<ComponentData> GetComponentData(IModelDoc2 swDoc)
    {
        var componentList = new List<ComponentData>();

        var components = GetTopLevelComponents(swDoc);

        foreach (IComponent2 comp in components)
        {
            var data = new ComponentData
            {
                Name = comp.Name2,
                FilePath = comp.GetPathName(),
                Configuration = comp.ReferencedConfiguration,
                FileName = System.IO.Path.GetFileName(comp.GetPathName()),
                IsSuppressed = comp.IsSuppressed(),
                ComponentID = comp.GetID()
            };

            // Try to get mass
            try
            {
                data.Mass = comp.GetMass();
            }
            catch
            {
                data.Mass = 0;
            }

            componentList.Add(data);
        }

        return componentList;
    }

    /// <summary>
    /// Finds components matching a specific file name.
    /// </summary>
    /// <param name="swDoc">The assembly</param>
    /// <param name="searchFileName">File name to search for</param>
    /// <returns>Matching components</returns>
    public List<IComponent2> FindComponentsByFileName(IModelDoc2 swDoc, string searchFileName)
    {
        var matching = new List<IComponent2>();

        var components = GetAllComponents(swDoc);

        foreach (IComponent2 comp in components)
        {
            string fileName = System.IO.Path.GetFileName(comp.GetPathName());
            if (fileName.Equals(searchFileName, StringComparison.OrdinalIgnoreCase))
            {
                matching.Add(comp);
            }
        }

        Console.WriteLine($"Found {matching.Count} components matching '{searchFileName}'");
        return matching;
    }

    /// <summary>
    /// Gets unique parts (not duplicates) from the assembly.
    /// </summary>
    public List<ComponentData> GetUniqueParts(IModelDoc2 swDoc)
    {
        var uniqueParts = new Dictionary<string, ComponentData>();

        var allComponents = GetComponentData(swDoc);

        foreach (var comp in allComponents)
        {
            string key = comp.FilePath.ToLower();

            if (!uniqueParts.ContainsKey(key))
            {
                comp.Quantity = 1;
                uniqueParts[key] = comp;
            }
            else
            {
                uniqueParts[key].Quantity++;
            }
        }

        var result = uniqueParts.Values.ToList();
        Console.WriteLine($"Found {result.Count} unique parts");

        return result;
    }

    /// <summary>
    /// Gets component count statistics.
    /// </summary>
    public void PrintComponentStatistics(IModelDoc2 swDoc)
    {
        var components = GetComponentData(swDoc);
        var unique = GetUniqueParts(swDoc);

        Console.WriteLine("\n=== Component Statistics ===");
        Console.WriteLine($"Total instances: {components.Count}");
        Console.WriteLine($"Unique parts: {unique.Count}");

        int suppressedCount = components.Count(c => c.IsSuppressed);
        Console.WriteLine($"Active: {components.Count - suppressedCount}");
        Console.WriteLine($"Suppressed: {suppressedCount}");

        double totalMass = components.Sum(c => c.Mass);
        Console.WriteLine($"Total mass: {totalMass:F4} kg");
    }

    /// <summary>
    /// Gets the document of a component to access its properties.
    /// </summary>
    public IModelDoc2 GetComponentDocument(IComponent2 comp, SldWorks swApp)
    {
        try
        {
            return comp.GetModelDoc2() as IModelDoc2;
        }
        catch
        {
            Console.WriteLine($"Could not get document for component: {comp.Name2}");
            return null;
        }
    }
}

/// <summary>
/// Data class for component information
/// </summary>
public class ComponentData
{
    public string Name { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string Configuration { get; set; }
    public bool IsSuppressed { get; set; }
    public int ComponentID { get; set; }
    public double Mass { get; set; }
    public int Quantity { get; set; } = 1;

    public override string ToString()
    {
        return $"{Name} ({FileName}) - Qty: {Quantity}, Mass: {Mass:F2} kg";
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

            if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
            {
                Console.WriteLine("Please open an assembly document");
                return;
            }

            var compMgr = new AssemblyComponentManager();

            // Example 1: Get and print component info
            Console.WriteLine("Example 1: Component Information");
            compMgr.PrintComponentInfo(swDoc);

            // Example 2: Get component data
            Console.WriteLine("Example 2: Component Data");
            var componentData = compMgr.GetComponentData(swDoc);
            foreach (var comp in componentData)
            {
                Console.WriteLine(comp);
            }

            // Example 3: Statistics
            Console.WriteLine("\nExample 3: Statistics");
            compMgr.PrintComponentStatistics(swDoc);

            // Example 4: Get unique parts
            Console.WriteLine("\nExample 4: Unique Parts");
            var unique = compMgr.GetUniqueParts(swDoc);
            foreach (var part in unique)
            {
                Console.WriteLine($"{part.FileName} x{part.Quantity}");
            }

            // Example 5: Find specific component
            Console.WriteLine("\nExample 5: Find Component");
            var found = compMgr.FindComponentsByFileName(swDoc, "Bracket.sldprt");
            foreach (var comp in found)
            {
                Console.WriteLine($"  - {comp.Name2}");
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

### VBA
```vba
Option Explicit

Dim swApp As SldWorks.SldWorks
Dim swDoc As SldWorks.ModelDoc2
Dim swAsm As SldWorks.AssemblyDoc

Sub main()
    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    If swDoc Is Nothing Then
        MsgBox "Please open an assembly"
        Exit Sub
    End If

    If swDoc.GetType() <> swDocASSEMBLY Then
        MsgBox "Please open an assembly, not a part"
        Exit Sub
    End If

    Set swAsm = swDoc

    ' Print component info
    PrintComponentInfo

    ' Get statistics
    GetComponentStatistics

    ' Find specific components
    FindComponentsByFileName "Bracket.sldprt"
End Sub

' Prints information about all top-level components
Sub PrintComponentInfo()
    Dim swComps() As SldWorks.Component2
    Dim i As Integer

    swComps = swAsm.GetComponents(True) ' true = top-level only

    Debug.Print "=== Assembly Components ==="

    If Not (Not swComps) Then
        For i = 0 To UBound(swComps)
            With swComps(i)
                Debug.Print i + 1 & ". " & .Name2
                Debug.Print "   File: " & .GetPathName()
                Debug.Print "   Config: " & .ReferencedConfiguration
                Debug.Print ""
            End With
        Next i
    End If
End Sub

' Gets all components including nested
Sub GetAllComponents()
    Dim swComps() As SldWorks.Component2
    Dim i As Integer

    swComps = swAsm.GetComponents(False) ' false = all components

    Debug.Print "Total components (including nested): " & UBound(swComps) + 1
End Sub

' Gets component count statistics
Sub GetComponentStatistics()
    Dim swComps() As SldWorks.Component2
    Dim totalCount As Integer
    Dim suppressedCount As Integer
    Dim i As Integer
    Dim totalMass As Double

    swComps = swAsm.GetComponents(False)

    If Not (Not swComps) Then
        totalCount = UBound(swComps) + 1

        For i = 0 To UBound(swComps)
            If swComps(i).IsSuppressed() Then
                suppressedCount = suppressedCount + 1
            End If
            totalMass = totalMass + swComps(i).GetMass()
        Next i
    End If

    Debug.Print "=== Component Statistics ==="
    Debug.Print "Total: " & totalCount
    Debug.Print "Suppressed: " & suppressedCount
    Debug.Print "Active: " & (totalCount - suppressedCount)
    Debug.Print "Total Mass: " & Format(totalMass, "0.0000") & " kg"
End Sub

' Finds components by file name
Sub FindComponentsByFileName(fileName As String)
    Dim swComps() As SldWorks.Component2
    Dim i As Integer
    Dim count As Integer

    swComps = swAsm.GetComponents(False)

    Debug.Print "Searching for: " & fileName

    If Not (Not swComps) Then
        For i = 0 To UBound(swComps)
            Dim compPath As String
            Dim compFile As String

            compPath = swComps(i).GetPathName()
            compFile = Right(compPath, Len(compPath) - InStrRev(compPath, "\"))

            If LCase(compFile) = LCase(fileName) Then
                Debug.Print "Found: " & swComps(i).Name2
                count = count + 1
            End If
        Next i
    End If

    Debug.Print "Total found: " & count
End Sub
```

## How It Works

1. **GetComponents(true)** — Returns only top-level components (direct children of assembly)
2. **GetComponents(false)** — Returns all components including nested ones (sub-assemblies expanded)
3. **IComponent2 interface** — Represents a single component instance with properties like:
   - `Name2` — Component name in assembly
   - `GetPathName()` — Full file path
   - `ReferencedConfiguration` — Which configuration is being used
   - `IsSuppressed()` — Whether it's hidden
   - `GetMass()` — Component weight
4. **Object array casting** — Result is cast from generic object array to specific component types

## Common Pitfalls

- **Problem:** GetComponents returns null
  - **Fix:** Verify document is actually an assembly. Check `swDoc.GetType() == swDocASSEMBLY`.

- **Problem:** Component file paths are empty or invalid
  - **Fix:** If the component is suppressed or virtual, GetPathName() may be empty. Check `IsSuppressed()` first.

- **Problem:** Getting all components instead of top-level
  - **Fix:** Remember to pass the boolean parameter: `GetComponents(true)` for top-level, `GetComponents(false)` for all.

- **Problem:** Cannot access nested component details
  - **Fix:** Use `GetAllComponents(false)` and check component hierarchy with `IComponent2.GetComponentDoc()`.

## Variations

### Variation 1: Get BOM Data for Excel Export
```csharp
public void ExportBomToCsv(IModelDoc2 swDoc, string csvPath)
{
    var unique = GetUniqueParts(swDoc);
    using (var writer = new System.IO.StreamWriter(csvPath))
    {
        writer.WriteLine("Part Number,Description,Quantity,Mass");
        foreach (var part in unique)
        {
            writer.WriteLine($"{part.FileName},{part.Name},{part.Quantity},{part.Mass:F4}");
        }
    }
}
```

### Variation 2: Get Components of Specific Type
```csharp
public List<IComponent2> GetComponentsByFileType(IModelDoc2 swDoc, string extension)
{
    var matching = new List<IComponent2>();
    var components = GetAllComponents(swDoc);
    foreach (var comp in components)
    {
        if (comp.GetPathName().EndsWith(extension, StringComparison.OrdinalIgnoreCase))
        {
            matching.Add(comp);
        }
    }
    return matching;
}
```

## Related Recipes
- [navigate-assembly-tree.md](../assemblies/navigate-assembly-tree.md) — Walk full hierarchy
- [batch-export-components.md](../assemblies/batch-export-components.md) — Export individual components
