# SwClaudeReview — Plugin Build Plan

## What We're Building

A SolidWorks COM add-in that extracts model and assembly data from the active document and sends it to the Claude API for AI-powered design review. The review is displayed in a task pane docked inside SolidWorks.

**Primary sources:**
- `../_archive/history/CODEX_solidworks_API.md` — build spec with exact code
- `../_archive/history/solidworks-api-research-2.md` — authoritative SW API reference
- `../_archive/history/CODEX_HANDOFF.md` — agent handoff with resolved conflicts and gotchas

---

## Current Extension: Material Assignment (2026-11-02)

`Assign Material` accepts typed text or drawing-note callouts, resolves them only against configured `.sldmat` databases, requires an unambiguous match and user confirmation, then uses `IPartDoc.SetMaterialPropertyName2` for the active part configuration. It also synchronizes the document `Material` custom property. Drawing input is safe only for a drawing with exactly one loaded referenced part; multi-part drawings must not auto-assign. See `TASKS.md` and `CODEX_HANDOFF.md` for build evidence and the remaining live gate.

---

## Batch Extension: Recursive Material Assignment (2026-11-02)

`Batch Assign Materials` walks all part descendants of an active assembly through `IAssemblyDoc.GetComponents(false)`, keeps configurations separate, silently opens saved unloaded parts only for inspection, and obtains a component-specific request from a configuration `Material` property or matching drawing notes. The batch review dialog supports manual requests and explicit skip approval; every selected row must resolve against a configured `.sldmat` definition before the first write. It deliberately does not assign a material to assemblies or subassemblies.

---

## Solution Layout

```
solidworks-plugin/
  PLAN.md                        ← this file
  TASKS.md                       ← discrete build tasks (checklist)
  SwClaudeReview/
    SwClaudeReview.csproj
    SwClaudeReview.sln
    src/
      SwClaudeReviewAddin.cs     — ISwAddin entry point
      ReviewPanel.cs             — WinForms UserControl (task pane UI)
      ModelExtractor.cs          — SW data extraction + data classes
      ClaudeClient.cs            — HTTP call to Claude API
    scripts/
      Register.bat               — RegAsm registration (run as admin)
      Register.ps1               — Registry entry creation (run as admin)
      Unregister.bat             — RegAsm unregistration
```

---

## Tech Decisions (locked)

| Decision | Value | Reason |
|---|---|---|
| Language | C# | Best COM interop, typed SW interfaces |
| Framework | .NET Framework 4.7.2 | SolidWorks requires full .NET Framework, not .NET Core |
| Project type | Class Library | COM add-in must be a DLL |
| UI | WinForms UserControl | Hosted in SolidWorks task pane via `DisplayWindowFromHandle` |
| Claude model | `claude-sonnet-4-6` | Current Sonnet; `CODEX_solidworks_API.md` had stale model ID |
| API key storage | `ANTHROPIC_API_KEY` env var | Never hardcode |
| JSON | Newtonsoft.Json | Established, no source-gen needed for .NET 4.7.2 |

---

## NuGet Packages

```xml
<PackageReference Include="SolidWorks.Interop.sldworks" Version="30.4.0" />
<PackageReference Include="SolidWorks.Interop.swconst" Version="30.4.0" />
<PackageReference Include="SolidWorks.Interop.swpublished" Version="30.4.0" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
```

**CRITICAL on every SW Interop reference:** `Embed Interop Types = False`
Setting True = `InvalidCastException` at every COM cast.

**Local implementation note (2026-05-05):** NuGet did not provide exact `SolidWorks.Interop.*` version `30.4.0` (`NU1102`, nearest `30.5.1`). This workstation has SOLIDWORKS `29.5.1.0001`, so `SwClaudeReview.csproj` currently references the installed `29.5.1.1` interop DLLs from `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist` with `EmbedInteropTypes=false` and copy-local enabled for RegAsm dependency resolution. Keep this unless a compatible internal `30.4.0` package source or newer SOLIDWORKS install is provided.

---

## Phase 1 — Scaffold + Task Pane

**Goal:** Add-in loads in SolidWorks. Task pane opens. Nothing else.

### SwClaudeReviewAddin.cs

Implementation note for the local SOLIDWORKS `29.5.1.1` interop: `CreateTaskpaneView2` is exposed on `ISldWorks`, not `ICommandManager`. The built project uses `_swApp.CreateTaskpaneView2("", "Claude Review")` and still calls `DisplayWindowFromHandle(...)` exactly for pane hosting.

