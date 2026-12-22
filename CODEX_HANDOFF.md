# SwClaudeReview â€” Codex Agent Handoff

**Last updated: 2026-11-02**

---

## 2026-11-02 Batch Material Assignment Update

- Added `BatchMaterialAssignmentService.cs`, `BatchMaterialAssignmentDialog.cs`, and a `Batch Assign Materials` action in `ReviewPanel.cs`.
- The batch uses `IAssemblyDoc.GetComponents(false)` to collect all descendant components, de-duplicates saved parts per referenced configuration, silently opens unloaded part files for inspection, and reads each configuration's `Material` property before a same-stem drawing-note fallback.
- The review dialog permits manual text edits and re-resolution. A selected unknown or ambiguous row blocks the whole batch before any writes; leaving a row unselected approves a skip. The apply phase uses the existing verified `IPartDoc.SetMaterialPropertyName2` route against each component's referenced configuration and keeps changed parts open while closing unchanged parts opened by the batch.
- Test-first evidence: batch discovery, validation, skip, and review-refresh tests failed before the APIs existed; `C:\tmp\swclaude-batch-config-final\SwClaudeReview.Tests.exe` passed all 25 tests after implementation. The normal Release DLL rebuilt with 0 warnings/0 errors, the registered add-in loaded in SOLIDWORKS, and `Batch Assign Materials` returned its expected no-active-document message. A disposable nested-assembly functional run remains pending.

---

## 2026-11-02 Material Assignment Update

- Added `MaterialAssignmentService.cs`, `DrawingMaterialSource.cs`, and `MaterialAssignmentDialog.cs`, plus the `Assign Material` action in `ReviewPanel.cs`.
- Text route: type a callout such as `MATERIAL: ABS-PC` in the prompt box. Drawing route: open a drawing with note text such as `MATERIAL: Aluminum 6061-T6`; the add-in reads drawing notes and continues only when the drawing references exactly one loaded part.
- Safety contract: only configured material databases are parsed; unknown or multiple matches do not change the model. A matched database/material pair is shown in a confirmation dialog. Applying uses `IPartDoc.SetMaterialPropertyName2` for the active configuration, confirms the assignment with `GetMaterialPropertyName2`, rebuilds, and syncs the document-level `Material` custom property.
- Test-first evidence: the four new tests failed before their APIs existed; temporary Release output at `C:\tmp\swclaude-material-final\` built with 0 warnings/0 errors and `SwClaudeReview.Tests.exe` passed all 19 tests. `python -m graphify update .` rebuilt 5,625 nodes, 6,084 edges, and 452 communities.
- Deployment blocker and next safe step: SOLIDWORKS currently locks `solidworks-plugin\SwClaudeReview\bin\Release\SwClaudeReview.dll`. Close SOLIDWORKS, run the normal Release build, reopen it, then test one saved part with typed text and one single-part drawing with a matching material note. Do not auto-assign from a multi-part drawing.

---

## 2026-10-29 Local Ollama Provider Update

- Added `OllamaChat.cs` and included it in the .NET Framework 4.7.2 project. It builds an Ollama `/api/chat` request with a system message, user text, and optional base64 screenshot images, and extracts `message.content` from the response.
- `ClaudeClient` now selects Ollama only when `SW_AI_PROVIDER=ollama`. It uses `OLLAMA_HOST` (default `http://localhost:11434`) and `OLLAMA_MODEL` (default `gemma3:4b`); any other provider setting preserves the existing Anthropic implementation. There is deliberately no automatic cloud fallback.
- Renamed the task-pane controls and statuses from Ask/Reset Claude to Ask/Reset AI where local routing applies.
- User configured the three Windows user variables, installed `gemma3:4b`, and confirmed SOLIDWORKS was closed. `docker exec ollama ollama list` showed `gemma3:4b` at 3.4 GB; a direct local `/api/chat` health prompt returned `Local provider healthy.`
- Test-first verification: the new Ollama contract tests failed because `OllamaChat` did not exist, then passed after implementation. All 15 smoke tests passed. Normal Release build passed and wrote `solidworks-plugin\SwClaudeReview\bin\Release\SwClaudeReview.dll` without a lock conflict.
- Next live gate: reopen SOLIDWORKS and use Review Active Model on a saved part; then test an assembly and Full Report to verify text-plus-screenshot local requests. To return to Anthropic, remove `SW_AI_PROVIDER` or set it to any value other than `ollama` before restarting SOLIDWORKS.

---

## 2026-05-07 Codex Update

### 2026-05-10 Pickup Update

