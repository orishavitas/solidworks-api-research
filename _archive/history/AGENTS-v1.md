# SOLIDWORKS API Research — Project Guide

## What This Is

A 4-phase research pipeline that builds a SOLIDWORKS API knowledge base from community sources (CodeStack, GitHub, Stack Overflow, CADBooster). The output is a navigable, cross-referenced reference for SOLIDWORKS API development in C# and VBA.

## Current Status

**Phase 5 complete (2026-03-27)** — Knowledge base has 70+ documents. All critical stubs filled. All top-10 community-requested automations covered.

**SwClaudeReview active plugin expansion (2026-05-07)** - The SOLIDWORKS COM add-in now has review, QC checklist, connection analysis, full report, selection review, export data, property assistant, spec-sheet draft generation, Ask Claude, Reset Claude, per-model memory, and local smoke tests. The Release DLL was rebuilt into `solidworks-plugin/SwClaudeReview/bin/Release/SwClaudeReview.dll`; existing COM registration points to that DLL. Remaining live gates are SOLIDWORKS UI retests, especially `Generate Spec Sheet` after reopening SOLIDWORKS.

**AI usage optimization status (2026-05-07)** - Current Claude calls use a local estimate only: `ceil(serializedPayload.Length / 4.0) + max_tokens`, tracked by a 10,000 estimated-token/minute governor. The plugin does not yet parse Anthropic `usage` or write per-call usage logs. Prompt caching and local Gemma 4 routing are design decisions only; implementation is pending.

**SwClaudeReview local provider update (2026-10-29)** - The Release DLL now supports explicit local routing: `SW_AI_PROVIDER=ollama` sends every AI review action to `OLLAMA_HOST` (default `http://localhost:11434`) using `OLLAMA_MODEL` (default `gemma3:4b`). It sends model text and Full Report screenshots locally, needs no API key, and has no automatic cloud fallback. Any other setting retains the Anthropic route. Anthropic usage logging is already implemented. The normal Release DLL rebuilt successfully while SOLIDWORKS was closed; remaining gate is a live local review after reopening SOLIDWORKS.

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
- **Claude token accounting is estimated, not actual** - `ClaudeClient` currently records `ceil(request JSON chars / 4) + max_tokens`; add actual `usage` parsing before trusting cost reports.
- **Prompt caching should cache stable prefixes only** - cache system/model-context blocks, not volatile user questions, screenshots, recent answer text, or timestamps.
- **Local model path should be provider-based** - use a provider abstraction and config file before adding Gemma 4/Ollama/llama.cpp so Claude remains the fallback for critical design review.

## SwClaudeReview Next Steps

1. Reopen SOLIDWORKS so it loads the rebuilt Release DLL, then test `Generate Spec Sheet` on a saved part and a saved assembly.
2. If spec-sheet generation still fails, capture the exact new error; next suspect is SOLIDWORKS rejecting the chosen `.slddrt` inside `IDrawingDoc.SetupSheet5`, not path discovery.
3. Implement per-call AI usage logging: parse Anthropic `usage`, log local estimate vs actual usage to `SwClaudeReviewExports\<model>\ai_usage.jsonl`, and surface last-call tokens in the task pane.
4. Add provider abstraction for local Gemma 4 E4B via llama.cpp/Ollama-compatible local endpoint, with Claude as fallback for final reports and critical review.
5. Add prompt caching only after actual usage logging exists, so cache writes/reads are verified instead of assumed.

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