```csharp
[ComVisible(true)]
[Guid("GENERATE-A-FRESH-GUID")]   // Tools > Create GUID in Visual Studio
[ClassInterface(ClassInterfaceType.None)]
public class SwClaudeReviewAddin : ISwAddin
{
    private ISldWorks _swApp;
    private SldWorks _swAppCoclass;   // held as field — prevents GC dropping events
    private ICommandManager _cmdMgr;
    private ITaskpaneView _taskPane;
    private ReviewPanel _panel;
    private int _addinCookie;

    public bool ConnectToSW(object thisISW, int cookie)
    {
        _swApp = (ISldWorks)thisISW;
        _swAppCoclass = (SldWorks)thisISW;
        _addinCookie = cookie;
        _cmdMgr = _swApp.GetCommandManager(cookie);
        CreateTaskPane();
        return true;
    }

    public bool DisconnectFromSW()
    {
        if (_taskPane != null) { _taskPane.DeleteView(); _taskPane = null; }
        _swApp = null;
        _swAppCoclass = null;
        return true;
    }

    private void CreateTaskPane()
    {
        // ITaskpaneView is not in the research file — known gap.
        // CreateTaskpaneView2 is the correct API from SolidWorks API Help.
        _taskPane = _cmdMgr.CreateTaskpaneView2("", "Claude Review");
        _panel = new ReviewPanel();
        _taskPane.DisplayWindowFromHandle(_panel.Handle.ToInt32());
    }
}
```

### ReviewPanel.cs (stub)

```csharp
public class ReviewPanel : UserControl
{
    public Button ReviewBtn;
    public RichTextBox OutputBox;

    public ReviewPanel()
    {
        ReviewBtn = new Button { Text = "Review Active Model", Dock = DockStyle.Top };
        OutputBox = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, Font = new Font("Consolas", 9f) };
        Controls.Add(OutputBox);
        Controls.Add(ReviewBtn);
    }
}
```

### Phase 1 Gate
- Add-in appears in SolidWorks Add-ins list
- Task pane opens with button and text box
- No exceptions in SolidWorks event log on load or unload

---

## Phase 2 — Model Extractor

**Goal:** Extract structured data from the active document. No Claude call yet.

### Data Classes

```csharp
public class ModelSummary
{
    public string DocumentType { get; set; }        // "Part" | "Assembly" | "Drawing"
    public string FilePath { get; set; }
    public string ActiveConfig { get; set; }
    public List<string> AllConfigs { get; set; }
    public Dictionary<string, string> CustomProperties { get; set; }
    public List<ComponentSummary> Components { get; set; }  // assembly only
    public MassSummary Mass { get; set; }
    public BoundingBoxSummary BoundingBox { get; set; }     // part only
}

public class ComponentSummary
{
    public string Name { get; set; }
    public string FilePath { get; set; }
    public string Config { get; set; }
    public bool IsVirtual { get; set; }
    public bool IsSuppressed { get; set; }
    public Dictionary<string, string> CustomProperties { get; set; }
    public MassSummary Mass { get; set; }
}

public class MassSummary
{
    public double MassKg { get; set; }
    public double VolumeM3 { get; set; }
    public double SurfaceAreaM2 { get; set; }
}

public class BoundingBoxSummary
{
    public double WidthMm { get; set; }
    public double HeightMm { get; set; }
    public double DepthMm { get; set; }
}
```

### ModelExtractor.Extract()

