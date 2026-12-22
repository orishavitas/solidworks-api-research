# SolidWorks Claude Review Add-in — Build Session

## Mission
Build a SolidWorks C# add-in that extracts model and assembly data from the active document and sends it to the Claude API for design review. Output is displayed in a task pane inside SolidWorks.

## Ground Rules
- `solidworks-api-research.md` is the ONLY source of truth for SolidWorks API calls. Do not invent or assume method names.
- Build one phase at a time. Gate each phase before proceeding.
- All SW API calls must happen on the main SolidWorks UI thread (API is not thread-safe).
- All spatial values from SW are in meters (SI). Multiply × 1000 for mm display.

---

## Project Setup (do this before Phase 1)

**Solution:** `SwClaudeReview.sln`  
**Project:** `SwClaudeReview` — C# Class Library, target **.NET Framework 4.7.2** (not .NET Core)

**NuGet packages (exact):**
```xml
<PackageReference Include="SolidWorks.Interop.sldworks" Version="30.4.0" />
<PackageReference Include="SolidWorks.Interop.swconst" Version="30.4.0" />
<PackageReference Include="SolidWorks.Interop.swpublished" Version="30.4.0" />
```

**CRITICAL — set on every SolidWorks.Interop.* reference:**
```
"Embed Interop Types" = False
```
Setting True causes `InvalidCastException` at runtime. This is the #1 cause of build-that-works-but-crashes.

**Generate a fresh GUID** for the add-in class. Use `Tools > Create GUID` in Visual Studio or `[Guid(System.Guid.NewGuid().ToString())]` — do not reuse example GUIDs.

---

## Phase 1 — Scaffold

**Goal:** Add-in loads in SolidWorks. Task pane opens. Stop here.

### Add-in class

```csharp
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swpublished;
using System.Runtime.InteropServices;

[ComVisible(true)]
[Guid("YOUR-FRESH-GUID-HERE")]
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
        _swAppCoclass = (SldWorks)thisISW;   // coclass reference for events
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
        _taskPane = _cmdMgr.CreateTaskpaneView2("", "Claude Review");
        _panel = new ReviewPanel();
        _taskPane.DisplayWindowFromHandle(_panel.Handle.ToInt32());
    }
}
```

### COM registration

**Register.bat** (run as Administrator):
```batch
%windir%\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe /u /codebase SwClaudeReview.dll
%windir%\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe /codebase SwClaudeReview.dll
```

**Registry entry** — add to project as post-build PowerShell or run manually:
```powershell
$guid = "{YOUR-FRESH-GUID-HERE}"
$regPath = "HKLM:\SOFTWARE\SolidWorks\AddIns\$guid"
New-Item -Path $regPath -Force | Out-Null
New-ItemProperty -Path $regPath -Name "(Default)" -Value "Claude Review" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "Description" -Value "AI design review via Claude" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "LoadAtStartup" -Value 1 -PropertyType DWord -Force | Out-Null
```

### Task pane UI stub

`ReviewPanel.cs` — WinForms UserControl:
```csharp
public class ReviewPanel : UserControl
{
    private Button _reviewBtn;
    private RichTextBox _outputBox;

    public ReviewPanel()
    {
        _reviewBtn = new Button { Text = "Review Active Model", Dock = DockStyle.Top };
        _outputBox = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true };
        Controls.Add(_outputBox);
        Controls.Add(_reviewBtn);
    }
}
```

**Phase 1 gate:** Add-in appears in SolidWorks Add-ins list, loads without errors, task pane opens with button and text box. Do not proceed to Phase 2 until this is confirmed.

---

## Phase 2 — Model Reader

**Goal:** Extract structured data from the active document. No Claude call yet.

### ModelExtractor.cs

