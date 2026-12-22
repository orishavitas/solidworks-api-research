# SwClaudeReview — Codex Agent Handoff

## What You Are Building

A SolidWorks C# COM add-in (`SwClaudeReview`) that:
1. Opens a task pane inside SolidWorks with a "Review" button
2. Extracts model/assembly data (properties, components, mass, bounding box) from the active document
3. Sends the data to the Claude API and displays the design review in the task pane

This is the first real application built on top of the `solidworks-api-research` knowledge base.

---

## Source Documents

| File | Role |
|---|---|
| `CODEX_solidworks_API.md` | Primary build spec — phases, exact code, validation checklist |
| `solidworks-api-research-2.md` | API reference — authoritative source for all SW method calls |

**Rule:** Every SolidWorks API call must have a matching pattern in `solidworks-api-research-2.md`. Do not invent method signatures.

---

## Project Setup

- Solution: `SwClaudeReview.sln`
- Project type: C# Class Library, **.NET Framework 4.7.2** (not .NET Core, not .NET 8)
- Active local SOLIDWORKS interop setup:
  - NuGet did not provide exact `SolidWorks.Interop.*` version `30.4.0` (`NU1102`; nearest public version was `30.5.1`).
  - This workstation has SOLIDWORKS `29.5.1.0001`; the project references installed interop DLLs version `29.5.1.1` from `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist`.
  - `Microsoft.NETFramework.ReferenceAssemblies.net472` `1.0.3` is used as a build-only package because the workstation lacks the global .NET Framework 4.7.2 targeting pack.
- **CRITICAL:** Set `"Embed Interop Types" = False` on every `SolidWorks.Interop.*` reference. True = runtime `InvalidCastException`.
- Active add-in GUID: `8d4025db-3f0a-4b6d-ae83-77d9527deae2`.

---

## Build Phases

### Phase 1 — Scaffold + Task Pane

Status: built, registered, and load/unload verified on 2026-05-05. Manual visual inspection of the task pane is still the last Phase 1 gate item.

Built files:
- `solidworks-plugin/SwClaudeReview/src/SwClaudeReviewAddin.cs`
- `solidworks-plugin/SwClaudeReview/src/ReviewPanel.cs`
- `solidworks-plugin/SwClaudeReview/scripts/Register.bat`
- `solidworks-plugin/SwClaudeReview/scripts/Register.ps1`
- `solidworks-plugin/SwClaudeReview/scripts/Register-Admin.ps1`

**Known gap:** `ITaskpaneView` and `CreateTaskpaneView2` are not documented in `solidworks-api-research-2.md`. The CODEX spec uses:
```csharp
_taskPane = _cmdMgr.CreateTaskpaneView2("", "Claude Review");
_taskPane.DisplayWindowFromHandle(_panel.Handle.ToInt32());
```
This is the correct pattern from the SolidWorks API help. Use it as written — it is not in the research file because the research pipeline did not crawl task pane documentation, not because the API doesn't exist.

For the installed SOLIDWORKS `29.5.1.1` interop, `CreateTaskpaneView2` is exposed on `ISldWorks`, not `ICommandManager`; the actual built code uses:
```csharp
_taskPane = (ITaskpaneView)_swApp.CreateTaskpaneView2("", "Claude Review");
_taskPane.DisplayWindowFromHandle(_panel.Handle.ToInt32());
```
Keep this local-compatible implementation unless the project is retargeted to a newer SOLIDWORKS interop where the method is available on `ICommandManager`.

**Verification completed:** Release MSBuild succeeded with 0 warnings and 0 errors; admin RegAsm registration succeeded; `HKLM:\SOFTWARE\SolidWorks\AddIns\{8d4025db-3f0a-4b6d-ae83-77d9527deae2}` exists; typed SOLIDWORKS automation returned `LoadAddIn=0; UnloadAddIn=0` where `0` is `swSuccess`.

**Remaining gate:** Visually confirm in SOLIDWORKS that the task pane opens with button + text box and no visible exception.

### Phase 2 — Model Extractor

**Next implementation target. Do this before any Claude API work.**

Build `ModelExtractor.cs` with `ModelSummary`, `ComponentSummary`, `MassSummary`, `BoundingBoxSummary` data classes.

**Verified patterns (from research-2.md):**
- `swDoc.Extension.CustomPropertyManager[""]` — document-level properties
- `propMgr.Get4(name, false, out val, out resolved)` — use `resolved` (evaluated value)
- `swDoc.Extension.CreateMassProperty()` — NOT `GetMassProperties()` (unreliable SW 2014+)
- `swAsm.GetComponents(true)` — top-level only (naming is counterintuitive)
- `comp.GetModelDoc2()` — **always null-check** (null for suppressed/lightweight)

