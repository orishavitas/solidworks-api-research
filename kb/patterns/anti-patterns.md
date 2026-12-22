---
title: "Anti-Patterns Catalog"
type: pattern
layer: B
tasks: [anti-patterns, patterns, pattern]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Anti-Patterns Catalog

What NOT to do when working with the SOLIDWORKS API. Each anti-pattern is documented with what goes wrong and how to fix it.

---

## .NET Interop Configuration

### ❌ ANTI-PATTERN: "Embed Interop Types" = True

**Problem:** Setting "Embed Interop Types" to True in Visual Studio causes runtime type casting failures when casting COM objects between multiple assemblies.

**Why it happens:** Embedded interop types are duplicated in each assembly, causing type identity mismatches at runtime.

**Symptoms:**
- `InvalidCastException` when casting IModelDoc2
- Type mismatch errors only at runtime, not compile time
- Works in simple projects, fails with multiple assemblies

**Fix:**
1. Right-click each SOLIDWORKS reference in Visual Studio
2. Select Properties
3. Set **"Embed Interop Types" = False**
4. Rebuild solution

```csharp
// WRONG: This will fail at runtime with embedded interop
IModelDoc2 doc = (IModelDoc2)someObject;

// RIGHT: Works correctly with "Embed Interop Types" = False
IModelDoc2 doc = (IModelDoc2)someObject;
```

---

### ❌ ANTI-PATTERN: Referencing COM Type Libraries from SOLIDWORKS Installation

**Problem:** Referencing `SolidWorks.Interop.*` directly from `C:\Program Files\SOLIDWORKS Corp\...` causes version lock and conflicts with multiple add-ins.

**Why it happens:** Installation directory references are machine-specific and tightly coupled to installed version.

**Symptoms:**
- Different machines have different versions of the DLL
- Conflicts when two add-ins use different installation paths
- Breaking changes after SOLIDWORKS updates

**Fix:** Always use NuGet packages:
```xml
<!-- CORRECT -->
<PackageReference Include="SolidWorks.Interop.sldworks" Version="30.4.0" />

<!-- WRONG -->
<Reference Include="SolidWorks.Interop.sldworks">
  <HintPath>C:\Program Files\SOLIDWORKS Corp\...\SolidWorks.Interop.sldworks.dll</HintPath>
</Reference>
```

---

### ❌ ANTI-PATTERN: Multiple COM Type Conflicts

**Problem:** When two add-ins reference different versions of COM type libraries or use embedded interop, type casting between them fails.

**Why it happens:** Each DLL loads its own copy of COM type definitions; type names match but type objects don't.

**Symptoms:**
- Add-in works alone but crashes when loaded with another add-in
- "Unable to cast object of type X to type X" message (same name, different identity)

**Fix:**
1. Ensure all add-ins use **NuGet PIAs** (not installation directory references)
2. All add-ins must use **"Embed Interop Types" = False**
3. Use matching PIA versions across all projects

---

## Connection & Session Management

### ❌ ANTI-PATTERN: Using Marshal.GetActiveObject Without Try-Catch

**Problem:** `Marshal.GetActiveObject()` throws `COMException` if SOLIDWORKS is not running, which often happens in batch/automated scenarios.

**Symptoms:**
- Application crashes with unhandled COMException
- No graceful error message to user

**Fix:** Always wrap in try-catch and provide fallback:
```csharp
// WRONG: Assumes SOLIDWORKS is always running
SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");

// CORRECT: Handle missing SOLIDWORKS gracefully
try
{
    SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
}
catch (COMException)
{
    Console.WriteLine("SOLIDWORKS not running. Start SOLIDWORKS and try again.");
    return;
}
```

---

### ❌ ANTI-PATTERN: Using Activator.CreateInstance for Existing Instances

**Problem:** `Activator.CreateInstance` may create a second SOLIDWORKS instance instead of connecting to the existing one (version-dependent behavior).

**Symptoms:**
- Unexpected second SOLIDWORKS process in Task Manager
- Resource exhaustion with many processes
- Unclear which instance owns which documents

**Fix:** Use ROT pattern to check for existing instances first:
```csharp
// WRONG: May spawn extra instances
Type swType = Type.GetTypeFromProgID("SldWorks.Application");
SldWorks swApp = (SldWorks)Activator.CreateInstance(swType);

// CORRECT: Check for existing instance first
SldWorks swApp = GetRunningInstanceViaROT();  // ROT implementation
if (swApp == null)
{
    // Only create new if none exists
    Type swType = Type.GetTypeFromProgID("SldWorks.Application");
    swApp = (SldWorks)Activator.CreateInstance(swType);
}
```

---

