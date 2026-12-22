---
title: "Property Reader-Writer"
type: workflow
layer: B
tasks: [property-reader-writer, reader-writer, simple, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Property Reader-Writer

**Complexity:** Simple
**Typical Implementation Time:** 1-2 hours
**Use When:** You need to read, write, or validate custom properties across multiple files at scale

## Overview

This workflow handles the most common SOLIDWORKS automation task: managing custom properties (metadata) across an organization's file base. Properties can be read from files, written back with updates, validated for required fields, or exported to spreadsheets. This is ideal for implementing company-wide metadata standards without modifying geometry.

Key use cases: Update revision numbers, ensure all parts have part number and description, sync part weight to ERP, bulk-update material specifications.

## Architecture

```
Source (Files/Database/Spreadsheet)
    ↓
Connect to SOLIDWORKS
    ↓
For Each File:
  ├─ OpenDoc6
  ├─ ReadCustomInfo() / SetCustomInfo()
  ├─ Save (or SaveAs)
  └─ Log changes
    ↓
Audit Trail / Change Report
```

## Step-by-Step Implementation

### Step 1: Connect to SOLIDWORKS

**Goal:** Establish connection (same as batch processor workflow).

**Key APIs:** `Marshal.GetActiveObject()`, `Activator.CreateInstance()`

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
        System.Threading.Thread.Sleep(1500);
        return swApp;
    }
}
```

### Step 2: Read Custom Properties

**Goal:** Extract all or specific custom properties from an open document.

**Key APIs:** `IModelDoc2.GetCustomInfo()`, `IModelDoc2.GetCustomInfoNames()`

```csharp
private static Dictionary<string, object> ReadAllProperties(IModelDoc2 swDoc)
{
    var properties = new Dictionary<string, object>();

    // Get all property names defined in the document
    object[] propNames = (object[])swDoc.GetCustomInfoNames();

    if (propNames != null)
    {
        foreach (string propName in propNames)
        {
            object propValue = swDoc.GetCustomInfo(propName);
            properties[propName] = propValue ?? "";
        }
    }

    return properties;
}

private static string ReadProperty(IModelDoc2 swDoc, string propertyName)
{
    object value = swDoc.GetCustomInfo(propertyName);
    return value != null ? value.ToString() : null;
}
```

### Step 3: Write Custom Properties

**Goal:** Update or create custom properties in an open document.

**Key APIs:** `IModelDoc2.SetCustomInfo()`

```csharp
private static bool WriteProperty(IModelDoc2 swDoc, string propertyName, string propertyValue)
{
    try
    {
        int result = swDoc.SetCustomInfo(propertyName, propertyValue);
        return result == 0; // 0 = success in SOLIDWORKS
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to write property {propertyName}: {ex.Message}");
        return false;
    }
}

private static bool WriteProperties(IModelDoc2 swDoc, Dictionary<string, string> properties)
{
    bool allSuccess = true;

    foreach (var kvp in properties)
    {
        if (!WriteProperty(swDoc, kvp.Key, kvp.Value))
        {
            allSuccess = false;
        }
    }

    return allSuccess;
}
```

### Step 4: Validate Properties

**Goal:** Check that required properties exist and contain valid values.

**Key APIs:** Same as read (`GetCustomInfo`)

```csharp
private static ValidationResult ValidateProperties(IModelDoc2 swDoc, List<string> requiredProps)
{
    var result = new ValidationResult { FilePath = swDoc.GetPathName() };
    var missing = new List<string>();
    var empty = new List<string>();

    foreach (string propName in requiredProps)
    {
        object value = swDoc.GetCustomInfo(propName);

        if (value == null)
        {
            missing.Add(propName);
        }
        else if (string.IsNullOrWhiteSpace(value.ToString()))
        {
            empty.Add(propName);
        }
    }

    result.IsValid = missing.Count == 0 && empty.Count == 0;
    result.MissingProperties = missing;
    result.EmptyProperties = empty;

    return result;
}

public class ValidationResult
{
    public string FilePath { get; set; }
    public bool IsValid { get; set; }
    public List<string> MissingProperties { get; set; } = new();
    public List<string> EmptyProperties { get; set; } = new();

