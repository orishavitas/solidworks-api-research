# SOLIDWORKS API Research — Project Guide

## What This Is

A 4-phase research pipeline that builds a SOLIDWORKS API knowledge base from community sources (CodeStack, GitHub, Stack Overflow, CADBooster). The output is a navigable, cross-referenced reference for SOLIDWORKS API development in C# and VBA.

## Current Status

**Phase 5 complete (2026-03-27)** — Knowledge base has 70+ documents. All critical stubs filled. All top-10 community-requested automations covered.

**SwClaudeReview Phase 1 mostly complete (2026-05-05)** — The SOLIDWORKS COM add-in scaffold builds, registers, and loads/unloads successfully in local SOLIDWORKS automation. Remaining Phase 1 gate item is human visual confirmation that the `Claude Review` task pane renders the `Review Active Model` button and output box in the SOLIDWORKS UI.

### Knowledge Base Location

```
phase-4-integration/outputs/knowledge-base/
```

This is the primary deliverable. Do not look elsewhere for API documentation.

### Active Plugin Location

```
solidworks-plugin/SwClaudeReview/
```

Use `solidworks-plugin/PLAN.md`, `solidworks-plugin/TASKS.md`, `CODEX_HANDOFF.md`, `CODEX_solidworks_API.md`, and `solidworks-api-research-2.md` as the governing sources for the plugin work.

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
- **Local plugin build uses installed SOLIDWORKS interop `29.5.1.1`** — NuGet did not provide requested `SolidWorks.Interop.* 30.4.0`; the project references `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist\SolidWorks.Interop.*.dll`.
- **Installed SOLIDWORKS exposes task-pane creation on `ISldWorks`** — use `_swApp.CreateTaskpaneView2("", "Claude Review")` plus `ITaskpaneView.DisplayWindowFromHandle(...)`; do not move it back to `ICommandManager` for this workstation.
- **Cast all return values explicitly** — `(IModelDoc2)swApp.ActiveDoc`, `(IMathPoint)mu.CreatePoint(...)`.
- **IComponent2.GetModelDoc2() returns null** for lightweight/suppressed components — always null-check.
- **IPropertyManagerPage2 handler = separate [ComVisible] class** — not the add-in class.
- **IExtrudeFeatureData2 requires AccessSelections/ReleaseSelectionAccess** around parameter access.
- **GetComponents(true)** = top-level only; **GetComponents(false)** = all descendants flat.

## SwClaudeReview Next Steps

1. Manually confirm the Phase 1 task pane renders in SOLIDWORKS.
2. If visual confirmation passes, mark the Phase 1 gate complete in `solidworks-plugin/TASKS.md`, `TODO.md`, and `CHANGELOG.md`.
3. Start Phase 2 by implementing `solidworks-plugin/SwClaudeReview/src/ModelExtractor.cs` with `ModelSummary`, `ComponentSummary`, `MassSummary`, and `BoundingBoxSummary`.
4. Wire the Phase 2 review button to extract and `Debug.Print` serialized model summaries only; do not start Claude API work until Phase 2 gates pass.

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

## graphify

This project has a graphify knowledge graph at graphify-out/.

Rules:
- Before answering architecture or codebase questions, read graphify-out/GRAPH_REPORT.md for god nodes and community structure
- If graphify-out/wiki/index.md exists, navigate it instead of reading raw files
- After modifying code files in this session, run `graphify update .` to keep the graph current (AST-only, no API cost)