**Known gap — bounding box:** `IPartDoc.GetPartBox(true)` is used in the CODEX spec but is not in the research file. The return format `[minX, minY, minZ, maxX, maxY, maxZ]` in meters is standard SolidWorks. Use as written, add a null check.

**Gate:** `ModelExtractor.Extract()` returns populated data logged to Debug output for both a part and an assembly.

Immediate next action: after the Phase 1 visual check, create `solidworks-plugin/SwClaudeReview/src/ModelExtractor.cs` and wire `ReviewPanel`/`SwClaudeReviewAddin` just enough for `ReviewBtn.Click` to extract and `Debug.Print` a serialized `ModelSummary`.

### Phase 3 — Claude API Call

Build `ClaudeClient.cs` with `ReviewAsync(ModelSummary)`.

**Model ID correction:** CODEX spec says `claude-sonnet-4-20250514`. Use the current ID: **`claude-sonnet-4-6`**.

**API key:** Read from `ANTHROPIC_API_KEY` environment variable. Never hardcode.

Set before launching SolidWorks:
```powershell
[System.Environment]::SetEnvironmentVariable("ANTHROPIC_API_KEY", "sk-ant-...", "User")
```

Wire `_reviewBtn.Click` in `ReviewPanel.cs`. Model extraction runs on the SW UI thread (button click = UI thread = correct). Async/await for the Claude call is safe from the UI thread.

**Gate:** Button calls Claude, response appears in the text box.

---

## Critical Rules (do not violate)

| Rule | Why |
|---|---|
| All SW API calls on main UI thread | API is not thread-safe — background thread = crash or silent failure |
| All spatial values are meters internally | Multiply × 1000 for mm display |
| No `Marshal.ReleaseComObject` in add-in code | Add-ins are in-process; GC manages COM lifetime. ReleaseComObject here causes double-free crashes |
| `Embed Interop Types = False` | True causes `InvalidCastException` at every COM cast |
| Store `SldWorks` coclass as field | `_swAppCoclass = (SldWorks)thisISW` — GC drops events if not held |
| Don't reuse a closed `IPropertyManagerPage2` | Must recreate after close |
| `GetComponents(true)` = top-level only | Flag is backwards from what you expect |
| `GetModelDoc2()` always null-check | Null for lightweight, suppressed, missing files |

---

## Null Checks Required

Every one of these can return null — guard all of them:

- `swApp.ActiveDoc`
- `comp.GetModelDoc2()`
- `comp.GetTransform2()`
- `swDoc.Extension.CustomPropertyManager[""]`
- `swDoc.Extension.CreateMassProperty()`
- `partDoc.GetPartBox(true)`
- `swDoc.GetActiveConfiguration()`

---

## Known Gaps in Research (not blockers)

These are missing from `solidworks-api-research-2.md` but needed by the CODEX spec. Use the CODEX spec as the authoritative source for these:

- `ITaskpaneView` / `CreateTaskpaneView2` / `DisplayWindowFromHandle` — task pane creation
- `IPartDoc.GetPartBox(bool)` — bounding box

These gaps exist because the research pipeline did not crawl those documentation pages, not because the APIs are wrong.

---

## Validation Checklist (all must pass before handoff complete)

- [x] Add-in loads without errors (`LoadAddIn=0`)
- [ ] Task pane opens with button and output area
- [ ] ModelExtractor returns populated data for a part
- [ ] ModelExtractor returns populated data for an assembly
- [ ] Review button calls Claude and displays result
- [ ] API key read from environment variable — not hardcoded anywhere
- [ ] No `Marshal.ReleaseComObject` calls in add-in code
- [ ] `Embed Interop Types = False` on all SW Interop references
- [ ] Model ID is `claude-sonnet-4-6`

---

## File Map

```
SwClaudeReview/
  SwClaudeReviewAddin.cs     — ISwAddin entry point, task pane creation
  ReviewPanel.cs             — WinForms UserControl, button + text box
  ModelExtractor.cs          — SW data extraction, all data classes
  ClaudeClient.cs            — HTTP call to Claude API
  Register.bat               — RegAsm registration script (run as admin)
  Register.ps1               — Registry entry creation (run as admin)
SwClaudeReview.sln
```

---

## COM Registration

After build, run as Administrator:

```batch
%windir%\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe /u /codebase SwClaudeReview.dll
%windir%\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe /codebase SwClaudeReview.dll
```

Then create the registry entry:
```powershell
$guid = "{YOUR-FRESH-GUID-HERE}"   # must match [Guid] attribute on add-in class
$regPath = "HKLM:\SOFTWARE\SolidWorks\AddIns\$guid"
New-Item -Path $regPath -Force | Out-Null
New-ItemProperty -Path $regPath -Name "(Default)" -Value "Claude Review" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "Description" -Value "AI design review via Claude" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "LoadAtStartup" -Value 1 -PropertyType DWord -Force | Out-Null
```

Restart SolidWorks after registration.
