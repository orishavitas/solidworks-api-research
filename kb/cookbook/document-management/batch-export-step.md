---
title: "Batch Export Documents to STEP Format"
type: recipe
layer: B
tasks: [batch-export-step, export-step, document-management, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Batch Export Documents to STEP Format

**Difficulty:** Intermediate
**Category:** document-management
**APIs Used:** ISldWorks.OpenDoc6, IModelDoc2.SaveAs4, File I/O
**Language:** C#

## Use Case
You need to convert a folder of SOLIDWORKS files (parts and assemblies) to STEP format for sharing with non-SOLIDWORKS users, CAM systems, or FEA analysis tools. Batch exporting saves time compared to manual file-by-file conversion.

## Prerequisites
- SOLIDWORKS 2020 or later with STEP export capability
- .NET Framework 4.5+ or .NET 5.0+
- Connection to SOLIDWORKS instance established
- Source directory containing .sldprt and .sldasm files
- Write permissions to output directory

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
/// Handles batch export of SOLIDWORKS files to STEP format
/// </summary>
public class StepExporter
{
    private readonly SldWorks _swApp;
    private int _successCount = 0;
    private int _failureCount = 0;

    public StepExporter(SldWorks swApp)
    {
        _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
    }

    /// <summary>
    /// Exports all SOLIDWORKS files in a directory to STEP format.
    /// </summary>
    /// <param name="sourceDirectory">Directory containing .sldprt and .sldasm files</param>
    /// <param name="outputDirectory">Where to save STEP files</param>
    /// <param name="recursive">Include subdirectories</param>
    /// <returns>Total number of successful exports</returns>
    public int ExportDirectoryToStep(string sourceDirectory, string outputDirectory, bool recursive = false)
    {
        // Validate input
        if (!Directory.Exists(sourceDirectory))
        {
            Console.WriteLine($"Error: Source directory not found: {sourceDirectory}");
            return 0;
        }

        // Create output directory if it doesn't exist
        if (!Directory.Exists(outputDirectory))
        {
            try
            {
                Directory.CreateDirectory(outputDirectory);
                Console.WriteLine($"Created output directory: {outputDirectory}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating output directory: {ex.Message}");
                return 0;
            }
        }

        // Reset counters
        _successCount = 0;
        _failureCount = 0;

        // Get all SOLIDWORKS files
        SearchOption searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        var swFiles = Directory.GetFiles(sourceDirectory, "*.sldprt", searchOption)
            .Concat(Directory.GetFiles(sourceDirectory, "*.sldasm", searchOption))
            .ToList();

        if (swFiles.Count == 0)
        {
            Console.WriteLine("No SOLIDWORKS files found in the specified directory");
            return 0;
        }

        Console.WriteLine($"Found {swFiles.Count} SOLIDWORKS files. Starting export...\n");

        // Process each file
        foreach (string filePath in swFiles)
        {
            ExportFileToStep(filePath, outputDirectory);
        }

        // Summary
        Console.WriteLine($"\n=== Export Summary ===");
        Console.WriteLine($"Successful: {_successCount}");
        Console.WriteLine($"Failed: {_failureCount}");
        Console.WriteLine($"Total: {swFiles.Count}");

        return _successCount;
    }

    /// <summary>
    /// Exports a single SOLIDWORKS file to STEP format.
    /// </summary>
    /// <param name="filePath">Full path to SOLIDWORKS file</param>
    /// <param name="outputDirectory">Directory for output STEP file</param>
    /// <returns>True if export was successful</returns>
    private bool ExportFileToStep(string filePath, string outputDirectory)
    {
        string fileName = Path.GetFileNameWithoutExtension(filePath);
        string outputPath = Path.Combine(outputDirectory, fileName + ".step");

        Console.WriteLine($"Exporting: {Path.GetFileName(filePath)}...");

        IModelDoc2 swDoc = null;

        try
        {
            // Determine document type from extension
            string ext = Path.GetExtension(filePath).ToLower();
            swDocumentTypes_e docType = ext == ".sldasm"
                ? swDocumentTypes_e.swDocASSEMBLY
                : swDocumentTypes_e.swDocPART;

            // Open the document
            int errors = 0;
            int warnings = 0;

            swDoc = _swApp.OpenDoc6(
                filePath,
                (int)docType,
                (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                "",
                ref errors,
                ref warnings
            );

            if (swDoc == null)
            {
                Console.WriteLine($"  ✗ Failed to open document (Errors: {errors})");
                _failureCount++;
                return false;
            }

            // Export to STEP
            int saveErrors = 0;
            int saveWarnings = 0;

            bool success = swDoc.SaveAs4(
                outputPath,
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                ref saveErrors,
                ref saveWarnings
            );

            if (success)
            {
                long fileSize = new FileInfo(outputPath).Length;
                Console.WriteLine($"  ✓ Exported to: {outputPath} ({fileSize / 1024} KB)");
                _successCount++;
                return true;
            }
            else
            {
                Console.WriteLine($"  ✗ SaveAs failed (Errors: {saveErrors}, Warnings: {saveWarnings})");
                _failureCount++;
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ✗ Exception: {ex.Message}");
            _failureCount++;
            return false;
        }
        finally
        {
            // Close the document
            if (swDoc != null)
            {
                try
                {
                    _swApp.CloseDoc(swDoc.GetTitle());
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(swDoc);
                }
                catch { }
            }
        }
    }

    /// <summary>
    /// Exports a single file and returns the output path.
    /// </summary>
    public string ExportSingleFile(string inputPath, string outputDirectory = null)
    {
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Error: File not found: {inputPath}");
            return null;
        }

        if (outputDirectory == null)
        {
            outputDirectory = Path.GetDirectoryName(inputPath);
        }

        string fileName = Path.GetFileNameWithoutExtension(inputPath);
        string outputPath = Path.Combine(outputDirectory, fileName + ".step");

        if (ExportFileToStep(inputPath, outputDirectory))
        {
            return outputPath;
        }

        return null;
    }
}

// ========== USAGE EXAMPLE ==========

public class Program
{
    public static void Main()
    {
        try
        {
            // Connect to SOLIDWORKS
            var swApp = (SldWorks)System.Runtime.InteropServices.Marshal
                .GetActiveObject("SldWorks.Application");

            var exporter = new StepExporter(swApp);

            // Example 1: Batch export entire directory
            string sourceDir = @"C:\Models\Parts";
            string outputDir = @"C:\Exports\STEP";

            int exported = exporter.ExportDirectoryToStep(sourceDir, outputDir, recursive: true);
            Console.WriteLine($"Total exported: {exported} files");

            // Example 2: Export single file
            string singleFile = @"C:\Models\Bracket.sldprt";
            string result = exporter.ExportSingleFile(singleFile, @"C:\Exports\SingleFile");
            if (result != null)
            {
                Console.WriteLine($"Exported to: {result}");
            }

            // Cleanup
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

1. **Directory Scanning** — `Directory.GetFiles()` finds all .sldprt and .sldasm files in the source directory
2. **Document Opening** — For each file, `OpenDoc6()` loads it with silent flag to avoid dialogs
3. **Format Detection** — File extension determines document type (part vs. assembly)
4. **STEP Export** — `SaveAs4()` with the .step file extension triggers SOLIDWORKS' STEP export
5. **Resource Cleanup** — Each document is closed and COM object released to avoid file locks
6. **Progress Tracking** — Success/failure counts are maintained for reporting

## Common Pitfalls

- **Problem:** Output files are empty or .stp extension isn't recognized
  - **Fix:** Use `.step` extension (uppercase is fine). Verify SOLIDWORKS STEP export is installed: Tools → Add-ins → SOLIDWORKS eDrawings for CAD & eDrawings & PDM Configurator

- **Problem:** "File is locked and cannot be saved"
  - **Fix:** Ensure you call `Marshal.ReleaseComObject()` on every document after closing. Background SOLIDWORKS processes may still hold locks.

- **Problem:** Some files export successfully but others fail silently
  - **Fix:** Add more detailed error logging. Check for corrupt references or missing components in the SOLIDWORKS file itself.

- **Problem:** Assemblies export but lose component information
  - **Fix:** This is expected behavior — STEP format flattens assemblies to a single 3D body. Use IGES format (.igs) for component preservation.

- **Problem:** Export takes very long time for large assemblies
  - **Fix:** Consider opening assemblies in "lightweight" mode. Check if you can suppress unnecessary components before export.

- **Problem:** "The object invoked has disconnected from its clients"
  - **Fix:** SOLIDWORKS crashed or was closed during export. Implement try-catch and continue with next file.

## Variations

### Variation 1: Export to Multiple Formats
```csharp
public int ExportToMultipleFormats(string sourceDir, string outputDir)
{
    var formats = new[] { ".step", ".iges", ".parasolid" };
    int total = 0;
    foreach (var format in formats)
    {
        // Create subdirectory for each format
        string formatDir = Path.Combine(outputDir, format.TrimStart('.').ToUpper());
        // Use SaveAs4 with different extensions
        total += ExportDirectoryToStep(sourceDir, formatDir);
    }
    return total;
}
```

### Variation 2: Preserve Directory Structure
```csharp
private string GetOutputPath(string filePath, string sourceRoot, string outputRoot)
{
    string relativePath = Path.GetRelativePath(sourceRoot, filePath);
    string outputDir = Path.Combine(outputRoot, Path.GetDirectoryName(relativePath));
    if (!Directory.Exists(outputDir))
        Directory.CreateDirectory(outputDir);

    string fileName = Path.GetFileNameWithoutExtension(relativePath);
    return Path.Combine(outputDir, fileName + ".step");
}
```

### Variation 3: Filter by Modification Date
```csharp
// Only export files modified in the last N days
var swFiles = Directory.GetFiles(sourceDirectory, "*.sldprt")
    .Where(f => File.GetLastWriteTime(f) > DateTime.Now.AddDays(-7))
    .ToList();
```

## Related Recipes
- [open-save-document.md](../document-management/open-save-document.md) — Opening and saving documents
- [batch-export-pdf.md](../document-management/batch-export-pdf.md) — Batch export drawings to PDF
- [batch-export-components.md](../assemblies/batch-export-components.md) — Export individual assembly components
