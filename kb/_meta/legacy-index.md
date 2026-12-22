# Master Index — SOLIDWORKS API Knowledge Base

**Last Updated:** 2026-03-26

---

## API Reference (16 classes)

### Document Management

| Class | Description | Status |
|---|---|---|
| [ISldWorks](../api-reference/document-management/ISldWorks.md) | Root application object; connection, document management, preferences | Complete |
| [IModelDoc2](../api-reference/document-management/IModelDoc2.md) | Base document interface; rebuild, save, feature access, custom properties | Complete |
| [IPartDoc](../api-reference/document-management/IPartDoc.md) | Part document specialization; body access | Basic |
| [IAssemblyDoc](../api-reference/document-management/IAssemblyDoc.md) | Assembly document; component access and navigation | Complete |
| [IDrawingDoc](../api-reference/document-management/IDrawingDoc.md) | Drawing document; sheets, views, annotations | Basic |
| [IModelDocExtension](../api-reference/document-management/IModelDocExtension.md) | Extended operations (300+ members); geometric analysis | Stub |

### Features

| Class | Description | Status |
|---|---|---|
| [IFeature](../api-reference/features/IFeature.md) | Feature tree node; tree navigation, type detection, definition access | Complete |
| [IFeatureManager](../api-reference/features/IFeatureManager.md) | Feature tree management and manipulation | Stub |
| [IExtrudeFeatureData2](../api-reference/features/IExtrudeFeatureData2.md) | Extrude feature parameters; depth, direction, draft | Complete |
| [ISketch](../api-reference/features/ISketch.md) | Sketch object; entities, edit mode | Basic |

### Add-ins

| Class | Description | Status |
|---|---|---|
| [ISwAddin](../api-reference/add-ins/ISwAddin.md) | Add-in lifecycle; ConnectToSW, DisconnectFromSW | Complete |
| [ICommandManager](../api-reference/add-ins/ICommandManager.md) | Menus, toolbars, command buttons | Basic |
| [IPropertyManagerPage2](../api-reference/add-ins/IPropertyManagerPage2.md) | Custom PropertyManager UI panels | Basic |

### Custom Properties

| Class | Description | Status |
|---|---|---|
| [ICustomPropertyManager](../api-reference/custom-properties/ICustomPropertyManager.md) | Document metadata; read, write, list, delete properties | Complete |

### Assemblies

| Class | Description | Status |
|---|---|---|
| [IComponent2](../api-reference/assemblies/IComponent2.md) | Assembly component; name, path, visibility, hierarchy, configuration | Complete |

### eDrawings

| Class | Description | Status |
|---|---|---|
| [EModelView](../api-reference/edrawings/EModelView.md) | eDrawings viewer control; open files, export PDF | Basic |

---

## Cookbook Recipes (15 recipes)

### Connection & Setup (3 recipes — Basic)