```csharp
public class ModelSummary
{
    public string DocumentType { get; set; }
    public string FilePath { get; set; }
    public string ActiveConfig { get; set; }
    public List<string> AllConfigs { get; set; }
    public Dictionary<string, string> CustomProperties { get; set; }
    public List<ComponentSummary> Components { get; set; }  // assembly only
    public MassSummary Mass { get; set; }
    public BoundingBoxSummary BoundingBox { get; set; }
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

**Extraction logic — follow exactly:**

```csharp
public static ModelSummary Extract(ISldWorks swApp)
{
    IModelDoc2 swDoc = (IModelDoc2)swApp.ActiveDoc;
    if (swDoc == null) return null;

    var summary = new ModelSummary
    {
        FilePath = swDoc.GetPathName(),
        ActiveConfig = swDoc.GetActiveConfiguration().Name,
        AllConfigs = ((object[])swDoc.GetConfigurationNames()).Cast<string>().ToList(),
        CustomProperties = ReadProperties(swDoc.Extension.CustomPropertyManager[""]),
    };

    switch ((swDocumentTypes_e)swDoc.GetType())
    {
        case swDocumentTypes_e.swDocPART:
            summary.DocumentType = "Part";
            summary.Mass = ReadMass(swDoc);
            summary.BoundingBox = ReadBoundingBox((IPartDoc)swDoc);
            break;

        case swDocumentTypes_e.swDocASSEMBLY:
            summary.DocumentType = "Assembly";
            summary.Components = ReadComponents((IAssemblyDoc)swDoc);
            summary.Mass = ReadMass(swDoc);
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
    object[] names;
    propMgr.GetPropertyNames2(out names);
    if (names == null) return dict;
    foreach (string name in (string[])names)
    {
        string val = "", resolved = "";
        propMgr.Get4(name, false, out val, out resolved);
        dict[name] = resolved;  // use resolved (evaluated) value
    }
    return dict;
}

private static MassSummary ReadMass(IModelDoc2 swDoc)
{
    // Use CreateMassProperty — NOT GetMassProperties() (unreliable in SW 2014+)
    IMassProperty massProp = (IMassProperty)swDoc.Extension.CreateMassProperty();
    if (massProp == null) return null;  // null = no material assigned

    massProp.UseSystemUnits = true;
    return new MassSummary
    {
        MassKg = massProp.Mass,
        VolumeM3 = massProp.Volume,
        SurfaceAreaM2 = massProp.SurfaceArea
    };
}

private static BoundingBoxSummary ReadBoundingBox(IPartDoc partDoc)
{
    double[] bb = (double[])partDoc.GetPartBox(true); // true = visible bodies only
    if (bb == null) return null;
    // [minX, minY, minZ, maxX, maxY, maxZ] in meters — multiply × 1000 for mm
    return new BoundingBoxSummary
    {
        WidthMm  = (bb[3] - bb[0]) * 1000,
        HeightMm = (bb[4] - bb[1]) * 1000,
        DepthMm  = (bb[5] - bb[2]) * 1000
    };
}

private static List<ComponentSummary> ReadComponents(IAssemblyDoc swAsm)
{
    // GetComponents(true) = TOP-LEVEL ONLY. This naming is counterintuitive.
    object[] comps = (object[])swAsm.GetComponents(true);
    var list = new List<ComponentSummary>();
    if (comps == null) return list;

    foreach (IComponent2 comp in comps)
    {
        var cs = new ComponentSummary
        {
            Name = comp.Name2,
            FilePath = comp.GetPathName(),
            Config = comp.GetConfigurationName(),
            IsVirtual = comp.IsVirtual,
            IsSuppressed = comp.IsSuppressed(),
        };

        // GetModelDoc2() returns null for lightweight or suppressed — always check
        IModelDoc2 compDoc = comp.GetModelDoc2() as IModelDoc2;
        if (compDoc != null)
        {
            cs.CustomProperties = ReadProperties(
                compDoc.Extension.CustomPropertyManager[""]);
            cs.Mass = ReadMass(compDoc);
        }

        list.Add(cs);
    }
    return list;
}
```

**Phase 2 gate:** `ModelExtractor.Extract()` returns a populated `ModelSummary` for both a part and an assembly. Log to Debug output. Do not proceed to Phase 3 until verified.

---

## Phase 3 — Claude Review Call

**Goal:** Send the model summary to Claude API, show response in task pane.

### Claude API call

```csharp
public static async Task<string> ReviewAsync(ModelSummary summary)
{
    string payload = JsonConvert.SerializeObject(new
    {
        model = "claude-sonnet-4-20250514",
        max_tokens = 1024,
        system = @"You are a mechanical design reviewer for hardware products.
Given a SolidWorks model summary, identify:
1. Missing or empty custom properties that should be filled (Part Number, Description, Material, Revision, Finish)
2. BOM risks (suppressed components, virtual parts, missing file paths)
3. Assembly completeness issues
4. Any obvious design concerns based on mass, bounding box, or component names
Be concise. Use bullet points. Flag critical items clearly.",
        messages = new[]
        {
            new { role = "user", content = $"Review this model:\n\n{JsonConvert.SerializeObject(summary, Formatting.Indented)}" }
        }
    });

    using var client = new HttpClient();
    client.DefaultRequestHeaders.Add("x-api-key", GetApiKey());
    client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

    var response = await client.PostAsync(
        "https://api.anthropic.com/v1/messages",
        new StringContent(payload, Encoding.UTF8, "application/json"));

    string json = await response.Content.ReadAsStringAsync();
    dynamic result = JsonConvert.DeserializeObject(json);
    return result.content[0].text;
}

private static string GetApiKey()
{
    // Read from environment variable — never hardcode
    return Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
        ?? throw new InvalidOperationException("ANTHROPIC_API_KEY not set");
}
```

### Wire up the button in ReviewPanel

```csharp
_reviewBtn.Click += async (s, e) =>
{
    _reviewBtn.Enabled = false;
    _outputBox.Text = "Reviewing...";
    try
    {
        // Model extraction must happen on the SW UI thread (already here since button click)
        var summary = ModelExtractor.Extract(_swApp);
        if (summary == null) { _outputBox.Text = "No active document."; return; }

        // Claude call is async — await is fine from UI thread
        string review = await ClaudeClient.ReviewAsync(summary);
        _outputBox.Text = review;
    }
    catch (Exception ex)
    {
        _outputBox.Text = $"Error: {ex.Message}";
    }
    finally
    {
        _reviewBtn.Enabled = true;
    }
};
```

### API key setup

Set before launching SolidWorks:
```powershell
[System.Environment]::SetEnvironmentVariable("ANTHROPIC_API_KEY", "sk-ant-...", "User")
```
Or add to system environment variables in Windows settings. Do not commit the key.

---

## Validation Checklist

- [ ] Add-in loads in SolidWorks without errors
- [ ] Task pane opens with button and output area
- [ ] ModelExtractor returns populated data for a part file
- [ ] ModelExtractor returns populated data for an assembly
- [ ] Review button calls Claude API and displays result
- [ ] API key read from environment variable, not hardcoded
- [ ] No `Marshal.ReleaseComObject` calls anywhere
- [ ] `Embed Interop Types = False` on all SW Interop references

---

## Known Gotchas (from research)

- `GetComponents(true)` = top-level only. `false` = all descendants flat. The naming is backwards.
- `GetModelDoc2()` returns null for lightweight or suppressed components — always null-check.
- Use `CreateMassProperty()` not `GetMassProperties()` — the latter is unreliable in SW 2014+.
- Never call SW API from background threads — all calls must be on the main UI thread.
- `ShowConfiguration2()` triggers a full rebuild — avoid in loops. Read config properties via `CustomPropertyManager[configName]` instead.
- Store the SldWorks coclass reference as a field (`_swAppCoclass`) — events disconnect if GC'd.
- Do not reuse a closed `IPropertyManagerPage2` — recreate it.
