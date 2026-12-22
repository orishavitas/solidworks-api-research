---
title: "IDrawingDoc"
type: api-card
layer: B
interface: IDrawingDoc
tasks: [drawing-doc, document-management, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IDrawingDoc

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** IModelDoc2
**Category:** Document Management
**Confidence:** MEDIUM — sheet/view/annotation operations confirmed; advanced view manipulation requires official API Help

## Overview

`IDrawingDoc` is the specialized document interface for drawing files (`.slddrw`). Cast from `IModelDoc2` when working with drawings. Provides sheet management, view creation, annotation access, and PDF/DXF export. Drawing documents are always linked to source 3D models — views update when the model changes.

## Access Pattern

```csharp
IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

// Always check type before casting
if ((swDocumentTypes_e)swDoc.GetType() != swDocumentTypes_e.swDocDRAWING)
{
    Console.WriteLine("Not a drawing document.");
    return;
}

IDrawingDoc swDrawing = (IDrawingDoc)swDoc;
```

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| `GetCurrentSheet()` | ISheet | Returns the active sheet |
| `GetSheets()` | object[] | Returns all sheets as `ISheet[]` |
| `InsertNewSheet3(...)` | ISheet | Adds a new sheet with specified template and size |
| `ActivateSheet(string sheetName)` | bool | Activates a sheet by name |
| `CreateDrawViewFromModelView3(string modelPath, string configName, double x, double y, double z)` | IView | Creates a model view on the active sheet |
| `InsertProjectedView3(double x, double y, int viewType)` | IView | Creates orthographic projection from selected parent view |
| `InsertNote(string text)` | INote | Inserts a text note on the active sheet |
| `ViewZoomtofit2()` | void | Zooms to fit all views on the current sheet |
| `GetDrawingComponent(IView view)` | IComponent2 | Gets component associated with a view |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| Inherits all `IModelDoc2` properties | — | — | Save, rebuild, custom properties, etc. |

## Code Examples

### Sheet Management
```csharp
IDrawingDoc swDrawing = (IDrawingDoc)swDoc;

// List all sheets
object[] sheets = (object[])swDrawing.GetSheets();
Console.WriteLine($"Drawing has {sheets?.Length ?? 0} sheets");

if (sheets != null)
{
    foreach (ISheet sheet in sheets)
        Console.WriteLine($"  Sheet: {sheet.GetName()} | Scale: 1:{1/sheet.Scale2:F0}");
}

// Get current sheet
ISheet current = swDrawing.GetCurrentSheet();
Console.WriteLine($"Active sheet: {current.GetName()}");

// Switch to a different sheet
swDrawing.ActivateSheet("Sheet2");
```

### View Iteration and Query
```csharp
ISheet sheet = swDrawing.GetCurrentSheet();

// GetViews() is on ISheet, not IDrawingDoc
object[] views = (object[])sheet.GetViews();
if (views == null) { Console.WriteLine("No views."); return; }

foreach (IView view in views)
{
    Console.WriteLine($"View: {view.Name}");
    Console.WriteLine($"  Scale: {view.ScaleDecimal}");
    Console.WriteLine($"  Out of date: {view.GetIsViewOutOfDate()}");
    Console.WriteLine($"  Model: {view.GetReferencedModelName()}");
}
```

### Create Drawing Views
```csharp
// See also: cookbook/drawings/generate-drawing-views.md for full example

// Create front view from a model
IView frontView = swDrawing.CreateDrawViewFromModelView3(
    @"C:\Parts\MyPart.sldprt",  // absolute model path
    "",                          // config name — "" = active config
    0.15, 0.15, 0);             // X, Y, Z in meters on sheet

if (frontView != null)
{
    frontView.Orientation3 = (int)swStandardViews_e.swFrontView;
    swDoc.GraphicsRedraw2();
}

// Insert projected view (must select parent view first)
IAnnotation ann = frontView.GetAnnotation();
ann?.Select4(false, null);

IView topView = swDrawing.InsertProjectedView3(
    0.15, 0.28,
    (int)swProjectedViewCreation_e.swProjectedViewCreationTop);
```

### Insert Annotation Note
```csharp
// Insert a note at a specific position on the sheet
INote note = (INote)swDoc.InsertNote("MATERIAL: 6061-T6 ALUMINUM");

if (note != null)
{
    IAnnotation ann = note.GetAnnotation();
    ann?.SetPosition(0.02, 0.05, 0);  // meters from sheet origin
}
```

### Batch Export to PDF
```csharp
// Export all sheets in a drawing to a single PDF
int errors = 0, warnings = 0;
swDoc.SaveAs4(
    @"C:\Output\MyDrawing.pdf",
    (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
    (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
    null, null,
    ref errors, ref warnings);

if (errors != 0)
    Console.WriteLine($"Export failed. Error: {errors}");
```

### Multi-Sheet Export (one PDF per sheet)
```csharp
object[] sheets = (object[])swDrawing.GetSheets();
foreach (ISheet sheet in sheets)
{
    // Activate each sheet before exporting
    swDrawing.ActivateSheet(sheet.GetName());
    swDoc.GraphicsRedraw2();

    string pdfPath = $@"C:\Output\{sheet.GetName()}.pdf";
    int e = 0, w = 0;
    swDoc.SaveAs4(pdfPath,
        (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
        (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
        null, null, ref e, ref w);
}
```

## ISheet Members (frequently used alongside IDrawingDoc)

`GetCurrentSheet()` returns an `ISheet`. Key `ISheet` members:

| Member | Type | Description |
|---|---|---|
| `GetName()` | string | Sheet name |
| `Scale2` | double | Sheet scale as decimal (e.g. 0.5 = 1:2) |
| `GetViews()` | object[] | All `IView` objects on this sheet |
| `GetAnnotations()` | object[] | All annotations on this sheet |
| `GetSize(ref int paperSize, ref double w, ref double h)` | void | Sheet paper size and dimensions in meters |

## Common Pitfalls

- **Problem:** `CreateDrawViewFromModelView3` returns null
  - **Fix:** The model path must exactly match the path SOLIDWORKS knows — use `IModelDoc2.GetPathName()` on the open model, not a manually typed path.

- **Problem:** `GetViews()` is called on `IDrawingDoc` but it's not there
  - **Fix:** `GetViews()` is on `ISheet`, not `IDrawingDoc`. Call `swDrawing.GetCurrentSheet().GetViews()`.

- **Problem:** View is placed but drawing doesn't update
  - **Fix:** Call `swDoc.GraphicsRedraw2()` after inserting views, and `swDoc.EditRebuild3()` if views show as stale.

- **Problem:** PDF export produces blank pages
  - **Fix:** Make sure the sheet is fully resolved (not lightweight). Call `swDoc.EditRebuild3()` before export.

- **Problem:** Exporting multiple sheets produces one combined PDF
  - **Fix:** This is correct SOLIDWORKS behavior — all sheets in one PDF. To get per-sheet PDFs, activate each sheet individually and export separately.

## Related Classes

- [IModelDoc2](./IModelDoc2.md) — Parent interface with save, rebuild, custom properties
- [ISldWorks](./ISldWorks.md) — Used to create new drawing via `NewDocument()`
- [IFeature](../features/IFeature.md) — Feature access (sheets can have feature annotations)

## See Also

- SOLIDWORKS API Help — DrawingDoc Object
- Cookbook: [batch-export-pdf](../../cookbook/document-management/batch-export-pdf.md)
- Cookbook: [generate-drawing-views](../../cookbook/drawings/generate-drawing-views.md)
- Cookbook: [insert-note-annotation](../../cookbook/drawings/insert-note-annotation.md)
