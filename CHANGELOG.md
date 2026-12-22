# Changelog

## 2026-12-22 - Engineer method before API lookup

- Added `_shared/engineer-method.md`: size the job, collect preliminary data (sketches, references, interfaces, sizes, process), decide the model, then name a recipe per step. Added `_templates/brief.md`; stages 01-03, `rules.md` and `AGENTS.md` now require it.
- First verified card: `kb/verified/centre-rectangle-extrude.md`, from the measured first-live-test run. Added `kb/cookbook/features/dimensioned-block.md` (compiles against interop 29.5.1.1, not yet run in SolidWorks).
- Corrected the `FeatureExtrusion3` card: `StartOffset` is a double, `Flip` is for cuts only, `Dir` reverses the extrusion.

## 2026-12-22 - SwClaudeReview add-in retired

- Ori retired the SwClaudeReview add-in: Claude Code driving the running SolidWorks through `stages/` and the solidworks-api-driver skill replaces it. Its tracked source, tests, docs and `docs/plugin ref docs/` moved to `_archive/addin-swclaudereview/`; the code stays as layer C evidence of calls that compile against interop 29.5.
- Untracked build output (`solidworks-plugin/**/bin`, `obj`) was left where it is, so the registered DLL still loads until it is unregistered: untick Claude Review in SolidWorks Tools > Add-ins, then run (admin) `RegAsm.exe /u /codebase solidworks-plugin\SwClaudeReview\bin\Release\SwClaudeReview.dll`; after that the leftover `solidworks-plugin/` folder can be deleted.

## 2026-12-22 - ICM restructure (branch icm-restructure)

- Restructured the repo with the Interpretable Context Methodology (Van Clief & McDermott, arXiv:2603.16021) after the SolidWorks bible review. Entry is now `AGENTS.md` (`CLAUDE.md` is the one-line pointer `@AGENTS.md`); the job pipeline is `stages/01_brief` to `05_promote`; the knowledge base moved from `phase-4-integration/outputs/knowledge-base/` to `kb/` with its own router; factory files live in `_shared/`, starters in `_templates/`, scripts in `_tools/`.
- Archived the finished v1 research pipeline (phases 1-4, scripts, v1 docs, agentos.json) to `_archive/pipeline-v1/`, including the 60 phase-3 files that duplicated the KB byte for byte. Archived `phase 1/` (older plugin snapshot), handoffs, session notes, the v1 AGENTS.md and CLAUDE.md, and the role stubs.
- Untracked generated files, build output and run debris (graphify-out, bin/obj, DLL/PDB/EXE, logs, tmp, test-output-*, .superpowers, .playwright-mcp); they remain on disk and are now gitignored.
- Fixed the 4 broken KB links and relinked the moved KB index pages. Full old-to-new map with ICM roles and referrers: `_meta/icm-migration-map.csv`.
- Held: `solidworks-plugin/` keeps its name and `docs/plugin ref docs/` stays in place, because the add-in hard-codes the sheet-format path and is registered from its current folder. Both move together with a rebuild, re-registration and the smoke tests.

## 2026-11-02 - SwClaudeReview Batch Material Assignment

- Added `Batch Assign Materials`, a recursive assembly/subassembly part scan with saved-part opening, unique part/configuration de-duplication, configuration custom-property and matching drawing-note sources, and exact installed-database resolution.
- The review dialog supports editable requests, explicit Resolve Entries, per-row apply/skip approval, all-selected-row validation before the first write, and a final assignment confirmation. Assignment uses each component's referenced configuration rather than whichever configuration happens to be active in its document. Suppressed, virtual, missing, and non-part components remain skipped.
- Added five red-first smoke tests for de-duplication, manual material resolution, approved skips, all-or-nothing selected-row validation, review refresh, and preserving an explicitly approved skip during refresh. A normal Release rebuild deployed the DLL with 0 warnings/0 errors; SOLIDWORKS registered and loaded the add-in, and the live command returned its expected no-active-document message. All 25 isolated smoke tests passed. A disposable model acceptance run remains pending.

## 2026-11-02 - SwClaudeReview Material Assignment

