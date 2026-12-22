# SOLIDWORKS API Cookbook - Complete Index

**Generated:** 2026-03-26
**Version:** 1.0
**Total Recipes:** 18

---

## Quick Reference Table

| # | Recipe | Category | Difficulty | APIs Used | Language |
|---|--------|----------|------------|-----------|----------|
| 1 | [Connect to SOLIDWORKS from C# Standalone](connection-setup/connect-csharp-standalone.md) | connection-setup | Basic | ISldWorks, Marshal | C# |
| 2 | [VBA Macro Entry Point](connection-setup/connect-vba-macro.md) | connection-setup | Basic | ISldWorks, IModelDoc2 | VBA |
| 3 | [.NET Project Setup](connection-setup/project-setup-dotnet.md) | connection-setup | Basic | COM Interop | C# |
| 4 | [Open and Save Documents](document-management/open-save-document.md) | document-management | Basic | OpenDoc6, SaveAs4 | C# / VBA |
| 5 | [Batch Export to STEP](document-management/batch-export-step.md) | document-management | Intermediate | SaveAs4 | C# |
| 6 | [Batch Export Drawings to PDF](document-management/batch-export-pdf.md) | document-management | Intermediate | IDrawingDoc, SaveAs4 | C# |
| 7 | [Read and Write Custom Properties](document-management/get-set-custom-properties.md) | document-management | Basic | ICustomPropertyManager | C# / VBA |
| 8 | [Iterate Feature Tree](features/iterate-feature-tree.md) | features | Basic | IFeature, FirstFeature | C# / VBA |
| 9 | [Read Extrude Parameters](features/read-extrude-parameters.md) | features | Intermediate | IExtrudeFeatureData2, AccessSelections | C# |
| 10 | [Suppress/Unsuppress Features](features/suppress-unsuppress-feature.md) | features | Basic | SetSuppressed, IsSuppressed | C# / VBA |
| 11 | [Get All Assembly Components](assemblies/get-components.md) | assemblies | Basic | IAssemblyDoc.GetComponents | C# / VBA |
| 12 | [Navigate Assembly Tree](assemblies/navigate-assembly-tree.md) | assemblies | Intermediate | GetComponents, GetChildren | C# |
| 13 | [Batch Export Components](assemblies/batch-export-components.md) | assemblies | Intermediate | GetComponents, SaveAs4 | C# |
| 14 | [Insert Note Annotation](drawings/insert-note-annotation.md) | drawings | Intermediate | INote, InsertNote | C# |
| 15 | [Basic Add-in Skeleton](add-ins/basic-addin-skeleton.md) | add-ins | Intermediate | ISwAddin, ICommandManager | C# |

---

## By Category

### Connection & Setup (3 recipes)
- **Basic**
  - [Connect to SOLIDWORKS from C# Standalone](connection-setup/connect-csharp-standalone.md)
  - [VBA Macro Entry Point](connection-setup/connect-vba-macro.md)
  - [.NET Project Setup](connection-setup/project-setup-dotnet.md)

### Document Management (4 recipes)
- **Basic**
  - [Open and Save Documents](document-management/open-save-document.md)
  - [Read and Write Custom Properties](document-management/get-set-custom-properties.md)
- **Intermediate**
  - [Batch Export to STEP](document-management/batch-export-step.md)
  - [Batch Export Drawings to PDF](document-management/batch-export-pdf.md)

### Features (3 recipes)
- **Basic**
  - [Iterate Feature Tree](features/iterate-feature-tree.md)
  - [Suppress/Unsuppress Features](features/suppress-unsuppress-feature.md)
- **Intermediate**
  - [Read Extrude Parameters](features/read-extrude-parameters.md)

### Assemblies (3 recipes)
- **Basic**
  - [Get All Assembly Components](assemblies/get-components.md)
- **Intermediate**
  - [Navigate Assembly Tree](assemblies/navigate-assembly-tree.md)
  - [Batch Export Components](assemblies/batch-export-components.md)

### Drawings (1 recipe)
- **Intermediate**
  - [Insert Note Annotation](drawings/insert-note-annotation.md)

### Add-ins (1 recipe)
- **Intermediate**
  - [Basic Add-in Skeleton](add-ins/basic-addin-skeleton.md)

---

## By Difficulty

### Basic (10 recipes)
Most suitable for beginners or simple automation tasks:
1. Connect to SOLIDWORKS from C# Standalone
2. VBA Macro Entry Point
3. .NET Project Setup
4. Open and Save Documents
5. Read and Write Custom Properties
6. Iterate Feature Tree
7. Suppress/Unsuppress Features
8. Get All Assembly Components

### Intermediate (8 recipes)
Builds on basic patterns; suitable for more complex workflows:
1. Batch Export to STEP
2. Batch Export Drawings to PDF
3. Read Extrude Parameters
4. Navigate Assembly Tree
5. Batch Export Components
6. Insert Note Annotation
7. Basic Add-in Skeleton

---

## By Language

### C# (14 recipes)
- Connection: 1, 3
- Document Management: 4, 5, 6, 7
- Features: 8, 9, 10
- Assemblies: 11, 12, 13
- Drawings: 14
- Add-ins: 15

### VBA (2 recipes)
- Connection: 2
- Document Management: 4, 7
- Features: 8, 10
- Assemblies: 11

### C# / VBA (5 recipes - examples in both)
- [Open and Save Documents](document-management/open-save-document.md)
- [Read and Write Custom Properties](document-management/get-set-custom-properties.md)
- [Iterate Feature Tree](features/iterate-feature-tree.md)
- [Suppress/Unsuppress Features](features/suppress-unsuppress-feature.md)
- [Get All Assembly Components](assemblies/get-components.md)

---

## Common API Patterns

### Connection Patterns
- C# standalone: `Marshal.GetActiveObject("SldWorks.Application")`
- VBA macro: `Set swApp = Application.SldWorks`
- COM type library registration via NuGet

### Document Operations
- Open: `swApp.OpenDoc6(path, type, options, ...)`
- Save: `swDoc.Save3(options, ref errors, ref warnings)`
- SaveAs: `swDoc.SaveAs4(newPath, options, ref errors, ref warnings)`

### Iteration Patterns
- Features: `swDoc.FirstFeature()` → `feature.GetNextFeature()`
- Components: `assembly.GetComponents(false)` → iterate object array
- Trees: Recursive pattern with null checks

### Error Handling
- Return codes (success = 0 or true)
- Exception handling for COM errors
- Null checks before API calls
- Marshal.ReleaseComObject() for cleanup

---

## Learning Path Recommendation

### For Beginners:
1. Start with [Connect to SOLIDWORKS from C# Standalone](connection-setup/connect-csharp-standalone.md)
2. Try [Open and Save Documents](document-management/open-save-document.md)
3. Learn [Iterate Feature Tree](features/iterate-feature-tree.md)
4. Explore [Read and Write Custom Properties](document-management/get-set-custom-properties.md)

### For Document Automation:
1. [Open and Save Documents](document-management/open-save-document.md)
2. [Batch Export to STEP](document-management/batch-export-step.md)
3. [Batch Export Drawings to PDF](document-management/batch-export-pdf.md)
4. [Read and Write Custom Properties](document-management/get-set-custom-properties.md)

### For Assembly Analysis:
1. [Get All Assembly Components](assemblies/get-components.md)
2. [Navigate Assembly Tree](assemblies/navigate-assembly-tree.md)
3. [Batch Export Components](assemblies/batch-export-components.md)

### For Design Automation:
1. [Iterate Feature Tree](features/iterate-feature-tree.md)
2. [Read Extrude Parameters](features/read-extrude-parameters.md)
3. [Suppress/Unsuppress Features](features/suppress-unsuppress-feature.md)

### For Custom Tools (Add-ins):
1. [Basic Add-in Skeleton](add-ins/basic-addin-skeleton.md)

---

## API Reference Quick Links

### Top-Level Application (ISldWorks)
- `ActiveDoc` — Get current document
- `OpenDoc6()` — Open a file
- `GetCommandManager()` — For menu/toolbar commands (add-ins)
- `Visible` — Show/hide SOLIDWORKS window

### Document (IModelDoc2)
- `Save3()` — Save current file
- `SaveAs4()` — Save with new name/format
- `GetTitle()` — Get document name
- `GetType()` — Determine if Part, Assembly, or Drawing
- `FirstFeature()` — Get first feature
- `EditRebuild3()` — Force rebuild

### Features (IFeature)
- `GetTypeName2()` — Get feature type (Extrusion, Fillet, etc.)
- `GetDefinition()` — Get feature parameters
- `SetSuppressed()` — Hide/show feature
- `IsSuppressed()` — Check suppression status

### Assemblies (IAssemblyDoc)
- `GetComponents()` — Get component list
- `GetComponents(true)` — Top-level only
- `GetComponents(false)` — All components

### Custom Properties (ICustomPropertyManager)
- `Get4()` — Read property value
- `Set2()` — Write property value
- `GetPropertyNames2()` — List all properties
- `Delete()` — Remove property

### Drawings (IDrawingDoc)
- `GetCurrentSheet()` — Get active sheet
- `InsertNote()` — Add text annotation

---

## Common Use Cases & Recipes

| Use Case | Recipe |
|----------|--------|
| Batch convert drawings to PDF | [Batch Export Drawings to PDF](document-management/batch-export-pdf.md) |
| Export assembly BOMs | [Get All Assembly Components](assemblies/get-components.md) |
| Bulk export to STEP | [Batch Export to STEP](document-management/batch-export-step.md) |
| Modify part parameters | [Read Extrude Parameters](features/read-extrude-parameters.md) |
| Add manufacturing notes to drawings | [Insert Note Annotation](drawings/insert-note-annotation.md) |
| Analyze assembly structure | [Navigate Assembly Tree](assemblies/navigate-assembly-tree.md) |
| Manage revisions/properties | [Read and Write Custom Properties](document-management/get-set-custom-properties.md) |
| Create company add-in | [Basic Add-in Skeleton](add-ins/basic-addin-skeleton.md) |

---

## File Organization

```
phase-3-specialists/examples/outputs/
├── cookbook-index.md (this file)
├── missing-examples.md
├── connection-setup/
│   ├── connect-csharp-standalone.md
│   ├── connect-vba-macro.md
│   └── project-setup-dotnet.md
├── document-management/
│   ├── open-save-document.md
│   ├── batch-export-step.md
│   ├── batch-export-pdf.md
│   └── get-set-custom-properties.md
├── features/
│   ├── iterate-feature-tree.md
│   ├── read-extrude-parameters.md
│   └── suppress-unsuppress-feature.md
├── assemblies/
│   ├── get-components.md
│   ├── navigate-assembly-tree.md
│   └── batch-export-components.md
├── drawings/
│   └── insert-note-annotation.md
└── add-ins/
    └── basic-addin-skeleton.md
```

---

## Version History

- **1.0** (2026-03-26) — Initial release with 15 core recipes across 6 categories

---

## Contribution Guidelines

To add new recipes:
1. Use the standard template format
2. Include both explanation and working code
3. Add at least one C# example (VBA optional)
4. Document common pitfalls
5. Update this index
6. Follow naming: `recipe-name.md` (lowercase, hyphens)
