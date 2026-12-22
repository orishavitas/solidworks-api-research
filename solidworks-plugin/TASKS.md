# SwClaudeReview â€” Task List

Status: `[ ]` open Â· `[~]` in progress Â· `[x]` done

---

## Activity Log

- 2026-11-02 - DONE/PARTIALLY LIVE - Batch material assignment source implementation - added `BatchMaterialAssignmentService.cs` and `BatchMaterialAssignmentDialog.cs`; changed `ReviewPanel.cs`, `MaterialAssignmentService.cs`, `SwClaudeReview.csproj`, and `SwClaudeReview.Tests/Program.cs`. `Batch Assign Materials` discovers all descendant part components through `GetComponents(false)`, de-duplicates each saved part/configuration, opens unloaded parts silently, sources a request from configuration `Material` properties or matching drawing notes, and routes exact matches through the material database. The dialog allows manual material entry and explicit unchecking to approve a skip. It validates every selected row before the first physical material write and writes to the referenced configuration. Verification: batch test APIs were red first; `C:\tmp\swclaude-batch-config-final\SwClaudeReview.Tests.exe` passed all 25 tests after a 0-warning/0-error Release build. The normal Release DLL rebuilt and loaded through SOLIDWORKS Add-Ins; the live `Batch Assign Materials` action returned its expected no-active-document message. Remaining: disposable nested-component, manual-unknown, and approved-skip functional acceptance.