```csharp
public static ModelSummary Extract(ISldWorks swApp)
{
    IModelDoc2 swDoc = (IModelDoc2)swApp.ActiveDoc;
    if (swDoc == null) return null;

    var summary = new ModelSummary
    {
        FilePath     = swDoc.GetPathName(),
        ActiveConfig = ((IConfiguration)swDoc.GetActiveConfiguration()).Name,
        AllConfigs   = ((object[])swDoc.GetConfigurationNames()).Cast<string>().ToList(),
        CustomProperties = ReadProperties(swDoc.Extension.CustomPropertyManager[""]),
    };

    switch ((swDocumentTypes_e)swDoc.GetType())
    {
        case swDocumentTypes_e.swDocPART:
            summary.DocumentType = "Part";
            summary.Mass         = ReadMass(swDoc);
            summary.BoundingBox  = ReadBoundingBox((IPartDoc)swDoc);
            break;

        case swDocumentTypes_e.swDocASSEMBLY:
            summary.DocumentType = "Assembly";
            summary.Components   = ReadComponents((IAssemblyDoc)swDoc);
            summary.Mass         = ReadMass(swDoc);
            break;

        case swDocumentTypes_e.swDocDRAWING:
            summary.DocumentType = "Drawing";
            break;
    }

    return summary;
}

private static Dictionary<string, string> ReadProperties(ICustomPropertyManager propMgr)
{
    var dict = new Dictionary<string, string>();
    if (propMgr == null) return dict;
    object[] names;
    propMgr.GetPropertyNames2(out names);
    if (names == null) return dict;
    foreach (string name in (string[])names)
    {
        string val = "", resolved = "";
        propMgr.Get4(name, false, out val, out resolved);
        dict[name] = resolved;
    }
    return dict;
}

private static MassSummary ReadMass(IModelDoc2 swDoc)
{
    // Use CreateMassProperty — NOT GetMassProperties() (unreliable SW 2014+)
    IMassProperty mp = (IMassProperty)swDoc.Extension.CreateMassProperty();
    if (mp == null) return null;
    mp.UseSystemUnits = true;
    return new MassSummary
    {
        MassKg       = mp.Mass,
        VolumeM3     = mp.Volume,
        SurfaceAreaM2 = mp.SurfaceArea
    };
}

private static BoundingBoxSummary ReadBoundingBox(IPartDoc partDoc)
{
    // GetPartBox(true) = visible bodies only. Returns [minX,minY,minZ,maxX,maxY,maxZ] in meters.
    // Not in research file (known gap) — method is correct per SolidWorks API Help.
    double[] bb = (double[])partDoc.GetPartBox(true);
    if (bb == null) return null;
    return new BoundingBoxSummary
    {
        WidthMm  = (bb[3] - bb[0]) * 1000,
        HeightMm = (bb[4] - bb[1]) * 1000,
        DepthMm  = (bb[5] - bb[2]) * 1000
    };
}

private static List<ComponentSummary> ReadComponents(IAssemblyDoc swAsm)
{
    // GetComponents(true) = top-level only (naming is counterintuitive — true ≠ recursive)
    object[] comps = (object[])swAsm.GetComponents(true);
    var list = new List<ComponentSummary>();
    if (comps == null) return list;

    foreach (IComponent2 comp in comps)
    {
        var cs = new ComponentSummary
        {
            Name        = comp.Name2,
            FilePath    = comp.GetPathName(),
            Config      = comp.GetConfigurationName(),
            IsVirtual   = comp.IsVirtual,
            IsSuppressed = comp.IsSuppressed(),
        };

        // GetModelDoc2() returns null for lightweight or suppressed — always null-check
        IModelDoc2 compDoc = comp.GetModelDoc2() as IModelDoc2;
        if (compDoc != null)
        {
            cs.CustomProperties = ReadProperties(compDoc.Extension.CustomPropertyManager[""]);
            cs.Mass = ReadMass(compDoc);
        }

        list.Add(cs);
    }
    return list;
}
```

### Phase 2 Gate
- `ModelExtractor.Extract()` returns populated `ModelSummary` logged to `Debug.Print` for:
  - A part file (has mass, bounding box, custom properties)
  - An assembly file (has component list, each with properties)

---

## Phase 3 — Claude API Call

**Goal:** Send model summary to Claude, display result in task pane.

### ClaudeClient.cs

```csharp
public static class ClaudeClient
{
    private const string ApiUrl = "https://api.anthropic.com/v1/messages";
    private const string Model  = "claude-sonnet-4-6";

    public static async Task<string> ReviewAsync(ModelSummary summary)
    {
        string payload = JsonConvert.SerializeObject(new
        {
            model      = Model,
            max_tokens = 1024,
            system     = @"You are a mechanical design reviewer for hardware products.
Given a SolidWorks model summary, identify:
1. Missing or empty custom properties (Part Number, Description, Material, Revision, Finish)
2. BOM risks: suppressed components, virtual parts, missing file paths
3. Assembly completeness issues
4. Design concerns based on mass, bounding box, or component names
Be concise. Use bullet points. Flag critical items clearly.",
            messages   = new[]
            {
                new
                {
                    role    = "user",
                    content = $"Review this model:\n\n{JsonConvert.SerializeObject(summary, Formatting.Indented)}"
                }
            }
        });

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("x-api-key", GetApiKey());
        client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

        var response = await client.PostAsync(
            ApiUrl,
            new StringContent(payload, Encoding.UTF8, "application/json"));

        response.EnsureSuccessStatusCode();
        string json = await response.Content.ReadAsStringAsync();
        dynamic result = JsonConvert.DeserializeObject(json);
        return (string)result.content[0].text;
    }

    private static string GetApiKey() =>
        Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
        ?? throw new InvalidOperationException("ANTHROPIC_API_KEY environment variable is not set.");
}
```

