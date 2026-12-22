# SOLIDWORKS API Research — Project Guide

## What This Is

A 4-phase research pipeline that builds a SOLIDWORKS API knowledge base from community sources (CodeStack, GitHub, Stack Overflow, CADBooster). The output is a navigable, cross-referenced reference for SOLIDWORKS API development in C# and VBA.

## Current Status

**SwClaudeReview batch material assignment (2026-11-02)** - `Batch Assign Materials` is deployed and loaded in SOLIDWORKS. It recursively discovers saved parts under the active assembly and subassemblies, including unloaded parts opened silently for inspection. It takes each configuration's `Material` custom property or matching drawing notes, resolves only installed `.sldmat` definitions, and shows a review table where unknowns can be entered manually or explicitly unchecked to skip. All selected rows validate before any material is applied. A normal Release rebuild passed with 0 warnings/0 errors, the live action displayed its expected no-document message, and 25 isolated smoke tests passed. Remaining live acceptance: a disposable saved assembly with nested components, a manually resolved unknown, and an approved skip.

**SwClaudeReview material assignment (2026-11-02)** - Source now adds an `Assign Material` task-pane action. It resolves a labeled text request or drawing-note callout against configured `.sldmat` databases, rejects ambiguous matches, requires explicit confirmation, applies the exact part material per active configuration, and synchronizes that configuration's `Material` custom property. A clean temporary Release build and 19 smoke tests passed; deployment and a live part/drawing test are pending because SOLIDWORKS is locking `bin\Release\SwClaudeReview.dll`.

**Phase 5 complete (2026-03-27)** — Knowledge base has 70+ documents. All critical stubs filled. All top-10 community-requested automations covered.

**SwClaudeReview local provider update (2026-10-29)** - The rebuilt add-in supports explicit local routing through Ollama: set `SW_AI_PROVIDER=ollama`, `OLLAMA_HOST=http://localhost:11434`, and `OLLAMA_MODEL=gemma3:4b`, then restart SOLIDWORKS. The local path needs no API key and has no automatic cloud fallback; the remaining gate is a live local review after reopening SOLIDWORKS.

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
