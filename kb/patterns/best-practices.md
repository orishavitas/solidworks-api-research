---
title: "SOLIDWORKS API Best Practices"
type: pattern
layer: B
tasks: [best-practices, patterns, pattern]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# SOLIDWORKS API Best Practices

Consolidated best practices organized by topic.

---

## Project Setup & Configuration

### Reference Management
- **Use NuGet PIAs:** Always install SOLIDWORKS interop packages from NuGet, not COM type libraries from installation directory
- **Embed Interop Types = False:** Mandatory for every SOLIDWORKS reference; prevents runtime type casting failures
- **One reference per project:** Avoid duplicate interop assemblies across projects
- **Version consistency:** Use matching PIA versions across all projects in the solution

### .NET Targeting
- **Target .NET Framework 4.7.2 minimum:** Provides compatibility with Windows 10+ and SOLIDWORKS 2018+
- **Avoid .NET Core:** SOLIDWORKS API requires full .NET Framework (Windows Forms, COM support)
- **Use modern C# features cautiously:** Stick to patterns that work with older SOLIDWORKS versions

### Project Structure
```
MyProject/
├── Core/
│   ├── SolidWorksConnection.cs
│   └── DocumentService.cs
├── Logic/
│   └── YourBusinessLogic.cs
├── UI/ (if needed)
└── Tests/
```

---

## Connection & Initialization

### Choose the Right Connection Pattern
- **ROT (Running Object Table):** Production standalone apps
- **Marshal.GetActiveObject:** Quick tests, guaranteed single instance
- **Activator.CreateInstance:** Prototypes, when SOLIDWORKS might not be running

### Handle Null ActiveDoc
```csharp
IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

if (swDoc == null)
{
    // No document open; inform user or return gracefully
    return;
}
```

### Always Validate Document Type Before Casting
```csharp
switch ((swDocumentTypes_e)swDoc.GetType())
{
    case swDocumentTypes_e.swDocPART:
        var partDoc = (IPartDoc)swDoc;
        // Process part...
        break;

    case swDocumentTypes_e.swDocASSEMBLY:
        var asmDoc = (IAssemblyDoc)swDoc;
        // Process assembly...
        break;
}
```

---

## Code Organization

### Separate API from Business Logic
- **SOLIDWORKS API layer:** Dedicated service class wrapping all COM calls
- **Business logic:** Pure C# classes that can be unit tested without SOLIDWORKS
- **Clear boundaries:** Logic classes should not reference SOLIDWORKS namespaces

### Create Wrapper Interfaces
```csharp
public interface IDocumentService
{
    void OpenDocument(string path);
    void SaveDocument();
    string GetProperty(string name);
    void SetProperty(string name, string value);
}

// Implementation hides SOLIDWORKS API details
```

### Use Dependency Injection
```csharp
public class MyProcessor
{
    private readonly IDocumentService _docService;
    private readonly ILog _logger;

    public MyProcessor(IDocumentService docService, ILog logger)
    {
        _docService = docService;
        _logger = logger;
    }
}
```

---

## Error Handling

### Always Check Return Values
SOLIDWORKS API returns null or false on failure, not exceptions:
```csharp
// WRONG
IModelDoc2 swDoc = swApp.OpenDoc6(...);
swDoc.SetCustomInfo("prop", "value");  // May crash if OpenDoc failed

// CORRECT
IModelDoc2 swDoc = swApp.OpenDoc6(...);
if (swDoc != null)
{
    swDoc.SetCustomInfo("prop", "value");
}
```

### Read Remarks & Accessors
Before using any API method:
1. Check the **Remarks** section for edge cases, required call sequences, version notes
2. Check **Accessors** for the proper routing to reach this interface
3. Check return value documentation for null/false conditions

### Implement Graceful Degradation
```csharp
// Provide default if property missing
string material = swDoc.GetCustomInfo("Material")?.ToString() ?? "Unknown";

// Retry with backoff for transient errors
const int maxRetries = 3;
for (int i = 0; i < maxRetries; i++)
{
    try
    {
        return ProcessDocument(swDoc);
    }
    catch (COMException ex) when (i < maxRetries - 1)
    {
        System.Threading.Thread.Sleep(100 * (i + 1));
    }
}
```

---

## Document Operations

### Safe Open/Close Pattern
```csharp
IModelDoc2 swDoc = null;
try
{
    swDoc = swApp.OpenDoc6(path, docType, options, "", ref errors, ref warnings);
    if (swDoc == null) return;

    // Process document
}
finally
{
    if (swDoc != null)
    {
        swApp.CloseDoc(swDoc.GetTitle());
    }
}
```