    public string GetSummary() => IsValid ? "PASS" : $"FAIL: Missing {MissingProperties.Count}, Empty {EmptyProperties.Count}";
}
```

### Step 5: Save Document

**Goal:** Write property changes back to file.

**Key APIs:** `SaveDoc()` (save in-place) or `SaveAs()` (with options)

```csharp
private static bool SaveDocument(SldWorks swApp, IModelDoc2 swDoc, bool backupBeforeSave = false)
{
    try
    {
        if (backupBeforeSave)
        {
            // Create backup before overwriting
            string originalPath = swDoc.GetPathName();
            string backupPath = originalPath + ".backup";
            if (File.Exists(originalPath) && !File.Exists(backupPath))
            {
                File.Copy(originalPath, backupPath);
            }
        }

        int errors = 0;
        int warnings = 0;
        bool result = swDoc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref errors, ref warnings);

        if (!result)
        {
            Console.WriteLine($"Save failed with error code: {errors}");
        }

        return result;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Save exception: {ex.Message}");
        return false;
    }
}
```

### Step 6: Batch Property Update Workflow

**Goal:** Orchestrate read → validate → update → save for multiple files.

**Key APIs:** Covered above

```csharp
private static void BatchUpdateProperties(SldWorks swApp, List<string> files,
    Dictionary<string, string> propertiesToUpdate)
{
    var report = new List<PropertyUpdateRecord>();

    foreach (string filePath in files)
    {
        if (!File.Exists(filePath))
        {
            report.Add(new PropertyUpdateRecord { File = Path.GetFileName(filePath), Status = "NOT_FOUND" });
            continue;
        }

        Console.WriteLine($"Processing: {Path.GetFileName(filePath)}...");

        int errors = 0;
        IModelDoc2 swDoc = (IModelDoc2)swApp.OpenDoc6(filePath, (int)swDocumentTypes_e.swDocNONE,
            (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref errors, ref warnings);

        if (swDoc == null)
        {
            report.Add(new PropertyUpdateRecord { File = Path.GetFileName(filePath), Status = "OPEN_FAILED" });
            continue;
        }

        var record = new PropertyUpdateRecord { File = Path.GetFileName(filePath) };

        // Read existing properties for comparison
        var oldProps = ReadAllProperties(swDoc);

        // Write new properties
        if (WriteProperties(swDoc, propertiesToUpdate))
        {
            if (SaveDocument(swApp, swDoc))
            {
                record.Status = "UPDATED";
                record.PropertiesChanged = propertiesToUpdate.Count;
            }
            else
            {
                record.Status = "SAVE_FAILED";
            }
        }
        else
        {
            record.Status = "WRITE_FAILED";
        }

        swApp.CloseDoc(swDoc.GetTitle());
        report.Add(record);
    }

    // Generate report
    Console.WriteLine("\n" + new string('=', 60));
    Console.WriteLine("Property Update Report:");
    foreach (var r in report)
    {
        Console.WriteLine($"  {r.File,-40} {r.Status,-15} ({r.PropertiesChanged} changed)");
    }

    var successCount = report.Count(r => r.Status == "UPDATED");
    Console.WriteLine($"\nSummary: {successCount}/{report.Count} files updated successfully");
}

public class PropertyUpdateRecord
{
    public string File { get; set; }
    public string Status { get; set; } // UPDATED, OPEN_FAILED, SAVE_FAILED, etc.
    public int PropertiesChanged { get; set; }
}
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| Property doesn't exist | `GetCustomInfo()` returns null | Create new property with `SetCustomInfo()` |
| Invalid property value | Validation fails | Log as warning, skip update for that property |
| File is read-only | `Save3()` returns false | Back up, report, skip file |
| Document locked | `OpenDoc6` returns null | Retry 2-3 times, then skip |
| Property name invalid | `SetCustomInfo()` throws | Validate property names first, log invalid ones |
| Out of disk space | `Save3()` fails with error code | Report disk space issue, abort batch |

## Performance Considerations

- **Batch efficiency:** Processing 1000 files takes ~15-20 minutes (typical speed: 1 file/second for read-write-save cycle)
- **Memory usage:** Keep ~10 files open at a time max; close immediately after saving
- **Backup strategy:** Create .backup files for safety on first run
- **Parallel processing:** If using multiple threads, each needs its own SOLIDWORKS instance (resource intensive)

## Testing Checklist

- [ ] Verify `GetCustomInfo()` returns null for non-existent property (not exception)
- [ ] Confirm `SetCustomInfo()` creates new property if it doesn't exist
- [ ] Test validation on file with missing required properties
- [ ] Verify backup files are created if enabled
- [ ] Test save with read-only file (should report error gracefully)
- [ ] Confirm property values persist after close and reopen
- [ ] Test with special characters in property values (quotes, commas, line breaks)
- [ ] Verify batch report accurately counts updated vs. failed files

## Common Variations

**Variation 1: Read Properties to CSV**
```csharp
using (var writer = new StreamWriter("properties_export.csv"))
{
    writer.WriteLine("File,PropertyName,Value");
    foreach (string file in files)
    {
        var swDoc = OpenDocument(file);
        var props = ReadAllProperties(swDoc);
        foreach (var kvp in props)
        {
            writer.WriteLine($"\"{Path.GetFileName(file)}\",\"{kvp.Key}\",\"{kvp.Value}\"");
        }
    }
}
```

**Variation 2: Update from External Source**
```csharp
// Read updates from database or API
var updates = FetchUpdatesFromERP(partNumbers);
foreach (var kvp in updates)
{
    propertiesToUpdate["Revision"] = kvp.Value.Revision;
    propertiesToUpdate["LastModified"] = DateTime.Now.ToString();
}
```

**Variation 3: Conditional Updates**
```csharp
// Only update if property meets condition
var currentRev = ReadProperty(swDoc, "Revision");
if (int.TryParse(currentRev, out int rev) && rev < 5)
{
    WriteProperty(swDoc, "Revision", (rev + 1).ToString());
}
```