Picked state:
- Spec-sheet still-missing repair is present in source and saved config: `%APPDATA%\SwClaudeReview\sheet_format_path.txt` points to `C:\Users\OriShavit\Dropbox\Product Team\product line_23.10.19\_Docs & Tamplates\solidworks\Drawing templates\spec sheet 02.26.slddrt`, and that file exists.
- `bin\Release\SwClaudeReview.dll` and `obj\Release\SwClaudeReview.dll` matched before today's work at `2026-05-07 16:13:41`; SolidWorks is currently running and holding the live DLL.

AI usage ledger implementation:
- Added `ClaudeUsageLedger.cs` and `ClaudeUsageRecord`.
- `ClaudeClient` parses Anthropic `usage` after each response and records estimate vs actual usage fields to `SwClaudeReviewExports\<model>\ai_usage.jsonl`.
- `ClaudeSessionState` now stores `LastUsage` / `LastUsagePath`; `ReviewPanel` displays last-call usage in the task-pane status label.
- Verification: red test first failed on missing `ClaudeUsageRecord`/`ClaudeUsageLedger`; temp-output build to `C:\tmp\swclaude-usage-green\` passed with 0 warnings/0 errors; smoke tests passed; `python -m graphify update .` rebuilt the graph to 274 nodes / 516 edges / 23 communities.
- Deployment blocker: normal Release copy into `bin\Release\SwClaudeReview.dll` failed because SolidWorks PID `38164` locks the loaded add-in. `obj\Release\SwClaudeReview.dll` is updated at `2026-05-10 10:29:11`, while `bin\Release\SwClaudeReview.dll` remains `2026-05-07 16:13:41`. Close SolidWorks, rerun normal Release build, then live-test a Claude call and confirm `ai_usage.jsonl` appears.

Sequential smoke-test runner:
- `SwClaudeReview.Tests` now runs an explicit ordered `SmokeTest[]` and prints `[PASS] n/13` or `[FAIL] n/13` per test.
- Verification: temp-output Release test build to `C:\tmp\swclaude-sequential-tests\` passed with 0 warnings/0 errors; `SwClaudeReview.Tests.exe` printed all 13 tests in order and passed; graphify update rebuilt 275 nodes / 504 edges / 22 communities.

### Session Handoff - AI Usage and Spec-Sheet Gate

- Quartet updated on 2026-05-07: `AGENTS.md`, `CHANGELOG.md`, `memory/architecture.md`, and `TODO.md`.
- Session log created at `sessions/2026-05-07.md`.
- Current next action: reopen SOLIDWORKS and run `Generate Spec Sheet` on a saved `.SLDPRT`; if it fails, capture the exact error and inspect `IDrawingDoc.SetupSheet5` with the saved Dropbox `.slddrt`.
- AI usage finding: `ClaudeClient` currently estimates request cost as `ceil(serializedPayload.Length / 4.0) + max_tokens`; it does not parse Anthropic `usage` yet.
- Optimization sequence: implement exact AI usage JSONL logging first, then prompt caching with verified cache write/read fields, then local Gemma 4 provider routing with Claude fallback.
- Git note: no push performed; worktree currently reports `solidworks-plugin/...` as untracked, so avoid broad staging or baseline commits until repo ownership is clarified.

### Overnight Expansion Update

Source implementation is complete and locally verified for the overnight expansion baseline. No git push was performed.

2026-05-07 follow-up:
- Export bundles are now per reviewed part/assembly: `SwClaudeReviewExports\<part-or-assembly name>\<timestamp>\`.
- Every export bundle includes `report_reader.html`, a standalone Compulocks-branded reader for that specific reviewed model with summary, badges, findings, and links to the CSV/JSON files.
- Verification: red test first failed on missing `ExportDatasetBuilder.BuildExportDirectory`; temp-output test build to `C:\tmp\swclaude-model-scoped-build\` passed with 0 warnings/0 errors; `SwClaudeReview.Tests.exe` passed; temp-output plugin build to `C:\tmp\swclaude-model-scoped-plugin\` passed with 0 warnings/0 errors; `python -m graphify update .` rebuilt the graph.
- Normal `bin\Release` replacement is pending because SolidWorks PID `32876` locked `bin\Release\SwClaudeReview.dll`. Close SolidWorks before rebuilding/registering the live DLL.

2026-05-07 rate/memory follow-up:
- Added `Reset Claude` button in `ReviewPanel.cs`.
- Added `ClaudeTrafficGovernor.cs`: rolling 10,000 estimated-token/minute budget; calls are not delayed while under budget and wait only until capacity returns.
- Added `ClaudeSessionState.cs`: clears current prompt context, recent Claude output, latest export pointer, compact memory, and the rate counter on reset.
- Added `ModelMemoryLoop.cs`: when a model is open, Ask Claude collects preliminary compact context (document type, config, components, connections, missing properties, export path, recent answer) and writes `model_memory.json` under `SwClaudeReviewExports\<model name>\`.
- Verification: red tests first failed on missing control APIs; temp-output test build to `C:\tmp\swclaude-memory-loop-build\` passed with 0 warnings/0 errors; smoke tests passed; temp-output plugin build to `C:\tmp\swclaude-memory-loop-plugin\` passed with 0 warnings/0 errors; `python -m graphify update .` rebuilt the graph to 239 nodes / 431 edges / 22 communities.
- Normal `bin\Release` replacement later succeeded after only `sldworks_fs` remained running: Release build copied `SwClaudeReview.dll` into `bin\Release` with 0 warnings and 0 errors. Reopen SolidWorks for the live UI gate.

2026-05-07 spec sheet template fix:
- Root cause for "couldn't load template": `SpecSheetService` was passing `docs/plugin ref docs/spec sheet 02.26.slddrt` to drawing creation APIs as the document template. `.slddrt` is a sheet format, not a `.drwdot` drawing template.
- Fix: `CreateSpecSheetDraft` now resolves a `.drwdot` drawing template via `ISldWorks.GetDocumentTemplate(...)` with local fallbacks (`Drawing.DRWDOT`, `iso.drwdot`, `ansi.drwdot`), creates the drawing from the `.drwdot`, then applies `spec sheet 02.26.slddrt` using `IDrawingDoc.SetupSheet5`.
- Verification: red test first failed on missing template-plan API; temp-output test build to `C:\tmp\swclaude-template-fix\` passed with 0 warnings/0 errors; smoke tests passed; normal Release build copied `SwClaudeReview.dll` into `bin\Release` with 0 warnings/0 errors; `python -m graphify update .` rebuilt the graph to 245 nodes / 444 edges / 23 communities. Resumed verification passed again from `C:\tmp\swclaude-template-final\` and normal Release still builds with 0 warnings/0 errors.
- Remaining live gate: reopen SolidWorks and run `Generate Spec Sheet` on a saved `.SLDPRT` and `.SLDASM`.

2026-05-07 spec sheet template discovery hardening:
- Added broader `.drwdot` discovery under `C:\ProgramData\SOLIDWORKS` and `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\data\templates`, plus `ChooseFirstUsableDrawingTemplate` to skip sheet formats and missing templates.
- Verification: temp-output test build to `C:\tmp\swclaude-template-hardened\` passed with 0 warnings/0 errors; smoke tests passed; `python -m graphify update .` rebuilt the graph to 250 nodes / 458 edges / 22 communities.
- Deployment blocker: normal Release copy into `bin\Release\SwClaudeReview.dll` failed because SolidWorks PID `52100` locks the loaded add-in. COM unload was not available (`GetActiveObject('SldWorks.Application')` returned `MK_E_UNAVAILABLE`). Close SolidWorks, rerun normal Release build, then live-test `Generate Spec Sheet`.

2026-05-07 spec sheet format picker fallback:
- Live error was `Spec sheet format not found`; the repo file exists at `docs\plugin ref docs\spec sheet 02.26.slddrt`, so the failure is runtime path discovery from SolidWorks.
- Added sheet-format discovery from saved selection, AppDomain base, current directory, loaded assembly location, and Documents/GitHub repo path. If unresolved, the add-in opens an `.slddrt` file picker and saves the selected path under `%APPDATA%\SwClaudeReview\sheet_format_path.txt`.
- Verification: red test first failed on missing `ChooseFirstUsableSheetFormat`; temp-output test build to `C:\tmp\swclaude-sheetformat-fix\` passed with 0 warnings/0 errors; smoke tests passed; `python -m graphify update .` rebuilt the graph to 260 nodes / 484 edges / 22 communities.
- Deployment blocker: normal Release copy into `bin\Release\SwClaudeReview.dll` failed because SolidWorks PID `50596` locks the loaded add-in. Close SolidWorks, rerun normal Release build, then test `Generate Spec Sheet` again.

Safety checkpoint:

2026-05-07 spec sheet still-missing repair:
- User still saw Spec sheet format not found; root cause is that the prior fix did not include the workstation's actual production sheet-format folder as a deterministic candidate.
- Added C:\Users\OriShavit\Dropbox\Product Team\product line_23.10.19\_Docs & Tamplates\solidworks\Drawing templates\spec sheet 02.26.slddrt to BuildSheetFormatCandidatePaths() before runtime path walking and exposed the candidate list for regression tests.
- Wrote %APPDATA%\SwClaudeReview\sheet_format_path.txt to the same Dropbox .slddrt path so the next add-in load resolves it immediately.
- Verification: red test first failed on missing BuildSheetFormatCandidatePaths; MSBuild.exe solidworks-plugin\SwClaudeReview.Tests\SwClaudeReview.Tests.csproj /p:Configuration=Release /p:OutputPath=..\..\test-output-sheetformat\ /v:minimal passed; test-output-sheetformat\SwClaudeReview.Tests.exe passed; normal Release SwClaudeReview.sln build passed and copied bin\Release\SwClaudeReview.dll at 2026-05-07 16:13.
- Registration note: admin RegAsm rerun failed from this non-elevated shell with registry write denial, but existing COM CodeBase already points to bin\Release\SwClaudeReview.dll, so restarting SOLIDWORKS should load the rebuilt DLL.


- Backup folder: `C:\tmp\swclaude-backups\20260507-084449`
- Local backup branch: `backup/swclaude-pre-overnight-20260507-084449`
- Recovery rule: close SolidWorks, restore the backup files, rebuild/register/load. Do not load current and backup add-in states side by side.

What changed:
- `ReviewPanel.cs` now includes four additional controls: `Export Data`, `Property Assistant`, `Generate Spec Sheet`, a compact prompt box, and `Ask Claude`.
- `ExportDatasetBuilder.cs` writes `model_summary.csv`, `custom_properties.csv`, `components_bom.csv`, `connections.csv`, `analysis_findings.csv`, and `model_summary.json` into `SwClaudeReviewExports\<timestamp>` beside the active model.
- `PropertySuggestionService.cs` detects missing/empty `Part Number`, `Description`, `Material`, `Revision`, and `Finish`; `PropertyAssistantDialog.cs` requires explicit approval before selected custom properties are written through `ICustomPropertyManager`.
- `SpecSheetService.cs` uses `docs/plugin ref docs/spec sheet 02.26.slddrt`, creates non-overwriting `.slddrw` drafts, inserts standard views, attempts `IView.InsertBomTable4` for assemblies, and relies on `components_bom.csv` as the canonical BOM fallback.
- `ClaudeConversationContext.cs` and `ClaudeClient.AskAsync` support freeform questions using model summary, selection summary, latest export path, and recent Claude output.
- `solidworks-plugin/SwClaudeReview.Tests/` adds local smoke tests for deterministic builders without requiring SolidWorks.

Verification done:
- Reflected installed interop APIs before using drawing/BOM/property-write surfaces: `IDrawingDoc.CreateDrawViewFromModelView3`, `IDrawingDoc.SetupSheet5/6`, `ISldWorks.NewDocument/NewDrawing2`, `IView.InsertBomTable4`, and `ICustomPropertyManager.Add3/Set2`.
- Red test first failed on missing `ExportFile`, then passed after implementation.
- `MSBuild.exe solidworks-plugin\SwClaudeReview.Tests\SwClaudeReview.Tests.csproj /t:Restore,Build /p:Configuration=Release /m` passed with 0 warnings and 0 errors.
- `solidworks-plugin\SwClaudeReview.Tests\bin\Release\SwClaudeReview.Tests.exe` passed.
- `MSBuild.exe solidworks-plugin\SwClaudeReview\SwClaudeReview.sln /t:Restore,Build /p:Configuration=Release /m` passed with 0 warnings and 0 errors.
- `python -m graphify update .` succeeded and rebuilt the graph to 194 nodes, 334 edges, 22 communities.

Remaining live gates:
1. Export Data on a part and an assembly; confirm all CSV/JSON files are written beside the model.
2. Property Assistant missing-field detection and approved custom property write.
3. Generate Spec Sheet for a part and an assembly using `spec sheet 02.26.slddrt`; confirm no overwrite.
4. Assembly BOM table insertion where supported; otherwise confirm `components_bom.csv` fallback.
5. Ask Claude with a selection and without a selection.

---

## 2026-05-06 Codex Update

### Phase 7 Update

Phase 7 Selection-Aware Review is implemented, build-verified, deployed to the normal Release DLL, and loaded by typed SOLIDWORKS automation.

What changed:
- `ReviewPanel.cs` has a fifth button: `Review Selection`.
- `SelectionExtractor.cs` extracts selected components, features, faces, edges, bodies, dimensions, vertices, selection type, owning component, owning feature, body name, selection point in mm, and safe fallback notes.
- `ClaudeClient.cs` has `SelectionReviewAsync(ModelSummary, SelectionSummary)` for focused selected-item review.

Verification done:
- Reflection confirmed `ISelectionMgr.GetSelectedObject6`, `GetSelectedObjectType3`, `GetSelectedObjectsComponent3`, and `GetSelectionPoint2` exist in the installed `29.5.1.1` interop.
- Normal Release compile initially succeeded but could not copy to `bin\Release\SwClaudeReview.dll` while SolidWorks PID `50828` had the DLL locked.
- After SolidWorks was closed, normal Release `Restore;Build` succeeded with 0 warnings and 0 errors and copied the Phase 7 DLL into `bin\Release`.
- Typed SOLIDWORKS automation returned `UnloadAddIn=0; LoadAddIn=0; swSuccess=0`.
- Clean Release Rebuild to `C:\tmp\swclaude-phase7-rebuild\` succeeded with 0 warnings and 0 errors.
- `SelectionSummary` smoke test passed from the rebuilt DLL.

Next Phase 7 gate:
1. Visually confirm task pane shows `Review Selection`.
2. Test: component selection, face/edge/feature/dimension selection, and no-selection message.

---

Phases 4-6 are implemented, build-verified, deployed to the normal Release DLL path, and user-confirmed live in SolidWorks.

What changed:
- `ReviewPanel.cs` now has four buttons: `Review Active Model`, `QC Checklist`, `Connection Analysis`, and `Full Report`.
- `ClaudeClient.cs` now has `QcChecklistAsync`, `ConnectionAnalysisAsync`, and `FullReportAsync`.
- `ModelExtractor.cs` now includes assembly `Connections`.
- `MateExtractor.cs` walks mate subfeatures and adds `MateType = "NONE"` rows for components with no extracted mate.
- `ScreenshotCapture.cs` uses `IModelDocExtension.SaveAs3`; installed interop `29.5.1.1` does not expose `IModelView.SaveBitmap`.
- `ReportBuilder.cs` writes a self-contained HTML report next to the SolidWorks file, or `%TEMP%` for unsaved models.

Verification done:
- Reflection confirmed `IModelDocExtension.SaveAs3` and mate interfaces including `IMate2` / `IMateEntity2` are available.
- Normal Release restore/build compiled, but could not copy to `bin\Release\SwClaudeReview.dll` because SolidWorks PID `27060` is locking the loaded DLL.
- Clean Release Rebuild to `C:\tmp\swclaude-review-rebuild\` succeeded with 0 warnings and 0 errors.
- `ReportBuilder` smoke test passed from the rebuilt DLL.
- After SolidWorks was closed, normal Release `Restore;Build` succeeded with 0 warnings and 0 errors and copied the rebuilt DLL into `bin\Release`.
- Typed SolidWorks automation returned `UnloadAddIn=0; LoadAddIn=0; swSuccess=0`.
- Final process check showed only `sldworks_fs`, so reopen SolidWorks for visual gates.
- User live validation on 2026-05-06: "all work". Phase 4 QC Checklist, Phase 5 Connection Analysis, and Phase 6 Full Report gates are complete based on that live confirmation.

Next safe step:
1. Live-gate `Review Selection`: component selection, geometry/dimension selection, and no-selection message.

---

## Current State

Current operative state: Phases 1-6 are complete and live-confirmed. Phase 7 is deployed and loaded; only visual/behavior gates remain.

Phases 1â€“3 are complete and verified in production. The add-in loads in SolidWorks, captures model data, calls Claude, and displays a formatted design review in the task pane. Verified live against a real part file (`grow light multi core concept.SLDPRT`).

**Your job: implement Phases 4, 5, and 6 in order. Gate each phase before proceeding.**

---

## What The Add-in Does Today

Current source state supersedes the older list below: the source now has five buttons (`Review Active Model`, `QC Checklist`, `Connection Analysis`, `Review Selection`, `Full Report`), assembly `Connections`, selection extraction, screenshot capture via `SaveAs3`, and HTML report output.

- Task pane with one button: **"Review Active Model"**
- Extracts: document type, file path, active config, all configs, custom properties, mass, bounding box (parts), component list with properties + mass (assemblies)
- Sends JSON to `claude-sonnet-4-6` with a design review system prompt
- Displays Claude's markdown response in a `RichTextBox`
- Status label shows progress states

---

## Project Location

```
solidworks-api-research/solidworks-plugin/SwClaudeReview/
```

All source is in `src/`. Build scripts in `scripts/`.

---

## Environment Facts (do not change these)

| Fact | Value |
|---|---|
| SOLIDWORKS version | 29.5.1.0001 |
| Interop DLLs | `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist\` version `29.5.1.1` |
| Framework | .NET Framework 4.7.2 (targeting pack from NuGet: `Microsoft.NETFramework.ReferenceAssemblies.net472 1.0.3`) |
| Add-in GUID | `8d4025db-3f0a-4b6d-ae83-77d9527deae2` |
| MSBuild | `C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe` |
| RegAsm | `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe` |
| API key env var | `solid-claude-plugin` (falls back to `ANTHROPIC_API_KEY`) |
| Claude model | `claude-sonnet-4-6` |

---

## Current File Map

```
src/
  SwClaudeReviewAddin.cs   â€” ISwAddin entry point, creates task pane
  ReviewPanel.cs           â€” WinForms UserControl, Review button, status label, output box
  ModelExtractor.cs        â€” extracts ModelSummary from active SW document
  ClaudeClient.cs          â€” HTTP POST to Claude API, TLS 1.2 forced
