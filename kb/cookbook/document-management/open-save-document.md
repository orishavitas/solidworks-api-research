---
title: "Open and Save SOLIDWORKS Documents"
type: recipe
layer: B
tasks: [open-save-document, save-document, document-management, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Open and Save SOLIDWORKS Documents

**Difficulty:** Basic
**Category:** document-management
**APIs Used:** ISldWorks.OpenDoc6, IModelDoc2.Save3, IModelDoc2.SaveAs4
**Language:** C# / VBA

## Use Case
You need to programmatically open SOLIDWORKS documents (parts, assemblies, or drawings) from a file path and save them with error handling. This is fundamental for batch processing, automated workflows, and document conversion scripts.

## Prerequisites
- SOLIDWORKS 2020 or later
- .NET references: SolidWorks.Interop.sldworks, SolidWorks.Interop.swconst
- Connection to SOLIDWORKS established (see connect-csharp-standalone.md or connect-vba-macro.md)
- Valid file paths to SOLIDWORKS documents

## Code Example

### C#
```csharp
using System;
using System.IO;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

public class DocumentManager
{
    private readonly SldWorks _swApp;

    public DocumentManager(SldWorks swApp)
    {
        _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
    }

    /// <summary>
    /// Opens a SOLIDWORKS document by file path.
    /// </summary>
    /// <param name="filePath">Full path to the SOLIDWORKS file</param>
    /// <param name="docType">Type of document (Part, Assembly, Drawing)</param>
    /// <param name="readOnly">Open in read-only mode if true</param>
    /// <returns>IModelDoc2 interface or null if open fails</returns>
    public IModelDoc2 OpenDocument(string filePath, swDocumentTypes_e docType, bool readOnly = false)
    {
        // Validate input
        if (string.IsNullOrEmpty(filePath))
        {
            Console.WriteLine("Error: File path cannot be empty");
            return null;
        }

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: File not found: {filePath}");
            return null;
        }

        // Prepare options
        int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent;
        if (readOnly)
        {
            options |= (int)swOpenDocOptions_e.swOpenDocOptions_ReadOnly;
        }

        // Initialize error tracking variables
        int errors = 0;
        int warnings = 0;

        try
        {
            // Open the document
            IModelDoc2 swDoc = _swApp.OpenDoc6(
                filePath,
                (int)docType,
                options,
                "",
                ref errors,
                ref warnings
            );

            if (swDoc == null)
            {
                Console.WriteLine($"Failed to open document: {filePath}");
                Console.WriteLine($"Errors: {errors}, Warnings: {warnings}");
                return null;
            }

            Console.WriteLine($"Successfully opened: {Path.GetFileName(filePath)}");
            if (warnings > 0)
            {
                Console.WriteLine($"Warning: Document opened with {warnings} warnings");
            }

            return swDoc;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception opening document: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Saves an open document with error handling.
    /// </summary>
    /// <param name="swDoc">Document to save</param>
    /// <returns>True if save was successful</returns>
    public bool SaveDocument(IModelDoc2 swDoc)
    {
        if (swDoc == null)
        {
            Console.WriteLine("Error: Document is null");
            return false;
        }

        // Check if document needs saving
        if (!swDoc.IsModified())
        {
            Console.WriteLine("Document has no unsaved changes");
            return true;
        }

        int errors = 0;
        int warnings = 0;

        try
        {
            // Save in silent mode
            bool boolStatus = swDoc.Save3(
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                ref errors,
                ref warnings
            );

            if (boolStatus)
            {
                Console.WriteLine($"Successfully saved: {swDoc.GetTitle()}");
                return true;
            }
            else
            {
                Console.WriteLine($"Save failed. Errors: {errors}, Warnings: {warnings}");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception saving document: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Saves a document to a new file in a different format.
    /// </summary>
    /// <param name="swDoc">Document to save</param>
    /// <param name="outputPath">Full path for the new file</param>
    /// <param name="saveAsFormat">Format to save as</param>
    /// <returns>True if successful</returns>
    public bool SaveDocumentAs(
        IModelDoc2 swDoc,
        string outputPath,
        swSaveAsOptions_e saveAsOptions = swSaveAsOptions_e.swSaveAsOptions_Silent)
    {
        if (swDoc == null || string.IsNullOrEmpty(outputPath))
        {
            Console.WriteLine("Error: Invalid parameters");
            return false;
        }

        // Ensure output directory exists
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            try
            {
                Directory.CreateDirectory(directory);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to create directory: {ex.Message}");
                return false;
            }
        }

        int errors = 0;
        int warnings = 0;

        try
        {
            bool boolStatus = swDoc.SaveAs4(
                outputPath,
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                ref errors,
                ref warnings
            );

            if (boolStatus)
            {
                Console.WriteLine($"Successfully saved to: {outputPath}");
                return true;
            }
            else
            {
                Console.WriteLine($"SaveAs failed. Errors: {errors}, Warnings: {warnings}");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception in SaveAs: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Closes a document safely without saving changes.
    /// </summary>
    public bool CloseDocument(IModelDoc2 swDoc, bool saveChanges = false)
    {
        if (swDoc == null)
            return true;

        try
        {
            int options = saveChanges ? 1 : 0; // 1=save, 0=discard
            _swApp.CloseDoc(swDoc.GetTitle());
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error closing document: {ex.Message}");
            return false;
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
            // Connect to SOLIDWORKS
            var swApp = (SldWorks)System.Runtime.InteropServices.Marshal
                .GetActiveObject("SldWorks.Application");

            var docManager = new DocumentManager(swApp);

            // Open a part file
            string partPath = @"C:\Models\MyPart.sldprt";
            IModelDoc2 part = docManager.OpenDocument(
                partPath,
                swDocumentTypes_e.swDocPART
            );

            if (part != null)
            {
                // Modify document (your automation here)
                Console.WriteLine($"Opened: {part.GetTitle()}");

                // Save changes
                docManager.SaveDocument(part);

                // Save to a new location
                string newPath = @"C:\Exports\MyPart_Modified.sldprt";
                docManager.SaveDocumentAs(part, newPath);

                // Close the document
                docManager.CloseDocument(part, saveChanges: false);
            }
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

    ' Open a part file
    Dim filePath As String
    filePath = "C:\Models\MyPart.sldprt"

    Dim swPart As SldWorks.ModelDoc2
    Set swPart = OpenDocument(filePath, swDocPART)

    If Not swPart Is Nothing Then
        Debug.Print "Opened: " & swPart.GetTitle()

        ' Save the document
        SaveDocument swPart

        ' Close without saving
        swApp.CloseDoc swPart.GetTitle()
    End If

    Set swPart = Nothing
    Set swApp = Nothing
End Sub

' Opens a SOLIDWORKS document
Function OpenDocument(filePath As String, docType As swDocumentTypes_e) As SldWorks.ModelDoc2
    Dim swDoc As SldWorks.ModelDoc2
    Dim errors As Long
    Dim warnings As Long

    Set swDoc = swApp.OpenDoc6(filePath, _
        docType, _
        swOpenDocOptions_Silent, _
        "", _
        errors, _
        warnings)

    If swDoc Is Nothing Then
        Debug.Print "Failed to open: " & filePath
        Debug.Print "Errors: " & errors & ", Warnings: " & warnings
    Else
        Debug.Print "Opened: " & swDoc.GetTitle()
    End If

    Set OpenDocument = swDoc
End Function

' Saves a document
Sub SaveDocument(swDoc As SldWorks.ModelDoc2)
    Dim errors As Long
    Dim warnings As Long
    Dim boolstatus As Boolean

    boolstatus = swDoc.Save3(swSaveAsOptions_Silent, errors, warnings)

    If boolstatus Then
        Debug.Print "Saved: " & swDoc.GetTitle()
    Else
        Debug.Print "Save failed. Errors: " & errors
    End If
End Sub

' Saves document to new location
Sub SaveDocumentAs(swDoc As SldWorks.ModelDoc2, newPath As String)
    Dim errors As Long
    Dim warnings As Long
    Dim boolstatus As Boolean

    boolstatus = swDoc.SaveAs4(newPath, swSaveAsOptions_Silent, errors, warnings)

    If boolstatus Then
        Debug.Print "Saved as: " & newPath
    Else
        Debug.Print "SaveAs failed. Errors: " & errors
    End If
End Sub
```

## How It Works

1. **OpenDoc6()** — Loads a SOLIDWORKS file from disk into memory. The `silent` flag prevents dialog popups. Parameters include document type, file path, and error tracking variables.
2. **Save3()** — Commits changes to the original file. Checks `IsModified()` first to avoid unnecessary disk I/O.
3. **SaveAs4()** — Writes the document to a new location, useful for format conversion and backups.
4. **CloseDoc()** — Releases the document from memory and locks on the file.
5. **Error/Warning Tracking** — Ref parameters (`ref errors, ref warnings`) capture save/open issues for logging.

## Common Pitfalls

- **Problem:** "File path is invalid" or "File not found"
  - **Fix:** Verify the path exists and uses correct separators. Use `File.Exists()` before opening.

- **Problem:** "File is locked" or "In use by another application"
  - **Fix:** Close all other instances of SOLIDWORKS and PDM. Release COM objects immediately after use with `Marshal.ReleaseComObject()`.

- **Problem:** Document opens but changes don't save
  - **Fix:** Ensure you call `SaveDocument()` or `Save3()`. Simply modifying the object in memory doesn't persist changes.

- **Problem:** "Errors: 1, Warnings: 0" but document appears to open
  - **Fix:** The document may have opened with recoverable errors (missing references, broken links). Inspect the document carefully.

- **Problem:** SaveAs fails silently (returns false but no exception)
  - **Fix:** Check output directory permissions. Ensure you have write access. The `swSaveAsOptions_Silent` flag suppresses error dialogs; check return codes instead.

- **Problem:** Opening/saving very large assemblies is slow
  - **Fix:** Use the `swOpenDocOptions_LoadModel` flag judiciously. For metadata-only operations, consider the Document Manager API instead.

## Variations

### Variation 1: Batch Open Multiple Documents
```csharp
public List<IModelDoc2> OpenMultipleDocuments(List<string> filePaths)
{
    var documents = new List<IModelDoc2>();
    foreach (var path in filePaths)
    {
        var doc = OpenDocument(path, swDocumentTypes_e.swDocPART);
        if (doc != null) documents.Add(doc);
    }
    return documents;
}
```

### Variation 2: Auto-detect Document Type from Extension
```csharp
private swDocumentTypes_e GetDocumentType(string filePath)
{
    string ext = Path.GetExtension(filePath).ToLower();
    return ext switch
    {
        ".sldprt" => swDocumentTypes_e.swDocPART,
        ".sldasm" => swDocumentTypes_e.swDocASSEMBLY,
        ".slddrw" => swDocumentTypes_e.swDocDRAWING,
        _ => throw new ArgumentException($"Unknown file type: {ext}")
    };
}
```

### Variation 3: Open with Recovery (Repair Mode)
```csharp
// Some documents with corruption can be recovered
int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent
            | (int)swOpenDocOptions_e.swOpenDocOptions_Repair;
IModelDoc2 doc = _swApp.OpenDoc6(filePath, (int)docType, options, "", ref errors, ref warnings);
```

## Related Recipes
- [batch-export-step.md](../document-management/batch-export-step.md) — Save to STEP format
- [batch-export-pdf.md](../document-management/batch-export-pdf.md) — Export drawings to PDF
- [get-set-custom-properties.md](../document-management/get-set-custom-properties.md) — Modify document metadata
