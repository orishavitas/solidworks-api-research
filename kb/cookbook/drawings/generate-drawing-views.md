---
title: "Generate Drawing Views from 3D Model"
type: recipe
layer: B
tasks: [generate-drawing-views, drawing-views, drawings, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Generate Drawing Views from 3D Model

**Difficulty:** Advanced
**Category:** drawings
**APIs Used:** IDrawingDoc, IView, ISheet, IModelDoc2.InsertNewView3, IDrawingDoc.CreateDrawViewFromModelView3
**Language:** C#

## Use Case
You need to programmatically create a SOLIDWORKS drawing and populate it with standard engineering views (front, top, right, isometric) from a 3D part or assembly. Essential for automating drawing generation in batch workflows — open a part, generate a drawing, export to PDF, close.

## Prerequisites
- SOLIDWORKS 2020 or later
- An open SOLIDWORKS part (.sldprt) or assembly (.sldasm) file, OR a file path to open
- A drawing template (.drwdot) file — use the default if not available
- .NET Framework 4.5+ or .NET 5.0+

## Code Example

### C#
```csharp
using System;
using System.IO;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Generates standard engineering drawing views from a 3D model.
/// </summary>
public class DrawingViewGenerator
{
    private readonly ISldWorks _swApp;

    public DrawingViewGenerator(ISldWorks swApp)
    {
        _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
    }

    /// <summary>
    /// Creates a new drawing from a model and adds standard views.
    /// Returns the drawing document, or null on failure.
    /// </summary>
    public IModelDoc2 GenerateDrawing(string modelPath, string templatePath = "")
    {
        // Use default template if none provided
        if (string.IsNullOrEmpty(templatePath))
            templatePath = _swApp.GetUserPreferenceStringValue(
                (int)swUserPreferenceStringValue_e.swDefaultTemplateDrawing);

        if (string.IsNullOrEmpty(templatePath) || !File.Exists(templatePath))
        {
            Console.WriteLine("No valid drawing template found. Check Tools > Options > Default Templates.");
            return null;
        }

        // Open the source model silently if not already open
        IModelDoc2 modelDoc = GetOrOpenModel(modelPath);
        if (modelDoc == null)
        {
            Console.WriteLine($"Failed to open model: {modelPath}");
            return null;
        }

        // Create a new drawing document from template
        IModelDoc2 drawDoc = _swApp.NewDocument(
            templatePath,
            (int)swDwgPaperSizes_e.swDwgPapersUserDefined,
            0, 0) as IModelDoc2;

        if (drawDoc == null)
        {
            Console.WriteLine("Failed to create new drawing document.");
            return null;
        }

        IDrawingDoc swDrawing = (IDrawingDoc)drawDoc;

        // Set the model to draw from
        string modelName = Path.GetFileName(modelPath);

        // Insert front view — anchor at sheet center
        IView frontView = InsertModelView(swDrawing, drawDoc, modelPath,
            swStandardViews_e.swFrontView, 0.15, 0.15);

        if (frontView == null)
        {
            Console.WriteLine("Failed to insert front view.");
            return drawDoc;
        }

        Console.WriteLine($"Inserted front view: {frontView.Name}");

        // Insert top view projected from front view
        IView topView = InsertProjectedView(swDrawing, drawDoc, frontView,
            swProjectedViewCreation_e.swProjectedViewCreationTop, 0.15, 0.28);
        if (topView != null) Console.WriteLine($"Inserted top view: {topView.Name}");

        // Insert right view projected from front view
        IView rightView = InsertProjectedView(swDrawing, drawDoc, frontView,
            swProjectedViewCreation_e.swProjectedViewCreationRight, 0.28, 0.15);
        if (rightView != null) Console.WriteLine($"Inserted right view: {rightView.Name}");

        // Insert isometric (named view)
        IView isoView = InsertNamedView(swDrawing, drawDoc, modelPath,
            "*Isometric", 0.28, 0.28);
        if (isoView != null) Console.WriteLine($"Inserted isometric view: {isoView.Name}");

        // Fit sheet to views
        drawDoc.ViewZoomtofit2();

        return drawDoc;
    }

    /// <summary>
    /// Inserts a standard model view (front, top, right, iso) onto the drawing.
    /// Coordinates are in meters (SOLIDWORKS internal units).
    /// Use sheet.GetSize() to get actual sheet dimensions for placement.
    /// </summary>
    private IView InsertModelView(IDrawingDoc swDrawing, IModelDoc2 drawDoc,
        string modelPath, swStandardViews_e viewType, double x, double y)
    {
        try
        {
            // CreateDrawViewFromModelView3: modelName, configName, x, y, z
            // configName = "" uses active configuration
            IView view = swDrawing.CreateDrawViewFromModelView3(
                modelPath, "", x, y, 0);

            if (view == null) return null;

            // Set view orientation
            view.Orientation3 = (int)viewType;
            drawDoc.GraphicsRedraw2();

            return view;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inserting model view: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Inserts a projected view based on an existing parent view.
    /// </summary>
    private IView InsertProjectedView(IDrawingDoc swDrawing, IModelDoc2 drawDoc,
        IView parentView, swProjectedViewCreation_e projType, double x, double y)
    {
        try
        {
            // Must select the parent view before creating projected view
            IAnnotation parentAnnotation = parentView.GetAnnotation();
            parentAnnotation?.Select4(false, null);

            IView projView = swDrawing.InsertProjectedView3(x, y, (int)projType);
            if (projView != null)
                drawDoc.GraphicsRedraw2();

            return projView;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inserting projected view: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Inserts a named view (e.g. "*Isometric", "*Dimetric", or a saved named view).
    /// </summary>
    private IView InsertNamedView(IDrawingDoc swDrawing, IModelDoc2 drawDoc,
        string modelPath, string viewName, double x, double y)
    {
        try
        {
            IView view = swDrawing.CreateDrawViewFromModelView3(modelPath, "", x, y, 0);
            if (view == null) return null;

            view.SetNamedView(viewName);
            drawDoc.GraphicsRedraw2();
            return view;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inserting named view: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Gets an already-open model or opens it silently.
    /// </summary>
    private IModelDoc2 GetOrOpenModel(string modelPath)
    {
        // Check if already open
        IModelDoc2 existing = _swApp.GetOpenDocument(modelPath) as IModelDoc2;
        if (existing != null) return existing;

        int errors = 0, warnings = 0;
        int docType = GetDocTypeFromExtension(modelPath);

        IModelDoc2 doc = _swApp.OpenDoc6(
            modelPath, docType,
            (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
            "", ref errors, ref warnings);

        if (doc == null || errors != 0)
        {
            Console.WriteLine($"OpenDoc6 failed. Error code: {errors}");
            return null;
        }
        return doc;
    }

    private int GetDocTypeFromExtension(string path)
    {
        string ext = Path.GetExtension(path).ToLower();
        return ext switch
        {
            ".sldprt" => (int)swDocumentTypes_e.swDocPART,
            ".sldasm" => (int)swDocumentTypes_e.swDocASSEMBLY,
            _ => (int)swDocumentTypes_e.swDocPART
        };
    }
}

// ========== BATCH USAGE EXAMPLE ==========

public class BatchDrawingGenerator
{
    private readonly ISldWorks _swApp;
    private readonly DrawingViewGenerator _generator;
    private readonly string _templatePath;
    private readonly string _outputFolder;

    public BatchDrawingGenerator(ISldWorks swApp, string templatePath, string outputFolder)
    {
        _swApp = swApp;
        _generator = new DrawingViewGenerator(swApp);
        _templatePath = templatePath;
        _outputFolder = outputFolder;
        Directory.CreateDirectory(outputFolder);
    }

    public void ProcessFolder(string sourceFolder)
    {
        var parts = Directory.GetFiles(sourceFolder, "*.sldprt", SearchOption.AllDirectories);
        Console.WriteLine($"Found {parts.Length} parts to process.");

        foreach (string partPath in parts)
        {
            ProcessOne(partPath);
        }
    }

    private void ProcessOne(string modelPath)
    {
        Console.WriteLine($"\nProcessing: {Path.GetFileName(modelPath)}");

        IModelDoc2 drawDoc = _generator.GenerateDrawing(modelPath, _templatePath);
        if (drawDoc == null)
        {
            Console.WriteLine("  FAILED — skipping");
            return;
        }

        // Export to PDF
        string pdfPath = Path.Combine(_outputFolder,
            Path.GetFileNameWithoutExtension(modelPath) + ".pdf");

        int errors = 0, warnings = 0;
        drawDoc.SaveAs4(pdfPath,
            (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
            (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
            null, null, ref errors, ref warnings);

        if (errors == 0)
            Console.WriteLine($"  Exported: {Path.GetFileName(pdfPath)}");
        else
            Console.WriteLine($"  PDF export failed. Error: {errors}");

        // Close the drawing without saving
        _swApp.CloseDoc(drawDoc.GetTitle());
    }
}

// ========== ENTRY POINT ==========

public class Program
{
    public static void Main()
    {
        var swApp = (ISldWorks)System.Runtime.InteropServices.Marshal
            .GetActiveObject("SldWorks.Application");

        // Single file example
        var generator = new DrawingViewGenerator(swApp);
        IModelDoc2 drawDoc = generator.GenerateDrawing(
            @"C:\Parts\MyPart.sldprt");

        if (drawDoc != null)
            Console.WriteLine($"Drawing created: {drawDoc.GetTitle()}");

        // Batch example
        var batchGen = new BatchDrawingGenerator(
            swApp,
            templatePath: @"C:\Templates\A4-landscape.drwdot",
            outputFolder: @"C:\Output\PDFs");

        batchGen.ProcessFolder(@"C:\Parts");
    }
}
```

### VBA — Insert Standard Views on Active Drawing
```vba
Sub InsertStandardViews()
    Dim swApp As SldWorks.SldWorks
    Dim swDraw As SldWorks.DrawingDoc
    Dim swView As SldWorks.View
    Dim modelPath As String

    Set swApp = Application.SldWorks
    Set swDraw = swApp.ActiveDoc

    If swDraw Is Nothing Then
        MsgBox "Open a drawing first."
        Exit Sub
    End If

    modelPath = "C:\Parts\MyPart.sldprt"

    ' Insert front view
    Set swView = swDraw.CreateDrawViewFromModelView3(modelPath, "", 0.1, 0.1, 0)
    If Not swView Is Nothing Then
        swView.Orientation3 = swStandardViews_e.swFrontView
        Debug.Print "Front view: " & swView.Name
    End If

    swDraw.ViewZoomtofit2
End Sub
```

## How It Works

1. **NewDocument()** — Creates a blank drawing from a `.drwdot` template
2. **CreateDrawViewFromModelView3()** — Places a model view on the sheet at given (X, Y) in meters
3. **view.Orientation3** — Sets which standard view orientation to use (`swFrontView`, `swTopView`, etc.)
4. **InsertProjectedView3()** — Creates an orthographic projection from a selected parent view
5. **SetNamedView()** — Switches to a named orientation (`"*Isometric"`, `"*Dimetric"`, or any saved view name)
6. **ViewZoomtofit2()** — Zooms the sheet to show all views

## Common Pitfalls

- **Problem:** `CreateDrawViewFromModelView3` returns null
  - **Fix:** The model path must be the full absolute path, exactly matching the path SOLIDWORKS has open. Use `IModelDoc2.GetPathName()` to get the canonical path from an open document.

- **Problem:** View is placed but shows wrong orientation
  - **Fix:** Set `view.Orientation3` immediately after creating the view, before any redraws. Orientation changes after the fact may not update the graphics without a `GraphicsRedraw2()` call.

- **Problem:** Projected views not aligning with parent
  - **Fix:** The parent view must be selected (via `IAnnotation.Select4`) before calling `InsertProjectedView3`. SOLIDWORKS uses the selection to determine the parent.

- **Problem:** `swDefaultTemplateDrawing` returns empty string
  - **Fix:** The user hasn't configured default templates. Go to Tools → Options → Default Templates. Alternatively, hardcode a known `.drwdot` path.

- **Problem:** Coordinates look right but views are off-sheet
  - **Fix:** SOLIDWORKS internal units are meters. An A4 sheet is ~0.297 × 0.210 m. Coordinates of (0.15, 0.15) place a view roughly in the center of A4.

## Variations

### Variation 1: Set view scale
```csharp
// After inserting a view, set its scale
IView view = /* ... */;
view.ScaleDecimal = 0.5;   // 1:2 scale
view.UseSheetScale = false; // Use custom scale, not sheet scale
```

### Variation 2: Insert section view
```csharp
// Section views require a sketch line selection — complex to automate
// Typically done interactively; use InsertSectionView3() after sketch line selection
```

### Variation 3: Get all views on a sheet
```csharp
ISheet sheet = swDrawing.GetCurrentSheet();
object[] views = (object[])sheet.GetViews();
foreach (IView v in views)
    Console.WriteLine($"View: {v.Name}, Scale: {v.ScaleDecimal}");
```

### Variation 4: Check if view is up to date
```csharp
foreach (IView v in views)
{
    if (v.GetIsViewOutOfDate())
    {
        v.Update();
        Console.WriteLine($"Updated stale view: {v.Name}");
    }
}
```

## Related Recipes
- [batch-export-pdf.md](../document-management/batch-export-pdf.md) — Export the generated drawing to PDF
- [insert-note-annotation.md](insert-note-annotation.md) — Add standard notes to the drawing
- [get-set-custom-properties.md](../document-management/get-set-custom-properties.md) — Populate title block from model properties
