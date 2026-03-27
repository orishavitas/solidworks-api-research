# SOLIDWORKS API Research — Project Guide

## What This Is

A 4-phase research pipeline that builds a SOLIDWORKS API knowledge base from community sources (CodeStack, GitHub, Stack Overflow, CADBooster). The output is a navigable, cross-referenced reference for SOLIDWORKS API development in C# and VBA.

## Current Status

**Phase 5 complete (2026-03-27)** — Knowledge base has 70+ documents. All critical stubs filled. All top-10 community-requested automations covered.

### Knowledge Base Location

```
phase-4-integration/outputs/knowledge-base/
```

This is the primary deliverable. Do not look elsewhere for API documentation.

## Architecture

### Pipeline Phases

| Phase | Description | Config Location |
|---|---|---|
| Phase 1 | Web acquisition from community sources | `phase-1-acquisition/` |
| Phase 2 | NotebookLM synthesis | `phase-2-notebooklm/` |
| Phase 3 | Specialist agent passes (API ref, cookbook, workflows) | `phase-3-specialists/` |
| Phase 4 | Integration — final knowledge base assembly | `phase-4-integration/` |

### Knowledge Base Structure

```
api-reference/          # 25+ class references (see below)
cookbook/               # 23 step-by-step recipes
workflows/              # 11 multi-step workflow guides
patterns/               # patterns-library, best-practices, anti-patterns
meta/                   # coverage-report, gaps-and-next-steps
```

### Documented API Classes

**HIGH confidence (production-safe):**
- ISldWorks, IModelDoc2, IAssemblyDoc, IPartDoc
- IFeature, IExtrudeFeatureData2, ICustomPropertyManager
- IComponent2, ISwAddin

**MEDIUM confidence (validate signatures before production):**
- IModelDocExtension, IFeatureManager, IDrawingDoc, ISketch
- IMathUtility, IPropertyManagerPage2, ICommandManager
- DPartDocEvents, ISldWorksEvents
- IConfiguration, IConfigurationMgr
- IBody2/IFace2/IEdge (geometry-interfaces.md), EModelView

## Critical API Facts

- **All spatial values are in meters** — SOLIDWORKS internal unit. Multiply × 1000 for mm display.
- **"Embed Interop Types" = False** — must be set on ALL SolidWorks.Interop.* assembly references.
- **Cast all return values explicitly** — `(IModelDoc2)swApp.ActiveDoc`, `(IMathPoint)mu.CreatePoint(...)`.
- **IComponent2.GetModelDoc2() returns null** for lightweight/suppressed components — always null-check.
- **IPropertyManagerPage2 handler = separate [ComVisible] class** — not the add-in class.
- **IExtrudeFeatureData2 requires AccessSelections/ReleaseSelectionAccess** around parameter access.
- **GetComponents(true)** = top-level only; **GetComponents(false)** = all descendants flat.

## Gaps (Not Yet Documented)

See `phase-4-integration/outputs/knowledge-base/meta/gaps-and-next-steps.md` for full list.

Critical gaps:
- ISelectionMgr — selection management interface
- Sheet metal feature data APIs
- Full PDM Professional API reference (cookbook exists, full reference missing)
- Surface body manipulation (IBody2 trim/offset operations)

## Working With This Repo

When generating code examples, always:
1. Cast COM return values explicitly
2. Use meters for all spatial values
3. Null-check `GetModelDoc2()`, `GetTransform2()`, `ActiveDoc`
4. Reference the cookbook recipe first — most use cases are covered