- Added `Assign Material` to the task pane. It accepts a typed material request or drawing-note text, scans configured `.sldmat` XML databases, normalizes punctuation/case, refuses ambiguous or unknown matches, and presents the exact target/database/material for confirmation.
- Applying uses `IPartDoc.SetMaterialPropertyName2` for the active configuration, reads it back for confirmation, forces a rebuild, and synchronizes the configuration-level `Material` custom property used by exports.
- Added 4 red-first smoke tests for normalized text, ambiguity refusal, drawing callouts, and material-database XML reading. A clean temporary Release build passed with 0 warnings/0 errors and all 19 smoke tests passed. `python -m graphify update .` rebuilt the graph to 5,625 nodes, 6,084 edges, and 452 communities. Deployment is blocked while SOLIDWORKS holds `bin\Release\SwClaudeReview.dll`.

## 2026-10-29 - Local Ollama Provider

- Added `OllamaChat.cs` and an explicit `SW_AI_PROVIDER=ollama` branch in `ClaudeClient`. The selected local route posts text and optional screenshots to `OLLAMA_HOST` + `/api/chat` using `OLLAMA_MODEL`; defaults are `http://localhost:11434` and `gemma3:4b`. Other settings preserve the existing Anthropic route, with no automatic cloud fallback.
- Updated the task-pane wording to Ask AI / Reset AI. Added request/response smoke coverage for the Ollama contract; the tests failed first while the adapter was absent, then all 15 tests passed after implementation.
- Verification: `gemma3:4b` is installed in the local container; a local `/api/chat` request returned `Local provider healthy.`; normal Release build passed and updated `solidworks-plugin/SwClaudeReview/bin/Release/SwClaudeReview.dll` while SOLIDWORKS was closed.

## 2026-10-29 - Local Ollama Setup Guide

- Added `docs/ollama-local-agent-setup.html`, a self-contained workshop-style guide for running the future SolidWorks local-AI route: verifying Docker/Ollama, pulling and testing `gemma3:4b`, setting non-secret Windows user variables after provider support lands, and handling common local-model failures.
- The guide explicitly distinguishes today’s Anthropic-only add-in from the planned Ollama provider layer, and documents that `.env.local` is not needed for this .NET Framework desktop add-in.
- Verification: HTML structure and diff checks passed; `python -m graphify update .` refreshed `graphify-out/` (5,566 nodes, 5,986 edges, 451 communities; HTML visual graph skipped because it exceeds the 5,000-node limit).

## 2026-05-10 - SwClaudeReview AI Usage Ledger