### ❌ ANTI-PATTERN: Not Handling Null ActiveDoc

**Problem:** Many methods depend on having an active document open. Ignoring null ActiveDoc causes null reference exceptions or silent failures.

**Symptoms:**
- `NullReferenceException` when trying to get properties
- Silent failures with no error message
- Code works in interactive use, fails in batch automation

**Fix:** Always check for null:
```csharp
// WRONG: Assumes a document is always open
IModelDoc2 swDoc = swApp.ActiveDoc;
swDoc.SetCustomInfo("prop", "value");  // Crashes if null

// CORRECT: Handle missing document
IModelDoc2 swDoc = swApp.ActiveDoc;
if (swDoc == null)
{
    Console.WriteLine("Please open a document first.");
    return;
}

swDoc.SetCustomInfo("prop", "value");
```

---

## Document Operations

### ❌ ANTI-PATTERN: Not Checking OpenDoc6 Return Value

**Problem:** `OpenDoc6` returns null on failure, not an exception. Ignoring the return value and assuming success causes subsequent operations to fail cryptically.

**Symptoms:**
- `NullReferenceException` on line after OpenDoc6
- File opens in UI but API fails silently
- Error messages don't indicate the actual problem

**Fix:** Always check return and error codes:
```csharp
// WRONG: Assumes success
IModelDoc2 swDoc = swApp.OpenDoc6(path, docType, options, "", ref errors, ref warnings);
swDoc.SetCustomInfo("prop", "value");

// CORRECT: Check return and error codes
int errors = 0;
int warnings = 0;

IModelDoc2 swDoc = swApp.OpenDoc6(path, docType, options, "", ref errors, ref warnings);

if (swDoc == null || errors != 0)
{
    Console.WriteLine($"Failed to open {path}. Error: {errors}");
    return;
}

swDoc.SetCustomInfo("prop", "value");
```

---

### ❌ ANTI-PATTERN: Not Casting Document to Specific Type

**Problem:** `IModelDoc2` is a base interface. Trying to access type-specific operations (like assembly components) on a part document fails.

**Symptoms:**
- `InvalidCastException` when casting to IAssemblyDoc
- Features/properties not found
- Code works for parts but crashes for assemblies

**Fix:** Check document type first:
```csharp
// WRONG: Assumes document is always an assembly
IAssemblyDoc asmDoc = (IAssemblyDoc)swDoc;
object[] comps = (object[])asmDoc.GetComponents(false);

// CORRECT: Check type before casting
if (swDoc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY)
{
    IAssemblyDoc asmDoc = (IAssemblyDoc)swDoc;
    object[] comps = (object[])asmDoc.GetComponents(false);
}
else
{
    Console.WriteLine("This is not an assembly document");
}
```

---

### ❌ ANTI-PATTERN: Not Closing Documents After Processing

**Problem:** Leaving documents open in memory (not calling CloseDoc) causes memory leaks and file locks.

**Symptoms:**
- Memory usage grows with each file processed
- Files remain locked; can't delete or modify them
- Eventually runs out of memory on large batches

**Fix:** Always close in finally block:
```csharp
// WRONG: Document stays open
IModelDoc2 swDoc = swApp.OpenDoc6(path, ...);
ProcessDocument(swDoc);

// CORRECT: Close in finally
IModelDoc2 swDoc = null;
try
{
    swDoc = swApp.OpenDoc6(path, ...);
    ProcessDocument(swDoc);
}
finally
{
    if (swDoc != null)
    {
        swApp.CloseDoc(swDoc.GetTitle());
    }
}
```

---

## Feature & Property Operations

### ❌ ANTI-PATTERN: Not Calling AccessSelections Before Reading Feature Data

**Problem:** Feature data objects (IExtrudeFeatureData2, etc.) require `AccessSelections()` before reading parameters, and `ReleaseSelectionAccess()` after. Skipping this causes null/invalid values.

**Symptoms:**
- Reading feature parameters returns 0 or invalid values
- Silent failures (wrong values used)
- Rare crashes in certain configurations

**Fix:** Always use the access pattern:
```csharp
// WRONG: Parameters read without AccessSelections
var featData = feat.GetDefinition() as IExtrudeFeatureData2;
double depth = featData.GetDepth(true);

// CORRECT: AccessSelections required
var featData = feat.GetDefinition() as IExtrudeFeatureData2;
if (featData != null)
{
    featData.AccessSelections(swDoc, null);  // REQUIRED
    try
    {
        double depth = featData.GetDepth(true);
    }
    finally
    {
        featData.ReleaseSelectionAccess();    // REQUIRED
    }
}
```

---

### ❌ ANTI-PATTERN: Assuming Property Exists Without Checking

