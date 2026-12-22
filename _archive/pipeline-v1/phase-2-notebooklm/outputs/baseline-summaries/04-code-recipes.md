# SOLIDWORKS API: Code Recipe Catalog

**Source:** NotebookLM Synthesis — Query 4
**Note Title:** SOLIDWORKS API Implementation Patterns and Code Recipes

---

## Category: Connection & Setup

### Recipe: C# Stand-Alone App — Basic Connection
- **What it does:** Connects to a running SOLIDWORKS instance and gets the active document
- **Interfaces:** `ISldWorks`, `IModelDoc2`
- **Language:** C#
- **Source:** CodeStack, CADBooster tutorials
```csharp
// Via Marshal.GetActiveObject
SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;
if (swDoc == null) { Console.WriteLine("No document open"); return; }
```

### Recipe: VBA — Standard Macro Entry Point
- **What it does:** Auto-generated entry point for all VBA macros
- **Interfaces:** `ISldWorks`, `IModelDoc2`
- **Language:** VBA
- **Source:** SOLIDWORKS native macro editor
```vba
Dim swApp As SldWorks.SldWorks
Dim swDoc As SldWorks.ModelDoc2

Sub main()
    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc
End Sub
```

---

## Category: Document Management

### Recipe: Open a Document
- **What it does:** Opens a SOLIDWORKS file programmatically
- **Interfaces:** `ISldWorks.OpenDoc6`
- **Language:** C#
```csharp
int errors = 0, warnings = 0;
IModelDoc2 swDoc = swApp.OpenDoc6(filePath,
    (int)swDocumentTypes_e.swDocPART,
    (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
    "", ref errors, ref warnings);
```

### Recipe: Save Document
- **What it does:** Saves the active document
- **Interfaces:** `IModelDoc2.Save3`
- **Language:** C#
```csharp
int errors = 0, warnings = 0;
swDoc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref errors, ref warnings);
```

### Recipe: Batch Export to STEP/IGES/Parasolid
- **What it does:** Opens a set of files and exports them to neutral format
- **Interfaces:** `ISldWorks`, `IModelDoc2.SaveAs`
- **Language:** C# (stand-alone)
- **Source:** Community forums, CADBooster examples

### Recipe: Get/Set Custom Properties
- **What it does:** Read and write document-level custom properties
- **Interfaces:** `IModelDoc2.CustomInfo2`, `ICustomPropertyManager`
- **Language:** C#
```csharp
ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];
string val = "", resolvedVal = "";
propMgr.Get4("Description", false, out val, out resolvedVal);
propMgr.Set2("Revision", "B");
```

---

## Category: Features & Sketches

### Recipe: Iterate Feature Tree
- **What it does:** Walks through all features in a part/assembly
- **Interfaces:** `IFeature`, `IModelDoc2.FirstFeature`
- **Language:** C#
- **Source:** CodeStack feature examples
```csharp
IFeature swFeat = swDoc.FirstFeature();
while (swFeat != null)
{
    Console.WriteLine($"{swFeat.Name} [{swFeat.GetTypeName2()}]");
    swFeat = swFeat.GetNextFeature();
}
```

### Recipe: Get Feature Data (Extrude)
- **What it does:** Reads the depth of an extrusion feature
- **Interfaces:** `IFeature`, `IExtrudeFeatureData2`
- **Language:** C#
```csharp
IExtrudeFeatureData2 extData = swFeat.GetDefinition() as IExtrudeFeatureData2;
extData.AccessSelections(swDoc, null); // required before reading
double depth = extData.GetDepth(true); // true = direction 1
extData.ReleaseSelectionAccess();
```

### Recipe: Custom Macro Feature (COM-based)
- **What it does:** Creates a custom feature that rebuilds like native SW feature
- **Interfaces:** `ISwAddin`, `IMacroFeatureData`, `IFeatureManager`
- **Language:** C# Add-in
- **Source:** CADsharp "Crown Jewel" tutorial, CodeStack examples
- **Note:** Two types: macro-based (embedded in doc) or COM-based (DLL)

