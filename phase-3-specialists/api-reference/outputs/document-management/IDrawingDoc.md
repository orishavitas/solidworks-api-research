# IDrawingDoc

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** IModelDoc2
**Category:** Document Management

## Overview

`IDrawingDoc` is a specialized document interface for drawing files (.SLDDRW). It inherits from `IModelDoc2` and provides drawing-specific operations such as creating and modifying drawings, managing annotations, views, and extracting markup data. Drawing documents represent 2D technical drawings generated from 3D models with standardized views, annotations, and dimensions.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| GetSheets | object[] | Returns array of all sheets in the drawing |
| GetCurrentSheet | ISheet | Returns the currently active sheet |
| GetAnnotations | object[] | Returns annotations on the drawing (notes, dimensions, etc.) |
| InsertNewSheet | ISheet | Inserts a new sheet into the drawing |
| GetViews | object[] | Returns all drawing views (not documented in baseline — requires official API reference) |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (Inherited from IModelDoc2) | | | All IModelDoc2 properties apply |

## Code Example

```csharp
// Cast document to IDrawingDoc
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

if (swDoc.GetType() == (int)swDocumentTypes_e.swDocDRAWING)
{
    IDrawingDoc drawDoc = (IDrawingDoc)swDoc;

    // Get all sheets
    object[] sheets = (object[])drawDoc.GetSheets();
    if (sheets != null)
    {
        foreach (object sheetObj in sheets)
        {
            ISheet sheet = (ISheet)sheetObj;
            string sheetName = sheet.GetName();
            // Process sheet...
        }
    }

    // Get current sheet
    ISheet currentSheet = drawDoc.GetCurrentSheet();

    // Get annotations on sheet
    object[] annotations = (object[])currentSheet.GetAnnotations();

    // Rebuild drawing
    drawDoc.Rebuild((int)swRebuildOptions_e.swRebuildAll);

    // Save drawing
    drawDoc.Save();
}
```

## Important Notes

- Drawing documents are always created from existing part or assembly documents
- Sheets are accessed as an array — check for null
- Annotations (notes, dimensions, balloons) are accessed through sheet objects
- Drawing automation use cases include "Insert Note" standardization and bulk PDF export
- Markup data extraction for client feedback workflows is supported through annotation interfaces
- (not documented in baseline — requires official API reference for advanced view and annotation manipulation)

## Related Classes

- [IModelDoc2](./IModelDoc2.md) — Parent document interface
- [ISldWorks](./ISldWorks.md) — Application-level object
- [IFeature](../features/IFeature.md) — Feature objects accessible through FirstFeature

## See Also

- SOLIDWORKS API Help — DrawingDoc Object
- Phase 2 Baseline — Drawings category
- Use cases — Drawing generation, PDF batch export, annotation automation
