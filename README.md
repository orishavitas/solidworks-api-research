# SOLIDWORKS API Research

A structured knowledge base for SOLIDWORKS API development, built through a 4-phase research pipeline: source acquisition → NotebookLM synthesis → specialist documentation → integrated knowledge base.

**Status:** v1.0-baseline — production-ready for research and development reference

---

## Quick Start

**New to SOLIDWORKS API?** → [`phase-4-integration/outputs/knowledge-base/getting-started.md`](phase-4-integration/outputs/knowledge-base/getting-started.md)

**Looking for a specific API interface?** → [`phase-4-integration/outputs/knowledge-base/api-reference/index.md`](phase-4-integration/outputs/knowledge-base/api-reference/index.md)

**Need working code?** → [`phase-4-integration/outputs/knowledge-base/cookbook/index.md`](phase-4-integration/outputs/knowledge-base/cookbook/index.md)

**Building something real?** → [`phase-4-integration/outputs/knowledge-base/workflows/index.md`](phase-4-integration/outputs/knowledge-base/workflows/index.md)

---

## Knowledge Base Contents

The integrated knowledge base lives in `phase-4-integration/outputs/knowledge-base/`:

```
knowledge-base/
├── README.md               ← Start here (project overview, task lookup)
├── index.md                ← Master index of all 40+ documents
├── getting-started.md      ← Beginner's guide: setup, first code, learning paths
│
├── api-reference/          ← 16 interfaces documented
│   ├── index.md
│   ├── document-management/    ISldWorks, IModelDoc2, IPartDoc, IAssemblyDoc, IDrawingDoc, IModelDocExtension
│   ├── features/               IFeature, IFeatureManager, IExtrudeFeatureData2, ISketch
│   ├── assemblies/             IComponent2
│   ├── add-ins/                ISwAddin, ICommandManager, IPropertyManagerPage2
│   ├── custom-properties/      ICustomPropertyManager
│   └── edrawings/              EModelView
│
├── cookbook/               ← 14+ ready-to-run recipes (C# + VBA)
│   ├── index.md
│   ├── connection-setup/       Connect from C#, VBA; .NET project setup
│   ├── document-management/    Open/save, batch export STEP/PDF, custom properties
│   ├── features/               Iterate feature tree, read extrude params, suppress features
│   ├── assemblies/             Get components, navigate assembly tree, batch export
│   ├── drawings/               Insert notes/annotations
│   └── add-ins/                Basic add-in skeleton
│
├── workflows/              ← 11 end-to-end guides
│   ├── index.md
│   ├── simple/                 Batch file processor, PDF exporter, property reader-writer
│   ├── intermediate/           Add-in development, assembly analysis, ERP integration, event-driven, standalone app
│   └── advanced/               Custom macro features, high-performance geometry, multi-session management
│
├── patterns/               ← Reusable patterns, best practices, anti-patterns
│   ├── index.md
│   ├── patterns-library.md
│   ├── best-practices.md
│   └── anti-patterns.md
│
└── meta/                   ← Coverage analysis, gaps, source attribution
    ├── coverage-report.md
    ├── gaps-and-next-steps.md
    └── source-attribution.md
```

---

## Common Tasks

| I want to... | Go to |
|---|---|
| Connect C# to SOLIDWORKS | `cookbook/connection-setup/connect-csharp-standalone.md` |
| Read/write custom properties | `cookbook/document-management/get-set-custom-properties.md` |
| Export drawings to PDF | `cookbook/document-management/batch-export-pdf.md` |
| Export parts to STEP | `cookbook/document-management/batch-export-step.md` |
| Walk the feature tree | `cookbook/features/iterate-feature-tree.md` |
| Suppress/unsuppress features | `cookbook/features/suppress-unsuppress-feature.md` |
| List assembly components | `cookbook/assemblies/get-components.md` |
| Build a SOLIDWORKS add-in | `cookbook/add-ins/basic-addin-skeleton.md` |
| Understand the object model | `api-reference/index.md` |
| Choose VBA vs C# vs add-in | `getting-started.md` |

---

## Research Pipeline

This knowledge base was built through a structured 4-phase pipeline:

| Phase | Purpose | Output |
|---|---|---|
| [Phase 1](phase-1-acquisition/) | Source acquisition | ~25,000 words from 7 sources (CodeStack, GitHub, forums, official docs) |
| [Phase 2](phase-2-notebooklm/) | NotebookLM synthesis | 7 baseline summary documents |
| [Phase 3](phase-3-specialists/) | Specialist documentation | 16 API refs, 14 cookbook recipes, 11 workflow guides |
| [Phase 4](phase-4-integration/) | Integration & navigation | 56-file unified knowledge base |

**Sources acquired:** CodeStack, CADBooster, xarial/codestack (GitHub), SOLIDWORKS developer portal, Stack Overflow `[solidworks-api]`, SOLIDWORKS user forums

**Not acquired (require SOLIDWORKS license):** Official API Help (help.solidworks.com), full object model reference

---

## Key Facts for New Developers

- **458 interfaces** in the SOLIDWORKS API
- **5 development approaches:** VBA macros, C# add-ins, C# stand-alone apps, VSTA macros, scripts
- **Rule of thumb:** Start with VBA to validate logic → migrate to C# for production
- **Critical gotcha:** Always set `"Embed Interop Types" = False` for all SolidWorks interop references
- **Always read the "Remarks" section** of any API method before using it — edge cases documented there only
- **Feature data pattern:** `AccessSelections()` → read/modify → `ReleaseSelectionAccess()` — no exceptions

---

## Coverage

- **6/10** top community-requested automations fully covered
- **8 high-confidence** API classes (ISldWorks, IModelDoc2, IAssemblyDoc, IFeature, etc.)
- **2 stub classes** require official API Help: `IModelDocExtension` (300+ members), `IFeatureManager`
- Full details: [`phase-4-integration/outputs/knowledge-base/meta/coverage-report.md`](phase-4-integration/outputs/knowledge-base/meta/coverage-report.md)
