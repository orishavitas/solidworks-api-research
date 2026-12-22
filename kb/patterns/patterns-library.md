---
title: "SOLIDWORKS API Patterns Library"
type: pattern
layer: B
tasks: [patterns-library, patterns, pattern]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# SOLIDWORKS API Patterns Library

Quick reference guide for common design patterns used across all SOLIDWORKS automation projects.

---

## Connection Patterns

### ROT (Running Object Table) — RECOMMENDED

**Use when:** Connecting from standalone app to existing SOLIDWORKS instance with multiple processes possible.

**Pros:** Handles multiple instances, no risk of creating unwanted new process, asynchronous startup support
**Cons:** More complex code

```csharp
private static SldWorks GetSolidWorksViaROT()
{
    try
    {
        GetRunningObjectTable(0, out IRunningObjectTable rot);
        rot.EnumRunning(out IEnumMoniker enumMoniker);

        IMoniker[] moniker = new IMoniker[1];
        while (enumMoniker.Next(1, moniker, IntPtr.Zero) == 0)
        {
            CreateBindCtx(0, out IBindCtx bindCtx);
            string displayName = "";
            moniker[0].GetDisplayName(bindCtx, null, out displayName);

            if (displayName.Contains("SldWorks.Application"))
            {
                object obj = null;
                rot.GetObject(moniker[0], out obj);
                if (obj is SldWorks) return (SldWorks)obj;
            }
        }
    }
    catch { }

    return null;
}

[DllImport("ole32.dll")]
private static extern int GetRunningObjectTable(int reserved, out IRunningObjectTable prot);

[DllImport("ole32.dll")]
private static extern int CreateBindCtx(int reserved, out IBindCtx ppbc);
```

---

### Activator.CreateInstance — Quick Prototypes Only

**Use when:** Quick testing, interactive script, or when SOLIDWORKS isn't running yet.

**Pros:** Simple, one-liner
**Cons:** May create unwanted new instance if SOLIDWORKS already running

```csharp
Type swType = Type.GetTypeFromProgID("SldWorks.Application");
SldWorks swApp = (SldWorks)Activator.CreateInstance(swType);
swApp.Visible = true;
System.Threading.Thread.Sleep(2000);  // Wait for startup
```

---

### Marshal.GetActiveObject — For Running Instance Only

**Use when:** Guaranteed SOLIDWORKS is running and you just want the active instance.

**Pros:** Simplest code
**Cons:** Throws if SOLIDWORKS not running; unpredictable if multiple instances

```csharp
try
{
    SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
}
catch (COMException)
{
    // SOLIDWORKS not running
    Console.WriteLine("SOLIDWORKS is not open");
}
```

---

## Iteration Patterns

### Feature Tree Traversal

```csharp
IFeature swFeat = swDoc.FirstFeature();
while (swFeat != null)
{
    string featType = swFeat.GetTypeName2();
    // Process feature...

    object featData = swFeat.GetDefinition();
    swFeat = swFeat.GetNextFeature();
}
```

---

### Component Tree Traversal (Assembly)

```csharp
IAssemblyDoc asmDoc = (IAssemblyDoc)swDoc;

// Top-level components only
object[] components = (object[])asmDoc.GetComponents(false);

if (components != null)
{
    foreach (IComponent2 comp in components)
    {
        string compName = comp.Name2;
        bool isSuppressed = comp.IsSuppressed() > 0;
        // Process component...
    }
}
```

---

### Face/Edge Enumeration

```csharp
IFace2 face = body.GetFirstFace();
while (face != null)
{
    // Process face...

    IEdge edge = face.GetFirstEdge();
    while (edge != null)
    {
        // Process edge...
        edge = edge.GetNextEdge();
    }

    face = face.GetNextFace();
}
```

---

### Configuration Names

```csharp
object[] configNames = (object[])doc.GetConfigurationNames();

if (configNames != null)
{
    foreach (string configName in configNames)
    {
        Console.WriteLine($"Configuration: {configName}");
    }
}
```

---

## Document Handling Patterns

### Safe Document Type Checking