**Problem:** `GetCustomInfo()` returns null if property doesn't exist. Using the value without checking causes null reference exceptions.

**Symptoms:**
- `NullReferenceException` when calling ToString()
- Silent failures if using null in calculations
- Code works for some files but crashes on others

**Fix:** Always check for null:
```csharp
// WRONG: Assumes property exists
string material = swDoc.GetCustomInfo("Material").ToString();

// CORRECT: Check for null
object value = swDoc.GetCustomInfo("Material");
string material = value != null ? value.ToString() : "Unknown";

// Or use null coalescing
string material = swDoc.GetCustomInfo("Material")?.ToString() ?? "Unknown";
```

---

### ❌ ANTI-PATTERN: Not Validating Property Values

**Problem:** Setting invalid property values or not validating before save causes silent corruption.

**Symptoms:**
- Invalid data in saved files
- Reports show incorrect values
- Problems only discovered after distribution

**Fix:** Validate before setting:
```csharp
// WRONG: No validation
swDoc.SetCustomInfo("Quantity", userInput);

// CORRECT: Validate first
if (int.TryParse(userInput, out int quantity) && quantity > 0)
{
    swDoc.SetCustomInfo("Quantity", quantity.ToString());
}
else
{
    Console.WriteLine("Invalid quantity: must be a positive number");
}
```

---

## Performance & Scale

### ❌ ANTI-PATTERN: Out-of-Process Geometry Operations

**Problem:** Complex geometry calculations via standalone (out-of-process) apps are extremely slow due to COM marshaling overhead.

**Symptoms:**
- Distance calculations take minutes for what should take seconds
- Face analysis on large models times out
- Mesh operations are unbearably slow

**Fix:** Use add-ins (in-process) for geometry-heavy work:
```csharp
// WRONG: Doing geometry operations from standalone
foreach (var face in faces)
{
    double dist = CalculateDistanceToReference(face);  // SLOW via COM
}

// CORRECT: Implement as add-in for in-process access
// Same code runs 100x faster
```

---

### ❌ ANTI-PATTERN: Screen Redraws During Bulk Operations

**Problem:** Every document modification triggers UI redraws, making bulk operations orders of magnitude slower.

**Symptoms:**
- Batch processing 100 files takes hours instead of minutes
- SOLIDWORKS UI flickers constantly
- Unresponsive GUI during automation

**Fix:** Suppress redraws:
```csharp
// WRONG: No suppression
for (int i = 0; i < 1000; i++)
{
    swDoc.SetCustomInfo("prop", value);  // Each one redraws
}

// CORRECT: Suppress redraws
swApp.SetUserPreferenceIntegerValue(
    (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave, 0);

try
{
    for (int i = 0; i < 1000; i++)
    {
        swDoc.SetCustomInfo("prop", value);
    }
}
finally
{
    swApp.SetUserPreferenceIntegerValue(
        (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave, 1);
}
```

---

### ❌ ANTI-PATTERN: Loading Large Assemblies Fully Resolved

**Problem:** Opening large assemblies without lightweight mode loads all geometry into memory, causing slowness and timeouts.

**Symptoms:**
- Assembly takes 5+ minutes to open
- Memory usage skyrockets
- Operations time out before completing

**Fix:** Use lightweight mode for traversal:
```csharp
// WRONG: Loads full geometry
IModelDoc2 swDoc = swApp.OpenDoc6(path, swDocASSEMBLY, 0, "", ref err, ref warn);

// CORRECT: Lightweight for tree traversal
int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent |
              (int)swOpenDocOptions_e.swOpenDocOptions_LoadLightweight;

IModelDoc2 swDoc = swApp.OpenDoc6(path, swDocASSEMBLY, options, "", ref err, ref warn);
```

---

## Documentation & Debugging

### ❌ ANTI-PATTERN: Ignoring the Remarks Section

**Problem:** Many API methods have critical behavior documented ONLY in the Remarks section. Ignoring it leads to silent failures or unexpected behavior.

**Symptoms:**
- Methods return null unexpectedly
- Required call sequences not followed
- Edge cases cause cryptic failures

**Fix:** Always read Remarks before using an API method:
```csharp
// Check API documentation (help.solidworks.com or offline help):
// 1. Read the method description
// 2. READ THE REMARKS SECTION (CRITICAL)
// 3. Check return value documentation
// 4. Check for version-specific behaviors
```

---

### ❌ ANTI-PATTERN: Not Logging API Return Values

**Problem:** Without logging return values and error codes, debugging failures is nearly impossible.

**Symptoms:**
- "It doesn't work" but no details on where it failed
- Developers spend hours guessing what went wrong
- Same bug reported multiple times

