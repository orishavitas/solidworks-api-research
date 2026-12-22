# SOLIDWORKS API Knowledge Base

A research-grade reference for SOLIDWORKS API automation, covering C# and VBA development for standalone applications, add-ins, and batch processing workflows.

**Built from:** Phase 1 source acquisition, Phase 2 NotebookLM synthesis, Phase 3 specialist documentation
**Last Updated:** 2026-03-26
**Status:** Production-ready for research and development reference

---

## What Is This?

This knowledge base documents the SOLIDWORKS COM API — the programming interface that allows developers to automate, extend, and integrate SOLIDWORKS through C# and VBA code. Content covers:

- **16 core API interfaces** with signatures, examples, and cross-references
- **15 cookbook recipes** for the most common automation tasks
- **11 workflow guides** from simple batch scripts to advanced add-in architecture
- **Patterns, best practices, and anti-patterns** from real-world community experience

Content is synthesized from official developer documentation, CodeStack community examples, CADBooster tutorials, GitHub repositories, and Stack Overflow answers. Method-level accuracy is research-grade (~85% structure, ~60% detail); validate critical signatures against the official SOLIDWORKS API Help before production use.

---

## How to Use This Knowledge Base

### "I want to get started"
- Read [Getting Started](../getting-started.md) — covers setup, first automation, and learning path
- Run [Connect to SOLIDWORKS from C#](../cookbook/connection-setup/connect-csharp-standalone.md) as your first code

### "I want to do a specific task"
Use the quick lookup table below, or browse [cookbook/index.md](../cookbook/index.md)

### "I want to understand an API class"
Browse [api-reference/index.md](../api-reference/index.md) — organized by category with object hierarchy

### "I want to build a full workflow"
Browse [workflows/index.md](../workflows/index.md) — organized by complexity with decision guide

### "I want to avoid mistakes"
Read [patterns/anti-patterns.md](../patterns/anti-patterns.md) first — covers the 8 most damaging pitfalls

---

## Quick Task Lookup

| I want to... | Go here |
|---|---|
| Connect to SOLIDWORKS from C# | [connect-csharp-standalone.md](../cookbook/connection-setup/connect-csharp-standalone.md) |
| Write a VBA macro | [connect-vba-macro.md](../cookbook/connection-setup/connect-vba-macro.md) |
| Set up a .NET project | [project-setup-dotnet.md](../cookbook/connection-setup/project-setup-dotnet.md) |
| Open and save a document | [open-save-document.md](../cookbook/document-management/open-save-document.md) |
| Batch export drawings to PDF | [batch-export-pdf.md](../cookbook/document-management/batch-export-pdf.md) |
| Batch export parts to STEP | [batch-export-step.md](../cookbook/document-management/batch-export-step.md) |
| Read/write custom properties | [get-set-custom-properties.md](../cookbook/document-management/get-set-custom-properties.md) |
| Iterate the feature tree | [iterate-feature-tree.md](../cookbook/features/iterate-feature-tree.md) |
| Read extrude parameters | [read-extrude-parameters.md](../cookbook/features/read-extrude-parameters.md) |
| Suppress or unsuppress features | [suppress-unsuppress-feature.md](../cookbook/features/suppress-unsuppress-feature.md) |
| List assembly components | [get-components.md](../cookbook/assemblies/get-components.md) |
| Navigate the assembly tree | [navigate-assembly-tree.md](../cookbook/assemblies/navigate-assembly-tree.md) |
| Export all assembly parts | [batch-export-components.md](../cookbook/assemblies/batch-export-components.md) |
| Insert a note on a drawing | [insert-note-annotation.md](../cookbook/drawings/insert-note-annotation.md) |
| Build a SOLIDWORKS add-in | [basic-addin-skeleton.md](../cookbook/add-ins/basic-addin-skeleton.md) |
| Process 100+ files automatically | [batch-file-processor.md](../workflows/simple/batch-file-processor.md) |
| Build a professional add-in | [addin-development-workflow.md](../workflows/intermediate/addin-development-workflow.md) |

---

## Table of Contents

```
knowledge-base/
├── README.md              (this file)
├── index.md               Master index of all content
├── getting-started.md     Beginner's guide to SOLIDWORKS API
│
├── api-reference/
│   ├── index.md           API navigation + object hierarchy
│   ├── document-management/
│   │   ├── ISldWorks.md         Root application object
│   │   ├── IModelDoc2.md        Base document interface
│   │   ├── IPartDoc.md          Part documents
│   │   ├── IAssemblyDoc.md      Assembly documents
│   │   ├── IDrawingDoc.md       Drawing documents
│   │   └── IModelDocExtension.md  Extended operations
│   ├── features/
│   │   ├── IFeature.md          Feature tree navigation
│   │   ├── IFeatureManager.md   Feature tree management
│   │   ├── IExtrudeFeatureData2.md  Extrude parameters
│   │   └── ISketch.md           Sketch objects
│   ├── assemblies/
│   │   └── IComponent2.md       Assembly component
│   ├── add-ins/
│   │   ├── ISwAddin.md          Add-in lifecycle
│   │   ├── ICommandManager.md   Menus and toolbars
│   │   └── IPropertyManagerPage2.md  Custom UI panels
│   ├── custom-properties/
│   │   └── ICustomPropertyManager.md  Document metadata
│   └── edrawings/
│       └── EModelView.md        eDrawings viewer
│
├── cookbook/
│   ├── index.md           Recipe navigation + task lookup
│   ├── connection-setup/
│   │   ├── connect-csharp-standalone.md
│   │   ├── connect-vba-macro.md
│   │   └── project-setup-dotnet.md
│   ├── document-management/
│   │   ├── open-save-document.md
│   │   ├── batch-export-step.md
│   │   ├── batch-export-pdf.md
│   │   └── get-set-custom-properties.md
│   ├── features/
│   │   ├── iterate-feature-tree.md
│   │   ├── read-extrude-parameters.md
│   │   └── suppress-unsuppress-feature.md
│   ├── assemblies/
│   │   ├── get-components.md
│   │   ├── navigate-assembly-tree.md
│   │   └── batch-export-components.md
│   ├── drawings/
│   │   └── insert-note-annotation.md
│   └── add-ins/
│       └── basic-addin-skeleton.md
│
├── workflows/
│   ├── index.md           Workflow navigation + decision guide
│   ├── simple/
│   │   ├── batch-file-processor.md
│   │   ├── drawing-pdf-exporter.md
│   │   └── property-reader-writer.md
│   ├── intermediate/
│   │   ├── addin-development-workflow.md
│   │   ├── assembly-analysis-workflow.md
│   │   ├── erp-integration-pattern.md
│   │   ├── event-driven-automation.md
│   │   └── standalone-app-architecture.md
│   └── advanced/
│       ├── custom-macro-feature.md
│       ├── high-performance-geometry.md
│       └── multi-session-management.md
│
├── patterns/
│   ├── index.md
│   ├── best-practices.md
│   ├── anti-patterns.md
│   └── patterns-library.md
│
└── meta/
    ├── coverage-report.md
    ├── source-attribution.md
    └── gaps-and-next-steps.md
```

---

## Key Concepts

**ISldWorks** — The root application object. Every automation starts here.

**IModelDoc2** — The base document interface (part, assembly, or drawing). Cast to IPartDoc, IAssemblyDoc, or IDrawingDoc for type-specific operations.

**Development approaches:**
- **VBA macros** — fastest to write, runs inside SOLIDWORKS, no deployment needed
- **C# standalone** — runs as separate .exe, good for batch processing
- **C# add-in** — runs inside SOLIDWORKS, best for UI integration and geometry work

**Critical setup rules:**
- Always install SOLIDWORKS interop packages via NuGet (not from installation directory)
- Always set "Embed Interop Types" = False on every SOLIDWORKS reference
- Target .NET Framework 4.7.2+ (not .NET Core)

---

## Accuracy & Limitations

- **Architecture and object relationships:** High confidence (verified against multiple sources)
- **Common method signatures:** High confidence (confirmed via code examples)
- **Detail-level method parameters:** Medium confidence (some inferred; verify against official API Help)
- **IModelDocExtension, IFeatureManager:** Low confidence (stubs only; requires official docs)

See [meta/coverage-report.md](./coverage-report.md) for detailed confidence levels by class.

---

## Sources

Content synthesized from:
- CodeStack (codestack.net) — primary community reference
- CADBooster tutorials
- GitHub: xarial/codestack code examples
- SOLIDWORKS official developer portal
- Stack Overflow [solidworks-api] tag
- SOLIDWORKS user forums

See [meta/source-attribution.md](./source-attribution.md) for full attribution.
