---
title: "Drawing-to-PDF Batch Exporter"
type: workflow
layer: B
tasks: [drawing-pdf-exporter, pdf-exporter, simple, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Drawing-to-PDF Batch Exporter

**Complexity:** Simple
**Typical Implementation Time:** 2-3 hours
**Use When:** You need to export multiple SOLIDWORKS drawings to PDF (most common automation request)

## Overview

This workflow is the single most-requested SOLIDWORKS automation: batch convert all drawings in a folder (or project) to PDF format. This is typically done to distribute designs to manufacturing, customers, or archival systems without requiring SOLIDWORKS licenses. The workflow handles sheet management, proper PDF naming, and error recovery for corrupted drawings.

Key feature: exports all sheets from multi-sheet drawings in a single PDF with proper page numbering.

## Architecture

```
Drawing Folder / List
    ↓
Connect to SOLIDWORKS
    ↓
For Each Drawing:
  ├─ OpenDoc6 (SLDDRW)
  ├─ Get all sheets
  ├─ SaveAs (PDF format)
  ├─ Close
  └─ Log success
    ↓
PDF Output Folder with summary
```

## Step-by-Step Implementation

### Step 1: Connect to SOLIDWORKS

**Goal:** Get SOLIDWORKS application instance.

**Key APIs:** `GetActiveObject()` or `CreateInstance()`

```csharp
private static SldWorks GetSolidWorksInstance()
{
    try
    {
        return (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
    }
    catch
    {
        Type swType = Type.GetTypeFromProgID("SldWorks.Application");
        SldWorks swApp = (SldWorks)Activator.CreateInstance(swType);
        swApp.Visible = true;
        System.Threading.Thread.Sleep(2000);
        return swApp;
    }
}
```

### Step 2: Locate Drawing Files

**Goal:** Build list of all .SLDDRW files to process.

**Key APIs:** `Directory.GetFiles()`, `Path` utilities

```csharp
private static List<string> GetDrawingFiles(string folderPath, bool recursive = true)
{
    var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
    return Directory.GetFiles(folderPath, "*.SLDDRW", searchOption).ToList();
}

private static List<string> GetDrawingFilesFromList(string csvPath)
{
    // Read CSV with one file path per line
    return File.ReadAllLines(csvPath)
        .Where(line => !string.IsNullOrWhiteSpace(line) && line.EndsWith(".SLDDRW", StringComparison.OrdinalIgnoreCase))
        .ToList();
}
```

### Step 3: Open Drawing Document

**Goal:** Open a drawing file and validate it's actually a drawing.

**Key APIs:** `OpenDoc6()`, `GetType()`

```csharp
private static IDrawingDoc OpenDrawing(SldWorks swApp, string filePath, ref int errors)
{
    int warnings = 0;
    int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent;

    IModelDoc2 swDoc = swApp.OpenDoc6(
        filePath,
        (int)swDocumentTypes_e.swDocDRAWING,
        options,
        "",
        ref errors,
        ref warnings);

    if (swDoc == null)
    {
        Console.WriteLine($"  Failed to open: {Path.GetFileName(filePath)} (error: {errors})");
        return null;
    }

    // Cast to IDrawingDoc
    IDrawingDoc swDrawing = (IDrawingDoc)swDoc;
    return swDrawing;
}
```

### Step 4: Get Sheet Information

**Goal:** Enumerate all sheets in the drawing (for logging and validation).

**Key APIs:** `IDrawingDoc.GetSheetNames()`, sheet iteration

```csharp
private static List<string> GetSheetNames(IDrawingDoc swDrawing)
{
    object[] sheetNames = (object[])swDrawing.GetSheetNames();
    return sheetNames?.Cast<string>().ToList() ?? new List<string>();
}

private static void LogSheetInfo(IDrawingDoc swDrawing)
{
    var sheets = GetSheetNames(swDrawing);
    Console.WriteLine($"  Sheets: {sheets.Count}");
    foreach (var sheet in sheets)
    {
        Console.WriteLine($"    - {sheet}");
    }
}
```

### Step 5: Export Drawing to PDF

**Goal:** Save the entire drawing (all sheets) as a single PDF.

**Key APIs:** `SaveAs()` with PDF format option

```csharp
private static bool ExportToPdf(IDrawingDoc swDrawing, string outputPdfPath)
{
    try
    {
        int errors = 0;
        int warnings = 0;

        // SaveAs with PDF format
        // Note: PDF export includes ALL sheets automatically
        bool result = swDrawing.SaveAs(
            outputPdfPath,
            (int)swSaveAsVersione_e.swSaveAsCurrentVersion,
            (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
            null,
            ref errors,
            ref warnings);

        if (!result)
        {
            Console.WriteLine($"  SaveAs failed with error: {errors}");
            return false;
        }

        if (warnings > 0)
        {
            Console.WriteLine($"  Export warnings: {warnings}");
        }

        return true;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  Export exception: {ex.Message}");
        return false;
    }
}
```

**Alternative approach: Using PrintService (advanced)**
For fine-grained control over page setup, margins, orientation:
```csharp
private static bool ExportToPdfAdvanced(SldWorks swApp, IDrawingDoc swDrawing, string outputPath)
{
    // Get print service
    IPrintService printService = swApp.GetPrintService();

    // Configure print settings
    printService.SetPageOrientation(swPageOrientation_e.swPageOrientation_Portrait);
    printService.SetPaperSize(swPageSize_e.swPageSize_A4);

    // Print to PDF
    bool result = printService.PrintToPDF(swDrawing as IModelDoc2, outputPath);
    return result;
}
```

### Step 6: Close and Clean Up

**Goal:** Release document from memory after export.

**Key APIs:** `CloseDoc()`

```csharp
private static void CloseDrawing(SldWorks swApp, IDrawingDoc swDrawing)
{
    if (swDrawing != null)
    {
        string title = ((IModelDoc2)swDrawing).GetTitle();
        swApp.CloseDoc(title);
    }
}
```

### Step 7: Batch Export Workflow

**Goal:** Orchestrate the complete export process for multiple drawings.

**Key APIs:** Covered above

```csharp
private static void BatchExportToPdf(SldWorks swApp, string inputFolder, string outputFolder)
{
    if (!Directory.Exists(outputFolder))
    {
        Directory.CreateDirectory(outputFolder);
    }

    var drawings = GetDrawingFiles(inputFolder, recursive: true);
    Console.WriteLine($"Found {drawings.Count} drawings to export.\n");

    var report = new List<ExportRecord>();
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    foreach (string dwgPath in drawings)
    {
        string fileName = Path.GetFileNameWithoutExtension(dwgPath);
        string pdfPath = Path.Combine(outputFolder, fileName + ".pdf");

        Console.WriteLine($"Exporting: {fileName}...");

        int errors = 0;
        IDrawingDoc swDrawing = OpenDrawing(swApp, dwgPath, ref errors);

        var record = new ExportRecord { DrawingFile = fileName };

        if (swDrawing == null)
        {
            record.Status = "OPEN_FAILED";
            record.ErrorCode = errors;
            report.Add(record);
            continue;
        }

        try
        {
            LogSheetInfo(swDrawing);

            if (ExportToPdf(swDrawing, pdfPath))
            {
                record.Status = "SUCCESS";
                record.OutputPdf = pdfPath;
                record.FileSize = new FileInfo(pdfPath).Length;
            }
            else
            {
                record.Status = "EXPORT_FAILED";
            }
        }
        finally
        {
            CloseDrawing(swApp, swDrawing);
        }

        report.Add(record);
    }

    stopwatch.Stop();

    // Generate report
    PrintExportReport(report, stopwatch.Elapsed);
}

private static void PrintExportReport(List<ExportRecord> report, TimeSpan elapsed)
{
    Console.WriteLine("\n" + new string('=', 70));
    Console.WriteLine("PDF Export Report");
    Console.WriteLine(new string('=', 70));

    var successful = report.Count(r => r.Status == "SUCCESS");

    foreach (var record in report)
    {
        string sizeInfo = record.FileSize > 0 ? $" ({record.FileSize / 1024} KB)" : "";
        Console.WriteLine($"  {record.DrawingFile,-40} {record.Status,-15}{sizeInfo}");
    }

    Console.WriteLine(new string('-', 70));
    Console.WriteLine($"Successful: {successful}/{report.Count}");
    Console.WriteLine($"Time: {elapsed.TotalSeconds:F1}s");
    Console.WriteLine($"Average: {elapsed.TotalSeconds / Math.Max(report.Count, 1):F2}s per file");
}

public class ExportRecord
{
    public string DrawingFile { get; set; }
    public string Status { get; set; } // SUCCESS, OPEN_FAILED, EXPORT_FAILED
    public string OutputPdf { get; set; }
    public long FileSize { get; set; }
    public int ErrorCode { get; set; }
}
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| Drawing file corrupted | `OpenDoc6` returns null | Log error code, skip file, continue |
| PDF output already exists | `File.Exists(pdfPath)` | Overwrite (or implement versioning) |
| Output folder doesn't exist | `Directory.Exists()` false | Create folder automatically |
| Insufficient disk space | `SaveAs` fails silently | Check available space before batch |
| Drawing references missing | `OpenDoc6` returns doc but with warnings | Still export the PDF (with missing refs warning) |
| PDF file is locked (open in reader) | `SaveAs` fails | Increment filename (add _1, _2) or report and skip |

## Performance Considerations

- **Export speed:** Typically 10-30 seconds per drawing depending on complexity and sheet count
- **Large batches:** For 100+ drawings, expect 15-45 minutes
- **Memory cleanup:** SOLIDWORKS holds graphics in memory; close each file promptly
- **PDF optimization:** PDFs generated by SOLIDWORKS are uncompressed by default (large file sizes)
- **Multi-threaded approach:** Not recommended; SOLIDWORKS API is not thread-safe

## Testing Checklist

- [ ] Verify simple single-sheet drawing exports correctly
- [ ] Test multi-sheet drawing (all sheets should appear in one PDF)
- [ ] Confirm PDF opens in Adobe Reader without errors
- [ ] Test with drawing containing linked references
- [ ] Verify output folder is created if it doesn't exist
- [ ] Test with corrupted drawing file (should report error gracefully)
- [ ] Check that export doesn't modify original drawing file
- [ ] Verify batch on 50+ drawings completes without memory leaks
- [ ] Confirm file sizes are reasonable (not bloated)

## Common Variations

**Variation 1: Export to Separate PDFs per Sheet**
```csharp
private static void ExportSheetsToSeparatePdfs(IDrawingDoc swDrawing, string outputFolder)
{
    var sheetNames = GetSheetNames(swDrawing);
    foreach (var sheetName in sheetNames)
    {
        swDrawing.SetCurrentSheet(sheetName);
        string pdfPath = Path.Combine(outputFolder, sheetName + ".pdf");
        ExportToPdf(swDrawing, pdfPath);
    }
}
```

**Variation 2: Preserve Folder Structure**
```csharp
string relativeFolder = Path.GetDirectoryName(dwgPath).Replace(inputFolder, "").TrimStart('\\');
string outputDir = Path.Combine(outputFolder, relativeFolder);
if (!Directory.Exists(outputDir)) Directory.CreateDirectory(outputDir);
string pdfPath = Path.Combine(outputDir, fileName + ".pdf");
```

**Variation 3: Conditional Export (by Name Pattern or Property)**
```csharp
// Only export drawings with "Release" in the name
if (fileName.Contains("Release"))
{
    // export
}

// Or only if "Status" property = "Ready"
var status = swDoc.GetCustomInfo("Status");
if (status?.ToString() == "Ready")
{
    // export
}
```

**Variation 4: Email Integration**
```csharp
// After export, send PDF via email
using (var client = new SmtpClient("smtp.company.com"))
{
    var mail = new MailMessage("automation@company.com", "team@company.com");
    mail.Subject = $"PDF Export: {fileName}";
    mail.Attachments.Add(new Attachment(pdfPath));
    client.Send(mail);
}
```