**Fix:** Log all API return values during development:
```csharp
// WRONG: Silent failure
int errors = 0;
swApp.OpenDoc6(path, docType, options, "", ref errors, ref warnings);

// CORRECT: Log return values
int errors = 0;
int warnings = 0;

logger.Debug("OpenDoc6 parameters: path={Path}, docType={Type}", path, docType);

IModelDoc2 swDoc = swApp.OpenDoc6(path, docType, options, "", ref errors, ref warnings);

logger.Debug("OpenDoc6 returned: doc={Doc}, errors={Errors}, warnings={Warnings}",
    swDoc != null ? swDoc.GetTitle() : "null", errors, warnings);

if (swDoc == null)
{
    logger.Error("Failed to open document. Error code: {ErrorCode}", errors);
}
```

---

## Testing & Deployment

### ❌ ANTI-PATTERN: Testing Only with Specific Files

**Problem:** Code works with the test files but fails on production files with different configurations, references, or properties.

**Symptoms:**
- "Works on my machine" but fails for users
- Edge cases not discovered
- Different SOLIDWORKS versions cause different failures

**Fix:** Test with diverse files:
- Simple part, complex part
- Small assembly, large assembly
- Drawing, multi-sheet drawing
- Files with broken references
- Files with various SOLIDWORKS versions

---

### ❌ ANTI-PATTERN: Not Testing on Clean Machine

**Problem:** Code relies on developer tools, references, or configurations not present on target machines.

**Symptoms:**
- Installation fails on user machines
- "Type not found" errors
- Works only with SOLIDWORKS SDK installed

**Fix:** Test on clean machine before release:
1. Use virtual machine or second physical machine
2. Install only SOLIDWORKS (no developer tools)
3. Deploy and test the application
4. Verify all dependencies are included

---

### ❌ ANTI-PATTERN: Hardcoding SOLIDWORKS Installation Path

**Problem:** Hardcoding `C:\Program Files\SOLIDWORKS Corp\...` fails on machines with different installation paths or languages.

**Symptoms:**
- Works on developer machine, fails on others
- Different SOLIDWORKS versions use different paths
- International versions have different directory names

**Fix:** Use API to discover paths:
```csharp
// WRONG: Hardcoded path
string swPath = @"C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\";

// CORRECT: Get from registry or API
string swPath = GetSolidWorksInstallPath();  // Queries registry

// Or even better: don't need the path, use API to find what you need
```

---

## Error Handling

### ❌ ANTI-PATTERN: Empty Catch Blocks

**Problem:** Silently swallowing exceptions hides the actual error, making debugging impossible.

**Symptoms:**
- "Something failed" but no details
- Silent data corruption
- Errors only discovered much later

**Fix:** Always log exceptions:
```csharp
// WRONG: Silent failure
try
{
    ProcessDocument(swDoc);
}
catch { }

// CORRECT: Log for debugging
try
{
    ProcessDocument(swDoc);
}
catch (Exception ex)
{
    logger.Error(ex, "Failed to process document: {DocPath}", swDoc.GetPathName());
    throw;  // Or handle appropriately
}
```

---

### ❌ ANTI-PATTERN: Blocking Save on Validation Errors

**Problem:** Preventing save on validation failures can frustrate users and cause data loss if they can't save changes.

**Symptoms:**
- User can't save their work
- Angry support tickets
- Workarounds that bypass your validation

**Fix:** Validate asynchronously or use non-blocking warnings:
```csharp
// WRONG: Blocks save
private int OnSave()
{
    if (!ValidateCompliance())
    {
        return 0;  // Block save
    }
    return 1;
}

// CORRECT: Log warning but allow save
private int OnSave()
{
    if (!ValidateCompliance())
    {
        logger.Warning("Document does not meet compliance requirements");
        // Optionally show UI message, but don't block save
    }
    return 1;  // Allow save
}
```

---

## Summary of Top Anti-Patterns

| Anti-Pattern | Impact | Fix |
|--------------|--------|-----|
| Embed Interop Types = True | Runtime crashes | Set to False |
| Marshal.GetActiveObject without try-catch | Unhandled exceptions | Add exception handling |
| Not checking OpenDoc6 return | Null reference errors | Check return value |
| Not calling AccessSelections | Wrong feature values | Use access pattern |
| Not closing documents | Memory leaks | Close in finally |
| Geometry operations out-of-process | Extreme slowness | Use add-in |
| Not reading Remarks section | Silent failures | Read documentation |
| Ignoring return codes | Blind to failures | Log all returns |

---

For more detailed guidance, see the corresponding Best Practices section and Patterns Library.