### Handle Document Type Mismatches
```csharp
if (swDoc.GetType() == (int)swDocumentTypes_e.swDocDRAWING)
{
    logger.Warning($"Expected part, got drawing: {swDoc.GetTitle()}");
    return;
}
```

### Document Title vs Path
- Use **GetPathName()** for file operations (save location)
- Use **GetTitle()** for display and document references
- Both are required for reliable document tracking

---

## Feature & Geometry Operations

### Feature Data Access Protocol
```csharp
var featData = feat.GetDefinition() as IExtrudeFeatureData2;
if (featData != null)
{
    featData.AccessSelections(swDoc, null);  // REQUIRED before reading
    try
    {
        var depth = featData.GetDepth(true);
        // Read parameters...
    }
    finally
    {
        featData.ReleaseSelectionAccess();    // REQUIRED after reading
    }
}
```

### Check Feature Suppression
```csharp
IFeature swFeat = swDoc.FirstFeature();
while (swFeat != null)
{
    if (swFeat.IsSuppressed() == 0)  // Not suppressed
    {
        // Process active feature
    }

    swFeat = swFeat.GetNextFeature();
}
```

### Geometry Operations: In-Process vs Out-of-Process
- **Use add-in (in-process)** for: geometry calculations, face analysis, mesh operations
- **Use standalone (out-of-process)** for: file management, property updates, export
- Out-of-process geometry operations are extremely slow due to COM marshaling

---

## Properties & Metadata

### Property Existence Check
```csharp
// Always check for null before using
object value = swDoc.GetCustomInfo("PropertyName");

if (value == null)
{
    logger.Warning("Property not found; creating with default value");
    swDoc.SetCustomInfo("PropertyName", "DefaultValue");
}
```

### Batch Property Operations
```csharp
// Get all properties first
object[] propNames = (object[])swDoc.GetCustomInfoNames();

if (propNames != null)
{
    var allProps = new Dictionary<string, string>();
    foreach (string name in propNames)
    {
        allProps[name] = swDoc.GetCustomInfo(name)?.ToString() ?? "";
    }
}
```

### Validate Required Properties Before Save
```csharp
private bool ValidateRequiredProperties(IModelDoc2 swDoc)
{
    var required = new[] { "PartNumber", "Description" };
    foreach (var prop in required)
    {
        if (string.IsNullOrEmpty(swDoc.GetCustomInfo(prop)?.ToString()))
        {
            logger.Error($"Required property missing: {prop}");
            return false;
        }
    }
    return true;
}
```

---

## Assembly Operations

### Lightweight vs Resolved Loading
```csharp
// For traversal/property extraction: lightweight (fast)
int options = (int)swOpenDocOptions_e.swOpenDocOptions_LoadLightweight;

// For geometry analysis: resolved (slow but complete)
options = 0;  // Default = resolved
```

### Component Iteration
```csharp
object[] comps = (object[])asmDoc.GetComponents(false);  // false = top-level only

if (comps != null)
{
    foreach (IComponent2 comp in comps)
    {
        string name = comp.Name2;
        bool isSupressed = comp.IsSuppressed() > 0;
        // Process...
    }
}
```

### Suppress/Unsuppress Safely
```csharp
// Verify component state before/after
if (comp.IsSuppressed() == 0)  // Currently active
{
    comp.SetSuppressed(1);  // Suppress it
    asmDoc.ForceRebuild3(false);  // Rebuild to apply change
}
```

---

## Performance Optimization

### Suppress Redraws for Bulk Operations
```csharp
// Save original setting
int originalValue = (int)swApp.GetUserPreferenceIntegerValue(
    (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave);

// Disable redraws
swApp.SetUserPreferenceIntegerValue(
    (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave, 0);

try
{
    for (int i = 0; i < 100; i++)
    {
        // Bulk modifications
    }
}
finally
{
    // Restore original setting
    swApp.SetUserPreferenceIntegerValue(
        (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave,
        originalValue);
}
```

### Use Silent Mode for Batch Operations
```csharp
int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent;

// Prevents dialogs and speeds up open
```

### Minimize File I/O
- Cache references instead of reopening files
- Batch operations before writing to disk
- Use asynchronous I/O for logging

### Document Manager API for Metadata
When reading properties from thousands of files:
```csharp
// Instead of opening full SOLIDWORKS:
// Use Document Manager API (lightweight, no UI)
// Much faster for metadata-only operations
```

---

## Event Handling

