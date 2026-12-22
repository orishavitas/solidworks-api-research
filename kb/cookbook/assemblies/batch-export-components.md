---
title: "Batch Export Assembly Components"
type: recipe
layer: B
tasks: [batch-export-components, export-components, assemblies, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Batch Export Assembly Components

**Difficulty:** Intermediate
**Category:** assemblies
**APIs Used:** IAssemblyDoc.GetComponents, IComponent2.GetPathName, IModelDoc2.SaveAs4
**Language:** C#

## Use Case
You need to extract individual components from an assembly and save them as separate files (e.g., for manufacturing, distribution, or archival). This automates the manual process of saving each component individually and supports batch export of sub-assemblies or parts.

## Prerequisites
- SOLIDWORKS 2020 or later
- An open assembly document
- .NET Framework 4.5+ or .NET 5.0+
- Write permissions to output directory
- Understanding of component file references

## Code Example

### C#
```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Exports assembly components to individual files
/// </summary>
public class ComponentExporter
{
    private readonly SldWorks _swApp;
    private int _exportedCount = 0;
    private int _skippedCount = 0;

    public ComponentExporter(SldWorks swApp)
    {
        _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
    }

    /// <summary>
    /// Exports all unique components from an assembly.
    /// </summary>
    /// <param name="swDoc">The assembly document</param>
    /// <param name="outputDirectory">Directory to save components</param>
    /// <param name="copyMode">Copy or reference original files</param>
    /// <returns>Number exported</returns>
    public int ExportAllComponents(IModelDoc2 swDoc, string outputDirectory, bool copyFiles = true)
    {
        if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
        {
            Console.WriteLine("Error: Not an assembly");
            return 0;
        }

        if (!Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        _exportedCount = 0;
        _skippedCount = 0;

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;

            // Get all unique components
            var uniqueComponents = GetUniqueComponents(swAsm);

            foreach (var comp in uniqueComponents)
            {
                ExportComponent(comp, outputDirectory, copyFiles);
            }

            Console.WriteLine($"\n=== Export Summary ===");
            Console.WriteLine($"Exported: {_exportedCount}");
            Console.WriteLine($"Skipped: {_skippedCount}");

            return _exportedCount;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return 0;
        }
    }

    /// <summary>
    /// Gets unique components (no duplicates based on file path).
    /// </summary>
    private List<IComponent2> GetUniqueComponents(IAssemblyDoc swAsm)
    {
        var uniqueDict = new Dictionary<string, IComponent2>();

        object[] allComps = (object[])swAsm.GetComponents(false);

        if (allComps != null)
        {
            foreach (IComponent2 comp in allComps)
            {
                string path = comp.GetPathName().ToLower();
                if (!uniqueDict.ContainsKey(path) && !string.IsNullOrEmpty(path))
                {
                    uniqueDict[path] = comp;
                }
            }
        }

        return uniqueDict.Values.ToList();
    }

    /// <summary>
    /// Exports a single component.
    /// </summary>
    private bool ExportComponent(IComponent2 comp, string outputDirectory, bool copyFile)
    {
        string sourcePath = comp.GetPathName();

        if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
        {
            Console.WriteLine($"Skipping {comp.Name2}: File not found");
            _skippedCount++;
            return false;
        }

        try
        {
            string fileName = Path.GetFileName(sourcePath);
            string destPath = Path.Combine(outputDirectory, fileName);

            if (copyFile)
            {
                // Simply copy the file
                File.Copy(sourcePath, destPath, overwrite: true);
                Console.WriteLine($"Copied: {fileName}");
            }
            else
            {
                // Open and resave to ensure compatibility
                int errors = 0;
                int warnings = 0;

                var doc = _swApp.OpenDoc6(
                    sourcePath,
                    DetectDocumentType(sourcePath),
                    (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                    "",
                    ref errors,
                    ref warnings
                );

                if (doc != null)
                {
                    doc.SaveAs4(destPath, (int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref errors, ref warnings);
                    _swApp.CloseDoc(doc.GetTitle());
                    Console.WriteLine($"Exported: {fileName}");
                }
                else
                {
                    Console.WriteLine($"Failed to open: {fileName}");
                    _skippedCount++;
                    return false;
                }
            }

            _exportedCount++;
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting {comp.Name2}: {ex.Message}");
            _skippedCount++;
            return false;
        }
    }

    /// <summary>
    /// Exports components to format-specific subdirectories.
    /// </summary>
    public int ExportComponentsByType(IModelDoc2 swDoc, string baseOutputDirectory)
    {
        if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
        {
            return 0;
        }

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
            var uniqueComponents = GetUniqueComponents(swAsm);

            int exportedCount = 0;

            foreach (var comp in uniqueComponents)
            {
                string sourcePath = comp.GetPathName();
                string ext = Path.GetExtension(sourcePath).ToLower();
                string typeDir = Path.Combine(baseOutputDirectory, ext.TrimStart('.'));

                if (!Directory.Exists(typeDir))
                {
                    Directory.CreateDirectory(typeDir);
                }

                if (ExportComponent(comp, typeDir, copyFile: true))
                {
                    exportedCount++;
                }
            }

            return exportedCount;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return 0;
        }
    }

    /// <summary>
    /// Exports components maintaining folder structure.
    /// </summary>
    public int ExportWithFolderStructure(IModelDoc2 swDoc, string baseSourceDir, string baseOutputDir)
    {
        if (swDoc == null)
            return 0;

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
            var uniqueComponents = GetUniqueComponents(swAsm);

            int exportedCount = 0;

            foreach (var comp in uniqueComponents)
            {
                string sourcePath = comp.GetPathName();
                string relativePath = Path.GetRelativePath(baseSourceDir, sourcePath);
                string destPath = Path.Combine(baseOutputDir, relativePath);

                string destDir = Path.GetDirectoryName(destPath);
                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                try
                {
                    File.Copy(sourcePath, destPath, overwrite: true);
                    Console.WriteLine($"Copied: {relativePath}");
                    exportedCount++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed: {relativePath} - {ex.Message}");
                }
            }

            return exportedCount;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return 0;
        }
    }

    /// <summary>
    /// Detects document type from file extension.
    /// </summary>
    private int DetectDocumentType(string filePath)
    {
        string ext = Path.GetExtension(filePath).ToLower();
        return ext switch
        {
            ".sldprt" => (int)swDocumentTypes_e.swDocPART,
            ".sldasm" => (int)swDocumentTypes_e.swDocASSEMBLY,
            ".slddrw" => (int)swDocumentTypes_e.swDocDRAWING,
            _ => (int)swDocumentTypes_e.swDocPART
        };
    }

    /// <summary>
    /// Lists all components without exporting.
    /// </summary>
    public void ListComponents(IModelDoc2 swDoc)
    {
        if (swDoc == null)
            return;

        try
        {
            IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
            var uniqueComponents = GetUniqueComponents(swAsm);

            Console.WriteLine($"\n=== Components to Export ({uniqueComponents.Count} unique) ===\n");

            foreach (var comp in uniqueComponents)
            {
                string path = comp.GetPathName();
                string fileName = Path.GetFileName(path);
                long fileSize = File.Exists(path) ? new FileInfo(path).Length : 0;

                Console.WriteLine($"{fileName} ({fileSize / 1024} KB)");
            }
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

            var exporter = new ComponentExporter(swApp);

            // Example 1: List components first
            Console.WriteLine("Example 1: List Components");
            exporter.ListComponents(swDoc);

            // Example 2: Export all components to single directory
            Console.WriteLine("\nExample 2: Export All Components");
            int exported = exporter.ExportAllComponents(swDoc, @"C:\Exports\Components", copyFiles: true);

            // Example 3: Export organized by file type
            Console.WriteLine("\nExample 3: Export by Type");
            exporter.ExportComponentsByType(swDoc, @"C:\Exports\ByType");

            // Example 4: Export with folder structure
            Console.WriteLine("\nExample 4: Export with Folder Structure");
            exporter.ExportWithFolderStructure(swDoc, @"C:\Models", @"C:\Exports\Structured");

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

1. **GetComponents(false)** — Retrieves all components including nested ones
2. **Uniqueness check** — Uses file path as key to avoid duplicate exports
3. **File copy** — Simple approach copies original files
4. **Open/Resave** — Alternative approach opens and resaves for format conversion
5. **Folder structure** — Preserves directory organization during export

## Common Pitfalls

- **Problem:** Some components export with empty file paths
  - **Fix:** Check `GetPathName()` is non-empty. Suppress or virtual components may have empty paths.

- **Problem:** Export takes very long
  - **Fix:** Use copyFiles=true for fast export. Resaving takes much longer.

- **Problem:** Folder structure lost in export
  - **Fix:** Use `ExportWithFolderStructure()` variant instead of simple copy.

## Variations

### Variation 1: Export only parts (not sub-assemblies)
```csharp
public int ExportPartsOnly(IModelDoc2 swDoc, string outputDir)
{
    // Check each component's file extension
    // Skip .sldasm files
}
```

### Variation 2: Create compressed archive of exported components
```csharp
public void ExportAsZip(IModelDoc2 swDoc, string zipPath)
{
    // Export to temp directory then compress
}
```

## Related Recipes
- [get-components.md](../assemblies/get-components.md) — Get component list
- [open-save-document.md](../document-management/open-save-document.md) — Save documents