| Recipe | Language | Description |
|---|---|---|
| [Connect to SOLIDWORKS from C#](../cookbook/connection-setup/connect-csharp-standalone.md) | C# | ROT/Marshal patterns for standalone apps |
| [VBA Macro Entry Point](../cookbook/connection-setup/connect-vba-macro.md) | VBA | Standard macro template and entry point |
| [.NET Project Setup](../cookbook/connection-setup/project-setup-dotnet.md) | C# | NuGet references, project config, PIA setup |

### Document Management (4 recipes)

| Recipe | Difficulty | Language |
|---|---|---|
| [Open and Save Documents](../cookbook/document-management/open-save-document.md) | Basic | C# / VBA |
| [Read and Write Custom Properties](../cookbook/document-management/get-set-custom-properties.md) | Basic | C# / VBA |
| [Batch Export to STEP](../cookbook/document-management/batch-export-step.md) | Intermediate | C# |
| [Batch Export Drawings to PDF](../cookbook/document-management/batch-export-pdf.md) | Intermediate | C# |

### Features (3 recipes)

| Recipe | Difficulty | Language |
|---|---|---|
| [Iterate Feature Tree](../cookbook/features/iterate-feature-tree.md) | Basic | C# / VBA |
| [Suppress/Unsuppress Features](../cookbook/features/suppress-unsuppress-feature.md) | Basic | C# / VBA |
| [Read Extrude Parameters](../cookbook/features/read-extrude-parameters.md) | Intermediate | C# |

### Assemblies (3 recipes)

| Recipe | Difficulty | Language |
|---|---|---|
| [Get All Assembly Components](../cookbook/assemblies/get-components.md) | Basic | C# / VBA |
| [Navigate Assembly Tree](../cookbook/assemblies/navigate-assembly-tree.md) | Intermediate | C# |
| [Batch Export Components](../cookbook/assemblies/batch-export-components.md) | Intermediate | C# |

### Drawings (1 recipe)

| Recipe | Difficulty | Language |
|---|---|---|
| [Insert Note Annotation](../cookbook/drawings/insert-note-annotation.md) | Intermediate | C# |

### Add-ins (1 recipe)

| Recipe | Difficulty | Language |
|---|---|---|
| [Basic Add-in Skeleton](../cookbook/add-ins/basic-addin-skeleton.md) | Intermediate | C# |

---

## Workflow Guides (11 guides)

### Simple Workflows

| Workflow | Time | Use Case |
|---|---|---|
| [Batch File Processor](../workflows/simple/batch-file-processor.md) | 2-3 hrs | Process many files with the same operation |
| [Drawing-to-PDF Exporter](../workflows/simple/drawing-pdf-exporter.md) | 2-3 hrs | Batch convert drawings to PDF |
| [Property Reader-Writer](../workflows/simple/property-reader-writer.md) | 1-2 hrs | Read, write, validate custom properties at scale |

### Intermediate Workflows

| Workflow | Time | Use Case |
|---|---|---|
| [Add-in Development](../workflows/intermediate/addin-development-workflow.md) | 10-15 hrs | Build custom tools inside SOLIDWORKS |
| [Assembly Analysis](../workflows/intermediate/assembly-analysis-workflow.md) | 6-10 hrs | Component traversal, BOM extraction, structural analysis |
| [ERP Integration Pattern](../workflows/intermediate/erp-integration-pattern.md) | 8-12 hrs | Sync SOLIDWORKS properties with ERP/PLM systems |
| [Event-Driven Automation](../workflows/intermediate/event-driven-automation.md) | 6-8 hrs | React to document open/save/close events |
| [Standalone App Architecture](../workflows/intermediate/standalone-app-architecture.md) | 8-12 hrs | Full standalone application structure |

### Advanced Workflows

| Workflow | Time | Use Case |
|---|---|---|
| [Custom Macro Feature](../workflows/advanced/custom-macro-feature.md) | 16-24 hrs | Native-looking parametric features in Feature Manager |
| [High-Performance Geometry](../workflows/advanced/high-performance-geometry.md) | 20-30 hrs | Face indexing, heat mapping, topology analysis |
| [Multi-Session Management](../workflows/advanced/multi-session-management.md) | 12-18 hrs | Coordinate multiple SOLIDWORKS instances in parallel |

---

## Patterns

| Document | Description |
|---|---|
| [Patterns Library](../patterns/patterns-library.md) | Code snippets for 10+ common patterns (connection, iteration, error handling, performance) |
| [Best Practices](../patterns/best-practices.md) | Consolidated best practices organized by topic |
| [Anti-Patterns](../patterns/anti-patterns.md) | 18 documented anti-patterns with fixes |

---

## Meta

| Document | Description |
|---|---|
| [Coverage Report](./coverage-report.md) | Accuracy levels, gaps, and confidence by class |
| [Source Attribution](./source-attribution.md) | All content sources and license information |
| [Gaps and Next Steps](./gaps-and-next-steps.md) | Missing content, planned additions, Phase 5 priorities |

---

## Cross-Reference: API Classes by Recipe

| API Class | Cookbook Recipes |
|---|---|
| ISldWorks | [connect-csharp-standalone](../cookbook/connection-setup/connect-csharp-standalone.md), [open-save-document](../cookbook/document-management/open-save-document.md), [batch-export-step](../cookbook/document-management/batch-export-step.md), [batch-export-pdf](../cookbook/document-management/batch-export-pdf.md) |
| IModelDoc2 | [open-save-document](../cookbook/document-management/open-save-document.md), [get-set-custom-properties](../cookbook/document-management/get-set-custom-properties.md), [iterate-feature-tree](../cookbook/features/iterate-feature-tree.md) |
| IAssemblyDoc | [get-components](../cookbook/assemblies/get-components.md), [navigate-assembly-tree](../cookbook/assemblies/navigate-assembly-tree.md), [batch-export-components](../cookbook/assemblies/batch-export-components.md) |
| IComponent2 | [get-components](../cookbook/assemblies/get-components.md), [navigate-assembly-tree](../cookbook/assemblies/navigate-assembly-tree.md), [batch-export-components](../cookbook/assemblies/batch-export-components.md) |
| IFeature | [iterate-feature-tree](../cookbook/features/iterate-feature-tree.md), [suppress-unsuppress-feature](../cookbook/features/suppress-unsuppress-feature.md), [read-extrude-parameters](../cookbook/features/read-extrude-parameters.md) |
| IExtrudeFeatureData2 | [read-extrude-parameters](../cookbook/features/read-extrude-parameters.md) |
| ICustomPropertyManager | [get-set-custom-properties](../cookbook/document-management/get-set-custom-properties.md) |
| IDrawingDoc | [batch-export-pdf](../cookbook/document-management/batch-export-pdf.md), [insert-note-annotation](../cookbook/drawings/insert-note-annotation.md) |
| ISwAddin | [basic-addin-skeleton](../cookbook/add-ins/basic-addin-skeleton.md) |
| ICommandManager | [basic-addin-skeleton](../cookbook/add-ins/basic-addin-skeleton.md) |

---

## Cross-Reference: Recipes by Workflow

| Workflow | Related Recipes |
|---|---|
| [Batch File Processor](../workflows/simple/batch-file-processor.md) | [connect-csharp-standalone](../cookbook/connection-setup/connect-csharp-standalone.md), [open-save-document](../cookbook/document-management/open-save-document.md) |
| [Drawing-to-PDF Exporter](../workflows/simple/drawing-pdf-exporter.md) | [batch-export-pdf](../cookbook/document-management/batch-export-pdf.md), [open-save-document](../cookbook/document-management/open-save-document.md) |
| [Property Reader-Writer](../workflows/simple/property-reader-writer.md) | [get-set-custom-properties](../cookbook/document-management/get-set-custom-properties.md) |
| [Assembly Analysis](../workflows/intermediate/assembly-analysis-workflow.md) | [get-components](../cookbook/assemblies/get-components.md), [navigate-assembly-tree](../cookbook/assemblies/navigate-assembly-tree.md) |
| [Add-in Development](../workflows/intermediate/addin-development-workflow.md) | [basic-addin-skeleton](../cookbook/add-ins/basic-addin-skeleton.md) |
| [ERP Integration Pattern](../workflows/intermediate/erp-integration-pattern.md) | [get-set-custom-properties](../cookbook/document-management/get-set-custom-properties.md), [batch-export-step](../cookbook/document-management/batch-export-step.md) |
