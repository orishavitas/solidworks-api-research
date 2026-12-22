# SwClaudeReview — Task List

Status: `[ ]` open · `[~]` in progress · `[x]` done

---

## Activity Log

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

## Phase 1 — Scaffold + Task Pane

- [x] Create `src/SwClaudeReviewAddin.cs` — `ISwAddin` with `ConnectToSW` / `DisconnectFromSW`
- [x] Create `src/ReviewPanel.cs` — WinForms `UserControl` with `ReviewBtn` (Button) and `OutputBox` (RichTextBox)
- [x] Implement `CreateTaskPane()` using installed-version `ISldWorks.CreateTaskpaneView2` and `DisplayWindowFromHandle`
- [x] Create `scripts/Register.bat` — RegAsm register/unregister
- [x] Create `scripts/Register.ps1` — registry entry under `HKLM:\SOFTWARE\SolidWorks\AddIns\{GUID}`
- [x] Build project - zero errors
- [x] Run `Register.bat` as Administrator
- [~] **GATE:** Launch SolidWorks -> Add-in appears in list -> task pane opens -> no exceptions

---

## Phase 2 — Model Extractor

- [ ] Create `src/ModelExtractor.cs` with data classes: `ModelSummary`, `ComponentSummary`, `MassSummary`, `BoundingBoxSummary`
- [ ] Implement `Extract(ISldWorks swApp)` — dispatches on document type
- [ ] Implement `ReadProperties(ICustomPropertyManager)` — returns `Dictionary<string, string>` using resolved values
- [ ] Implement `ReadMass(IModelDoc2)` — uses `Extension.CreateMassProperty()` (not `GetMassProperties`)
- [ ] Implement `ReadBoundingBox(IPartDoc)` — uses `GetPartBox(true)`, returns mm values
- [ ] Implement `ReadComponents(IAssemblyDoc)` — `GetComponents(true)` top-level, null-checks `GetModelDoc2()`
- [ ] Add `Debug.Print` of serialized `ModelSummary` in `ReviewBtn.Click` handler (temporary, remove in Phase 3)
- [ ] **GATE:** Open a part → click Review → Debug output shows populated `ModelSummary` with mass + bounding box
- [ ] **GATE:** Open an assembly → click Review → Debug output shows component list with properties

---

## Phase 3 — Claude API Call

- [ ] Create `src/ClaudeClient.cs` — `ReviewAsync(ModelSummary)` with `HttpClient` POST to `https://api.anthropic.com/v1/messages`
- [ ] Model ID: `claude-sonnet-4-6` (not the stale ID from CODEX spec)
- [ ] API key: read from `ANTHROPIC_API_KEY` env var — throw `InvalidOperationException` if missing
- [ ] Wire `ReviewBtn.Click` in `ReviewPanel` — extract → send → display, with enable/disable and error handling
- [ ] Pass `ISldWorks` reference into `ReviewPanel` constructor
- [ ] Set `ANTHROPIC_API_KEY` user environment variable, restart SolidWorks
- [ ] **GATE:** Open a part → click Review → Claude response appears in task pane
- [ ] **GATE:** Open an assembly → click Review → Claude response includes component-level observations
- [ ] Remove `Debug.Print` from Phase 2

---

## Polish (post-Phase 3)

- [ ] Add status label showing "Extracting..." / "Reviewing..." / "Done" states
- [ ] Handle HTTP errors gracefully (rate limit, auth failure, network timeout)
- [ ] Add "Copy to Clipboard" button on the output box
- [ ] Consider: save last review to `%TEMP%\swclaude_last_review.txt` for external access
- [ ] Consider: add a CommandManager button as alternative to task pane button

---

## Known Gaps to Watch

- `ITaskpaneView` / `CreateTaskpaneView2` — not in knowledge base, use as written in PLAN.md
- `IPartDoc.GetPartBox` — not in knowledge base, use as written in PLAN.md
- If either throws `MissingMethodException` or `COMException`, check SolidWorks version compatibility