```

### Key interop quirks already resolved

- `CreateTaskpaneView2` is on `ISldWorks`, not `ICommandManager` (29.5.1 interop)
- `GetPropertyNames` is `GetNames()` on this interop (not `GetPropertyNames2`)
- Component config name is `comp.ReferencedConfiguration` (not `GetConfigurationName()`)
- `dynamic` keyword requires `Microsoft.CSharp` â€” avoided; use `JObject.Parse` from Newtonsoft instead
- TLS 1.2 must be forced: `ServicePointManager.SecurityProtocol = Tls12 | Tls11`
- `Embed Interop Types = False` on all three SW Interop references â€” non-negotiable

---

## Build + Register Workflow

**Build:**
```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe' `
  'solidworks-plugin\SwClaudeReview\SwClaudeReview.sln' /t:Restore,Build /p:Configuration=Release /m
```

**Register (requires admin â€” use the pre-built script):**
```powershell
# writes to C:\Users\OriShavit\AppData\Local\Temp\sw-regasm.log
Start-Process powershell -Verb RunAs -Wait -ArgumentList `
  '-NoProfile -ExecutionPolicy Bypass -File C:\Users\OriShavit\AppData\Local\Temp\sw-regasm.ps1'
```

The `sw-regasm.ps1` script un-registers then re-registers using the Release DLL path. It already exists â€” do not recreate it.

