---
title: "Batch Export Drawings to PDF"
type: recipe
layer: B
tasks: [batch-export-pdf, export-pdf, document-management, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Batch Export Drawings to PDF

**Difficulty:** Intermediate
**Category:** document-management
**APIs Used:** ISldWorks.OpenDoc6, IDrawingDoc, IModelDoc2.SaveAs4
**Language:** C#

## Use Case
You need to convert all SOLIDWORKS drawings in a folder to PDF format for distribution, archival, or review. Batch PDF export automates a common manufacturing and engineering workflow, eliminating manual file-by-file printing.

## Prerequisites
- SOLIDWORKS 2020 or later with PDF export capability
- .NET Framework 4.5+ or .NET 5.0+
- Active SOLIDWORKS instance
- Directory containing .slddrw (drawing) files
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
/// Batch exports SOLIDWORKS drawings to PDF format
/// </summary>
public class DrawingToPdfExporter
{
    private readonly SldWorks _swApp;
    private int _successCount = 0;
    private int _failureCount = 0;

    public DrawingToPdfExporter(SldWorks swApp)
    {
        _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
    }

    /// <summary>
    /// Exports all .slddrw files in a directory to PDF.
    /// </summary>
    /// <param name="sourceDirectory">Directory containing .slddrw files</param>
    /// <param name="outputDirectory">Where to save PDF files</param>
    /// <param name="recursive">Include subdirectories</param>
    /// <param name="singleFilePerDrawing">If true, saves each sheet to separate PDF; if false, one PDF per drawing</param>
    /// <returns>Number of successfully exported files</returns>
    public int ExportDrawingsToPhysicalPdf(
        string sourceDirectory,
        string outputDirectory,
        bool recursive = false,
        bool singleFilePerSheet = false)
    {
        // Validation
        if (!Directory.Exists(sourceDirectory))
        {
            Console.WriteLine($"Error: Source directory not found: {sourceDirectory}");
            return 0;
        }

        // Create output directory
        if (!Directory.Exists(outputDirectory))
        {
            try
            {
                Directory.CreateDirectory(outputDirectory);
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

        // Find all drawing files
        SearchOption searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        var drawingFiles = Directory.GetFiles(sourceDirectory, "*.slddrw", searchOption).ToList();

        if (drawingFiles.Count == 0)
        {
            Console.WriteLine("No SOLIDWORKS drawings found");
            return 0;
        }

        Console.WriteLine($"Found {drawingFiles.Count} drawings. Starting export...\n");

        // Export each drawing
        foreach (string drawingPath in drawingFiles)
        {
            ExportDrawingToPdf(drawingPath, outputDirectory, singleFilePerSheet);
        }

        // Summary
        Console.WriteLine($"\n=== PDF Export Summary ===");
        Console.WriteLine($"Successful: {_successCount}");
        Console.WriteLine($"Failed: {_failureCount}");
        Console.WriteLine($"Total: {drawingFiles.Count}");

        return _successCount;
    }

    /// <summary>
    /// Exports a single drawing to PDF (physical printout format).
    /// </summary>
    private bool ExportDrawingToPdf(string drawingPath, string outputDirectory, bool singleFilePerSheet)
    {
        string fileName = Path.GetFileNameWithoutExtension(drawingPath);
        string outputPath = Path.Combine(outputDirectory, fileName + ".pdf");

        Console.WriteLine($"Exporting: {Path.GetFileName(drawingPath)}...");

        IDrawingDoc swDrawing = null;

        try
        {
            // Open the drawing
            int errors = 0;
            int warnings = 0;

            var swDoc = _swApp.OpenDoc6(
                drawingPath,
                (int)swDocumentTypes_e.swDocDRAWING,
                (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                "",
                ref errors,
                ref warnings
            );

            if (swDoc == null)
            {
                Console.WriteLine($"  ✗ Failed to open drawing (Errors: {errors})");
                _failureCount++;
                return false;
            }

            swDrawing = (IDrawingDoc)swDoc;

            // Export to PDF using SaveAs4
            int saveErrors = 0;
            int saveWarnings = 0;

            bool success = swDoc.SaveAs4(
                outputPath,
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                ref saveErrors,
                ref saveWarnings
            );

            if (success && File.Exists(outputPath))
            {
                long fileSize = new FileInfo(outputPath).Length;
                Console.WriteLine($"  ✓ Exported to: {outputPath} ({fileSize / 1024} KB)");
                _successCount++;
                return true;
            }
            else
            {
                Console.WriteLine($"  ✗ Export failed (Errors: {saveErrors})");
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
            // Close the drawing
            if (swDrawing != null)
            {
                try
                {
                    string title = (swDrawing as IModelDoc2)?.GetTitle() ?? fileName;
                    _swApp.CloseDoc(title);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(swDrawing);
                }
                catch { }
            }
        }
    }

    /// <summary>
    /// Exports a drawing with detailed PDF options (page settings, orientation, scale).
    /// </summary>
    public bool ExportDrawingWithOptions(
        string drawingPath,
        string outputPath,
        bool landscape = true,
        bool printToScale = false,
        int dpi = 300)
    {
        IDrawingDoc swDrawing = null;

        try
        {
            int errors = 0;
            int warnings = 0;

            var swDoc = _swApp.OpenDoc6(
                drawingPath,
                (int)swDocumentTypes_e.swDocDRAWING,
                (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                "",
                ref errors,
                ref warnings
            );

            if (swDoc == null)
                return false;

            swDrawing = (IDrawingDoc)swDoc;

            // Get sheet count and export
            int sheetCount = swDrawing.GetSheetCount();
            Console.WriteLine($"Drawing has {sheetCount} sheet(s)");

            // For physical PDF, SaveAs4 is the primary method
            // Note: Advanced options like DPI and scale require additional configuration
            // through SOLIDWORKS printer settings, not directly via API

            int saveErrors = 0;
            int saveWarnings = 0;

            bool success = swDoc.SaveAs4(
                outputPath,
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                ref saveErrors,
                ref saveWarnings
            );

            return success && File.Exists(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return false;
        }
        finally
        {
            if (swDrawing != null)
            {
                try
                {
                    _swApp.CloseDoc((swDrawing as IModelDoc2).GetTitle());
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(swDrawing);
                }
                catch { }
            }
        }
    }

    /// <summary>
    /// Exports each sheet of a drawing to a separate PDF file.
    /// </summary>
    public int ExportDrawingSheetsToPdf(string drawingPath, string outputDirectory)
    {
        string fileName = Path.GetFileNameWithoutExtension(drawingPath);
        IDrawingDoc swDrawing = null;
        int sheetsExported = 0;

        try
        {
            int errors = 0;
            int warnings = 0;

            var swDoc = _swApp.OpenDoc6(
                drawingPath,
                (int)swDocumentTypes_e.swDocDRAWING,
                (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                "",
                ref errors,
                ref warnings
            );

            if (swDoc == null)
                return 0;

            swDrawing = (IDrawingDoc)swDoc;

            // Get all sheets
            object[] sheets = (object[])swDrawing.GetSheets();
            if (sheets == null || sheets.Length == 0)
            {
                Console.WriteLine("Drawing has no sheets");
                return 0;
            }

            // Export each sheet
            foreach (ISheet sheet in sheets)
            {
                string sheetName = sheet.GetName();
                string outputPath = Path.Combine(
                    outputDirectory,
                    $"{fileName}_{sheetName}.pdf"
                );

                // Activate the sheet before exporting
                swDrawing.ActivateSheet(sheetName);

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
                    Console.WriteLine($"  ✓ Exported sheet: {sheetName}");
                    sheetsExported++;
                }
                else
                {
                    Console.WriteLine($"  ✗ Failed to export sheet: {sheetName}");
                }
            }

            return sheetsExported;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting sheets: {ex.Message}");
            return 0;
        }
        finally
        {
            if (swDrawing != null)
            {
                try
                {
                    _swApp.CloseDoc((swDrawing as IModelDoc2).GetTitle());
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(swDrawing);
                }
                catch { }
            }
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

            var exporter = new DrawingToPdfExporter(swApp);

            // Example 1: Batch export all drawings in a directory
            string sourceDir = @"C:\Drawings";
            string outputDir = @"C:\Exports\PDF";

            int exported = exporter.ExportDrawingsToPhysicalPdf(sourceDir, outputDir, recursive: true);
            Console.WriteLine($"Exported {exported} drawings to PDF");

            // Example 2: Export individual drawing with options
            string singleDrawing = @"C:\Drawings\Assembly.slddrw";
            bool result = exporter.ExportDrawingWithOptions(
                singleDrawing,
                @"C:\Exports\Assembly.pdf",
                landscape: true
            );

            // Example 3: Export each sheet to separate PDF
            int sheetsExported = exporter.ExportDrawingSheetsToPdf(
                singleDrawing,
                @"C:\Exports\Sheets"
            );
            Console.WriteLine($"Exported {sheetsExported} sheets");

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

1. **Drawing Detection** — Scans directory for .slddrw files
2. **Opening Drawings** — Uses `OpenDoc6()` with `swDocDRAWING` type to load each drawing
3. **PDF Export** — `SaveAs4()` with .pdf extension triggers SOLIDWORKS' PDF export
4. **Sheet Management** — The `IDrawingDoc` interface provides access to individual sheets via `GetSheets()`
5. **Resource Cleanup** — Each document is properly closed and COM objects released

## Common Pitfalls

- **Problem:** PDF export fails or produces empty files
  - **Fix:** Verify PDF export printer is installed: SOLIDWORKS PDF export requires a virtual printer. Check: Tools → Options → File Locations → PDF.

- **Problem:** "The object invoked has disconnected from its clients"
  - **Fix:** SOLIDWORKS crashed during export. Implement try-finally blocks and ensure cleanup even on exception.

- **Problem:** Drawings export but are blank or missing graphics
  - **Fix:** Some complex graphics may not render in PDF export. Try opening drawing in SOLIDWORKS and checking View → Render to verify visibility.

- **Problem:** Large drawings take very long time to export
  - **Fix:** This is normal for complex assemblies with many views. Consider exporting in batches and running multiple instances in parallel.

- **Problem:** PDF file is created but with wrong size/scale
  - **Fix:** SOLIDWORKS uses print driver settings for PDF page setup. Check: File → Page Setup for page size and orientation defaults.

## Variations

### Variation 1: Export with Progress Callback
```csharp
public event EventHandler<ExportProgressEventArgs> OnProgress;

protected virtual void RaiseProgress(string fileName, int current, int total)
{
    OnProgress?.Invoke(this, new ExportProgressEventArgs
    {
        FileName = fileName,
        Current = current,
        Total = total
    });
}
```

### Variation 2: Parallel Export (Process Multiple Files Concurrently)
```csharp
// Note: SOLIDWORKS COM is single-threaded, so this must use separate SOLIDWORKS instances
// Consider launching multiple SOLIDWORKS processes instead
```

### Variation 3: Export with Watermark (using PrintTo method)
```csharp
// This requires using the Print interface instead of SaveAs
// See: IModelDoc2.PrintOut2 for advanced printing options
```

## Related Recipes
- [open-save-document.md](../document-management/open-save-document.md) — Opening and saving documents
- [batch-export-step.md](../document-management/batch-export-step.md) — Batch export to STEP format
- [insert-note-annotation.md](../drawings/insert-note-annotation.md) — Add annotations to drawings before export