---

## Category: Assemblies

### Recipe: Get All Top-Level Components
- **What it does:** Lists all components at the top level of an assembly
- **Interfaces:** `IAssemblyDoc.GetComponents`
- **Language:** C#
```csharp
IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
object[] comps = (object[])swAsm.GetComponents(true); // true = top-level only
foreach (IComponent2 comp in comps)
{
    Console.WriteLine(comp.Name2 + " — " + comp.GetPathName());
}
```

### Recipe: Batch Export Assembly Components
- **What it does:** Exports selected assembly components to STEP files
- **Interfaces:** `IAssemblyDoc`, `IModelDoc2.SaveAs`
- **Language:** Stand-alone C#
- **Source:** Community forums, CodeStack examples

---

## Category: Drawings

### Recipe: Batch Export Drawings to PDF
- **What it does:** Opens all drawings in a folder and exports them as PDFs
- **Interfaces:** `ISldWorks`, `IDrawingDoc`, `IModelDoc2.SaveAs`
- **Language:** C# stand-alone or VBA
- **Source:** Community forums, CodeStack

### Recipe: Insert Note (Annotation)
- **What it does:** Programmatically inserts a text note on a drawing sheet
- **Interfaces:** `IDrawingDoc`, `INote`, `IAnnotation`
- **Language:** C#
- **Source:** CodeStack drawing examples

---

## Category: eDrawings

### Recipe: Batch PDF Export via eDrawings
- **What it does:** Exports SOLIDWORKS files to PDF without full SW license
- **Interfaces:** eDrawings API (`EModelView`, `EModelMarkupView`)
- **Language:** C# (WinForms or WPF host)
- **Source:** CodeStack eDrawings examples
- **Note:** Does not require SOLIDWORKS license — only eDrawings viewer

### Recipe: Host eDrawings Viewer in WPF
- **What it does:** Embeds an eDrawings viewer in a custom Windows application
- **Interfaces:** `EModelViewControl` (ActiveX), WPF WindowsFormsHost
- **Language:** C# WPF
- **Source:** CodeStack examples

---

## Category: Add-in Development

### Recipe: Basic SOLIDWORKS Add-in Skeleton
- **What it does:** Minimal COM add-in that loads with SOLIDWORKS
- **Interfaces:** `ISwAddin`, `ISldWorks`, `ICommandManager`
- **Language:** C# (Class Library)
- **Source:** CodeStack add-in guides, SwEx Framework
```csharp
[ComVisible(true)]
[Guid("YOUR-GUID-HERE")]
public class MyAddin : ISwAddin
{
    private ISldWorks _swApp;
    private int _addinID;

    public bool ConnectToSW(object ThisSW, int Cookie)
    {
        _swApp = (ISldWorks)ThisSW;
        _addinID = Cookie;
        // Initialize UI, events...
        return true;
    }

    public bool DisconnectFromSW()
    {
        // Cleanup
        return true;
    }
}
```

### Recipe: PropertyManager Page
- **What it does:** Creates a custom panel in the SOLIDWORKS PropertyManager
- **Interfaces:** `IPropertyManagerPage2`, `IPropertyManagerPageHandler`
- **Language:** C# Add-in
- **Source:** CodeStack PropertyManager examples, SwEx Framework

---

## Key GitHub Repositories for Examples

| Repo | Stars | Focus |
|------|-------|-------|
| xarial/codestack | 304⭐ | Most comprehensive example library |
| xarial/xcad | 182⭐ | xCAD.NET framework |
| CAD-Booster/solidworks-api | 122⭐ | SolidDNA framework |
| BlueByteSystemsInc/SOLIDWORKSVBAMacros | — | VBA macro examples |
| codestackdev/solidworks-api-examples | — | SwEx Framework examples |
