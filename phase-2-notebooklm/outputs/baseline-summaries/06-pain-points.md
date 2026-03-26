# SOLIDWORKS API: Pain Points, Pitfalls & Known Issues

**Source:** NotebookLM Synthesis — Query 6
**Note Title:** Navigating the Pitfalls of SOLIDWORKS API Development

---

## Critical .NET Interop Issues

### ❌ "Embed Interop Types" = True (most common crash)
**Problem:** Setting "Embed Interop Types" to True in .NET 4.0+ causes runtime type casting exceptions when casting COM objects between multiple assemblies.

**Fix:** Always set **"Embed Interop Types" = False** for ALL SolidWorks interop references.

**Why it's dangerous:** Visual Studio defaults to True for COM references. Developers often don't notice until runtime.

### ❌ Referencing COM Type Libraries from SOLIDWORKS Installation
**Problem:** Referencing `SolidWorks.Interop.*` directly from `C:\Program Files\SOLIDWORKS Corp\...` causes version lock and multi-add-in conflicts.

**Fix:** Use NuGet packages or local third-party PIA folders.

### ❌ Multi-Add-in COM Type Conflicts
**Problem:** When two add-ins reference different COM type library versions or use embedded interop, type casting between them fails at runtime.

**Fix:** All add-ins in the same SOLIDWORKS instance must use compatible PIA references.

---

## Connection & Session Issues

### ❌ Marshal.GetActiveObject throws when SW is not running
**Problem:** `Marshal.GetActiveObject("SldWorks.Application")` throws `COMException` if SOLIDWORKS is not open.

**Fix:** Wrap in try/catch. Use ROT pattern to check for running instances before connecting.

### ❌ Activator.CreateInstance creates unwanted new instances
**Problem:** If SOLIDWORKS is already running, `Activator.CreateInstance` may create a second instance instead of connecting to the existing one (version-dependent).

**Fix:** Use ROT pattern to check for existing instances first.

### ❌ Multiple SOLIDWORKS instances confusion
**Problem:** When multiple SOLIDWORKS instances are running, `Marshal.GetActiveObject` connects to an unpredictable one.

**Fix:** ROT pattern — enumerate running instances and select by process ID.

---

## Documentation Gotchas

### ❌ "Remarks" section not read
**Problem:** Many API methods have critical behavior documented ONLY in the "Remarks" section. Ignoring it leads to silent failures or unexpected behavior.

**Examples of what Remarks documents:**
- Methods that require calling AccessSelections() before reading feature data
- Methods that return null in certain document states
- Thread-safety restrictions
- Required sequences of calls

**Fix:** ALWAYS read the "Remarks" and "Accessors" sections before using any API method.

### ❌ Official help.solidworks.com blocked
**Problem:** `help.solidworks.com` returns HTTP 403 Forbidden from most networks. Likely IP-based or requires SOLIDWORKS license authentication.

**Workaround:** Use offline SOLIDWORKS help (installed with product), CodeStack as alternative reference.

---

## Performance Pitfalls

### ❌ Out-of-process calls for geometry operations
**Problem:** Complex geometric calculations via stand-alone (out-of-process) apps are extremely slow due to COM marshaling overhead.

**Fix:** Use add-ins (in-process) for geometry-intensive work.

### ❌ Screen redraws during bulk operations
**Problem:** Every document modification triggers UI redraws, making bulk operations orders of magnitude slower.

**Fix:** Suppress redraws during bulk operations using user preferences settings, or batch in silent mode.

### ❌ Large assembly loading
**Problem:** Opening large assemblies fully resolved is slow. API operations on all-resolved large assemblies can time out.

**Fix:** Use lightweight mode, or process components individually without fully resolving.

---

## Feature Data Access

### ❌ Not calling AccessSelections() before reading feature data
**Problem:** Feature data objects (e.g., `IExtrudeFeatureData2`) require `AccessSelections()` before reading parameters, and `ReleaseSelectionAccess()` after.

**Fix:**
```csharp
extData.AccessSelections(swDoc, null);  // required
double depth = extData.GetDepth(true);
extData.ReleaseSelectionAccess();       // required
```

### ❌ Feature tree iteration order issues
**Problem:** The Feature Manager tree order may differ from expectation. Suppressed features still appear in iteration.

**Fix:** Check `swFeat.IsSuppressed()` during iteration if needed.

---

## Version Compatibility

### ❌ API method versioning
**Problem:** Many API methods have multiple numbered versions (e.g., `Save3`, `OpenDoc6`). Using older versions may lose functionality or behave differently.

**Fix:** Use the highest-numbered version of each method.

### ❌ Add-in DLL version mismatch
**Problem:** Add-in compiled against one SOLIDWORKS version may have type compatibility issues with newer versions (if not using PIAs properly).

**Fix:** Use NuGet PIAs which are version-neutral.

---

## Debugging Difficulties

### Common issues:
- **COM exceptions with unhelpful messages** — often from interop configuration issues
- **Silent failures** — many API methods return `false` or `null` on failure without throwing
- **Always check return values** from API calls
- **Add-in debugging** — requires attaching Visual Studio debugger to SOLIDWORKS process
- **Crash on load** — usually COM registration or interop configuration
- **No stack trace** — COM interop exceptions often lack meaningful stack traces

### Community Tips:
- Start development in VBA (immediate feedback in SOLIDWORKS)
- Migrate to C# only after logic is validated in VBA
- Use SOLIDWORKS Macro Recorder to discover API calls for unfamiliar operations
- Log all API return values during development

---

## Common Beginner Mistakes

1. Using COM type libraries instead of PIAs
2. Forgetting to handle null `ActiveDoc` (no document open)
3. Not reading "Remarks" section of API documentation
4. Using stand-alone apps for geometry operations (should use add-ins)
5. Not releasing COM objects properly (memory leaks)
6. Hardcoding SOLIDWORKS installation paths
7. Not checking return values from API calls
8. Forgetting `AccessSelections()` before reading feature data
9. Using oldest API method versions
10. Testing only on one SOLIDWORKS version