```csharp
IModelDoc2 swDoc = swApp.ActiveDoc;

if (swDoc == null)
{
    Console.WriteLine("No document open");
    return;
}

switch ((swDocumentTypes_e)swDoc.GetType())
{
    case swDocumentTypes_e.swDocPART:
        ProcessPart((IPartDoc)swDoc);
        break;

    case swDocumentTypes_e.swDocASSEMBLY:
        ProcessAssembly((IAssemblyDoc)swDoc);
        break;

    case swDocumentTypes_e.swDocDRAWING:
        ProcessDrawing((IDrawingDoc)swDoc);
        break;
}
```

---

### Open Document Safely

```csharp
int errors = 0;
int warnings = 0;

IModelDoc2 swDoc = swApp.OpenDoc6(
    filePath,
    (int)swDocumentTypes_e.swDocNONE,  // Auto-detect
    (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
    "",
    ref errors,
    ref warnings);

if (swDoc == null)
{
    Console.WriteLine($"Failed to open: error {errors}");
    return;
}

try
{
    // Process document...
}
finally
{
    swApp.CloseDoc(swDoc.GetTitle());
}
```

---

### Save with Error Checking

```csharp
int errors = 0;
int warnings = 0;

bool result = swDoc.Save3(
    (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
    ref errors,
    ref warnings);

if (!result)
{
    Console.WriteLine($"Save failed: error {errors}");
}
```

---

## Property Management Patterns

### Read Custom Property

```csharp
object value = swDoc.GetCustomInfo("PropertyName");

if (value != null)
{
    string strValue = value.ToString();
    Console.WriteLine($"Property: {strValue}");
}
else
{
    Console.WriteLine("Property not found");
}
```

---

### Write Custom Property

```csharp
int result = swDoc.SetCustomInfo("PropertyName", "NewValue");

if (result == 0)
{
    Console.WriteLine("Property set successfully");
}
else
{
    Console.WriteLine($"Failed to set property: error {result}");
}
```

---

### Read All Custom Properties

```csharp
var properties = new Dictionary<string, string>();

object[] propNames = (object[])swDoc.GetCustomInfoNames();

if (propNames != null)
{
    foreach (string propName in propNames)
    {
        object value = swDoc.GetCustomInfo(propName);
        properties[propName] = value?.ToString() ?? "";
    }
}

foreach (var kvp in properties)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}
```

---

## Error Handling Patterns

### Always Check Return Values

SOLIDWORKS API rarely throws exceptions; most failures return null or false.

```csharp
IModelDoc2 swDoc = swApp.OpenDoc6(...);

// WRONG: Don't assume it succeeded
// swDoc.SetCustomInfo("prop", "value");

// RIGHT: Check before using
if (swDoc != null)
{
    swDoc.SetCustomInfo("prop", "value");
}
```

---

### Feature Data Access (Critical Pattern)

Feature data requires AccessSelections/ReleaseSelectionAccess:

```csharp
var featData = feat.GetDefinition() as IExtrudeFeatureData2;

if (featData != null)
{
    featData.AccessSelections(swDoc, null);  // REQUIRED
    try
    {
        double depth = featData.GetDepth(true);
        // Read data...
    }
    finally
    {
        featData.ReleaseSelectionAccess();    // REQUIRED
    }
}
```

---

### COM Exception Handling

```csharp
try
{
    SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
}
catch (COMException ex) when (ex.HResult == -2147221021)  // E_NOINTERFACE
{
    Console.WriteLine("SOLIDWORKS not running");
}
catch (COMException ex)
{
    Console.WriteLine($"COM error: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
```

---

### Graceful Degradation

```csharp
// Try to get property; default to empty string if not available
string material = swDoc.GetCustomInfo("Material")?.ToString() ?? "Unknown";

// Try to get mass properties; default to 0 if fails
double weight = 0;
try
{
    var massProps = partDoc.GetMassProperties(0);
    if (massProps != null && massProps.Length > 1)
        weight = (double)massProps[1];
}
catch { }
```

---

## Interop Configuration Patterns

### Critical: Embed Interop Types

For **every SOLIDWORKS COM reference**, set in Visual Studio:
- Right-click reference → Properties
- **"Embed Interop Types" = False**

NOT doing this causes type casting failures between assemblies.

---

### Use NuGet PIAs, Not COM Type Libraries

**CORRECT:**
```xml
<PackageReference Include="SolidWorks.Interop.sldworks" Version="30.4.0" />
```