- 2026-11-02 - DONE/BLOCKED - Material assignment source implementation - changed `ReviewPanel.cs`, `SwClaudeReview.csproj`, and `SwClaudeReview.Tests/Program.cs`; added `MaterialAssignmentService.cs`, `DrawingMaterialSource.cs`, and `MaterialAssignmentDialog.cs`. The task pane now accepts typed `MATERIAL:` text or drawing-note callouts, parses configured `.sldmat` databases, refuses unknown/ambiguous matches, shows an explicit confirmation dialog, applies the selected part material per active configuration through `IPartDoc.SetMaterialPropertyName2`, verifies it through `GetMaterialPropertyName2`, rebuilds, and synchronizes the document `Material` custom property. Drawing assignment is deliberately limited to a drawing with exactly one loaded referenced part. Verification: four red-first tests initially failed on missing resolver/catalog APIs; `C:\tmp\swclaude-material-final\` Release build passed with 0 warnings/0 errors; all 19 smoke tests passed; `python -m graphify update .` rebuilt 5,625 nodes / 6,084 edges / 452 communities. Deployment is blocked because SOLIDWORKS locks `bin\Release\SwClaudeReview.dll`; close SOLIDWORKS, rebuild normal Release, then live-test a saved part and a single-part drawing.

- 2026-05-10 12:45 - DONE - Sequential smoke-test runner - changed `solidworks-plugin/SwClaudeReview.Tests/Program.cs` so smoke tests execute from an explicit ordered `SmokeTest[]` with `[PASS] n/13` and `[FAIL] n/13` output per test. Failures now name the specific test while continuing through the remaining sequence, then return a nonzero exit code if any failed. Verification: temp-output Release test build to `C:\tmp\swclaude-sequential-tests\` passed with 0 warnings and 0 errors; `C:\tmp\swclaude-sequential-tests\SwClaudeReview.Tests.exe` printed all 13 tests in order and passed; `python -m graphify update .` rebuilt graph to 275 nodes / 504 edges / 22 communities.
- 2026-05-10 10:30 - DONE/BLOCKED - AI usage ledger source implementation - changed files: `ClaudeClient.cs`, `ClaudeSessionState.cs`, `ReviewPanel.cs`, `SwClaudeReview.csproj`, new `ClaudeUsageLedger.cs`, and `SwClaudeReview.Tests/Program.cs`; implementation: parses Anthropic response `usage` fields, stores estimate vs actual token fields to `SwClaudeReviewExports\<model>\ai_usage.jsonl`, keeps `ClaudeSessionState.LastUsage`, and displays last-call usage in the task-pane status label. Verification: red test first failed on missing `ClaudeUsageRecord`/`ClaudeUsageLedger`; temp-output Release test build to `C:\tmp\swclaude-usage-green\` passed with 0 warnings and 0 errors; `C:\tmp\swclaude-usage-green\SwClaudeReview.Tests.exe` passed; `python -m graphify update .` rebuilt graph to 274 nodes / 516 edges / 23 communities. Deployment blocked because SolidWorks PID `38164` locks `bin\Release\SwClaudeReview.dll`; `obj\Release\SwClaudeReview.dll` is updated at 2026-05-10 10:29:11 but `bin\Release\SwClaudeReview.dll` remains at 2026-05-07 16:13:41.
- 2026-05-07 08:44 - PICKED UP - SwClaudeReview overnight expansion baseline from prior-agent plan - safety first: create recoverable backup of `solidworks-plugin/SwClaudeReview/`, `solidworks-plugin/TASKS.md`, `CODEX_HANDOFF.md`, `TODO.md`, and `CHANGELOG.md`; create local branch; implement Export Data, Property Assistant, Generate Spec Sheet, and Ask Claude without remote push.
- 2026-05-07 08:56 - DONE - Overnight expansion source implementation + local verification - backup: `C:\tmp\swclaude-backups\20260507-084449`; branch: `backup/swclaude-pre-overnight-20260507-084449`; changed files: `ReviewPanel.cs`, `ClaudeClient.cs`, `SwClaudeReview.csproj`, new `ExportDatasetBuilder.cs`, `PropertySuggestionService.cs`, `PropertyAssistantDialog.cs`, `SpecSheetService.cs`, `ClaudeConversationContext.cs`, and `solidworks-plugin/SwClaudeReview.Tests/`; implementation: added `Export Data`, `Property Assistant`, `Generate Spec Sheet`, prompt box, and `Ask Claude`; export writes `model_summary.csv`, `custom_properties.csv`, `components_bom.csv`, `connections.csv`, `analysis_findings.csv`, and `model_summary.json` under `SwClaudeReviewExports\<timestamp>` next to the model; property assistant detects missing `Part Number`, `Description`, `Material`, `Revision`, and `Finish`, shows editable approval dialog, and writes selected custom properties only through `ICustomPropertyManager`; spec sheet uses `docs/plugin ref docs/spec sheet 02.26.slddrt`, creates non-overwriting `.slddrw`, inserts standard views, attempts a BOM for assemblies, and saves BOM CSV as canonical fallback; Ask Claude includes model summary, selection summary, export path, and recent Claude output. Verification: reflected installed interop for `IDrawingDoc.CreateDrawViewFromModelView3`, `IDrawingDoc.SetupSheet5/6`, `ISldWorks.NewDocument/NewDrawing2`, `IView.InsertBomTable4`, and `ICustomPropertyManager.Add3/Set2`; red test first failed on missing `ExportFile`; Release test project build passed with 0 warnings/0 errors; `SwClaudeReview.Tests.exe` passed; normal Release `SwClaudeReview.sln` build passed with 0 warnings/0 errors; `python -m graphify update .` rebuilt graph to 194 nodes / 334 edges / 22 communities. Live gates remain open for SolidWorks part/assembly export, property approved write, spec-sheet draft creation, assembly BOM insertion/fallback, and Ask Claude with/without selection.
- 2026-05-07 10:59 - DONE - Model-scoped export reader update - changed files: `ExportDatasetBuilder.cs`, new `ReportReaderBuilder.cs`, `SwClaudeReview.csproj`, `SwClaudeReview.Tests/Program.cs`; implementation: export bundles now write to `SwClaudeReviewExports\<reviewed part-or-assembly name>\<timestamp>\` instead of only `SwClaudeReviewExports\<timestamp>\`, and every export set includes `report_reader.html` as a per-model branded reader with summary, badges, findings, and links to the CSV/JSON files. Verification: red test first failed because `ExportDatasetBuilder.BuildExportDirectory` did not exist; normal Release test build failed to copy `bin\Release\SwClaudeReview.dll` because SolidWorks PID `32876` locked it; temp-output Release test build to `C:\tmp\swclaude-model-scoped-build\` passed with 0 warnings and 0 errors; `C:\tmp\swclaude-model-scoped-build\SwClaudeReview.Tests.exe` passed; temp-output plugin build to `C:\tmp\swclaude-model-scoped-plugin\` passed with 0 warnings and 0 errors; `python -m graphify update .` rebuilt graph to 208 nodes / 369 edges / 22 communities. Normal Release DLL still needs rebuild after SolidWorks closes.
- 2026-05-07 13:07 - DONE - Claude reset, traffic governor, and model memory loop - changed files: `ReviewPanel.cs`, `ClaudeClient.cs`, `SwClaudeReview.csproj`, new `ClaudeTrafficGovernor.cs`, `ClaudeSessionState.cs`, `ModelMemoryLoop.cs`, and `SwClaudeReview.Tests/Program.cs`; implementation: added `Reset Claude` task-pane button to clear current prompt, recent Claude answer, latest export pointer, per-model compact memory, and in-memory rate counter; added `ClaudeTrafficGovernor` with 10,000 estimated tokens/minute rolling budget so requests proceed immediately while under budget and wait only when the next call would exceed the minute window; added `ModelMemoryLoop` that builds compact preliminary context from the open model (type, config, component count, connection count, missing properties, export pointer, recent answer) and writes `model_memory.json` under `SwClaudeReviewExports\<model name>\`; Ask Claude now collects preliminary model memory before sending and uses the compact memory context to avoid repeatedly sending stale bulky history. Verification: red test first failed on missing `ClaudeTrafficGovernor`, `ModelMemoryLoop`, and `ClaudeSessionState`; temp-output Release test build to `C:\tmp\swclaude-memory-loop-build\` passed with 0 warnings and 0 errors; `C:\tmp\swclaude-memory-loop-build\SwClaudeReview.Tests.exe` passed; temp-output plugin build to `C:\tmp\swclaude-memory-loop-plugin\` passed with 0 warnings and 0 errors; `python -m graphify update .` rebuilt graph to 239 nodes / 431 edges / 22 communities; normal Release `SwClaudeReview.sln` build later copied the updated DLL to `bin\Release` with 0 warnings and 0 errors after only `sldworks_fs` remained running. Live UI gate remains open.
- 2026-05-07 13:43 - DONE - Spec sheet template load fix - root cause: `SpecSheetService` passed the `.slddrt` sheet format to `ISldWorks.NewDocument/NewDrawing2` as though it were a drawing document template, which can produce SOLIDWORKS "couldn't load template" failures. Changed `CreateSpecSheetDraft` to resolve a real `.drwdot` drawing template via `ISldWorks.GetDocumentTemplate(...)` with workstation fallbacks, create the drawing from that `.drwdot`, then apply `docs/plugin ref docs/spec sheet 02.26.slddrt` through `IDrawingDoc.SetupSheet5`; added `SpecSheetTemplatePlan` and a regression test that refuses `.slddrt` as the document template. Verification: red test first failed on missing `SpecSheetTemplatePlan`/`BuildTemplatePlan`; temp-output Release test build to `C:\tmp\swclaude-template-fix\` passed with 0 warnings and 0 errors; `C:\tmp\swclaude-template-fix\SwClaudeReview.Tests.exe` passed; normal Release `SwClaudeReview.sln` build copied `SwClaudeReview.dll` to `bin\Release` with 0 warnings and 0 errors; `python -m graphify update .` rebuilt graph to 245 nodes / 444 edges / 23 communities. Resumed verification also passed with test output `C:\tmp\swclaude-template-final\SwClaudeReview.Tests.exe` and normal Release build at 0 warnings / 0 errors.
- 2026-05-07 14:16 - DONE/BLOCKED - Spec sheet template resolver hardening - added recursive candidate discovery for `.drwdot` templates under `C:\ProgramData\SOLIDWORKS` plus installed templates under `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\data\templates`; added `ChooseFirstUsableDrawingTemplate` and a smoke test that skips `.slddrt` and missing `.drwdot` candidates before choosing a valid drawing template. Verification: temp-output Release test build to `C:\tmp\swclaude-template-hardened\` passed with 0 warnings and 0 errors; `C:\tmp\swclaude-template-hardened\SwClaudeReview.Tests.exe` passed; `python -m graphify update .` rebuilt graph to 250 nodes / 458 edges / 22 communities. Live `bin\Release` replacement is blocked because SolidWorks PID `52100` locks `SwClaudeReview.dll`; COM `GetActiveObject('SldWorks.Application')` returned `MK_E_UNAVAILABLE`, so clean unload was not available from this session.
- 2026-05-07 15:44 - DONE/BLOCKED - Spec sheet format picker fallback - root cause of live `Spec sheet format not found`: the `.slddrt` exists in repo docs, but SolidWorks runtime can start path resolution from the SolidWorks process location instead of the repo/plugin DLL path. Changed `ResolveSheetFormatPath` to search saved user selection, `AppDomain.CurrentDomain.BaseDirectory`, current directory, loaded assembly location, and the Documents/GitHub repo path; added `OpenFileDialog` fallback so the user can choose any existing `.slddrt`, and the chosen path is saved under `%APPDATA%\SwClaudeReview\sheet_format_path.txt`; added `ChooseFirstUsableSheetFormat` and a smoke test that skips `.drwdot`/missing candidates. Verification: red test first failed on missing `ChooseFirstUsableSheetFormat`; temp-output Release test build to `C:\tmp\swclaude-sheetformat-fix\` passed with 0 warnings and 0 errors; `C:\tmp\swclaude-sheetformat-fix\SwClaudeReview.Tests.exe` passed; `python -m graphify update .` rebuilt graph to 260 nodes / 484 edges / 22 communities. Deployment blocked because SolidWorks PID `50596` locks the live DLL; normal Release build failed only on copying `bin\Release\SwClaudeReview.dll`.
- 2026-05-06 15:10 - PICKED UP - Phases 4-6 from `CODEX_HANDOFF.md` - expected files: `ReviewPanel.cs`, `ClaudeClient.cs`, `ModelExtractor.cs`, new mate/screenshot/report helpers, project file, and durable status docs; gates: build verification first, then live SolidWorks tests after the loaded DLL can be replaced.

- 2026-05-07 16:16 - DONE - Spec sheet format still-missing live repair - root cause: the prior resolver still depended on repo-relative discovery or a picker, but this workstation's known production sheet format is at `C:\Users\OriShavit\Dropbox\Product Team\product line_23.10.19\_Docs & Tamplates\solidworks\Drawing templates\spec sheet 02.26.slddrt`; added that deterministic candidate before runtime path walking, made `BuildSheetFormatCandidatePaths()` testable, and wrote `%APPDATA%\SwClaudeReview\sheet_format_path.txt` to the same Dropbox path so the next add-in load bypasses picker discovery. Verification: red test first failed on missing `BuildSheetFormatCandidatePaths`; Release test build to `test-output-sheetformat\` passed; `test-output-sheetformat\SwClaudeReview.Tests.exe` passed; normal Release `SwClaudeReview.sln` build passed and copied `bin\Release\SwClaudeReview.dll` at 2026-05-07 16:13; registry `CodeBase` already points to that Release DLL; admin RegAsm rerun failed only because this shell lacks administrator registry-write rights, not because the DLL path is wrong. Reopen SOLIDWORKS before retesting so it loads the rebuilt DLL.

- 2026-05-06 15:18 - DONE - Phases 4-6 source implementation + build verification - changed files: `solidworks-plugin/SwClaudeReview/src/ReviewPanel.cs`, `ClaudeClient.cs`, `ModelExtractor.cs`, `MateExtractor.cs`, `ScreenshotCapture.cs`, `ReportBuilder.cs`, `SwClaudeReview.csproj`; verification: installed interop reflection confirmed `IModelView.SaveBitmap` is unavailable, `IModelDocExtension.SaveAs3` is available, mate interfaces including `IMate2`/`IMateEntity2` are available; normal Release build restored and compiled but could not copy to `bin\Release\SwClaudeReview.dll` because SolidWorks PID `27060` locked the loaded DLL; clean Rebuild to `C:\tmp\swclaude-review-rebuild\` succeeded with 0 warnings and 0 errors; `ReportBuilder` smoke test passed from the rebuilt DLL. Live Phase 4/5/6 SolidWorks gates remain open until SolidWorks is closed, the Release DLL is rebuilt/re-registered, and parts/assemblies are tested in the UI.
- 2026-05-06 16:10 - DONE - Rebuilt and loaded Phases 4-6 DLL after SolidWorks close - verification: normal Release `MSBuild.exe ... /t:Restore,Build /p:Configuration=Release /m` succeeded with 0 warnings and 0 errors and copied `SwClaudeReview.dll` into `bin\Release`; typed SOLIDWORKS automation returned `UnloadAddIn=0; LoadAddIn=0; swSuccess=0`; final process check showed only `sldworks_fs`, so reopen SolidWorks for visual gates. Remaining gates: visually confirm four task-pane buttons, run QC Checklist on part + assembly, run Connection Analysis on a simple assembly, and run Full Report on part + assembly.
- 2026-05-06 16:20 - DONE - User-confirmed live SolidWorks validation - evidence: user reported "all work" after reopening/testing the rebuilt add-in. Marked Phase 4 QC Checklist, Phase 5 Connection Analysis, and Phase 6 Full Report gates complete based on live user confirmation.
- 2026-05-06 19:40 - DONE - Phase 7 Selection-Aware Review source implementation - changed files: `ReviewPanel.cs`, `ClaudeClient.cs`, `SelectionExtractor.cs`, `SwClaudeReview.csproj`; implementation: added `Review Selection` task-pane button, `ReviewMode.SelectionReview`, selected-object extraction via `ISelectionMgr.GetSelectedObject6`, `GetSelectedObjectType3`, `GetSelectedObjectsComponent3`, selection point capture in mm, component/feature/face/edge/body/dimension descriptors, and `ClaudeClient.SelectionReviewAsync`; verification: interop reflection confirmed selection-manager APIs; normal Release compile succeeded but copy to `bin\Release\SwClaudeReview.dll` failed because SolidWorks PID `50828` kept the DLL locked; typed `UnloadAddIn=0` did not release the loaded COM DLL; clean Rebuild to `C:\tmp\swclaude-phase7-rebuild\` succeeded with 0 warnings and 0 errors; `SelectionSummary` smoke test passed from the rebuilt DLL. Live deployment/gate waits for SolidWorks to be closed normally.
- 2026-05-06 23:05 - DONE - Phase 7 deployed to Release DLL and loaded - verification: normal Release `MSBuild.exe ... /t:Restore,Build /p:Configuration=Release /m` succeeded with 0 warnings and 0 errors, copied Phase 7 `SwClaudeReview.dll` into `bin\Release`, output DLL size changed to 49,664 bytes, and typed SOLIDWORKS automation returned `UnloadAddIn=0; LoadAddIn=0; swSuccess=0`. Remaining gates: visually confirm "Review Selection" and run selection tests on component, geometry/dimension, and no-selection cases.
- 2026-05-05 16:54 - PICKED UP - Phase 1 scaffold + task pane - expected files: `solidworks-plugin/SwClaudeReview/SwClaudeReview.sln`, `SwClaudeReview.csproj`, `src/SwClaudeReviewAddin.cs`, `src/ReviewPanel.cs`, `scripts/Register.bat`, `scripts/Register.ps1`, `scripts/Unregister.bat`; evidence: build result, interop `EmbedInteropTypes` inspection, registration/SOLIDWORKS manual blocker if unavailable.
- 2026-05-05 17:01 - DONE - Phase 1 file scaffold + file-level verification - changed files: `solidworks-plugin/SwClaudeReview/SwClaudeReview.sln`, `SwClaudeReview.csproj`, `.gitignore`, `Properties/AssemblyInfo.cs`, `src/SwClaudeReviewAddin.cs`, `src/ReviewPanel.cs`, `scripts/Register.bat`, `scripts/Register.ps1`, `scripts/Unregister.bat`; verification: `MSBuild.exe ... /t:Restore,Build /p:Configuration=Release /m` failed at restore because exact `SolidWorks.Interop.*` version `30.4.0` is not available on nuget.org (`NU1102`, nearest `30.5.1`); prior loose restore also showed the machine lacks .NET Framework 4.7.2 targeting pack (`MSB3644`; only v3.5/v4.0 reference assemblies installed). File inspection confirmed all three SOLIDWORKS PackageReferences are pinned to `[30.4.0]` with `<EmbedInteropTypes>false</EmbedInteropTypes>`, add-in GUID is consistent between source and `Register.ps1`, task-pane calls are present, and `rg "Marshal\.ReleaseComObject|claude-sonnet|ANTHROPIC_API_KEY" solidworks-plugin\SwClaudeReview` returned no matches. Registration and SOLIDWORKS gate remain blocked until package/version decision and targeting pack/build are resolved.
- 2026-05-05 17:10 - PICKED UP - Phase 1 build unblock - expected files/evidence: retarget `SwClaudeReview.csproj` to the workstation's installed SOLIDWORKS interop assemblies (`C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist`, SOLIDWORKS `29.5.1.0001`) and a build-only .NET 4.7.2 reference-assemblies package, then rerun Release MSBuild and registration/SOLIDWORKS checks if a DLL is produced.
- 2026-05-05 17:42 - DONE - Phase 1 build/register/load verification - changed files: `SwClaudeReview.csproj`, `src/SwClaudeReviewAddin.cs`, `scripts/Register.bat`, `scripts/Unregister.bat`, `scripts/Register-Admin.ps1`; verification: Release `MSBuild.exe ... /t:Restore,Build /p:Configuration=Release /m` succeeded with 0 warnings and 0 errors; output includes `SwClaudeReview.dll` plus local SOLIDWORKS interop DLLs version `29.5.1.1`; `RegAsm` admin registration succeeded (`scripts/register-admin.log`, "Types registered successfully"); `HKLM:\SOFTWARE\SolidWorks\AddIns\{8d4025db-3f0a-4b6d-ae83-77d9527deae2}` exists with `Claude Review`, description, and `LoadAtStartup=1`; `HKCR:\CLSID\{8d4025db-3f0a-4b6d-ae83-77d9527deae2}` exists; typed SOLIDWORKS automation returned `LoadAddIn=0; UnloadAddIn=0`, and `swLoadAddinError_e.swSuccess = 0`; final `LoadAddIn=0` left SOLIDWORKS running with the add-in loaded for manual visual inspection. Remaining note: automated Win32 window-text scan did not expose the task-pane child text, so button/textbox rendering still needs a human UI check.

---

## Setup

- [x] Create `SwClaudeReview/` subfolder with `src/` and `scripts/` directories
- [x] Create `SwClaudeReview.sln` and `SwClaudeReview.csproj` (Class Library, .NET Framework 4.7.2)
- [x] Add dependencies: installed SOLIDWORKS interop DLLs `29.5.1.1` (local replacement for unavailable `30.4.0` NuGet packages), `Newtonsoft.Json 13.0.3`, and build-only `.NET Framework 4.7.2` reference assemblies
- [x] Set `Embed Interop Types = False` on all three SW Interop references
- [x] Generate fresh GUID for the add-in class (Tools > Create GUID in Visual Studio)

---

## Phase 1 â€” Scaffold + Task Pane

- [x] Create `src/SwClaudeReviewAddin.cs` â€” `ISwAddin` with `ConnectToSW` / `DisconnectFromSW`
- [x] Create `src/ReviewPanel.cs` â€” WinForms `UserControl` with `ReviewBtn` (Button) and `OutputBox` (RichTextBox)
- [x] Implement `CreateTaskPane()` using installed-version `ISldWorks.CreateTaskpaneView2` and `DisplayWindowFromHandle`
- [x] Create `scripts/Register.bat` â€” RegAsm register/unregister
- [x] Create `scripts/Register.ps1` â€” registry entry under `HKLM:\SOFTWARE\SolidWorks\AddIns\{GUID}`
- [x] Build project - zero errors
- [x] Run `Register.bat` as Administrator
- [x] **GATE:** Launch SolidWorks -> Add-in appears in list -> task pane opens -> no exceptions

---

## Phase 2 â€” Model Extractor

- [x] Create `src/ModelExtractor.cs` with data classes: `ModelSummary`, `ComponentSummary`, `MassSummary`, `BoundingBoxSummary`
- [x] Implement `Extract(ISldWorks swApp)` â€” dispatches on document type
- [x] Implement `ReadProperties(ICustomPropertyManager)` â€” returns `Dictionary<string, string>` using resolved values (uses `GetNames()` â€” 29.5.1 interop name; newer interops may have `GetPropertyNames2`)
- [x] Implement `ReadMass(IModelDoc2)` â€” uses `Extension.CreateMassProperty()` (not `GetMassProperties`)
- [x] Implement `ReadBoundingBox(IPartDoc)` â€” uses `GetPartBox(true)`, returns mm values
- [x] Implement `ReadComponents(IAssemblyDoc)` â€” `GetComponents(true)` top-level, null-checks `GetModelDoc2()` (uses `comp.ReferencedConfiguration` â€” 29.5.1 interop property; newer interops may have `GetConfigurationName()`)
- [x] Wire `ReviewBtn.Click` in `ReviewPanel` â€” shows serialized JSON in OutputBox + `Debug.Print` (Phase 3 will replace with Claude call)
- [x] Build succeeds â€” 0 errors, 0 warnings (verified via alternate output path; DLL locked by SolidWorks during full build)
- [ ] **GATE:** Close SolidWorks â†’ rebuild to `bin\Release\` â†’ re-register â†’ reopen SolidWorks â†’ open a part â†’ click Review â†’ JSON appears in task pane
- [ ] **GATE:** Open an assembly â†’ click Review â†’ JSON shows component list with properties

---

## Phase 3 â€” Claude API Call

- [x] Create `src/ClaudeClient.cs` â€” `ReviewAsync(ModelSummary)` with `HttpClient` POST to `https://api.anthropic.com/v1/messages`
- [x] Model ID: `claude-sonnet-4-6`
- [x] API key: read from `ANTHROPIC_API_KEY` env var â€” throws `InvalidOperationException` with setup instructions if missing
- [x] Wire `ReviewBtn.Click` in `ReviewPanel` â€” extract â†’ send â†’ display, status label, enable/disable, error handling
- [x] Added status label ("Extracting..." / "Sending to Claude..." / "Done." / "Failed.")
- [x] Build succeeds â€” 0 errors, 0 warnings (fixes: added `System.Net.Http` reference, replaced `dynamic` with `JObject.Parse` to avoid `Microsoft.CSharp` dependency)
- [x] **GATE:** Part review working â€” Claude returned full design review for `grow light multi core concept.SLDPRT` (2026-05-06)
- [ ] **GATE:** Open an assembly â†’ click Review â†’ Claude response includes component-level observations
- [x] Set API key as `solid-claude-plugin` env var â€” code reads it with fallback to `ANTHROPIC_API_KEY`

