# SOLIDWORKS API: Common Patterns & Code Idioms

**Source:** NotebookLM Synthesis — Query 3
**Note Title:** Essential Design Patterns for SOLIDWORKS API Development

---

## Connection Patterns

Establishing a connection to `ISldWorks` is the fundamental starting point.

### VBA Connection (built-in)
```vba
' Auto-generated when creating new macro in SOLIDWORKS
Set swApp = Application.SldWorks
Set swDoc = swApp.ActiveDoc
```

### C# — Activator.CreateInstance
```csharp
// Quickest method — creates new instance or connects to existing
// Limitation: cannot precisely control which instance
Type swType = Type.GetTypeFromProgID("SldWorks.Application");
SldWorks swApp = (SldWorks)Activator.CreateInstance(swType);
swApp.Visible = true;
```

### C# — Marshal.GetActiveObject
```csharp
// Strict — attaches ONLY to already-running session
// Throws exception if SOLIDWORKS is not open
SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
```

### C# — Running Object Table (ROT) ✅ RECOMMENDED
```csharp
// Most robust — retrieves specific instance by process ID
// Handles multiple active SOLIDWORKS sessions
// Supports asynchronous startup with timeout controls
// See CodeStack ROT examples for full implementation
```

**Recommendation:** Use ROT pattern for production C# code. Use `Activator.CreateInstance` for quick prototypes.

---

## Iteration Patterns

### Document Hierarchy Navigation
```csharp
// Standard drill-down pattern
ISldWorks swApp = GetSolidWorksInstance(); // via ROT
IModelDoc2 swDoc = swApp.ActiveDoc;

// Cast to specific document type
if (swDoc.GetType() == (int)swDocumentTypes_e.swDocPART)
{
    IPartDoc partDoc = (IPartDoc)swDoc;
}
else if (swDoc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY)
{
    IAssemblyDoc asmDoc = (IAssemblyDoc)swDoc;
}
```

### Feature Manager Tree Iteration
```csharp
// Iterate features in a document
IFeature swFeat = swDoc.FirstFeature();
while (swFeat != null)
{
    string featType = swFeat.GetTypeName2();
    // Process feature...

    // Access feature data (parameters)
    object featData = swFeat.GetDefinition();

    swFeat = swFeat.GetNextFeature();
}
```

**Key concept:** Features split into two object types:
- **Specific Feature Object** (e.g., `ISketch`, `IExtrudeFeatureData2`) — represents the feature
- **Feature Data Object** — contains underlying settings and parameters

### Assembly Component Iteration
```csharp
// Navigate assembly tree
IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
object[] components = (object[])swAsm.GetComponents(false); // false = top-level only
foreach (IComponent2 comp in components)
{
    string compName = comp.Name2;
    // Process component...
}
```

---

## Error Handling Patterns

### Connection Exception Handling
```csharp
try
{
    SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
}
catch (COMException ex)
{
    // SOLIDWORKS not running — start it or inform user
    Console.WriteLine("SOLIDWORKS is not open: " + ex.Message);
}
```

### Critical Idiom: Always Read "Remarks" + "Accessors"
The SOLIDWORKS API documentation's "Remarks" and "Accessors" sections are MANDATORY reading. They document:
- Specific quirks and edge cases
- Required routing to safely reach certain interfaces
- Version-specific behaviors
- Return value interpretation

### .NET Interop Configuration (prevents runtime crashes)
1. Use **Primary Interop Assemblies (PIA)** — NOT COM type libraries
2. Set **"Embed Interop Types" = False** in all .NET 4.0+ projects
3. Reference from NuGet or local third-party folder — NOT from SOLIDWORKS install directory
4. Never share COM type libraries across multiple add-ins

---

## Performance Optimization Patterns

### Large Assembly — Minimize Redraws
```csharp
// Suppress screen redraws during bulk operations
swApp.SetUserPreferenceIntegerValue(
    (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave, 0);

// ... bulk operations ...

swApp.SetUserPreferenceIntegerValue(
    (int)swUserPreferenceIntegerValue_e.swGraphicsRebuildOnSave, 1);
```

### Batch Processing Pattern
- Write standalone apps for batch operations
- Avoid opening files in UI when processing programmatically
- Use Document Manager API for metadata without loading full SOLIDWORKS

### In-Process vs Out-of-Process
- **Add-in (in-process):** Required for performance-critical geometry operations
- **Stand-alone (out-of-process):** Acceptable for document management and property operations
- Complex geometric calculations (heat mapping, face indexing) MUST run in-process

---

## Framework Abstractions

Reduce COM boilerplate by using wrapper frameworks:

| Framework | Stars | Language | Best For |
|-----------|-------|----------|----------|
| **xCAD.NET** | 182⭐ | C# | Modern .NET abstraction, geometry |
| **SwEx Framework** | (CodeStack) | C# | Production add-ins, property pages |
| **SolidDNA** | 122⭐ | C# | Fluent API, rapid development |

All three abstract the raw COM API to reduce boilerplate and improve type safety.