**WRONG:**
```xml
<!-- Don't reference from installation directory -->
<Reference Include="SolidWorks.Interop.sldworks">
  <HintPath>C:\Program Files\SOLIDWORKS Corp\...</HintPath>
</Reference>
```

---

## Batch Processing Patterns

### Process with Progress Reporting

```csharp
int total = files.Count;
int processed = 0;
int successful = 0;

foreach (string filePath in files)
{
    try
    {
        IModelDoc2 swDoc = swApp.OpenDoc6(...);
        if (swDoc != null)
        {
            // Process...
            successful++;
            swApp.CloseDoc(swDoc.GetTitle());
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    finally
    {
        processed++;
        int percent = (processed * 100) / total;
        Console.WriteLine($"Progress: {percent}%");
    }
}

Console.WriteLine($"Result: {successful}/{total} successful");
```

---

### Early Exit Pattern

Stop batch processing on critical error:

```csharp
bool criticalError = false;

foreach (string filePath in files)
{
    if (criticalError) break;

    try
    {
        // Process...
    }
    catch (OutOfMemoryException)
    {
        Console.WriteLine("Out of memory; stopping batch");
        criticalError = true;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error on {filePath}: {ex.Message}");
        // Continue with next file
    }
}
```

---

## Event Handling Patterns

### Document Event Attachment

```csharp
private Dictionary<string, DocumentEvents> _events = new();

public void OnDocumentOpened(IModelDoc2 swDoc)
{
    string docPath = swDoc.GetPathName();

    if (!_events.ContainsKey(docPath))
    {
        var docEvents = new DocumentEvents(swDoc);
        _events[docPath] = docEvents;
    }
}

public void OnDocumentClosed(IModelDoc2 swDoc)
{
    string docPath = swDoc.GetPathName();

    if (_events.TryGetValue(docPath, out var events))
    {
        events.Detach();
        _events.Remove(docPath);
    }
}
```

---

### Event Handler Cleanup

Always detach event handlers to prevent memory leaks:

```csharp
public void Detach()
{
    try
    {
        ((DPartDocEvents_EventHandler)_partDoc).OnSave -= OnSave;
        ((DPartDocEvents_EventHandler)_partDoc).OnOpen -= OnOpen;
    }
    catch { }
}
```

---

## Performance Patterns

### Suppress Redraws During Bulk Operations

```csharp
swApp.SetUserPreferenceIntegerValue(
    (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave, 0);

try
{
    // Bulk operations (modifications, properties, etc.)
    for (int i = 0; i < 100; i++)
    {
        // ... process ...
    }
}
finally
{
    swApp.SetUserPreferenceIntegerValue(
        (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave, 1);
}
```

---

### Lightweight Assembly Loading

```csharp
int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent |
              (int)swOpenDocOptions_e.swOpenDocOptions_LoadLightweight;

IModelDoc2 swDoc = swApp.OpenDoc6(
    filePath,
    (int)swDocumentTypes_e.swDocASSEMBLY,
    options,
    "",
    ref errors,
    ref warnings);
```

---

### In-Process vs Out-of-Process

| Operation | Use |
|-----------|-----|
| Geometry calculations, face analysis | Add-in (in-process) |
| File management, properties | Standalone (out-of-process) |
| Real-time updates, UI integration | Add-in |
| Batch processing, scheduling | Standalone |

---

## Logging & Debugging Patterns

### Structured Logging (Serilog)

```csharp
using Serilog;

var logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day)
    .WriteTo.Console()
    .CreateLogger();

logger.Information("Processing file: {FilePath}", filePath);
logger.Warning("Property missing: {PropertyName}", "Material");
logger.Error(ex, "Failed to process: {FilePath}", filePath);
```

---

### Return Values Logging

Always log API return values during development:

```csharp
int errors = 0;
int warnings = 0;

IModelDoc2 swDoc = swApp.OpenDoc6(..., ref errors, ref warnings);

logger.Debug("OpenDoc6: errors={Errors}, warnings={Warnings}", errors, warnings);

if (swDoc == null)
{
    logger.Error("Failed to open document. Error code: {ErrorCode}", errors);
}
```

---

## Resources for Patterns

- **Official Remarks Section:** Always read the "Remarks" section for each API method; it documents critical quirks and edge cases
- **CodeStack Examples:** Real-world patterns with explanations
- **API Documentation:** help.solidworks.com (when accessible) or offline help