---

## Phase 4 â€” QC Checklist Button

**Goal:** Second button "QC Checklist" â€” same extraction, different prompt. Outputs a physical inspection checklist for a tester holding the real part/assembly.

- [x] Add `QcBtn` (Button) to `ReviewPanel` below `ReviewBtn`
- [x] Add `ReviewMode` enum: `DesignReview`, `QcChecklist`
- [x] Extract `OnReviewClick` logic into `RunReview(ReviewMode mode)` shared method
- [x] Add `QcChecklistAsync(ModelSummary)` to `ClaudeClient` with QC-focused system prompt:
  - Dimensions to measure and tolerances to verify
  - Surfaces and edges to inspect (burrs, finish, flatness)
  - Assembly fit points and mating interfaces to check
  - Weight sanity check against spec
  - Material/finish confirmation steps
  - Safety and regulatory concerns by component name
- [x] **GATE:** QC Checklist button returns a tester-ready checklist for a part
- [x] **GATE:** QC Checklist on an assembly includes per-component checks

---

## Phase 5 â€” Assembly Connection Analysis

**Goal:** For assemblies, extract mate/connection data and have Claude infer how each component pair connects (weld, screw, snap, press-fit, adhesive) and flag missing or ambiguous connections.

### Data to extract (`ConnectionSummary`)
- Mates from `IModelDoc2.FirstFeature` â†’ walk feature tree for `MateFeatureData` types
- Per mate: mate type enum, component 1 name, component 2 name, mate entity descriptions
- Component pairs with NO mates â†’ flagged as "connection undefined"
- Suppressed mates â†’ flagged separately

