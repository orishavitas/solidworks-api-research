---
title: "Navigate Assembly Tree Hierarchy"
type: recipe
layer: B
tasks: [navigate-assembly-tree, assembly-tree, assemblies, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Navigate Assembly Tree Hierarchy

**Difficulty:** Intermediate
**Category:** assemblies
**APIs Used:** IAssemblyDoc.GetComponents, IComponent2.GetChildren, IComponent2.IsSuppressed
**Language:** C#

## Use Case
You need to traverse the complete assembly hierarchy to understand component relationships, particularly in multi-level sub-assemblies. This is essential for analyzing assembly structure, checking component relationships, or performing recursive operations on nested components.

## Prerequisites
- SOLIDWORKS 2020 or later
- An open assembly with nested sub-assemblies
- .NET Framework 4.5+ or .NET 5.0+
- Understanding of assembly hierarchy (top-level, sub-assembly, parts)

## Code Example

### C#
```csharp
using System;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Navigates and analyzes assembly hierarchy
/// </summary>
public class AssemblyHierarchyNavigator
{
    /// <summary>
    /// Prints the entire assembly tree with indentation showing hierarchy.
    /// </summary>
    public void PrintAssemblyTree(IModelDoc2 swDoc)
    {
        if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
        {
            Console.WriteLine("Error: Document is not an assembly");
            return;
        }

        Console.WriteLine($"\n=== Assembly Hierarchy: {swDoc.GetTitle()} ===\n");

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
            object[] topComponents = (object[])swAsm.GetComponents(true);

            if (topComponents != null)
            {
                foreach (IComponent2 comp in topComponents)
                {
                    PrintComponentNode(comp, 0);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Recursively prints a component and its children with indentation.
    /// </summary>
    private void PrintComponentNode(IComponent2 comp, int depth)
    {
        if (comp == null)
            return;

        string indent = new string(' ', depth * 2);
        string suppressed = comp.IsSuppressed() ? " [SUPPRESSED]" : "";

        Console.WriteLine($"{indent}{comp.Name2}{suppressed}");

        // Check if this is a sub-assembly with children
        try
        {
            object[] children = (object[])comp.GetChildren();
            if (children != null)
            {
                foreach (IComponent2 child in children)
                {
                    PrintComponentNode(child, depth + 1);
                }
            }
        }
        catch
        {
            // Not a sub-assembly or no children
        }
    }

    /// <summary>
    /// Gets all components at a specific depth level.
    /// </summary>
    public List<IComponent2> GetComponentsAtDepth(IModelDoc2 swDoc, int targetDepth)
    {
        var componentsAtDepth = new List<IComponent2>();

        if (swDoc == null)
            return componentsAtDepth;

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
            object[] topComponents = (object[])swAsm.GetComponents(true);

            if (topComponents != null)
            {
                foreach (IComponent2 comp in topComponents)
                {
                    CollectComponentsAtDepth(comp, 0, targetDepth, componentsAtDepth);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        return componentsAtDepth;
    }

    private void CollectComponentsAtDepth(IComponent2 comp, int currentDepth, int targetDepth, List<IComponent2> result)
    {
        if (comp == null)
            return;

        if (currentDepth == targetDepth)
        {
            result.Add(comp);
        }

        if (currentDepth < targetDepth)
        {
            try
            {
                object[] children = (object[])comp.GetChildren();
                if (children != null)
                {
                    foreach (IComponent2 child in children)
                    {
                        CollectComponentsAtDepth(child, currentDepth + 1, targetDepth, result);
                    }
                }
            }
            catch
            {
                // No children
            }
        }
    }

    /// <summary>
    /// Gets the depth of the assembly tree.
    /// </summary>
    public int GetAssemblyDepth(IModelDoc2 swDoc)
    {
        if (swDoc == null)
            return 0;

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
            object[] topComponents = (object[])swAsm.GetComponents(true);

            if (topComponents == null)
                return 1;

            int maxDepth = 1;
            foreach (IComponent2 comp in topComponents)
            {
                int compDepth = GetComponentDepth(comp);
                if (compDepth > maxDepth)
                    maxDepth = compDepth;
            }

            return maxDepth;
        }
        catch
        {
            return 1;
        }
    }

    private int GetComponentDepth(IComponent2 comp)
    {
        if (comp == null)
            return 1;

        try
        {
            object[] children = (object[])comp.GetChildren();
            if (children == null)
                return 1;

            int maxChildDepth = 1;
            foreach (IComponent2 child in children)
            {
                int childDepth = GetComponentDepth(child);
                if (childDepth > maxChildDepth)
                    maxChildDepth = childDepth;
            }

            return maxChildDepth + 1;
        }
        catch
        {
            return 1;
        }
    }

    /// <summary>
    /// Gets path to a component in the hierarchy (breadcrumb).
    /// </summary>
    public List<string> GetPathToComponent(IAssemblyDoc swAsm, string targetComponentName)
    {
        var path = new List<string>();

        try
        {
            object[] topComponents = (object[])swAsm.GetComponents(true);
            if (topComponents != null)
            {
                foreach (IComponent2 comp in topComponents)
                {
                    path.Clear();
                    if (FindComponentPath(comp, targetComponentName, path))
                    {
                        return path;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        return path;
    }

    private bool FindComponentPath(IComponent2 comp, string targetName, List<string> path)
    {
        path.Add(comp.Name2);

        if (comp.Name2 == targetName)
        {
            return true;
        }

        try
        {
            object[] children = (object[])comp.GetChildren();
            if (children != null)
            {
                foreach (IComponent2 child in children)
                {
                    if (FindComponentPath(child, targetName, path))
                    {
                        return true;
                    }
                }
            }
        }
        catch
        {
            // No children
        }

        path.RemoveAt(path.Count - 1);
        return false;
    }

    /// <summary>
    /// Gets statistics about assembly structure.
    /// </summary>
    public void PrintAssemblyStatistics(IModelDoc2 swDoc)
    {
        if (swDoc == null)
            return;

        Console.WriteLine("\n=== Assembly Statistics ===\n");

        int totalParts = 0;
        int totalSubAssemblies = 0;
        int suppressedCount = 0;

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
            object[] allComps = (object[])swAsm.GetComponents(false); // All components

            if (allComps != null)
            {
                foreach (IComponent2 comp in allComps)
                {
                    if (comp.IsSuppressed())
                        suppressedCount++;

                    // Try to determine if it's a sub-assembly
                    try
                    {
                        object[] children = (object[])comp.GetChildren();
                        if (children != null && children.Length > 0)
                            totalSubAssemblies++;
                        else
                            totalParts++;
                    }
                    catch
                    {
                        totalParts++;
                    }
                }
            }

            int treeDepth = GetAssemblyDepth(swDoc);

            Console.WriteLine($"Total components: {allComps?.Length ?? 0}");
            Console.WriteLine($"Parts: {totalParts}");
            Console.WriteLine($"Sub-assemblies: {totalSubAssemblies}");
            Console.WriteLine($"Suppressed: {suppressedCount}");
            Console.WriteLine($"Tree depth: {treeDepth}");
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

            if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
            {
                Console.WriteLine("Please open an assembly");
                return;
            }

            var navigator = new AssemblyHierarchyNavigator();

            // Example 1: Print tree
            navigator.PrintAssemblyTree(swDoc);

            // Example 2: Get statistics
            navigator.PrintAssemblyStatistics(swDoc);

            // Example 3: Get depth
            int depth = navigator.GetAssemblyDepth(swDoc);
            Console.WriteLine($"\nAssembly depth: {depth} levels");

            // Example 4: Get components at specific level
            var level1 = navigator.GetComponentsAtDepth(swDoc, 1);
            Console.WriteLine($"\nLevel 1 components: {level1.Count}");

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

1. **GetComponents(true)** — Gets only top-level components
2. **GetChildren()** — For each component, retrieves its child components (in sub-assemblies)
3. **Recursive traversal** — Walks down tree by calling GetChildren on each component
4. **Depth tracking** — Indentation shows nesting level

## Common Pitfalls

- **Problem:** GetChildren() throws exception
  - **Fix:** Some components (parts) have no children. Wrap in try-catch.

- **Problem:** Stack overflow on recursive functions
  - **Fix:** Add depth limit or cycle detection for complex assemblies.

- **Problem:** Cannot find component in hierarchy
  - **Fix:** Component name may not exactly match. Compare with case-insensitive search.

## Variations

### Variation 1: Find Component in Hierarchy
```csharp
public IComponent2 FindComponent(IAssemblyDoc swAsm, string componentName)
{
    object[] topComps = (object[])swAsm.GetComponents(true);
    if (topComps != null)
    {
        foreach (IComponent2 comp in topComps)
        {
            var found = FindComponentRecursive(comp, componentName);
            if (found != null) return found;
        }
    }
    return null;
}

private IComponent2 FindComponentRecursive(IComponent2 comp, string targetName)
{
    if (comp.Name2 == targetName) return comp;
    try
    {
        object[] children = (object[])comp.GetChildren();
        if (children != null)
        {
            foreach (IComponent2 child in children)
            {
                var found = FindComponentRecursive(child, targetName);
                if (found != null) return found;
            }
        }
    }
    catch { }
    return null;
}
```

## Related Recipes
- [get-components.md](../assemblies/get-components.md) — Get top-level components
- [batch-export-components.md](../assemblies/batch-export-components.md) — Export components
