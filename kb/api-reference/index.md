---
title: "API Reference — Navigation"
type: api-card
layer: B
tasks: [index, api-reference, api-card]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# API Reference — Navigation

**16 classes documented** | Synthesized from Phase 2 NotebookLM baseline summaries
**Last Updated:** 2026-03-26

---

## Object Hierarchy

```
ISldWorks  (Application root)
├── IModelDoc2  (Document base — all open documents)
│   ├── IPartDoc          (cast from IModelDoc2 for .SLDPRT)
│   ├── IAssemblyDoc      (cast from IModelDoc2 for .SLDASM)
│   │   └── IComponent2   (each component instance within the assembly)
│   ├── IDrawingDoc       (cast from IModelDoc2 for .SLDDRW)
│   └── IModelDocExtension  (accessed via IModelDoc2.Extension)
│
├── Features
│   ├── IFeatureManager   (IModelDoc2.FeatureManager)
│   └── IFeature          (IModelDoc2.FirstFeature() → GetNextFeature())
│       ├── IExtrudeFeatureData2   (IFeature.GetDefinition() for extrude type)
│       └── ISketch                (IFeature.GetDefinition() for sketch type)
│
├── ICustomPropertyManager  (IModelDoc2.Extension.CustomPropertyManager)
│
└── Add-in Integration
    ├── ISwAddin          (implemented by your add-in DLL)
    ├── ICommandManager   (ISldWorks.GetCommandManager())
    └── IPropertyManagerPage2  (ISldWorks.CreatePropertyManagerPage())

eDrawings (separate API — no ISldWorks dependency)
└── EModelView  (WinForms/WPF control)
```

---

## Document Management (6 classes)

| Class | One-Line Description | Confidence |
|---|---|---|
| [ISldWorks](./document-management/ISldWorks.md) | Root application object; your entry point to everything | High |
| [IModelDoc2](./document-management/IModelDoc2.md) | Base document interface for all open files | High |
| [IPartDoc](./document-management/IPartDoc.md) | Part-specific operations; body access | Medium |
| [IAssemblyDoc](./document-management/IAssemblyDoc.md) | Assembly operations; component navigation | High |
| [IDrawingDoc](./document-management/IDrawingDoc.md) | Drawing operations; sheets, views, annotations | Medium |
| [IModelDocExtension](./document-management/IModelDocExtension.md) | 300+ extended operations; geometric analysis (stub) | Low |

**How to get a document:**
```csharp
IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;   // currently active document
// or
IModelDoc2 swDoc = swApp.OpenDoc6(path, docType, options, "", ref errors, ref warnings);
```

**How to cast to specific type:**
```csharp
if (swDoc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY)
{
    IAssemblyDoc asmDoc = (IAssemblyDoc)swDoc;
}
```

---

## Features (4 classes)

| Class | One-Line Description | Confidence |
|---|---|---|
| [IFeature](./features/IFeature.md) | Single node in Feature Manager tree; navigation and type detection | High |
| [IFeatureManager](./features/IFeatureManager.md) | Tree-level operations; create/delete features (stub — no detail from baseline) | Low |
| [IExtrudeFeatureData2](./features/IExtrudeFeatureData2.md) | Parameter data for Boss-Extrude features; depth, direction, symmetry | High |
| [ISketch](./features/ISketch.md) | Sketch feature; entity access, edit mode | Medium |

**Feature tree traversal pattern:**
```csharp
IFeature swFeat = swDoc.FirstFeature();
while (swFeat != null)
{
    string featType = swFeat.GetTypeName2();
    // process feature...
    swFeat = swFeat.GetNextFeature();
}
```

**Feature data access pattern (critical — requires AccessSelections):**
```csharp
var featData = feat.GetDefinition() as IExtrudeFeatureData2;
if (featData != null)
{
    featData.AccessSelections(swDoc, null);   // required
    try   { double depth = featData.GetDepth(true); }
    finally { featData.ReleaseSelectionAccess(); }   // required
}
```

---

## Assemblies (1 class)

| Class | One-Line Description | Confidence |
|---|---|---|
| [IComponent2](./assemblies/IComponent2.md) | A single component instance within an assembly | High |

**Get all top-level components:**
```csharp
IAssemblyDoc asmDoc = (IAssemblyDoc)swDoc;
object[] comps = (object[])asmDoc.GetComponents(false);  // false = top-level only
```

---

## Add-ins (3 classes)

| Class | One-Line Description | Confidence |
|---|---|---|
| [ISwAddin](./add-ins/ISwAddin.md) | Interface your add-in must implement; ConnectToSW / DisconnectFromSW | High |
| [ICommandManager](./add-ins/ICommandManager.md) | Register menus, toolbars, and command buttons | Medium |
| [IPropertyManagerPage2](./add-ins/IPropertyManagerPage2.md) | Create custom UI panels in the PropertyManager pane | Medium |

---

## Custom Properties (1 class)

| Class | One-Line Description | Confidence |
|---|---|---|
| [ICustomPropertyManager](./custom-properties/ICustomPropertyManager.md) | Read, write, list, and delete document custom properties | High |

**Access pattern:**
```csharp
ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];  // "" = general properties
```

---

## eDrawings (1 class)

| Class | One-Line Description | Confidence |
|---|---|---|
| [EModelView](./edrawings/EModelView.md) | WinForms/WPF control for viewing SOLIDWORKS files without a license | Medium |

---

## Quick Navigation by Use Case

### Batch Document Processing
- [ISldWorks](./document-management/ISldWorks.md) — open/close documents
- [IModelDoc2](./document-management/IModelDoc2.md) — document operations
- [ICustomPropertyManager](./custom-properties/ICustomPropertyManager.md) — update metadata

### Assembly Automation
- [IAssemblyDoc](./document-management/IAssemblyDoc.md) — access assembly
- [IComponent2](./assemblies/IComponent2.md) — manipulate components

### Feature and Design Automation
- [IFeature](./features/IFeature.md) — feature tree iteration
- [IExtrudeFeatureData2](./features/IExtrudeFeatureData2.md) — extrude parameters
- [ISketch](./features/ISketch.md) — sketch manipulation

### Drawing Automation
- [IDrawingDoc](./document-management/IDrawingDoc.md) — create/modify drawings
- [EModelView](./edrawings/EModelView.md) — batch PDF export (no license)

### Custom Add-in Development
- [ISwAddin](./add-ins/ISwAddin.md) — implement lifecycle
- [IPropertyManagerPage2](./add-ins/IPropertyManagerPage2.md) — custom UI panels
- [ICommandManager](./add-ins/ICommandManager.md) — menu/toolbar integration

---

## Confidence Levels Explained

| Level | Meaning |
|---|---|
| **Complete / High** | Core methods documented with working examples; verified against multiple sources |
| **Basic / Medium** | Primary operations documented; some details missing or inferred |
| **Stub / Low** | Class documented but method detail lacking; requires official API reference |

For stubs, consult: help.solidworks.com or CodeStack (codestack.net).
