# TODO â€” SOLIDWORKS API Research

## Completed Maintenance

- [x] **Consolidate AI-agent reference** â€” Rebuilt `solidworks-api-research.md` on 2026-05-05 from all 72 files in `phase-4-integration/outputs/knowledge-base/`, preserving source method names/signatures/code snippets and flagging version notes, method variants, and missing task-pane/bounding-box/tolerance coverage.

---

Status key: `[ ]` open Â· `[~]` in progress Â· `[x]` done

---

## Active Implementation

- [~] **SwClaudeReview batch material assignment** - `Batch Assign Materials` recursively walks active assemblies/subassemblies, opens unloaded saved parts for inspection, de-duplicates by part/configuration, reads configuration `Material` custom properties or same-stem drawing notes, and resolves only configured `.sldmat` databases. The review dialog lets users edit a material request, resolve it, or uncheck it to approve a skip; every selected row validates before the first write. Verification: five red-first smoke tests added; a normal Release rebuild deployed `bin\Release\SwClaudeReview.dll` with 0 warnings/0 errors, the registered add-in loaded in SOLIDWORKS, and its live command returned the expected no-active-document message; all 25 isolated smoke tests passed. Remaining gate: a disposable saved assembly with a nested subassembly, an unknown manual material, and an approved skip.

- [~] **SwClaudeReview material assignment** - Source implementation adds an `Assign Material` action for typed `MATERIAL:` text and drawing-note callouts. It resolves only against configured `.sldmat` databases, refuses ambiguous/unknown matches, prompts for confirmation, applies the exact material to the active part configuration, and synchronizes that configuration's `Material` custom property. Verification: four red-first smoke tests added; temporary Release build passed with 0 warnings/0 errors and all 19 smoke tests passed; graphify update completed. Remaining gate: close SOLIDWORKS, rebuild the normal Release DLL, then live-test a saved part and a single-part drawing with a `MATERIAL: <exact installed material>` note.

- [~] **SwClaudeReview AI usage ledger** - Source implementation parses Anthropic `usage` fields, records estimate vs actual `input_tokens`, `output_tokens`, `cache_creation_input_tokens`, and `cache_read_input_tokens`, appends JSONL to `SwClaudeReviewExports\<model>\ai_usage.jsonl`, and exposes the last-call usage text through the task-pane status label. The normal Release DLL was rebuilt on 2026-10-29 after SOLIDWORKS was closed. Remaining live gate: run one Anthropic review and confirm the updated JSONL record.

- [ ] **SwClaudeReview prompt caching** - Implement only after the AI usage ledger exists. Cache stable prefixes such as system instructions and repeated model-context blocks; keep user questions, recent Claude answers, screenshots, timestamps, and active selection deltas outside cache breakpoints. Verification must show `cache_creation_input_tokens` on first call and `cache_read_input_tokens` on repeated calls.

- [~] **SwClaudeReview local Ollama provider** - Implemented explicit local routing in `ClaudeClient` for `SW_AI_PROVIDER=ollama`, with `OLLAMA_HOST` defaulting to `http://localhost:11434` and `OLLAMA_MODEL` defaulting to `gemma3:4b`. `OllamaChat` translates existing text and screenshot request content to Ollama `/api/chat`; all current AI actions use the local route when selected, with no automatic cloud fallback. Verification: two red-first request/response smoke tests added; all 15 smoke tests passed; `gemma3:4b` is installed and an end-to-end local request returned `Local provider healthy.`; normal Release build passed and wrote `bin\Release\SwClaudeReview.dll`. Remaining live gate: restart SOLIDWORKS and run Review Active Model, an assembly review, and Full Report.

