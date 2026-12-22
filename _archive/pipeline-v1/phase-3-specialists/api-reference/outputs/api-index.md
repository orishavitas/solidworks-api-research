# SOLIDWORKS API Reference Index

**Generated from:** Phase 2 NotebookLM Baseline Summaries
**Last Updated:** 2026-03-26
**Status:** Research Documentation (In-Process)

---

## Alphabetical Index

### A

- **[IAssemblyDoc](./document-management/IAssemblyDoc.md)** — Specialized document interface for assembly files (.SLDASM); provides component manipulation and assembly tree navigation

### C

- **[ICommandManager](./add-ins/ICommandManager.md)** — Programmatic control over SOLIDWORKS menus, toolbars, and command buttons for add-in UI integration
- **[IComponent2](./assemblies/IComponent2.md)** — Represents a single component (part instance) within an assembly; provides access to component properties and manipulation

### D

- **[IDrawingDoc](./document-management/IDrawingDoc.md)** — Specialized document interface for drawing files (.SLDDRW); provides drawing creation, annotation management, and view handling

### E

- **[EModelView](./edrawings/EModelView.md)** — Main interface for eDrawings viewer control; enables file viewing, PDF export, and markup collection without full SOLIDWORKS license
- **[IExtrudeFeatureData2](./features/IExtrudeFeatureData2.md)** — Parameter data for extrude features; accessed through IFeature.GetDefinition() when feature type is "Extrude"

### F

- **[IFeature](./features/IFeature.md)** — Represents a single feature in the Feature Manager tree; provides tree navigation (first → next pattern) and feature-specific data access

- **[IFeatureManager](./features/IFeatureManager.md)** — Provides programmatic access to Feature Manager design tree and feature manipulation operations

### I

### M

- **[IModelDoc2](./document-management/IModelDoc2.md)** — Document-level object representing an open SOLIDWORKS document; governs rebuilds, custom properties, configurations, and Feature Manager access

- **[IModelDocExtension](./document-management/IModelDocExtension.md)** — Extends IModelDoc2 with 300+ additional members for advanced geometric analysis, face indexing, and heat mapping

### P

- **[IPropertyManagerPage2](./add-ins/IPropertyManagerPage2.md)** — Interface for creating custom UI panels in the SOLIDWORKS PropertyManager pane; enables native-looking add-in UIs with controls like text boxes and buttons

### S

- **[ISketch](./features/ISketch.md)** — Represents a sketch feature in the Feature Manager tree; provides access to sketch entities (points, lines, arcs, circles) and relations

- **[ISldWorks](./document-management/ISldWorks.md)** — Root application object representing the SOLIDWORKS application; provides application-level functionality like document management and add-in control

- **[ISwAddin](./add-ins/ISwAddin.md)** — Core interface that all SOLIDWORKS add-ins must implement; defines ConnectToSW() and DisconnectFromSW() lifecycle hooks for COM DLL add-ins

### C (continued)

- **[ICustomPropertyManager](./custom-properties/ICustomPropertyManager.md)** — Programmatic access to custom document properties and metadata; essential for metadata automation, title block updates, and ERP/PLM integration

---

## Index by Category

### Document Management (6 classes)
1. [ISldWorks](./document-management/ISldWorks.md)
2. [IModelDoc2](./document-management/IModelDoc2.md)
3. [IPartDoc](./document-management/IPartDoc.md)
4. [IAssemblyDoc](./document-management/IAssemblyDoc.md)
5. [IDrawingDoc](./document-management/IDrawingDoc.md)
6. [IModelDocExtension](./document-management/IModelDocExtension.md)

### Features (4 classes)
1. [IFeature](./features/IFeature.md)
2. [IExtrudeFeatureData2](./features/IExtrudeFeatureData2.md)
3. [ISketch](./features/ISketch.md)
4. [IFeatureManager](./features/IFeatureManager.md)

### Add-ins (3 classes)
1. [ISwAddin](./add-ins/ISwAddin.md)
2. [IPropertyManagerPage2](./add-ins/IPropertyManagerPage2.md)
3. [ICommandManager](./add-ins/ICommandManager.md)

### Custom Properties (1 class)
1. [ICustomPropertyManager](./custom-properties/ICustomPropertyManager.md)

### Assemblies (1 class)
1. [IComponent2](./assemblies/IComponent2.md)

### eDrawings (1 class)
1. [EModelView](./edrawings/EModelView.md)

---

## Class Hierarchy

```
ISldWorks (Application)
├── IModelDoc2 (Document Base)
│   ├── IPartDoc (inherits)
│   ├── IAssemblyDoc (inherits)
│   │   └── IComponent2 (components within)
│   ├── IDrawingDoc (inherits)
│   └── IModelDocExtension (extension)
├── Features & Feature Manager
│   ├── IFeature (tree navigation)
│   ├── IFeatureManager (tree management)
│   ├── IExtrudeFeatureData2 (feature-specific data)
│   └── ISketch (sketch feature data)
├── Custom Properties
│   └── ICustomPropertyManager
├── Add-ins
│   ├── ISwAddin (lifecycle)
│   ├── IPropertyManagerPage2 (UI)
│   └── ICommandManager (menus/toolbars)
└── eDrawings (separate API)
    └── EModelView (viewer control)
```

---

## Quick Navigation by Use Case

### Batch Document Processing
- [ISldWorks](./document-management/ISldWorks.md) — Open/close documents
- [IModelDoc2](./document-management/IModelDoc2.md) — Document operations
- [ICustomPropertyManager](./custom-properties/ICustomPropertyManager.md) — Update metadata

### Assembly Automation
- [IAssemblyDoc](./document-management/IAssemblyDoc.md) — Access assembly
- [IComponent2](./assemblies/IComponent2.md) — Manipulate components

### Feature & Design Automation
- [IFeature](./features/IFeature.md) — Feature tree iteration
- [IExtrudeFeatureData2](./features/IExtrudeFeatureData2.md) — Extrude parameters
- [ISketch](./features/ISketch.md) — Sketch manipulation

### Drawing Automation
- [IDrawingDoc](./document-management/IDrawingDoc.md) — Create/modify drawings
- [EModelView](./edrawings/EModelView.md) — Batch PDF export

### Custom Add-in Development
- [ISwAddin](./add-ins/ISwAddin.md) — Implement lifecycle
- [IPropertyManagerPage2](./add-ins/IPropertyManagerPage2.md) — Custom UI
- [ICommandManager](./add-ins/ICommandManager.md) — Menu integration

### Advanced Document Operations
- [IModelDocExtension](./document-management/IModelDocExtension.md) — Extended features

---

## Completeness Notes

- **16 core classes documented** from Phase 2 baseline summaries
- **All major document types** covered (Part, Assembly, Drawing)
- **Feature access patterns** fully documented
- **Add-in development lifecycle** fully covered
- **eDrawings viewer** documented
- Some class details marked as "(not documented in baseline — requires official API reference)" — see individual page Important Notes sections

See [coverage-report.md](./coverage-report.md) for detailed documentation status.
