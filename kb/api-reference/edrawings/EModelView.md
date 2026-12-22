---
title: "EModelView"
type: api-card
layer: B
interface: EModelView
tasks: [e-model-view, model-view, edrawings, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# EModelView

**Namespace:** SolidWorks.Interop.eDrawings
**Inheritance:** COM interface (eDrawings Viewer object)
**Category:** eDrawings

## Overview

`EModelView` is the main interface for the eDrawings viewer control. eDrawings is a lightweight viewing and markup tool that doesn't require a full SOLIDWORKS license. The `EModelView` interface allows programmatic control of the viewer, including loading files, exporting to PDF, controlling display options, and collecting markup data from users. This is valuable for batch PDF export, client review workflows, and custom viewing applications.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| OpenDocument | bool | Opens a drawing or model file in the eDrawings viewer |
| ExportToPDF | bool | Exports the currently open document to PDF |
| Print | bool | Prints the document |
| GetFileName | string | Returns the name of the currently open file |
| Close | bool | Closes the current document |
| ShowMarkupToolbar | (varies) | Shows/hides markup tools for annotations (not documented in baseline — requires official API reference) |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (not documented in baseline — requires official API reference) | | | Query eDrawings API Help for property details |

## Code Example

```csharp
// Use eDrawings viewer for PDF export
// eDrawings can be embedded in Windows Forms or WPF applications

// Example: Batch PDF export (no SOLIDWORKS license needed)
var eDrawingsApp = new eDrawings.Application();
eDrawingsApp.OpenDocument(@"C:\Models\Drawing1.slddrw");

// Export to PDF
eDrawingsApp.ExportToPDF(@"C:\Output\Drawing1.pdf");

// Close and process next file
eDrawingsApp.CloseDocument();
```

## Important Notes

- eDrawings is a separate product/API from SOLIDWORKS but included with SOLIDWORKS installation
- eDrawings does NOT require a full SOLIDWORKS license for viewing and basic operations
- The viewer can be embedded in Windows Forms or WPF controls for custom applications
- PDF export through eDrawings is lighter weight than SOLIDWORKS batch export
- Markup collection is supported for client feedback workflows
- (not documented in baseline — requires official API reference for detailed viewer control and event handling)
- Common use case: batch PDF export for manufacturing, client review, or archival

## Access Pattern

```csharp
// eDrawings can be used as a COM object in .NET
// Create instance and interact with IEModelViewControl interface

using eDrawings; // Requires eDrawings type library reference

var eDrawingsControl = new eDrawings.eDrawingsControl();
// Embed control in Windows Forms or WPF window
// Access through EModelView interface for operations
```

## Related Classes

- None in core SOLIDWORKS API (eDrawings is separate)

## See Also

- eDrawings API Help — EModelView Object
- Phase 2 Baseline — eDrawings category
- Use cases — Batch PDF export, custom viewing applications, client markup collection