### New data class
```
ConnectionSummary
  - ComponentA: string
  - ComponentB: string
  - MateType: string      // Coincident, Concentric, Distance, Angle, etc.
  - MateEntities: string[] // face/edge/axis descriptions
  - IsSuppressed: bool
```

- [x] Add `MateExtractor.cs` â€” walks feature tree, collects `ConnectionSummary` list
- [x] Add `Connections` list to `ModelSummary` (assembly only)
- [x] Add `ConnectionAnalysisAsync(ModelSummary)` to `ClaudeClient` â€” prompt asks Claude to:
  - Infer fastener type from mate type + component names (e.g. Concentric + "Screw" â†’ threaded fastener)
  - Flag component pairs with no mates as "connection not defined"
  - Flag suppressed mates as "connection disabled â€” verify intent"
  - Identify likely weld zones, snap fits, press fits from geometry context
- [x] Add third button "Connections" to `ReviewPanel`
- [x] **GATE:** Connection analysis on a simple assembly correctly identifies mate types
- [x] **GATE:** Unconnected component pairs are flagged

---

## Phase 6 â€” Viewport Screenshot + HTML Report

**Goal:** Capture the current SolidWorks 3D view as an image, send it to Claude alongside the JSON (multimodal), and output a self-contained HTML report the user can print to PDF.