**SolidWorks must be closed before build/register.** The DLL is locked while SW is running.

---

## Critical Rules â€” Never Violate

| Rule | Consequence |
|---|---|
| All SW API calls on main UI thread | Crash or silent failure |
| `Embed Interop Types = False` | `InvalidCastException` at every COM cast |
| No `Marshal.ReleaseComObject` in add-in | Double-free crash |
| Store `SldWorks` coclass as field | GC drops events silently |
| Use `JObject.Parse` not `dynamic` | `dynamic` requires `Microsoft.CSharp` reference which is not present |
| Force TLS 1.2 before `HttpClient` calls | Anthropic rejects TLS 1.0/1.1 â€” `HttpRequestException` |
| Null-check: `ActiveDoc`, `GetModelDoc2()`, `CreateMassProperty()`, `GetPartBox()`, `GetActiveConfiguration()` | NullReferenceException |

---

## Phase 4 â€” QC Checklist Button

**Goal:** Add a second button "QC Checklist" to the task pane. Same extraction, different Claude prompt. Outputs a physical inspection checklist for a tester holding the real part or assembly.

### UI change â€” `ReviewPanel.cs`

Add `QcBtn` below `ReviewBtn`. Extract shared logic into `RunReview(ReviewMode mode)`:

```csharp
public enum ReviewMode { DesignReview, QcChecklist }
```