- Updated `SwClaudeReview.Tests` to run smoke tests sequentially through a named ordered test list. Output now reports `[PASS] n/13` or `[FAIL] n/13` per test and returns a nonzero exit code after the sequence if any test failed.
- Added `ClaudeUsageLedger.cs` and `ClaudeUsageRecord` to parse Anthropic response `usage` data and persist per-call JSONL usage records under `SwClaudeReviewExports\<model>\ai_usage.jsonl`.
- `ClaudeClient` now records estimated tokens, HTTP status, success flag, `input_tokens`, `output_tokens`, `cache_creation_input_tokens`, and `cache_read_input_tokens` after each Claude call. `ReviewPanel` displays the most recent usage summary in the task-pane status label.
- Verification: red test first failed on missing usage-ledger types; temp-output Release build to `C:\tmp\swclaude-usage-green\` passed with 0 warnings and 0 errors; `SwClaudeReview.Tests.exe` passed; `python -m graphify update .` rebuilt the graph. Live `bin\Release` deployment is blocked while SolidWorks PID `38164` has the add-in DLL loaded.

## 2026-05-07 â€” SwClaudeReview Overnight Expansion Source Implementation

- Session handoff update: documented current plugin state, AI usage accounting findings, prompt-caching optimization path, and local Gemma 4 provider plan across AGENTS/TODO/memory/session log. No remote push.
- Investigated plugin token usage. Current Claude calls estimate cost as `ceil(serializedPayload.Length / 4.0) + max_tokens`; per-action output caps are 2048 tokens except Full Report at 3072. The plugin does not yet parse Anthropic `usage`, so exact per-call spend is not persisted.
- Evaluated Anthropic prompt caching for the plugin. Decision: add actual usage logging first, then cache stable system/model-context blocks only; do not cache volatile questions, recent answer text, screenshots, or timestamped data.
- Evaluated local Gemma 4 on the 32 GB RAM / 8 GB VRAM laptop. Decision: test Gemma 4 E4B IT via llama.cpp/Ollama-compatible local endpoint for cheap iterative work, with Claude fallback for final reports and critical mechanical review.
- Follow-up: fixed the still-reported `Spec sheet format not found` by adding the workstation's production sheet-format folder (`Dropbox\Product Team\product line_23.10.19\_Docs & Tamplates\solidworks\Drawing templates`) as an automatic resolver candidate and writing `%APPDATA%\SwClaudeReview\sheet_format_path.txt` to that path. Verification: red test first failed on missing candidate API; temp Release test build and smoke tests passed; normal Release build copied `SwClaudeReview.dll` into `bin\Release` at 2026-05-07 16:13; existing COM registration already points to that DLL. Restart SOLIDWORKS before retesting.


- Follow-up: fixed `Generate Spec Sheet` template loading. Root cause was using `spec sheet 02.26.slddrt` as the drawing document template; SOLIDWORKS expects `.drwdot` for document creation and `.slddrt` for sheet format setup. `SpecSheetService` now resolves a `.drwdot` via `ISldWorks.GetDocumentTemplate(...)` with local fallbacks, creates the drawing from that template, then applies `spec sheet 02.26.slddrt` through `IDrawingDoc.SetupSheet5`. Added a regression test for `.drwdot` / `.slddrt` separation. Verification: temp test build, smoke tests, normal Release build, and graphify update passed; resumed verification also passed from `C:\tmp\swclaude-template-final\`.
- Follow-up: hardened spec-sheet template discovery further. `SpecSheetService` now scans readable `.drwdot` candidates under `C:\ProgramData\SOLIDWORKS` and installed SOLIDWORKS data templates, chooses the first existing `.drwdot`, and keeps `.slddrt` rejected as a document template. Verification: temp-output test build and smoke tests passed from `C:\tmp\swclaude-template-hardened\`; graphify update passed. Live Release DLL copy is pending because SolidWorks PID `52100` has the add-in loaded.
- Follow-up: added a picker fallback for missing spec-sheet `.slddrt` files. Sheet format resolution now checks saved user selection, the loaded assembly path, current/base directories, and the Documents/GitHub repo path; if still unresolved, it opens a file picker for `.slddrt` and saves that choice under `%APPDATA%\SwClaudeReview\sheet_format_path.txt`. Verification: red test failed on missing `ChooseFirstUsableSheetFormat`; temp-output build and smoke tests passed from `C:\tmp\swclaude-sheetformat-fix\`; graphify update passed. Live Release copy is pending because SolidWorks PID `50596` locks the add-in DLL.
- Follow-up: added `Reset Claude`, `ClaudeTrafficGovernor`, `ClaudeSessionState`, and `ModelMemoryLoop`. Claude calls now use a rolling 10,000 estimated-token/minute budget and delay only when the next request would exceed the current minute window. `Ask Claude` collects preliminary open-model data before sending, stores a compact per-model `model_memory.json` under `SwClaudeReviewExports\<model name>\`, and uses that compact memory instead of repeating bulky history. `Reset Claude` clears the prompt, recent answer, export pointer, compact memory, and local rate counter. Verification used temp output paths while SolidWorks locked the live DLL; after only `sldworks_fs` remained, normal Release copied the updated DLL into `bin\Release` with 0 warnings and 0 errors.
- Follow-up: export bundles are now scoped per reviewed part/assembly under `SwClaudeReviewExports\<part-or-assembly name>\<timestamp>\` instead of a shared timestamp-only folder. Each bundle now includes `report_reader.html`, a branded Compulocks reader with model summary, badges, analysis findings, and links to the CSV/JSON files. Verification used temp output paths because SolidWorks PID `32876` locked the normal Release DLL; temp Release test build and smoke tests passed, temp plugin build passed, and `python -m graphify update .` rebuilt the graph.
- Created a recoverable local backup at `C:\tmp\swclaude-backups\20260507-084449` and local branch `backup/swclaude-pre-overnight-20260507-084449` before editing.
- Added `Export Data` task-pane support. It writes `model_summary.csv`, `custom_properties.csv`, `components_bom.csv`, `connections.csv`, `analysis_findings.csv`, and `model_summary.json` under `SwClaudeReviewExports\<timestamp>` next to the active model, with `%TEMP%` fallback for unsaved models.
- Added `ExportDatasetBuilder.cs` for CSV/JSON generation, including BOM quantity aggregation, material/finish custom property columns, mass, suppression/virtual status, and missing-field flags.
- Added `Property Assistant` support through `PropertySuggestionService.cs` and `PropertyAssistantDialog.cs`. It detects missing/empty `Part Number`, `Description`, `Material`, `Revision`, and `Finish`, shows editable suggestions with checkboxes, and applies selected values only through `ICustomPropertyManager`.
- Added `Generate Spec Sheet` support through `SpecSheetService.cs`. It resolves `docs/plugin ref docs/spec sheet 02.26.slddrt`, creates a non-overwriting `.slddrw`, inserts standard views from the active model, attempts BOM insertion for assemblies through `IView.InsertBomTable4`, and keeps CSV BOM export as the canonical fallback.
- Added freeform Claude conversation support through a compact prompt box, `Ask Claude` button, `ClaudeConversationContext.cs`, and `ClaudeClient.AskAsync`. Context includes model summary, current selection summary when present, latest export path, and recent Claude output.
- Added `solidworks-plugin/SwClaudeReview.Tests/`, a local .NET Framework console smoke-test project for deterministic export/property/spec/context behavior without launching SolidWorks.
- Verification: reflected installed SOLIDWORKS interop for drawing, BOM, and property-write APIs; red test first failed on missing `ExportFile`; Release test project build passed with 0 warnings and 0 errors; smoke tests passed; normal Release `SwClaudeReview.sln` build passed with 0 warnings and 0 errors; `python -m graphify update .` rebuilt the graph. Live SolidWorks part/assembly gates remain pending.

---

## 2026-05-06 â€” SwClaudeReview Phase 7 Selection-Aware Review

- Added `Review Selection` as a fifth task-pane action. It uses the current SolidWorks selection instead of reviewing the entire document.
- Added `SelectionExtractor.cs` with `SelectionSummary`, `SelectionItemSummary`, and `PointSummary`; it reads `ISelectionMgr.GetSelectedObject6`, `GetSelectedObjectType3`, `GetSelectedObjectsComponent3`, and `GetSelectionPoint2`.
- Selection extraction now describes components, features, faces, edges, bodies, display dimensions, dimensions, vertices, and unknown COM selections with conservative null-safe fallbacks.
- Added `ClaudeClient.SelectionReviewAsync(ModelSummary, SelectionSummary)` with a prompt that keeps Claude focused on the selected component, geometry, feature, or dimension while using the full model as context.
- Verification: interop reflection confirmed the installed selection APIs; clean Release Rebuild to `C:\tmp\swclaude-phase7-rebuild\` succeeded with 0 warnings and 0 errors; `SelectionSummary` smoke test passed from the rebuilt DLL. After SolidWorks was closed, normal Release `Restore;Build` succeeded with 0 warnings and 0 errors, copied the Phase 7 DLL into `bin\Release`, and typed SOLIDWORKS automation returned `UnloadAddIn=0; LoadAddIn=0; swSuccess=0`. Visual and selected-object behavior gates remain pending.

---

## 2026-05-06 â€” SwClaudeReview Phases 4-6 Source Implementation

- Added task-pane source support for four actions: `Review Active Model`, `QC Checklist`, `Connection Analysis`, and `Full Report`, with shared `RunReview(ReviewMode mode)` flow and button enable/disable handling.
- Added QC and connection Claude prompts plus multimodal full-report request support in `ClaudeClient.cs`, still using `claude-sonnet-4-6`, TLS 1.2, `solid-claude-plugin`, and `ANTHROPIC_API_KEY` fallback.
- Added assembly `Connections` extraction through `MateExtractor.cs`; it walks mate subfeatures, reads `IMate2` / `IMateEntity2` where available, records suppressed mates, and adds `MateType = "NONE"` rows for components with no connection entry.
- Added `ScreenshotCapture.cs` using `IModelDocExtension.SaveAs3` to export a temp PNG because installed SOLIDWORKS interop `29.5.1.1` does not expose `IModelView.SaveBitmap`.
- Added `ReportBuilder.cs` to write self-contained HTML reports next to the SolidWorks file, with embedded viewport image when capture succeeds and a basic Markdown-to-HTML conversion for Claude output.
- Verification: interop reflection confirmed `SaveAs3` and mate interfaces are present; normal Release build restored and compiled but could not overwrite `bin\Release\SwClaudeReview.dll` because SolidWorks PID `27060` locked the loaded add-in; clean Release Rebuild to `C:\tmp\swclaude-review-rebuild\` succeeded with 0 warnings and 0 errors; `ReportBuilder` smoke test passed from the rebuilt DLL. Live part/assembly gates remain open until SolidWorks is closed and the new DLL is rebuilt/registered into `bin\Release`.
- Follow-up deployment after SolidWorks was closed: normal Release `Restore;Build` succeeded with 0 warnings and 0 errors and copied the rebuilt DLL into `bin\Release`; typed SOLIDWORKS automation returned `UnloadAddIn=0; LoadAddIn=0; swSuccess=0`. Final process check showed only `sldworks_fs`, so SolidWorks should be reopened for visual Phase 4-6 gates.
- Live validation: user reported "all work" after testing the rebuilt add-in in SolidWorks, so Phase 4 QC Checklist, Phase 5 Connection Analysis, and Phase 6 Full Report gates are marked complete.

---

## 2026-05-05 â€” SwClaudeReview Phase 1 Scaffold Blocked at Build Gate

- Added the initial `solidworks-plugin/SwClaudeReview/` C# .NET Framework 4.7.2 class-library scaffold with solution/project files, COM-visible `SwClaudeReviewAddin`, WinForms `ReviewPanel`, RegAsm registration scripts, and matching add-in GUID `8d4025db-3f0a-4b6d-ae83-77d9527deae2`.
- Pinned SOLIDWORKS interop package references to exact version `[30.4.0]` and set `<EmbedInteropTypes>false</EmbedInteropTypes>` on all three interop references.
- Build verification is blocked: NuGet reports exact `SolidWorks.Interop.*` version `30.4.0` is unavailable from nuget.org (`NU1102`, nearest `30.5.1`), and the workstation lacks .NET Framework 4.7.2 targeting assemblies (`MSB3644`). Registration and SOLIDWORKS launch verification were not run because no DLL was produced.
- Follow-up unblock: retargeted the project to the installed SOLIDWORKS `29.5.1.1` interop DLLs under `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist`, added build-only .NET 4.7.2 reference assemblies, and changed the task-pane creation call to the installed-version `ISldWorks.CreateTaskpaneView2` surface.
- Release build now succeeds with 0 warnings and 0 errors; admin RegAsm and SOLIDWORKS add-in registry registration succeeded; typed SOLIDWORKS automation verified `LoadAddIn=0` and `UnloadAddIn=0` (`swSuccess`). Visual task-pane rendering still needs human confirmation in the SOLIDWORKS UI.

---

## 2026-05-05 â€” Agent-Focused Consolidated Reference

- Rebuilt `solidworks-api-research.md` as a single AI-agent-oriented markdown reference with the requested five sections: Entry Point, Model Traversal, Properties & Metadata, UI, and Gotchas & Version Notes.
- Read all 72 files under `phase-4-integration/outputs/knowledge-base/` and consolidated the relevant method names, signatures, code snippets, version flags, conflicts, and known gaps.
- Removed the prior unsourced task-pane snippet and explicitly flagged that the Phase 4 knowledge base has PropertyManager Page coverage but no dedicated `ITaskpaneView` / `CreateTaskpaneView2` task-pane recipe.

---

## 2026-03-27 â€” Phase 5: Gap-Filling Complete

### New API References
- `geometry/IMathUtility.md` â€” 3D math: CreatePoint, CreateVector, CreateTransformRotateAxis, ArrayData matrix layout
- `geometry/geometry-interfaces.md` â€” IBody2, IFace2, IEdge: body/face/edge access, in-process add-in requirement
- `events/event-system-overview.md` â€” COM connection point model, pre/post naming, return value semantics
- `events/DPartDocEvents.md` â€” 8 part document events with C# subscription examples
- `events/ISldWorksEvents.md` â€” 6 application-level events
- `document-management/IConfiguration.md` â€” Name, IsSuppressed, GetChildren, SuppressionState
- `document-management/IConfigurationMgr.md` â€” AddConfiguration, DeleteConfiguration, fast property path

### Upgraded API References (stubs â†’ full)
- `document-management/IModelDocExtension.md` â€” upgraded from 2-method stub to full reference (10 methods, DisplayDimension, SelectByID2, CreateMassProperty)
- `features/IFeatureManager.md` â€” upgraded from stub to full reference with FeatureExtrusion3 enum tables, end-to-end workflow

### Expanded API References
- `features/ISketch.md` â€” GetSketchSegments, GetConstraints, ISketch vs ISketchManager table
- `document-management/IDrawingDoc.md` â€” CreateDrawViewFromModelView3, InsertProjectedView3, ISheet member table
- `assemblies/IComponent2.md` â€” GetModelDoc2, GetTransform2, SetSuppressed2, tree walk example

### New Cookbook Recipes (15 â†’ 23)
- `features/mass-properties.md` â€” IMassProperty, all SI units, assembly weight rollup
- `features/configuration-management.md` â€” ShowConfiguration2, fast property path via CustomPropertyManager[configName]
- `features/sketch-automation.md` â€” ISketchManager, CreateLine/Circle/Rectangle, SketchAddConstraints, AddDimension2, AddToDB batch mode
- `document-management/document-manager-metadata.md` â€” ISwDMClassFactory, batch metadata without SOLIDWORKS license
- `drawings/generate-drawing-views.md` â€” CreateDrawViewFromModelView3, InsertProjectedView3, batch â†’ PDF pipeline
- `assemblies/extract-bom-to-csv.md` â€” flat GetComponents(false), quantity dedup, custom properties, RFC 4180 CSV
- `add-ins/property-manager-page.md` â€” 639-line recipe, two-file architecture, Part Stamp tool
- `data-management/pdm-workflow-automation.md` â€” IEdmVault5, LoginAuto, batch state transition, data card variables

### Meta
- README.md â€” full project overview with quick-start task table
- `meta/coverage-report.md` â€” updated to Phase 5 status
- `meta/gaps-and-next-steps.md` â€” high-priority items marked done

---

## 2026-03-26 â€” Phase 4: Integration (v1.0-baseline)

Initial knowledge base assembly with 56 documents from Phase 3 specialist outputs.

**Tagged:** `v1.0-baseline`

### Contents at baseline
- 16 API reference documents
- 15 cookbook recipes
- 11 workflow guides
- patterns library, best practices, anti-patterns
- meta documents (coverage report, gaps, source attribution)

---

## 2026-02-19 â€” Phase 3: Specialists

Three specialist agent passes producing:
- API Reference: 16 class documents
- Cookbook: 15 recipes (C# primary, VBA dual-language for 5)
- Workflows: 11 guides (simple/intermediate/advanced)

---

## 2026-02-19 â€” Phase 2: NotebookLM Synthesis

7 baseline documents from NotebookLM synthesis of Phase 1 sources:
1. api-overview, api-categories, patterns-idioms, code-recipes, use-cases, frameworks, object-model

---

## 2026-02-17 â€” Phase 1: Acquisition

Web acquisition from 7/9 targeted sources (~25,000 words):
- CodeStack, CADBooster, GitHub xarial/codestack, SOLIDWORKS developer portal (partial), Getting Started docs, Stack Overflow [solidworks-api], SOLIDWORKS forums

Not acquired: official API Help (requires license), Object Model docs (requires license)