- [~] **SwClaudeReview spec-sheet format still-missing repair** - Source implementation and live DLL replacement are complete for resolving the remaining `Spec sheet format not found` error. The add-in now searches saved selection, the Dropbox production sheet-format folder, loaded assembly/current/base paths, and the repo path, then prompts only if automatic discovery fails; `%APPDATA%\SwClaudeReview\sheet_format_path.txt` is prewritten to the production `spec sheet 02.26.slddrt`. Verification: red test failed on missing sheet-format candidate API; temp-output Release build and smoke tests passed from `test-output-sheetformat\`; normal Release build copied `SwClaudeReview.dll` into `bin\Release` at 2026-05-07 16:13; COM registration already points to that DLL. Remaining live gate: reopen SOLIDWORKS and test `Generate Spec Sheet` again.


- [~] **SwClaudeReview overnight expansion live gates** â€” Source implementation is complete and locally verified for Export Data, Property Assistant, Generate Spec Sheet, and Ask Claude. Added deterministic CSV/JSON export builders, missing-property suggestions and approval dialog, spec-sheet draft creation using `docs/plugin ref docs/spec sheet 02.26.slddrt`, freeform Claude context assembly, and a local smoke-test console project. Verification: backup created at `C:\tmp\swclaude-backups\20260507-084449`; local branch `backup/swclaude-pre-overnight-20260507-084449`; installed interop reflected for drawing/BOM/property-write surfaces; red test first failed on missing `ExportFile`; Release test build passed with 0 warnings/0 errors; smoke tests passed; normal Release `SwClaudeReview.sln` build passed with 0 warnings/0 errors; `python -m graphify update .` succeeded. Remaining gates: live SolidWorks export on part and assembly, property assistant approved write, spec-sheet draft creation for part and assembly, assembly BOM output/fallback, and Ask Claude with/without selection.

- [~] **SwClaudeReview per-model export reader deployment** â€” Source implementation is complete for per reviewed part/assembly export organization. `Export Data` now scopes output as `SwClaudeReviewExports\<part-or-assembly name>\<timestamp>\` and includes a local `report_reader.html` in each export bundle. Verification: red test first failed on missing `BuildExportDirectory`; temp-output Release test build passed with 0 warnings/0 errors; smoke tests passed; temp-output plugin build passed with 0 warnings/0 errors; graphify update succeeded. Remaining gate: close SolidWorks, rebuild normal `bin\Release`, then live-test export on one part and one assembly and open each generated `report_reader.html`.

- [~] **SwClaudeReview Claude reset + rate/memory controls** â€” Source implementation is complete for `Reset Claude`, 10k estimated-token/minute traffic governing, and per-model compact memory. Ask Claude now collects preliminary data from the open model before calling Claude and writes/uses `SwClaudeReviewExports\<model name>\model_memory.json`. Verification: red test first failed on missing control APIs; temp-output Release test build passed with 0 warnings/0 errors; smoke tests passed; temp-output plugin build passed with 0 warnings/0 errors; graphify update succeeded; normal Release build copied the updated DLL into `bin\Release` with 0 warnings/0 errors. Remaining gate: reopen SolidWorks and live-test Reset Claude plus repeated Ask Claude calls on one part.

- [~] **SwClaudeReview spec sheet live gate** â€” Fixed template loading path. The add-in now creates drawings from a real `.drwdot` drawing template and applies `docs/plugin ref docs/spec sheet 02.26.slddrt` as the sheet format, instead of trying to load the `.slddrt` as the document template. Verification: regression test added and passed; resumed temp-output Release test build to `C:\tmp\swclaude-template-final\` passed; smoke tests passed; normal Release build copied the DLL into `bin\Release`; graphify update passed. Remaining gate: reopen SolidWorks and run `Generate Spec Sheet` on a saved part and assembly.

- [~] **SwClaudeReview hardened spec-sheet template discovery** â€” Source implementation is complete for broader `.drwdot` discovery. The resolver now checks SOLIDWORKS API preferences, ProgramData SOLIDWORKS template folders, and installed SOLIDWORKS data templates, while rejecting `.slddrt` as a document template. Verification: temp-output Release test build and smoke tests passed from `C:\tmp\swclaude-template-hardened\`; graphify update passed. Remaining deployment gate: close SolidWorks PID `52100`, rebuild normal Release so `bin\Release\SwClaudeReview.dll` is replaced, then live-test `Generate Spec Sheet`.

- [~] **SwClaudeReview spec-sheet format picker fallback** â€” Source implementation is complete for resolving the missing `.slddrt` sheet format. The add-in now searches from the loaded assembly path and repo path, then prompts the user to choose a `.slddrt` if automatic discovery fails; the chosen path is saved in `%APPDATA%\SwClaudeReview\sheet_format_path.txt`. Verification: red test failed on missing sheet-format resolver API; temp-output Release build and smoke tests passed from `C:\tmp\swclaude-sheetformat-fix\`; graphify update passed. Remaining deployment gate: close SolidWorks PID `50596`, rebuild normal Release, then test `Generate Spec Sheet` again.

- [~] **SwClaudeReview Phase 7 Selection-Aware Review** â€” Source implementation is complete, build-verified, deployed to `bin\Release`, and loaded by typed SOLIDWORKS automation. Added `Review Selection` button, `SelectionExtractor.cs`, selection summaries for components/features/faces/edges/bodies/dimensions, and `ClaudeClient.SelectionReviewAsync`. Verification: reflection confirmed `ISelectionMgr.GetSelectedObject6`, `GetSelectedObjectType3`, and `GetSelectedObjectsComponent3`; clean Release Rebuild to `C:\tmp\swclaude-phase7-rebuild\` passed with 0 warnings and 0 errors; `SelectionSummary` smoke test passed; normal Release build copied the Phase 7 DLL into `bin\Release`; typed SOLIDWORKS automation returned `UnloadAddIn=0; LoadAddIn=0; swSuccess=0`. Remaining gates: visually confirm the `Review Selection` button, then test selected component, selected geometry/dimension, and no-selection cases.

- [x] **SwClaudeReview Phases 4-6 live gate** â€” QC Checklist, Connection Analysis, and Full Report are implemented, build-verified, deployed to `bin\Release`, and user-confirmed live in SolidWorks on 2026-05-06. The task pane has four buttons; `ModelSummary` includes assembly `Connections`; `MateExtractor.cs` walks mate features via `IMate2`/`IMateEntity2`; `ScreenshotCapture.cs` uses `IModelDocExtension.SaveAs3` because this installed interop does not expose `IModelView.SaveBitmap`; `ReportBuilder.cs` writes a self-contained HTML report. Verification: clean Release Rebuild to `C:\tmp\swclaude-review-rebuild\` passed with 0 warnings and 0 errors, normal Release build copied the rebuilt DLL into `bin\Release`, typed SOLIDWORKS automation returned `UnloadAddIn=0; LoadAddIn=0; swSuccess=0`, and the user reported "all work" after live testing.

- [x] **SwClaudeReview live UI validation** â€” After SolidWorks was closed, the normal Release build replaced `bin\Release\SwClaudeReview.dll` successfully with 0 warnings and 0 errors. Typed SOLIDWORKS automation then returned `UnloadAddIn=0; LoadAddIn=0; swSuccess=0`. User then confirmed the live rebuilt add-in works.

- [~] **SwClaudeReview Phase 1 scaffold + task pane** â€” File scaffold, Release build, RegAsm registration, SOLIDWORKS add-in registry entry, and typed SOLIDWORKS load/unload verification are complete. The project now builds against the installed SOLIDWORKS `29.5.1.1` interop DLLs because NuGet does not provide the originally requested `30.4.0` packages. Remaining Phase 1 gate item: visually confirm in SOLIDWORKS that the `Claude Review` task pane renders the `Review Active Model` button and output box; SOLIDWORKS was left running with `LoadAddIn=0` for inspection.

---

## High Priority â€” Blocks Production Use

- [ ] **ISelectionMgr** â€” Selection management interface. Essential for add-ins that respond to user selections. `AddSelectionListItem`, `GetSelectedObject6`, `DeSelect` â€” currently completely undocumented.

- [ ] **ISwDMApplication / ISwDMDocument full reference** â€” Document Manager API cookbook exists (`cookbook/document-management/document-manager-metadata.md`) but no API reference class document. Important for batch metadata tools that don't require SOLIDWORKS license.

- [ ] **Validate MEDIUM-confidence method signatures** â€” IModelDocExtension, IFeatureManager have ~70% verified signatures. Before production use, compare against official SOLIDWORKS API Help. Create a validation checklist per class.

---

## Medium Priority â€” Common Use Cases

- [ ] **IConfiguration advanced operations** â€” `IConfiguration.GetChildren()` for derived configs, `swConfigOption_e` full enum, configuration-specific property access patterns. Current doc covers basics only.

- [ ] **DAssemblyDocEvents** â€” Assembly-level events (ComponentStateChangeNotify, AddItemNotify). Currently only DPartDocEvents and ISldWorksEvents are documented.

- [ ] **IView / IViewport** â€” Drawing view interface. `IDrawingDoc` documents how to create views, but IView itself (scale, orientation, out-of-date status, projected view parent) has no dedicated reference.

- [ ] **IAnnotation / IDimension** â€” Dimension and annotation access. Referenced from cookbook but no API reference document.

- [ ] **ISketch constraint manipulation** â€” `SketchAddConstraints` in ISketchManager is listed but not fully documented. Adding coincident, parallel, perpendicular, horizontal relations programmatically.

- [ ] **Sketch dimension modification** â€” Reading and writing dimension values in existing sketches. Highly requested community use case (listed in meta/gaps-and-next-steps.md).

---

## Low Priority â€” Specialized / Niche

- [ ] **PDM Professional API full reference** â€” `IEdmVault5`, `IEdmFile5`, `IEdmFolder5`. Cookbook recipe exists (`data-management/pdm-workflow-automation.md`) but no class-level reference. Separate API from SOLIDWORKS API proper.

- [ ] **Sheet metal feature APIs** â€” `IBendTableAnnotation`, `IFlatPatternFeatureData`. Specialized use case; requires sheet metal add-in.

- [ ] **IBody2 advanced operations** â€” Trim, offset, combine, Boolean operations. Geometry interfaces doc covers basic access; manipulation operations not documented.

- [ ] **Surface body APIs** â€” Surface modeling interfaces. Separate from solid body manipulation.

- [ ] **FEA integration** â€” Export to ANSYS, Nastran formats via API. Niche but requested.

- [ ] **Multi-session management expansion** â€” `multi-session-management.md` workflow guide exists but PDM+batch automation coordination could be deeper.

---

## Maintenance

- [ ] **Re-verify IFeatureManager FeatureExtrusion3 parameter order** â€” Parameter 16 (startCondition) and param 17 (endCondition) order is inferred from community examples, not official docs. Confirm before production.

- [ ] **Update source-attribution.md** â€” Phase 5 added content from community examples but attribution wasn't updated after the Phase 4 baseline.

- [ ] **Add VBA examples to Phase 5 recipes** â€” Phase 5 cookbook recipes (BOM, mass properties, sketch automation, etc.) are C#-only. The Phase 3 baseline had 5 dual-language recipes; consistency would be nice.