Both buttons call `RunReview` with their respective mode. `ClaudeClient` dispatches to the correct method based on mode.

### New method â€” `ClaudeClient.QcChecklistAsync(ModelSummary summary)`

System prompt focus:
- Dimensions to measure and tolerances to verify (reference bounding box values from summary)
- Surfaces and edges to inspect: burrs, sharp edges, finish quality, flatness
- Assembly fit points and mating interfaces to check by hand
- Weight check: expected vs actual (use `MassKg` from summary, convert to grams for small parts)
- Material and finish confirmation steps
- Per-component checks for assemblies (iterate `Components` list)
- Flag any component named with "prototype", "concept", "WIP", "temp", or "v[0-9]" as requiring extra scrutiny

Output format: numbered checklist grouped by category, suitable for a printed QC sheet.

### Gate
- QC Checklist button returns a tester-ready checklist for a real part
- For an assembly: checklist includes a per-component section

---

## Phase 5 â€” Assembly Connection Analysis

**Goal:** Third button "Connections". For assemblies, walk the mate feature tree, extract how each component pair is joined, and have Claude infer connection type (weld, screw, snap, press-fit, adhesive, unknown) and flag missing or ambiguous connections.

### New data class â€” add to `ModelExtractor.cs`

```csharp
public class ConnectionSummary
{
    public string ComponentA { get; set; }
    public string ComponentB { get; set; }
    public string MateType { get; set; }       // "Coincident", "Concentric", "Distance", etc.
    public List<string> MateEntities { get; set; }  // face/edge/axis descriptions if available
    public bool IsSuppressed { get; set; }
}
```