### Always Detach Handlers on Document Close
```csharp
public void OnDocumentClosed(IModelDoc2 swDoc)
{
    if (_eventHandlers.TryGetValue(swDoc.GetPathName(), out var handler))
    {
        handler.Detach();
        _eventHandlers.Remove(swDoc.GetPathName());
    }
}
```

### Avoid Blocking in Event Handlers
```csharp
// WRONG: Long operation in OnSave (blocks user)
private int OnSave()
{
    HeavyProcessing();  // This freezes SOLIDWORKS
    return 1;
}

// CORRECT: Queue for background processing
private int OnSave()
{
    _workQueue.Enqueue(() => HeavyProcessing());
    return 1;  // Return immediately
}
```

### Return Appropriate Values
```csharp
// OnSave/OnOpen event handlers
return 1;  // Allow operation to proceed
return 0;  // Block operation (for validation)

// OnDelete event handler
return 1;  // Allow deletion
return 0;  // Block deletion
```

---

## Deployment & Distribution

### Add-in Deployment Checklist
- [ ] All dependencies included (DLLs, configs)
- [ ] COM registration script tested on target machine
- [ ] "Embed Interop Types" = False confirmed
- [ ] GUID is unique (not copied from another add-in)
- [ ] Registry entry created at HKLM\SOFTWARE\SolidWorks\AddIns
- [ ] No hardcoded paths (use environment variables)
- [ ] Tested on clean machine (no dev tools)
- [ ] Works with target SOLIDWORKS versions

### Standalone App Deployment
- [ ] Publish as self-contained executable
- [ ] Include appsettings.json and README
- [ ] Document minimum .NET Framework version
- [ ] Document minimum SOLIDWORKS version
- [ ] Test on system without SOLIDWORKS developer tools

---

## Testing Strategies

### Validate in VBA First
1. Use SOLIDWORKS Macro Recorder to discover API calls
2. Test logic in VBA (immediate feedback, no compile cycle)
3. Migrate to C# when logic is confirmed

### Separate Business Logic for Unit Tests
```csharp
// This can be tested without SOLIDWORKS
public class BillingCalculator
{
    public decimal CalculatePrice(double weight, string material)
    {
        // No SOLIDWORKS API calls
    }
}

// This requires SOLIDWORKS
[IntegrationTest]
public void TestWithSolidWorks()
{
    var service = new DocumentService(swApp);
    service.SetProperty(doc, "Price", "100");
}
```

### Test Multiple SOLIDWORKS Versions
If shipping to customers, test against oldest supported version.

---

## Versioning & Compatibility

### Use Latest API Method Versions
```csharp
// Prefer OpenDoc6 over OpenDoc5, OpenDoc4, etc.
// Older versions may lose functionality
```

### Document Minimum Version Requirements
```
Requires: SOLIDWORKS 2018 SP5 or later
Tested on: 2018 SP5, 2019, 2020, 2021
```

### Version-Specific Behaviors
Some methods behave differently across versions. Document these in code comments.

---

## Debugging Tips

### Enable Detailed Logging During Development
```csharp
var logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .CreateLogger();
```

### Use Debug Output
```csharp
System.Diagnostics.Debug.WriteLine($"Variable value: {value}");
```

### Check SOLIDWORKS Macro Recorder
SOLIDWORKS → Tools → Macro → Recorder: see actual API calls for unfamiliar operations.

### Common Error Messages
- **Type casting error:** "Embed Interop Types" is True or COM type library conflict
- **COM error with no detail:** Often from interop configuration; check registry entries
- **Silent failure (null return):** Check Remarks section for required preconditions

---

## Community Standards

### Naming Conventions
- Methods: `PascalCase` (e.g., `OpenDocument`)
- Variables: `camelCase` (e.g., `swApp`, `featureList`)
- Constants: `UPPER_CASE` (e.g., `MAX_RETRIES`)
- Interfaces: Start with `I` (SOLIDWORKS convention)

### Comments & Documentation
- Document "why," not "what"
- Explain non-obvious SOLIDWORKS quirks
- Link to official documentation or CodeStack examples

### Exception Handling Philosophy
- Catch specific exceptions first (COMException, ArgumentException)
- Log full context (file path, property name, etc.)
- Return sensible defaults when possible
- Fail fast on critical errors; continue on non-critical

---

## Resources & Further Learning

- **Official Documentation:** help.solidworks.com (when accessible)
- **CodeStack (codestack.net):** Best community reference with examples
- **CADBooster:** Tutorials and object model explanations
- **GitHub: xarial/codestack:** Extensive code examples library
- **SOLIDWORKS Forums:** Community Q&A
- **Stack Overflow [solidworks-api]:** Specific technical questions
