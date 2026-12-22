---
title: "Batch File Processor"
type: workflow
layer: B
tasks: [batch-file-processor, file-processor, simple, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Batch File Processor

**Complexity:** Simple
**Typical Implementation Time:** 2-3 hours
**Use When:** You need to process multiple SOLIDWORKS files with the same operation (read properties, validate, export, modify)

## Overview

A batch file processor is a stand-alone C# application that opens SOLIDWORKS files sequentially, performs an operation on each, and closes them. This workflow is ideal for file management tasks that don't require geometry calculations (use add-ins for those). The processor handles file lists, error recovery, and progress tracking without requiring user interaction for each file.

Key advantage: operates out-of-process, so SOLIDWORKS UI remains responsive. Process hundreds of files in the background.

## Architecture

```
Input List (folder or CSV)
    ↓
Connect to SOLIDWORKS (ROT pattern)
    ↓
For Each File:
  ├─ OpenDoc6 → Get document reference
  ├─ Process (read/write/validate)
  ├─ Close (save or discard)
  └─ Log result
    ↓
Summary Report (success/failures/skipped)
```

## Step-by-Step Implementation

### Step 1: Set Up Connection (ROT Pattern)

**Goal:** Establish a connection to a running SOLIDWORKS instance, with graceful fallback if not running.

**Key APIs:** `GetObject()` from Running Object Table, `SldWorks.Application`

```csharp
private static SldWorks GetSolidWorksInstance()
{
    try
    {
        // Try to get running instance from ROT
        return (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
    }
    catch (COMException)
    {
        // Not running — start it
        Type swType = Type.GetTypeFromProgID("SldWorks.Application");
        SldWorks swApp = (SldWorks)Activator.CreateInstance(swType);
        swApp.Visible = true;
        System.Threading.Thread.Sleep(2000); // Wait for startup
        return swApp;
    }
}
```

### Step 2: Build File List

**Goal:** Gather all target files (from folder, CSV, or hardcoded list).

**Key APIs:** `Directory.GetFiles()`, `File.ReadAllLines()`

```csharp
private static List<string> GetFilesToProcess(string inputPath)
{
    var files = new List<string>();

    if (File.Exists(inputPath))
    {
        // CSV file with one file path per line
        files.AddRange(File.ReadAllLines(inputPath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList());
    }
    else if (Directory.Exists(inputPath))
    {
        // All SLDPRT and SLDASM in folder
        files.AddRange(Directory.GetFiles(inputPath, "*.SLDPRT"));
        files.AddRange(Directory.GetFiles(inputPath, "*.SLDASM"));
    }

    return files;
}
```

### Step 3: Open Document Safely

**Goal:** Open a single file with error checking. Handle file locks, permission issues, missing references.

**Key APIs:** `OpenDoc6()`, `GetType()` for document type detection

```csharp
private static IModelDoc2 OpenDocument(SldWorks swApp, string filePath, ref int errors)
{
    int warnings = 0;
    int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent;

    IModelDoc2 swDoc = swApp.OpenDoc6(
        filePath,
        (int)swDocumentTypes_e.swDocNONE,  // Auto-detect type
        options,
        "",
        ref errors,
        ref warnings);

    if (swDoc == null)
    {
        Console.WriteLine($"Failed to open {Path.GetFileName(filePath)}. Error code: {errors}");
        return null;
    }

    if (warnings > 0)
    {
        Console.WriteLine($"  Warnings: {warnings}");
    }

    return swDoc;
}
```

### Step 4: Process Document

**Goal:** Execute the core operation (read property, validate, export, etc.).

**Key APIs:** Depends on operation. For properties: `IModelDoc2.GetCustomInfo()`. For validation: feature iteration via `FirstFeature()`. For export: `SaveAs()`.

```csharp
private static bool ProcessDocument(IModelDoc2 swDoc, string operationType)
{
    try
    {
        switch (operationType)
        {
            case "read_properties":
                return ReadProperties(swDoc);
            case "validate":
                return ValidateDocument(swDoc);
            case "export_step":
                return ExportAsStep(swDoc);
            default:
                return false;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  Process error: {ex.Message}");
        return false;
    }
}

private static bool ReadProperties(IModelDoc2 swDoc)
{
    string propName = "Description";
    object propValue = swDoc.GetCustomInfo(propName);

    if (propValue == null)
    {
        Console.WriteLine($"  Property '{propName}' not found.");
        return false;
    }

    Console.WriteLine($"  {propName}: {propValue}");
    return true;
}
```

### Step 5: Close Document

**Goal:** Release the document from memory without saving (unless required by operation).

**Key APIs:** `CloseDoc()`

```csharp
private static void CloseDocument(SldWorks swApp, IModelDoc2 swDoc, bool save = false)
{
    if (swDoc != null)
    {
        swApp.CloseDoc(swDoc.GetTitle());
    }
}
```

### Step 6: Batch Loop & Reporting

**Goal:** Iterate all files, track results, and generate summary.

**Key APIs:** None (pure C# logic)

```csharp
private static void ProcessBatch(SldWorks swApp, List<string> files, string operation)
{
    int successful = 0, failed = 0, skipped = 0;
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    foreach (string filePath in files)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"SKIP: {Path.GetFileName(filePath)} (not found)");
            skipped++;
            continue;
        }

        Console.WriteLine($"Processing: {Path.GetFileName(filePath)}...");

        int errors = 0;
        IModelDoc2 swDoc = OpenDocument(swApp, filePath, ref errors);

        if (swDoc == null)
        {
            failed++;
            continue;
        }

        bool result = ProcessDocument(swDoc, operation);
        CloseDocument(swApp, swDoc, save: false);

        if (result)
        {
            successful++;
        }
        else
        {
            failed++;
        }
    }

    stopwatch.Stop();

    // Summary
    Console.WriteLine("\n" + new string('=', 50));
    Console.WriteLine($"Completed in {stopwatch.Elapsed.TotalSeconds:F1}s");
    Console.WriteLine($"  Successful: {successful}");
    Console.WriteLine($"  Failed:     {failed}");
    Console.WriteLine($"  Skipped:    {skipped}");
    Console.WriteLine($"  Total:      {files.Count}");
}
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| File not found | `File.Exists()` returns false | Skip file, log, continue |
| File locked by another process | `OpenDoc6` returns null | Retry 2-3 times with delay, then skip |
| File missing references | `OpenDoc6` returns null but sets errors | Log error code, close without save, continue |
| Document type mismatch | Document opens but wrong type | Close and skip, log mismatch |
| Property doesn't exist | `GetCustomInfo()` returns null | Check for null, log warning, continue |
| SOLIDWORKS not running | `Marshal.GetActiveObject` throws | Start new instance, log, continue |

## Performance Considerations

- **Suppress redraws during batch:** Set `swGraphicsRebuildOnSave = 0` before loop, restore after
- **Use silent mode:** Pass `swOpenDocOptions_Silent` to avoid dialogs
- **Process in background thread:** Long batch operations should run on separate thread to keep UI responsive
- **Implement file queuing:** Use `BlockingCollection<T>` for producer-consumer pattern across multiple threads
- **Typical speed:** ~5-10 files per minute depending on file size and operation complexity

## Testing Checklist

- [ ] Verify ROT connection works with running SOLIDWORKS instance
- [ ] Test with non-existent file path (should skip gracefully)
- [ ] Test with invalid/corrupted SOLIDWORKS file (should report error)
- [ ] Confirm file list parsing works (folder scan, CSV read)
- [ ] Verify close operation releases file handles (check Task Manager)
- [ ] Test on large batch (100+ files) and verify summary counts
- [ ] Confirm no orphaned SOLIDWORKS processes after completion
- [ ] Verify error logging captures all failures with file names

## Common Variations

**Variation 1: Selective Processing**
Instead of processing all files, filter by name pattern or property value:
```csharp
files = files.Where(f => Path.GetFileName(f).StartsWith("Part_")).ToList();
```

**Variation 2: Parallel Processing**
Process multiple files simultaneously (requires separate SOLIDWORKS instances or thread-safe API design):
```csharp
Parallel.ForEach(files, new ParallelOptions { MaxDegreeOfParallelism = 3 },
    filePath => ProcessDocument(filePath));
```

**Variation 3: Report Generation**
Export results to CSV for analysis:
```csharp
var results = new List<dynamic>();
// ... build results list during processing ...
using (var writer = new StreamWriter("report.csv"))
{
    writer.WriteLine("File,Status,Details");
    foreach (var result in results)
        writer.WriteLine($"{result.File},{result.Status},{result.Details}");
}
```