Add `List<ConnectionSummary> Connections` to `ModelSummary` (populated for assemblies only).

### New file â€” `MateExtractor.cs`

Walk the feature tree looking for mate features:

```csharp
public static List<ConnectionSummary> Extract(IModelDoc2 swDoc)
{
    var list = new List<ConnectionSummary>();
    IFeature feat = swDoc.FirstFeature() as IFeature;
    while (feat != null)
    {
        if (feat.GetTypeName2() == "MateGroup")
        {
            IFeature subFeat = feat.GetFirstSubFeature() as IFeature;
            while (subFeat != null)
            {
                // each subFeat is an individual mate
                // GetSpecificFeature2() returns the mate data object
                // cast based on GetTypeName2(): "Coincident", "Concentric", "Distance", etc.
                ProcessMate(subFeat, list);
                subFeat = subFeat.GetNextSubFeature() as IFeature;
            }
        }
        feat = feat.GetNextFeature() as IFeature;
    }
    return list;
}
```

**Interop risk:** `IMateFeatureData` subtypes vary by mate type. Use reflection to confirm available types:
```powershell
Add-Type -Path 'C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist\SolidWorks.Interop.sldworks.dll'
[System.AppDomain]::CurrentDomain.GetAssemblies() | ForEach-Object { $_.GetTypes() } | Where-Object Name -match 'Mate' | Select-Object Name
```