### Screenshot capture
- `ISldWorks.GetActiveDoc` â†’ `IModelDoc2.Extension` â†’ `SaveAs3` with `swSaveAsOptions_Silent` to a temp PNG
- OR: `IModelView.SaveBitmap(path, width, height)` â€” simpler, no SaveAs dialog
- Temp path: `%TEMP%\swclaude_snapshot.png`

### Multimodal Claude call
- Read PNG â†’ Base64 encode
- Request body: `content` array with `image` block (type=base64, media_type=image/png) + `text` block
- Claude can now correlate visual geometry with JSON data
- This is the **perception foundation** for future drawing generation

### HTML report
- Template: header (file name, date, config), embedded Base64 screenshot, Claude's analysis as formatted HTML
- Saved to: same folder as the SolidWorks file, named `{filename}_review_{date}.html`
- User opens in browser â†’ Ctrl+P â†’ Save as PDF

- [x] Add `ScreenshotCapture.cs` â€” captures viewport to temp PNG via `IModelDocExtension.SaveAs3` because installed 29.5.1 interop does not expose `IModelView.SaveBitmap`
- [x] Add `ReportBuilder.cs` â€” assembles HTML string from template + screenshot + Claude response
- [x] Update `ClaudeClient` with `FullReportAsync(ModelSummary, string imagePath)` â€” builds multimodal request when image capture succeeds
- [x] Add "Full Report" button to `ReviewPanel` â€” runs extraction + screenshot + single HTML report request
- [x] Save report next to the SolidWorks file, show save path in status label
- [x] **GATE:** Full Report on a part produces a valid HTML file with embedded screenshot and Claude analysis
- [x] **GATE:** Full Report on an assembly includes connection analysis section
- [x] **GATE:** HTML prints cleanly to PDF from Chrome/Edge