### Wire button in ReviewPanel

Add to `ReviewPanel` constructor — requires `_swApp` reference passed in:

```csharp
ReviewBtn.Click += async (s, e) =>
{
    ReviewBtn.Enabled = false;
    OutputBox.Text    = "Extracting model data...";
    try
    {
        var summary = ModelExtractor.Extract(_swApp);
        if (summary == null) { OutputBox.Text = "No active document open."; return; }

        OutputBox.Text = "Sending to Claude...";
        string review  = await ClaudeClient.ReviewAsync(summary);
        OutputBox.Text = review;
    }
    catch (Exception ex)
    {
        OutputBox.Text = $"Error: {ex.Message}";
    }
    finally
    {
        ReviewBtn.Enabled = true;
    }
};
```

### Phase 3 Gate
- Clicking Review with a part open sends data to Claude and displays the review
- API key is read from environment variable — confirm with Debug.Print that it's being read

---

## COM Registration

After build, run these as Administrator.

**scripts/Register.bat**
```batch
@echo off
set REGASM=%windir%\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe
%REGASM% /u /codebase SwClaudeReview.dll
%REGASM% /codebase SwClaudeReview.dll
echo Registration complete. Restart SolidWorks.
pause
```

**scripts/Register.ps1** — update `$guid` to match `[Guid]` attribute on the add-in class:
```powershell
$guid    = "{YOUR-FRESH-GUID-HERE}"
$regPath = "HKLM:\SOFTWARE\SolidWorks\AddIns\$guid"
New-Item -Path $regPath -Force | Out-Null
New-ItemProperty -Path $regPath -Name "(Default)"    -Value "Claude Review"                -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "Description"  -Value "AI design review via Claude"  -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "LoadAtStartup" -Value 1                             -PropertyType DWord  -Force | Out-Null
```

---

## Critical Rules — Never Violate

| Rule | Consequence if broken |
|---|---|
| All SW API calls on main UI thread | Crash or silent failure |
| `Embed Interop Types = False` | `InvalidCastException` at every COM cast |
| No `Marshal.ReleaseComObject` in add-in | Double-free crash |
| Store `SldWorks` coclass as field | GC drops events silently |
| Null-check `ActiveDoc`, `GetModelDoc2()`, `CreateMassProperty()`, `GetPartBox()` | NullReferenceException |
| Never hardcode `ANTHROPIC_API_KEY` | Security |

---

## Null Checks — Required Everywhere

- `swApp.ActiveDoc` — null if no document open
- `swDoc.GetActiveConfiguration()` — null if document not fully loaded
- `swDoc.GetConfigurationNames()` — null on corrupt document
- `swDoc.Extension.CustomPropertyManager[""]` — null if document not fully loaded
- `swDoc.Extension.CreateMassProperty()` — null if no material assigned
- `comp.GetModelDoc2()` — null for lightweight, suppressed, or missing file
- `partDoc.GetPartBox(true)` — null if no solid bodies

---

## Known API Gaps (not blockers)

These two SW API calls are used in Phase 1 and 2 but are not in the knowledge base research files. Both are correct per official SolidWorks API Help:

- `ICommandManager.CreateTaskpaneView2(iconPath, title)` — task pane creation
- `ITaskpaneView.DisplayWindowFromHandle(hwnd)` — embed WinForms control
- `IPartDoc.GetPartBox(bool visibleOnly)` — bounding box as `double[6]`

---

## API Key Setup (one-time)

Set before launching SolidWorks. SolidWorks inherits environment variables from its launch environment.

```powershell
[System.Environment]::SetEnvironmentVariable("ANTHROPIC_API_KEY", "sk-ant-...", "User")
```

Then restart SolidWorks for the variable to be in scope.

---

## Validation Checklist

- [ ] Project builds without warnings
- [ ] `Embed Interop Types = False` on all three SW Interop references
- [ ] Fresh GUID generated — not a copied example GUID
- [ ] Add-in appears in SolidWorks Add-ins list
- [ ] Task pane opens on load
- [ ] No exceptions on load or unload
- [ ] `ModelExtractor.Extract()` returns data for a part
- [ ] `ModelExtractor.Extract()` returns data for an assembly
- [ ] Review button displays Claude response
- [ ] API key read from env var — not hardcoded
- [ ] No `Marshal.ReleaseComObject` anywhere in add-in code
- [ ] Model ID is `claude-sonnet-4-6`