If specific mate data interfaces are unavailable, fall back to `feat.GetTypeName2()` for mate type and component names from `feat.Name` parsing.

**Component pairs with zero mates** â€” after building the connection list, cross-reference against the component list. Any component with no entry in either `ComponentA` or `ComponentB` â†’ add a synthetic `ConnectionSummary` with `MateType = "NONE"`.

### New Claude method â€” `ClaudeClient.ConnectionAnalysisAsync(ModelSummary summary)`

Prompt instructs Claude to:
- Infer fastener type from mate type + component names (Concentric + "Bolt"/"Screw"/"M[0-9]" â†’ threaded fastener)
- Flag `MateType = "NONE"` as `[UNCONNECTED] â€” connection method not defined`
- Flag `IsSuppressed = true` as `[DISABLED MATE] â€” verify this is intentional`
- Identify likely weld zones (components named "Bracket", "Frame", "Plate" with coincident planar mates)
- Identify snap fits (thin-wall components with coincident + concentric mates, no fastener names)
- Output: table of component pairs â†’ inferred connection type â†’ confidence â†’ notes

### Gate
- Connections button on a simple assembly correctly identifies mate types
- Unconnected components are flagged

---

## Phase 6 â€” Viewport Screenshot + HTML Report

**Goal:** Fourth button "Full Report". Captures the current SolidWorks 3D viewport as a PNG, sends it to Claude as a multimodal message alongside the JSON, and saves a self-contained HTML report the user can print to PDF.

### Screenshot capture â€” new file `ScreenshotCapture.cs`

```csharp
public static string CaptureViewport(ISldWorks swApp)
{
    IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;
    if (swDoc == null) return null;

    string path = System.IO.Path.Combine(
        System.IO.Path.GetTempPath(), "swclaude_snapshot.png");

    // IModelView.SaveBitmap(filePath, width, height)
    // width=0, height=0 = use current view size
    IModelView view = swDoc.ActiveView as IModelView;
    if (view == null) return null;

    bool ok = view.SaveBitmap(path, 1280, 960);
    return ok ? path : null;
}
```

**Interop risk:** `IModelView.SaveBitmap` â€” confirm method exists on 29.5.1 interop:
```powershell
Add-Type -Path 'C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist\SolidWorks.Interop.sldworks.dll'
[SolidWorks.Interop.sldworks.IModelView].GetMethods() | Where-Object Name -match 'Bitmap|Save|Image' | Select-Object Name
```

If `SaveBitmap` is unavailable, fallback: use `IModelDoc2.Extension.SaveAs3` to a temp PNG path with `swSaveAsOptions_Silent`.

### Multimodal Claude call â€” update `ClaudeClient.cs`

Add overload `FullReportAsync(ModelSummary summary, string imagePath)`:

```csharp
// Build content array with image block + text block
var content = new JArray
{
    new JObject
    {
        ["type"] = "image",
        ["source"] = new JObject
        {
            ["type"]       = "base64",
            ["media_type"] = "image/png",
            ["data"]       = Convert.ToBase64String(File.ReadAllBytes(imagePath))
        }
    },
    new JObject
    {
        ["type"] = "text",
        ["text"] = "Review this SolidWorks model. The image shows the current 3D viewport.\n\n"
                 + JsonConvert.SerializeObject(summary, Formatting.Indented)
    }
};
```