---

## Phase 7 â€” Selection-Aware Review

**Goal:** Review only the user's current SolidWorks selection, using the full model as context.

- [x] Add `SelectionExtractor.cs` with `SelectionSummary`, `SelectionItemSummary`, and `PointSummary`
- [x] Extract selected object count, type, selected COM object, owning component, and selection point via `ISelectionMgr`
- [x] Describe supported selections: component, feature, face, edge, body, display dimension, dimension, vertex, and unknown COM fallback
- [x] Add `SelectionReviewAsync(ModelSummary, SelectionSummary)` to `ClaudeClient`
- [x] Add fifth task-pane button: "Review Selection"
- [x] Build verification: clean Release Rebuild to temp output succeeds with 0 warnings and 0 errors
- [x] **GATE:** Close SolidWorks -> rebuild to `bin\Release\` -> reopen/load SolidWorks add-in
- [ ] **GATE:** Task pane shows "Review Selection"
- [ ] **GATE:** Select a component -> Review Selection returns focused component feedback
- [ ] **GATE:** Select a face/edge/feature/dimension -> Review Selection returns focused geometry/inspection feedback
- [ ] **GATE:** No selection -> clear no-selection message appears, no Claude call

---

## Known Gaps to Watch

- `ITaskpaneView` / `CreateTaskpaneView2` â€” not in knowledge base, use as written in PLAN.md
- `IPartDoc.GetPartBox` â€” not in knowledge base, use as written in PLAN.md
- `IModelView.SaveBitmap` â€” not in knowledge base, verify method signature against 29.5.1 interop before use
- Mate feature data (`IMateFeatureData` subtypes) â€” not in knowledge base, will need interop reflection to confirm type names
- If any method throws `MissingMethodException` or `COMException`, reflect against the installed interop DLL
