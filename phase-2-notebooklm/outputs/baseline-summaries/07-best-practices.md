# SOLIDWORKS API: Best Practices Guide

**Source:** NotebookLM Synthesis — Query 7
**Note Title:** SOLIDWORKS API Development Best Practices Guide

---

## 1. Project Setup & References

### ✅ Reference Configuration (Critical)
- **Use NuGet PIAs:** Install SolidWorks interop via NuGet packages, not from SOLIDWORKS install directory
- **Set "Embed Interop Types" = False** for every SolidWorks interop reference
- **Target .NET Framework** appropriate for your SOLIDWORKS version

### ✅ Project Structure
```
MySwAddin/
├── MySwAddin.csproj        (Class Library, COM-visible)
├── MySwAddin.cs            (ISwAddin implementation)
├── UI/
│   └── PropertyManagerPage.cs
├── Logic/
│   └── FeatureProcessor.cs
└── install.bat             (COM registration script)
```

### ✅ COM Registration (Add-ins)
- Register via `regasm /codebase MySwAddin.dll`
- Create registry entries under `HKLM\SOFTWARE\SolidWorks\AddIns\{GUID}`
- Use install script — do not rely on Visual Studio deploy

---

## 2. Choosing the Right Development Approach

| Scenario | Recommended Approach |
|----------|---------------------|
| Quick automation / learning | VBA Macro |
| Batch file processing | C# Stand-alone |
| Custom UI inside SW | C# Add-in |
| IP-protected macro | VSTA Macro |
| Geometry-intensive operations | C# Add-in (in-process) |
| No SOLIDWORKS license needed | Document Manager API or eDrawings API |
| Vault/PDM automation | PDM Professional API |

**Rule of thumb:** Start with VBA to validate logic, then migrate to C# for production.

---

## 3. Connection Best Practices

### ✅ Use ROT Pattern for Stand-alone Apps
The Running Object Table pattern is the most robust connection method:
- Handles multiple running instances
- No risk of spawning unwanted new instances
- Supports asynchronous startup with timeout

### ✅ Always Handle Null ActiveDoc
```csharp
IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;
if (swDoc == null)
{
    MessageBox.Show("Please open a document first.");
    return;
}
```

### ✅ Check Document Type Before Casting
```csharp
switch ((swDocumentTypes_e)swDoc.GetType())
{
    case swDocumentTypes_e.swDocPART:
        ProcessPart((IPartDoc)swDoc);
        break;
    case swDocumentTypes_e.swDocASSEMBLY:
        ProcessAssembly((IAssemblyDoc)swDoc);
        break;
}
```

---

## 4. Code Organization

### ✅ Separate API Logic from Business Logic
- Keep SOLIDWORKS API calls in dedicated service classes
- Business logic (calculations, validation) in separate, testable classes
- Makes unit testing possible without SOLIDWORKS installed

### ✅ Wrapper Classes
Abstract COM interactions behind clean interfaces:
```csharp
public interface IDocumentService
{
    void SaveDocument();
    string GetProperty(string name);
    void SetProperty(string name, string value);
}
```

### ✅ Consider Using a Framework
For add-ins, consider xCAD.NET, SwEx, or SolidDNA instead of raw COM:
- Reduces boilerplate
- Better error handling
- More maintainable code

---

## 5. Error Handling

### ✅ Always Check Return Values
SOLIDWORKS API rarely throws exceptions — it returns null or false on failure:
```csharp
IModelDoc2 swDoc = swApp.OpenDoc6(path, docType, options, "", ref errors, ref warnings);
if (swDoc == null || errors != 0)
{
    LogError($"Failed to open {path}. Error code: {errors}");
    return;
}
```

### ✅ Read "Remarks" Documentation
Before any API call, read:
- **Remarks** — edge cases, required call sequences, version notes
- **Accessors** — how to reach this interface from parent objects

### ✅ Feature Data Access Pattern
```csharp
// Always use AccessSelections/ReleaseSelectionAccess
var featData = feat.GetDefinition() as IExtrudeFeatureData2;
if (featData != null)
{
    featData.AccessSelections(swDoc, null);
    try { /* read/modify data */ }
    finally { featData.ReleaseSelectionAccess(); }
}
```

---

## 6. Performance Optimization

### ✅ Suppress Redraws for Bulk Operations
```csharp
swApp.SetUserPreferenceIntegerValue(
    (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave, 0);
try { /* bulk operations */ }
finally
{
    swApp.SetUserPreferenceIntegerValue(
        (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave, 1);
}
```

### ✅ Use In-Process for Geometry Operations
- Complex geometry = add-in (in-process)
- File management/properties = stand-alone (out-of-process is fine)

### ✅ Document Manager for Metadata at Scale
- Extracting properties from thousands of files? Use Document Manager API
- Avoids loading full SOLIDWORKS — much faster

### ✅ Lightweight Mode for Assembly Inspection
- Load assemblies in lightweight mode when possible
- Only resolve components when geometry access is needed

---

## 7. Testing Strategies

### ✅ Validate in VBA First
- Use SOLIDWORKS Macro Recorder to discover API calls
- Test logic in VBA (immediate, no compile cycle)
- Migrate to C# when logic is confirmed

### ✅ Separate Business Logic for Unit Tests
- Business logic classes can be tested without SOLIDWORKS
- API interaction classes require integration testing with SOLIDWORKS

### ✅ Test on Multiple SW Versions
- If shipping to customers, test on oldest supported version
- Focus on API method return value consistency

---

## 8. Version Compatibility

### ✅ Use Latest API Method Versions
- Always use the highest-numbered method version (e.g., `OpenDoc6` not `OpenDoc`)
- Older versions may be deprecated or lose functionality

### ✅ PIA Version Neutrality
- NuGet PIAs are designed to be version-neutral
- Avoid version-specific interop DLLs from installation directories

### ✅ Document Minimum Version Requirements
- State minimum SOLIDWORKS version in your tool's documentation
- Test against minimum version before release

---

## 9. Deployment

### ✅ Add-in Deployment Checklist
- [ ] COM registration with `regasm /codebase`
- [ ] Registry entry under HKLM\SOFTWARE\SolidWorks\AddIns\{GUID}
- [ ] All dependency DLLs distributed
- [ ] PIA references (not COM type libraries)
- [ ] "Embed Interop Types" = False confirmed
- [ ] Tested on target machine (clean install)

### ✅ Stand-alone Deployment
- Publish as self-contained executable or installer
- No COM registration needed
- Include error messages for "SOLIDWORKS not running" case

---

## 10. Community Resources

| Resource | Best For |
|----------|----------|
| CodeStack (codestack.net) | Primary community reference |
| CADBooster (cadbooster.com) | Tutorials, object model explanations |
| CADsharp (cadsharp.com) | Advanced topics, macro features |
| GitHub: xarial/codestack | Code examples library (304⭐) |
| GitHub: xarial/xcad | xCAD.NET framework (182⭐) |
| SOLIDWORKS Forums | Community Q&A |
| Stack Overflow [solidworks-api] | Specific questions |