System prompt for full report: combine design review + QC checklist + connection analysis into one structured output with clear section headers.

### HTML report â€” new file `ReportBuilder.cs`

```csharp
public static string BuildHtml(ModelSummary summary, string claudeResponse, string imagePath)
{
    string imageData = imagePath != null && File.Exists(imagePath)
        ? Convert.ToBase64String(File.ReadAllBytes(imagePath))
        : null;

    string imgTag = imageData != null
        ? $"<img src='data:image/png;base64,{imageData}' style='max-width:100%;border:1px solid #ccc;'/>"
        : "<p><em>No viewport image captured.</em></p>";

    // Convert Claude markdown to basic HTML (replace **bold**, bullet points, headers)
    string body = ConvertMarkdownToHtml(claudeResponse);

    return $@"<!DOCTYPE html>
<html><head><meta charset='utf-8'/>
<title>Claude Review â€” {summary.FilePath}</title>
<style>
  body {{ font-family: Segoe UI, sans-serif; max-width: 900px; margin: 40px auto; color: #222; }}
  h1 {{ font-size: 1.2em; color: #333; border-bottom: 2px solid #0078d4; padding-bottom: 6px; }}
  h2 {{ font-size: 1em; color: #0078d4; margin-top: 24px; }}
  table {{ border-collapse: collapse; width: 100%; margin: 12px 0; }}
  td, th {{ border: 1px solid #ddd; padding: 6px 10px; text-align: left; }}
  th {{ background: #f0f0f0; }}
  .meta {{ color: #666; font-size: 0.85em; margin-bottom: 20px; }}
  @media print {{ body {{ margin: 20px; }} }}
</style>
</head><body>
<h1>SolidWorks Claude Review</h1>
<div class='meta'>
  <strong>File:</strong> {summary.FilePath}<br/>
  <strong>Type:</strong> {summary.DocumentType} &nbsp;|&nbsp;
  <strong>Config:</strong> {summary.ActiveConfig}<br/>
  <strong>Generated:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}
</div>
{imgTag}
<hr/>
{body}
</body></html>";
}
```

Save report to same folder as the SolidWorks file:
```csharp
string dir    = Path.GetDirectoryName(summary.FilePath);
string stem   = Path.GetFileNameWithoutExtension(summary.FilePath);
string date   = DateTime.Now.ToString("yyyyMMdd-HHmm");
string report = Path.Combine(dir, $"{stem}_review_{date}.html");
File.WriteAllText(report, html, Encoding.UTF8);
```

Show path in status label. User opens in browser â†’ Ctrl+P â†’ Save as PDF.

### Gate
- Full Report on a part produces a valid HTML file with embedded screenshot and Claude analysis
- Full Report on an assembly includes connection analysis section
- HTML prints cleanly to PDF from Chrome/Edge (no clipped content, readable font size)

---

## Updated UI Layout â€” `ReviewPanel.cs`

Four buttons stacked at the top, output box fills the rest:

```
[ Review Active Model    ]   â† design review (existing)
[ QC Checklist           ]   â† Phase 4
[ Connection Analysis    ]   â† Phase 5 (assembly only â€” disable for parts)
[ Full Report            ]   â† Phase 6 (all modes + screenshot â†’ HTML)
[ status label           ]
[ RichTextBox output     ]
```

For "Connection Analysis": check `summary.DocumentType == "Assembly"` after extraction and show a message if it's a part.

---

## Validation Checklist

### Phases 1â€“3 (already done â€” do not re-implement)
- [x] Add-in loads without errors
- [x] Task pane opens with Review button and output area
- [x] ModelExtractor returns populated data for a part
- [x] Review button calls Claude and displays result (verified 2026-05-06)
- [x] API key read from `solid-claude-plugin` env var
- [x] No `Marshal.ReleaseComObject` in add-in code
- [x] `Embed Interop Types = False` on all SW Interop references
- [x] TLS 1.2 forced before HttpClient calls
- [x] Model ID is `claude-sonnet-4-6`

### Phase 4
- [x] QC Checklist button returns checklist for a part
- [x] QC Checklist on assembly includes per-component section

### Phase 5
- [x] Connection Analysis button works on a simple assembly
- [x] Unconnected components flagged
- [x] Button disabled/shows message for part documents

### Phase 6
- [x] Screenshot captured to temp PNG
- [x] Multimodal request sends image + JSON to Claude
- [x] HTML report saved next to SolidWorks file
- [x] Report opens in browser and prints to PDF cleanly
