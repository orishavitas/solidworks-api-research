## Entry Point — how to get the SldWorks object, ISwAddin interface, COM registration

### Source Files Read

`phase-4-integration/outputs/knowledge-base/` recursively: 72 files.

Primary source files for this section:

- `api-reference/document-management/ISldWorks.md`
- `cookbook/connection-setup/connect-csharp-standalone.md`
- `cookbook/connection-setup/connect-vba-macro.md`
- `api-reference/add-ins/ISwAddin.md`
- `cookbook/add-ins/basic-addin-skeleton.md`
- `workflows/intermediate/addin-development-workflow.md`
- `cookbook/connection-setup/project-setup-dotnet.md`
- `getting-started.md`

### SldWorks Object — Standalone C#

Version flag: SOLIDWORKS 2020 or later in `connect-csharp-standalone.md`.

```csharp
using System;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

class SolidWorksConnection
{
    /// <summary>
    /// Connects to a running SOLIDWORKS instance via COM automation.
    /// </summary>
    public static void ConnectToSolidWorks()
    {
        try
        {
            // Get the running SOLIDWORKS instance using COM marshalling
            // This assumes SOLIDWORKS is already running; if not, an exception is thrown
            SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");

            // Verify connection
            if (swApp == null)
            {
                Console.WriteLine("Failed to connect to SOLIDWORKS.");
                return;
            }

            Console.WriteLine($"Connected to SOLIDWORKS {swApp.RevisionNumber}");

            // Get the active document
            IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

            if (swDoc == null)
            {
                Console.WriteLine("No active document. Please open a file in SOLIDWORKS.");
                return;
            }

            // Display document information
            Console.WriteLine($"Active Document: {swDoc.GetTitle()}");
            Console.WriteLine($"Document Type: {swDoc.GetType()}");

            // Example: Perform some automation
            Console.WriteLine($"Full path: {swDoc.GetPathName()}");

            // Clean up COM references
            Marshal.ReleaseComObject(swDoc);
            Marshal.ReleaseComObject(swApp);
            swDoc = null;
            swApp = null;
        }
        catch (COMException ex)
        {
            Console.WriteLine($"Error: Could not connect to SOLIDWORKS. Make sure SOLIDWORKS is running.");
            Console.WriteLine($"Details: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    /// <summary>
    /// Alternative: Creates a new SOLIDWORKS instance if one doesn't exist.
    /// </summary>
    public static SldWorks CreateSolidWorksInstance()
    {
        try
        {
            // Try to get running instance first
            return (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
        }
        catch (COMException)
        {
            // If not running, create a new instance
            Type swType = Type.GetTypeFromProgID("SldWorks.Application");
            return (SldWorks)Activator.CreateInstance(swType);
        }
    }

    /// <summary>
    /// Safe disconnection with proper COM cleanup.
    /// </summary>
    public static void DisconnectFromSolidWorks(SldWorks swApp, IModelDoc2 swDoc)
    {
        try
        {
            // Release COM objects in reverse order of acquisition
            if (swDoc != null)
            {
                Marshal.ReleaseComObject(swDoc);
            }

            if (swApp != null)
            {
                Marshal.ReleaseComObject(swApp);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning during cleanup: {ex.Message}");
        }
    }
}
```

Variant:

```csharp
public static SldWorks ConnectWithRetry(int maxRetries = 3, int delayMs = 500)
{
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            return (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
        }
        catch (COMException)
        {
            if (i < maxRetries - 1)
            {
                System.Threading.Thread.Sleep(delayMs);
            }
            else
            {
                throw;
            }
        }
    }
    return null;
}
```

### SldWorks Object — VBA

Version flag: SOLIDWORKS 2020 or later in `connect-vba-macro.md`.

```vba
' SOLIDWORKS Macro Entry Point Template
' This is the standard pattern for all VBA macros in SOLIDWORKS

Option Explicit

Dim swApp As SldWorks.SldWorks
Dim swDoc As SldWorks.ModelDoc2
Dim boolstatus As Boolean

Sub main()
    ' Initialize application and document references
    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    ' Check if a document is actually open
    If swDoc Is Nothing Then
        MsgBox "Please open a SOLIDWORKS file first", vbExclamation, "No Document Open"
        Exit Sub
    End If

    ' Log some basic information
    Debug.Print "Active Document: " & swDoc.GetTitle()
    Debug.Print "Document Type: " & swDoc.GetType()
    Debug.Print "Full Path: " & swDoc.GetPathName()

    ' Call your main macro logic here
    PerformYourAutomation

    ' Save the document if modified
    If swDoc.IsModified() Then
        boolstatus = swDoc.Save3(swSaveAsOptions_Silent, 0, 0)
        If boolstatus Then
            MsgBox "Document saved successfully", vbInformation, "Success"
        Else
            MsgBox "Failed to save document", vbExclamation, "Error"
        End If
    End If

    ' Clean up
    Set swDoc = Nothing
    Set swApp = Nothing

End Sub
```

### ISldWorks Key Methods

| Method | Return Type | Notes |
|---|---:|---|
| `OpenDoc6` | `IModelDoc2` | Opens a document file and returns the document object |
| `CreateDocument` | `IModelDoc2` | Creates a new document |
| `CloseDoc` | `bool` | Closes a document |
| `GetActiveDoc` | `IModelDoc2` | Returns currently active document |
| `GetFirstDocument` | `IModelDoc2` | First open document |
| `GetNextDocument` | `IModelDoc2` | Next open document |
| `RunCommand` | `int` | Executes menu commands |
| `GetVersion` | `int` | Returns the SOLIDWORKS version number |
| `ActiveDoc` | `IModelDoc2` | Current document property |
| `Visible` | `bool` | Window visibility |

### ISwAddin Interface

```csharp
// Minimal add-in implementation
[ComVisible(true)]
[Guid("YOUR-GUID-HERE")]
public class MyAddIn : ISwAddin
{
    private SldWorks swApp;

    public bool ConnectToSW(object thisISW, int cookie)
    {
        swApp = (SldWorks)thisISW;
        swApp.SendMsgToUser("My Add-in Loaded");

        // Initialize custom UI, event listeners, etc.
        // Setup PropertyManager pages, toolbars, etc.

        return true;
    }

    public bool DisconnectFromSW()
    {
        // Cleanup: unregister event handlers, save state
        swApp = null;
        return true;
    }
}
```

Version flag: SOLIDWORKS 2020 or later in `basic-addin-skeleton.md`.

```csharp
[ComVisible(true)]
[Guid("YOUR-UNIQUE-GUID-HERE")] // Generate a new GUID for your add-in
public class MyAddIn : ISwAddin
{
    private ISldWorks _swApp = null;
    private int _addinCookie = 0;
    private ICommandManager _cmdMgr = null;

    #region ISwAddin Implementation

    /// <summary>
    /// Called when SOLIDWORKS loads the add-in.
    /// </summary>
    public bool ConnectToSW(object ThisSW, int Cookie)
    {
        _swApp = (ISldWorks)ThisSW;
        _addinCookie = Cookie;

        try
        {
            Console.WriteLine("MyAddIn: Connecting to SOLIDWORKS...");

            // Initialize command manager
            _cmdMgr = _swApp.GetCommandManager(Cookie);

            // Add custom menu items or toolbar buttons
            AddMenuItems();

            // Subscribe to events
            SubscribeToEvents();

            Console.WriteLine("MyAddIn: Connected successfully!");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"MyAddIn: Connection failed - {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Called when SOLIDWORKS unloads the add-in.
    /// </summary>
    public bool DisconnectFromSW()
    {
        try
        {
            Console.WriteLine("MyAddIn: Disconnecting from SOLIDWORKS...");

            // Unsubscribe from events
            UnsubscribeFromEvents();

            // Clean up resources
            if (_cmdMgr != null)
            {
                Marshal.ReleaseComObject(_cmdMgr);
            }

            _cmdMgr = null;
            _swApp = null;

            Console.WriteLine("MyAddIn: Disconnected");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"MyAddIn: Disconnect error - {ex.Message}");
            return false;
        }
    }
```

### COM Registration

Registry source:

```text
HKEY_LOCAL_MACHINE\SOFTWARE\SolidWorks\AddIns\{GUID}
  - Title: "My Custom Tool"
  - Description: "Description of my add-in"
```

Manual registration:

```batch
cd "C:\Program Files\Microsoft.NET\Framework\v4.0.30319"
RegAsm.exe "C:\Path\To\MyAddIn.dll" /codebase
```

Unregistration:

```batch
RegAsm.exe "C:\Path\To\MyAddIn.dll" /u
```

Workflow registration script:

```batch
@echo off

REM Unregister old version
regasm /u /codebase MySwAddin.dll

REM Register new version
regasm /codebase MySwAddin.dll

REM Add registry entry for SOLIDWORKS
REM HKEY_LOCAL_MACHINE\SOFTWARE\SolidWorks\AddIns\{GUID}

echo Installation complete. Restart SOLIDWORKS.
pause
```

PowerShell registry variant:

```powershell
$guid = "{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}"
$regPath = "HKLM:\SOFTWARE\SolidWorks\AddIns\$guid"

New-Item -Path $regPath -Force | Out-Null
New-ItemProperty -Path $regPath -Name "(Default)" -Value "My Add-in" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "Description" -Value "My SOLIDWORKS Add-in" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "LoadAtStartup" -Value 1 -PropertyType DWord -Force | Out-Null
```

Project setup:

```xml
<Project Sdk="Microsoft.NET.Sdk.WindowsDesktop">
  <PropertyGroup>
    <TargetFramework>net472</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="SolidWorks.Interop.sldworks" Version="2023.*" />
    <PackageReference Include="SolidWorks.Interop.swconst" Version="2023.*" />
    <PackageReference Include="SolidWorks.Interop.swpublished" Version="2023.*" />
  </ItemGroup>
</Project>
```

Variant:

```xml
<!-- MySwAddin.csproj -->
<Project Sdk="Microsoft.NET.Sdk.WindowsDesktop">
  <PropertyGroup>
    <TargetFramework>net4.7.2</TargetFramework>
    <OutputType>Library</OutputType>
    <AssemblyName>MySwAddin</AssemblyName>

    <!-- Critical: Must be COM visible -->
    <GenerateComInterface>true</GenerateComInterface>
  </PropertyGroup>

  <!-- COM visibility for each assembly -->
  <ItemGroup>
    <ComVisibleAssembly Include="true" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="SolidWorks.Interop.sldworks" Version="30.4.0" />
    <PackageReference Include="SolidWorks.Interop.swconst" Version="30.4.0" />
    <PackageReference Include="SolidWorks.Interop.swpublished" Version="30.4.0" />
  </ItemGroup>
</Project>
```

## Model Traversal — assembly tree, part iteration, config access

### Source Files Read

Primary source files for this section:

- `api-reference/document-management/IModelDoc2.md`
- `api-reference/document-management/IAssemblyDoc.md`
- `api-reference/assemblies/IComponent2.md`
- `cookbook/assemblies/get-components.md`
- `cookbook/assemblies/navigate-assembly-tree.md`
- `workflows/intermediate/assembly-analysis-workflow.md`
- `api-reference/document-management/IConfiguration.md`
- `api-reference/document-management/IConfigurationMgr.md`
- `cookbook/features/configuration-management.md`
- `api-reference/features/IFeature.md`
- `cookbook/features/iterate-feature-tree.md`

### Document Type and Feature Tree

```csharp
// Get active document and perform operations
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

if (swDoc != null)
{
    // Determine document type
    int docType = swDoc.GetType();

    // Rebuild document
    swDoc.Rebuild((int)swRebuildOptions_e.swRebuildAll);

    // Get custom properties
    ICustomPropertyManager custPropMgr = swDoc.GetCustomPropertyManager("");

    // Iterate features
    IFeature swFeat = swDoc.FirstFeature;
    while (swFeat != null)
    {
        string featType = swFeat.GetTypeName2();
        swFeat = swFeat.GetNextFeature();
    }

    // Save document
    swDoc.Save();
}
```

### IComponent2 Access Pattern

```csharp
IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;

// true = top-level only | false = all components at every nesting level (flat)
object[] comps = (object[])swAsm.GetComponents(true);

foreach (IComponent2 comp in comps)
{
    // work with comp...
}
```

### Iterate Top-Level Components

```csharp
IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
object[] comps = (object[])swAsm.GetComponents(true);  // top-level only

if (comps == null) { Console.WriteLine("No components."); return; }

foreach (IComponent2 comp in comps)
{
    if (comp.IsSuppressed()) continue;  // skip suppressed

    Console.WriteLine($"Component: {comp.Name2}");
    Console.WriteLine($"  File: {comp.GetPathName()}");
    Console.WriteLine($"  Config: {comp.GetConfigurationName()}");
    Console.WriteLine($"  Virtual: {comp.IsVirtual}");
}
```

### Component Document Access

```csharp
foreach (IComponent2 comp in comps)
{
    if (comp.IsSuppressed()) continue;

    // GetModelDoc2() may return null for:
    // - Suppressed components
    // - Lightweight components (not fully resolved)
    // - Components whose file is missing
    IModelDoc2 compDoc = comp.GetModelDoc2() as IModelDoc2;
    if (compDoc == null)
    {
        Console.WriteLine($"  {comp.Name2}: document not loaded (lightweight or suppressed)");
        continue;
    }

    // Now access the document's properties, features, mass, etc.
    ICustomPropertyManager propMgr = compDoc.Extension.CustomPropertyManager[""];
    string val = "", resolved = "";
    propMgr.Get4("Description", false, out val, out resolved);
    Console.WriteLine($"  {comp.Name2}: {resolved}");
}
```

### Component Transform

```csharp
// Transform is a 4x4 matrix in meters
// Useful for computing distances, checking alignment

IMathTransform transform = (IMathTransform)comp.GetTransform2();
if (transform != null)
{
    // ArrayData returns double[16]: rotation matrix (3x3) + translation (3) + scale
    double[] data = (double[])transform.ArrayData;
    // Translation is at indices [9], [10], [11] — in meters
    double x = data[9], y = data[10], z = data[11];
    Console.WriteLine($"  Position: ({x*1000:F2}, {y*1000:F2}, {z*1000:F2}) mm");
}
```

### Recursive Assembly Tree Walk

```csharp
void WalkComponents(IComponent2 comp, int depth)
{
    string indent = new string(' ', depth * 2);
    Console.WriteLine($"{indent}{comp.Name2}");

    object[] children = (object[])comp.GetChildren();
    if (children == null) return;

    foreach (IComponent2 child in children)
        WalkComponents(child, depth + 1);
}

// Start from top level
object[] topLevel = (object[])swAsm.GetComponents(true);
foreach (IComponent2 comp in topLevel)
    WalkComponents(comp, 0);
```

More complete navigator:

```csharp
/// <summary>
/// Prints the entire assembly tree with indentation showing hierarchy.
/// </summary>
public void PrintAssemblyTree(IModelDoc2 swDoc)
{
    if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
    {
        Console.WriteLine("Error: Document is not an assembly");
        return;
    }

    Console.WriteLine($"\n=== Assembly Hierarchy: {swDoc.GetTitle()} ===\n");

    try
    {
        IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
        object[] topComponents = (object[])swAsm.GetComponents(true);

        if (topComponents != null)
        {
            foreach (IComponent2 comp in topComponents)
            {
                PrintComponentNode(comp, 0);
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

/// <summary>
/// Recursively prints a component and its children with indentation.
/// </summary>
private void PrintComponentNode(IComponent2 comp, int depth)
{
    if (comp == null)
        return;

    string indent = new string(' ', depth * 2);
    string suppressed = comp.IsSuppressed() ? " [SUPPRESSED]" : "";

    Console.WriteLine($"{indent}{comp.Name2}{suppressed}");

    // Check if this is a sub-assembly with children
    try
    {
        object[] children = (object[])comp.GetChildren();
        if (children != null)
        {
            foreach (IComponent2 child in children)
            {
                PrintComponentNode(child, depth + 1);
            }
        }
    }
    catch
    {
        // Not a sub-assembly or no children
    }
}
```

### Find Component Variant

```csharp
public IComponent2 FindComponent(IAssemblyDoc swAsm, string componentName)
{
    object[] topComps = (object[])swAsm.GetComponents(true);
    if (topComps != null)
    {
        foreach (IComponent2 comp in topComps)
        {
            var found = FindComponentRecursive(comp, componentName);
            if (found != null) return found;
        }
    }
    return null;
}

private IComponent2 FindComponentRecursive(IComponent2 comp, string targetName)
{
    if (comp.Name2 == targetName) return comp;
    try
    {
        object[] children = (object[])comp.GetChildren();
        if (children != null)
        {
            foreach (IComponent2 child in children)
            {
                var found = FindComponentRecursive(child, targetName);
                if (found != null) return found;
            }
        }
    }
    catch { }
    return null;
}
```

### Suppress and Unsuppress Component

```csharp
// Suppress in active configuration only
comp.SetSuppressed2(
    (int)swComponentSuppressionState_e.swComponentSuppressed,
    (int)swComponentConfigurationOpts2_e.swComponentThisConfiguration,
    null);

// Unsuppress
comp.SetSuppressed2(
    (int)swComponentSuppressionState_e.swComponentFullyResolved,
    (int)swComponentConfigurationOpts2_e.swComponentThisConfiguration,
    null);

swDoc.EditRebuild3();
```

### Configuration Access

Version flag: SOLIDWORKS 2020 or later in `configuration-management.md`.

```csharp
/// <summary>
/// Returns the names of all configurations in the document.
/// </summary>
/// <param name="swDoc">The open SOLIDWORKS document</param>
/// <returns>Array of configuration name strings, or empty array on failure</returns>
public string[] GetAllConfigurationNames(IModelDoc2 swDoc)
{
    if (swDoc == null)
    {
        Console.WriteLine("Error: Document is null");
        return new string[0];
    }

    try
    {
        // GetConfigurationNames returns object[] that must be cast to string[]
        object rawNames = swDoc.GetConfigurationNames();

        if (rawNames == null)
        {
            Console.WriteLine("No configurations found (document may be corrupt)");
            return new string[0];
        }

        string[] names = (string[])rawNames;
        Console.WriteLine($"Found {names.Length} configuration(s):");
        foreach (string name in names)
        {
            Console.WriteLine($"  - {name}");
        }

        return names;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error getting configuration names: {ex.Message}");
        return new string[0];
    }
}
```

```csharp
/// <summary>
/// Returns the IConfiguration object for the currently active configuration.
/// </summary>
/// <param name="swDoc">The open SOLIDWORKS document</param>
/// <returns>Active IConfiguration, or null on failure</returns>
public IConfiguration GetActiveConfiguration(IModelDoc2 swDoc)
{
    if (swDoc == null)
    {
        Console.WriteLine("Error: Document is null");
        return null;
    }

    try
    {
        IConfiguration swConfig = swDoc.GetActiveConfiguration() as IConfiguration;

        if (swConfig == null)
        {
            Console.WriteLine("Could not retrieve active configuration");
            return null;
        }

        Console.WriteLine($"Active configuration: {swConfig.Name}");

        if (!string.IsNullOrEmpty(swConfig.Comment))
        {
            Console.WriteLine($"  Comment: {swConfig.Comment}");
        }

        return swConfig;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error getting active configuration: {ex.Message}");
        return null;
    }
}
```

```csharp
/// <summary>
/// Activates (switches to) a named configuration.
/// WARNING: This triggers a full model rebuild. Avoid calling in tight loops — see Gotchas.
/// </summary>
/// <param name="swDoc">The open SOLIDWORKS document</param>
/// <param name="configName">Exact configuration name (case-sensitive)</param>
/// <returns>True if successfully activated</returns>
public bool ActivateConfiguration(IModelDoc2 swDoc, string configName)
{
    if (swDoc == null || string.IsNullOrEmpty(configName))
    {
        Console.WriteLine("Error: Document or config name is null/empty");
        return false;
    }

    try
    {
        // ShowConfiguration2 returns true on success
        bool success = swDoc.ShowConfiguration2(configName);

        if (success)
        {
            Console.WriteLine($"Activated configuration: {configName}");
        }
        else
        {
            Console.WriteLine($"Failed to activate configuration: '{configName}'");
            Console.WriteLine("  (Check that the name is exact and the document is not read-only)");
        }

        return success;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error activating configuration '{configName}': {ex.Message}");
        return false;
    }
}
```

Fast config-scoped property access without activation:

```csharp
/// <summary>
/// Reads a property from all configurations WITHOUT switching the active config.
/// This is the fast path — no rebuild triggered, safe for large files.
/// </summary>
/// <param name="swDoc">The open SOLIDWORKS document</param>
/// <param name="propertyName">Property to read from each configuration</param>
/// <returns>Dictionary mapping config name to property value</returns>
public Dictionary<string, string> ReadPropertyAcrossAllConfigs(IModelDoc2 swDoc, string propertyName)
{
    var results = new Dictionary<string, string>();

    if (swDoc == null || string.IsNullOrEmpty(propertyName))
    {
        return results;
    }

    try
    {
        string[] configNames = (string[])swDoc.GetConfigurationNames();

        foreach (string configName in configNames)
        {
            // Access config-scoped properties directly — NO config switch needed
            string value = GetConfigurationProperty(swDoc, configName, propertyName);
            results[configName] = value;
            Console.WriteLine($"  [{configName}] {propertyName} = '{value}'");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error reading property across configs: {ex.Message}");
    }

    return results;
}
```

Create configuration:

```csharp
/// <summary>
/// Creates a new configuration programmatically.
/// Uses IConfigurationMgr (accessed via IModelDoc2.ConfigurationManager).
/// </summary>
/// <param name="swDoc">The open SOLIDWORKS document</param>
/// <param name="newConfigName">Name for the new configuration</param>
/// <param name="comment">Optional comment/description</param>
/// <param name="copyFromConfig">
///     Name of existing configuration to copy settings from.
///     Pass empty string to derive from the current active configuration.
/// </param>
/// <returns>The newly created IConfiguration, or null on failure</returns>
public IConfiguration CreateConfiguration(
    IModelDoc2 swDoc,
    string newConfigName,
    string comment = "",
    string copyFromConfig = "")
{
    if (swDoc == null || string.IsNullOrEmpty(newConfigName))
    {
        Console.WriteLine("Error: Document or name is null/empty");
        return null;
    }

    try
    {
        // Access the configuration manager through the document
        IConfigurationMgr configMgr = swDoc.ConfigurationManager;

        if (configMgr == null)
        {
            Console.WriteLine("Could not access ConfigurationManager");
            return null;
        }

        // AddConfiguration parameters:
        //   configName  — new configuration name
        //   comment     — optional description
        //   altPartNum  — alternate part number (can be empty)
        //   options     — swConfigurationOptions2_e flags (0 = default)
        IConfiguration newConfig = configMgr.AddConfiguration(
            newConfigName,
            comment ?? "",
            "",
            (int)swConfigurationOptions2_e.swConfigOption_DontActivate,
            copyFromConfig ?? "",
            "") as IConfiguration;

        if (newConfig == null)
        {
            Console.WriteLine($"Failed to create configuration '{newConfigName}'");
            Console.WriteLine("  (Name may already exist, or document may be read-only)");
            return null;
        }

        Console.WriteLine($"Created configuration: '{newConfigName}'");
        return newConfig;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error creating configuration '{newConfigName}': {ex.Message}");
        return null;
    }
}
```

## Properties & Metadata — custom properties, bounding box, mass, tolerances, annotations

### Source Files Read

Primary source files for this section:

- `api-reference/custom-properties/ICustomPropertyManager.md`
- `api-reference/document-management/IModelDocExtension.md`
- `cookbook/document-management/get-set-custom-properties.md`
- `cookbook/document-management/document-manager-metadata.md`
- `cookbook/features/mass-properties.md`
- `cookbook/assemblies/extract-bom-to-csv.md`
- `api-reference/geometry/geometry-interfaces.md`
- `api-reference/document-management/IDrawingDoc.md`
- `cookbook/drawings/insert-note-annotation.md`
- `cookbook/features/sketch-automation.md`
- `workflows/intermediate/erp-integration-pattern.md`

### Custom Properties — Preferred Pattern

```csharp
// Modern approach — use IModelDocExtension.CustomPropertyManager
// NOT IModelDoc2.CustomInfo2 (deprecated pattern)

IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

// Document-level properties (config name = "")
ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];

string val = "", resolvedVal = "";
int retVal = propMgr.Get4("Description", false, out val, out resolvedVal);
// resolvedVal contains the evaluated value (equations resolved)
// val contains the raw value (may contain equation string)

// Write a property
propMgr.Set2("Revision", "B");

// Configuration-specific property
ICustomPropertyManager configPropMgr = swDoc.Extension.CustomPropertyManager["Default"];
configPropMgr.Set2("Material", "1060 Alloy");
```

Variant from `ICustomPropertyManager.md`:

```csharp
// Read and write custom properties
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

// Get custom property manager (empty string = document properties)
ICustomPropertyManager custPropMgr = swDoc.GetCustomPropertyManager("");

// Get all property names
string[] propNames = (string[])custPropMgr.GetNames();

// Read properties
foreach (string propName in propNames)
{
    string propValue = custPropMgr.Get(propName);
    Console.WriteLine($"{propName}: {propValue}");
}

// Write a custom property
custPropMgr.Set("PartNumber", "ABC-12345");
custPropMgr.Set("Revision", "Rev A");
custPropMgr.Set("Material", "Aluminum");

// Save document to persist changes
swDoc.Save();
```

More complete custom-property manager:

```csharp
/// <summary>
/// Gets all custom properties from a document.
/// </summary>
/// <param name="swDoc">The SOLIDWORKS document</param>
/// <returns>Dictionary of property names and values</returns>
public Dictionary<string, string> GetAllCustomProperties(IModelDoc2 swDoc)
{
    var properties = new Dictionary<string, string>();

    if (swDoc == null)
    {
        Console.WriteLine("Error: Document is null");
        return properties;
    }

    try
    {
        // Get the custom property manager for the document (empty string = document scope)
        ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];

        if (propMgr == null)
        {
            Console.WriteLine("Could not access custom property manager");
            return properties;
        }

        // Get count of properties
        int propCount = propMgr.Count;

        if (propCount == 0)
        {
            Console.WriteLine("No custom properties found");
            return properties;
        }

        // Iterate through all properties
        object propNames = null;
        propMgr.GetPropertyNames2(out propNames);

        if (propNames != null)
        {
            string[] names = (string[])propNames;
            foreach (string propName in names)
            {
                string value = "";
                string resolvedValue = "";

                // Get property value
                bool exists = propMgr.Get4(propName, false, out value, out resolvedValue);

                if (exists)
                {
                    properties[propName] = value ?? "";
                    Console.WriteLine($"  {propName}: {value}");
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error reading properties: {ex.Message}");
    }

    return properties;
}
```

```csharp
/// <summary>
/// Sets a custom property value, creating it if it doesn't exist.
/// </summary>
/// <param name="swDoc">The SOLIDWORKS document</param>
/// <param name="propertyName">Name of the property</param>
/// <param name="value">Value to set</param>
/// <returns>True if successful</returns>
public bool SetCustomProperty(IModelDoc2 swDoc, string propertyName, string value)
{
    if (swDoc == null || string.IsNullOrEmpty(propertyName))
    {
        Console.WriteLine("Error: Document or property name is invalid");
        return false;
    }

    try
    {
        ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];

        if (propMgr == null)
        {
            Console.WriteLine("Could not access custom property manager");
            return false;
        }

        // Set2: Sets a property value
        // Returns 0 if successful, non-zero otherwise
        int result = propMgr.Set2(propertyName, value ?? "");

        if (result == 0)
        {
            Console.WriteLine($"Set property '{propertyName}' = '{value}'");
            return true;
        }
        else
        {
            Console.WriteLine($"Failed to set property '{propertyName}'. Error code: {result}");
            return false;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error setting property '{propertyName}': {ex.Message}");
        return false;
    }
}
```

Configuration property:

```csharp
/// <summary>
/// Gets custom properties from a specific configuration (assembly component).
/// </summary>
public string GetConfigurationProperty(IModelDoc2 swDoc, string configurationName, string propertyName)
{
    if (swDoc == null)
        return "";

    try
    {
        // Get property manager for specific configuration
        ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[configurationName];

        if (propMgr == null)
            return "";

        string value = "";
        string resolvedValue = "";

        bool exists = propMgr.Get4(propertyName, false, out value, out resolvedValue);

        return exists ? value : "";
    }
    catch
    {
        return "";
    }
}
```

VBA:

```vba
' Gets a custom property value
Function GetCustomProperty(propName As String) As String
    Dim custPropMgr As SldWorks.CustomPropertyManager
    Dim value As String
    Dim resolvedValue As String

    Set custPropMgr = swDoc.Extension.CustomPropertyManager("")

    If custPropMgr Is Nothing Then
        GetCustomProperty = ""
        Exit Function
    End If

    custPropMgr.Get4 propName, False, value, resolvedValue
    GetCustomProperty = value
End Function
```

### Document Manager Metadata Without SOLIDWORKS

```csharp
ISwDMCustomPropertyManager propMgr = dmDoc.GetCustomPropertyManager("");
```

Document Manager method variants:

| Interface | Methods |
|---|---|
| `ISwDMDocument` | `GetTitle()`, `GetCustomPropertyManager(config)`, `GetAllExternalReferences4(...)`, `GetConfigurationCount()`, `GetConfigurationNames()`, `CloseDoc()` |
| `ISwDMCustomPropertyManager` | `GetPropertyNames()`, `Get2(name)`, `Get3(name, out val, out resolvedVal)` |

### Mass Properties

Version flag: SOLIDWORKS 2018 or later in `mass-properties.md`.

```csharp
using System;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Extracts mass properties from a SOLIDWORKS part or assembly.
/// </summary>
public class MassPropertiesReader
{
    private readonly ISldWorks _swApp;

    public MassPropertiesReader(ISldWorks swApp)
    {
        _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
    }

    public MassData GetMassProperties(IModelDoc2 swDoc)
    {
        if (swDoc == null)
            throw new ArgumentNullException(nameof(swDoc));

        // CreateMassProperty returns IMassProperty — the correct way to get mass data
        // Do NOT use IModelDoc2.GetMassProperties (older, less reliable)
        IMassProperty massProp = swDoc.Extension.CreateMassProperty();

        if (massProp == null)
        {
            Console.WriteLine("Failed to create mass property object. Is a material assigned?");
            return null;
        }

        // For assemblies: optionally include/exclude components
        // massProp.UseSystemUnits = true;  // use document units (default)

        bool status = massProp.RecalcSection(swInertiaReferenceFrameType_e.swInertiaReferenceFrame_CenterOfMass);
        if (!status)
        {
            Console.WriteLine("Warning: Mass property recalculation returned false.");
        }

        // All values are in SI units (kg, m, m^2, m^3) regardless of document units
        double massKg    = massProp.Mass;
        double volumeM3  = massProp.Volume;
        double surfaceM2 = massProp.SurfaceArea;

        // Center of mass — array of [x, y, z] in meters
        double[] com = (double[])massProp.CenterOfMass;

        // Principal moments of inertia — array of [Lx, Ly, Lz] in kg·m²
        double[] moments = (double[])massProp.PrincipalMomentsOfInertia;

        return new MassData
        {
            MassKg         = massKg,
            MassLbs        = massKg * 2.20462,
            VolumeM3       = volumeM3,
            VolumeCm3      = volumeM3 * 1e6,
            SurfaceAreaM2  = surfaceM2,
            SurfaceAreaCm2 = surfaceM2 * 1e4,
            CenterOfMassX  = com != null ? com[0] * 1000 : 0,  // convert m → mm
            CenterOfMassY  = com != null ? com[1] * 1000 : 0,
            CenterOfMassZ  = com != null ? com[2] * 1000 : 0,
            Ixx = moments != null ? moments[0] : 0,
            Iyy = moments != null ? moments[1] : 0,
            Izz = moments != null ? moments[2] : 0,
        };
    }
}
```

Assembly component masses:

```csharp
/// <summary>
/// Gets mass for all top-level assembly components (for BOM weight rollup).
/// </summary>
public void PrintComponentMasses(IModelDoc2 swDoc)
{
    if ((swDocumentTypes_e)swDoc.GetType() != swDocumentTypes_e.swDocASSEMBLY)
    {
        Console.WriteLine("Not an assembly.");
        return;
    }

    IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
    object[] comps = (object[])swAsm.GetComponents(true); // top-level only

    if (comps == null)
    {
        Console.WriteLine("No components found.");
        return;
    }

    double totalMassKg = 0;
    Console.WriteLine($"{"Component",-40} {"Mass (kg)",10}");
    Console.WriteLine(new string('-', 52));

    foreach (IComponent2 comp in comps)
    {
        if (comp.IsSuppressed()) continue;

        // Open the component's model to get its mass
        IModelDoc2 compDoc = comp.GetModelDoc2() as IModelDoc2;
        if (compDoc == null) continue;

        IMassProperty mp = compDoc.Extension.CreateMassProperty();
        if (mp == null) continue;

        double mass = mp.Mass;
        totalMassKg += mass;
        Console.WriteLine($"{comp.Name2,-40} {mass,10:F4}");
    }

    Console.WriteLine(new string('-', 52));
    Console.WriteLine($"{"TOTAL",-40} {totalMassKg,10:F4}");
}
```

Selection-scoped mass:

```csharp
// Select specific bodies before calling CreateMassProperty
// The mass property will scope to the selection
swDoc.Extension.SelectByID2("Boss-Extrude1", "SOLIDBODY", 0, 0, 0, false, 0, null, 0);
IMassProperty mp = swDoc.Extension.CreateMassProperty();
// mp.Mass now reflects only selected body
swDoc.ClearSelection2(true);
```

### Bounding Box and Geometry Interfaces

No direct `GetBox` production recipe was found in the Phase 4 knowledge-base files. Bounding-box-related source appears in `sketch-automation.md` as a selection helper note:

```text
Uses the midpoint of the segment's bounding box as the pick location.
```

Geometry mass-property variant from `geometry-interfaces.md`:

| Method | Return Type | Notes |
|---|---:|---|
| `GetMassProperties(int nCalcType)` | `double[]` | Returns mass properties array |
| `GetFaces()` | `object[]` | Body faces |
| `GetEdges()` | `object[]` | Face edges |
| `GetNormal()` | `double[]` | Face normal |
| `GetArea()` | `double` | Face area |

### Tolerances

No dedicated tolerances API reference was found in the Phase 4 knowledge-base files. Tolerance appears as drawing-note text in `insert-note-annotation.md`:

```csharp
var standardNotes = new[]
{
    ("BREAK ALL SHARP EDGES", 0.5, 8.0),
    ("REMOVE BURRS", 0.5, 7.5),
    ("ALL DIMENSIONS IN INCHES", 0.5, 7.0),
    ("TOLERANCE: ±0.01\" UNLESS OTHERWISE SPECIFIED", 0.5, 6.5)
};
```

### Annotations

Version flag: SOLIDWORKS 2020 or later in `insert-note-annotation.md`.

```csharp
/// <summary>
/// Inserts a text note at a specified location on the drawing.
/// </summary>
/// <param name="swDoc">The drawing document</param>
/// <param name="noteText">Text to display</param>
/// <param name="xPosition">X coordinate in inches</param>
/// <param name="yPosition">Y coordinate in inches</param>
/// <returns>True if successful</returns>
public bool InsertNote(IModelDoc2 swDoc, string noteText, double xPosition, double yPosition)
{
    if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocDRAWING)
    {
        Console.WriteLine("Error: Not a drawing document");
        return false;
    }

    try
    {
        IDrawingDoc swDrawing = (IDrawingDoc)swDoc;
        ISheet activeSheet = swDrawing.GetCurrentSheet();

        if (activeSheet == null)
        {
            Console.WriteLine("Error: No active sheet");
            return false;
        }

        // Insert note at position
        INote swNote = swDoc.InsertNote(noteText);

        if (swNote == null)
        {
            Console.WriteLine("Failed to insert note");
            return false;
        }

        // Set position (must get annotation and set its position)
        IAnnotation swAnnotation = swNote.GetAnnotation();
        if (swAnnotation != null)
        {
            // Position in inches from lower-left corner
            swAnnotation.SetPosition(xPosition, yPosition, 0);
        }

        Console.WriteLine($"Inserted note: {noteText} at ({xPosition}, {yPosition})");
        return true;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error inserting note: {ex.Message}");
        return false;
    }
}
```

IDrawingDoc annotation variant:

```csharp
// Insert a note at a specific position on the sheet
INote note = (INote)swDoc.InsertNote("MATERIAL: 6061-T6 ALUMINUM");

if (note != null)
{
    IAnnotation ann = note.GetAnnotation();
    ann?.SetPosition(0.02, 0.05, 0);  // meters from sheet origin
}
```

Drawing sheet annotations:

```csharp
object[] annotations = (object[])swDrawing.GetCurrentSheet().GetAnnotations();

if (annotations != null && annotations.Length > 0)
{
    IAnnotation lastAnnotation = (IAnnotation)annotations[annotations.Length - 1];
    INote note = lastAnnotation.GetObject() as INote;

    if (note != null)
    {
        // Format the note text
        note.SetBold(isBold);
        // Additional formatting would require accessing ITextFormat
        Console.WriteLine("Applied formatting");
    }
}
```

## UI — task pane creation and management

### Source Files Read

Primary source files for this section:

- `api-reference/add-ins/ICommandManager.md`
- `api-reference/add-ins/IPropertyManagerPage2.md`
- `cookbook/add-ins/basic-addin-skeleton.md`
- `cookbook/add-ins/property-manager-page.md`
- `workflows/intermediate/addin-development-workflow.md`
- `workflows/advanced/custom-macro-feature.md`

### Task Pane Source Coverage

No source file in `phase-4-integration/outputs/knowledge-base/` contains `ITaskpaneView`, `CreateTaskpaneView2`, `CreateTaskpaneView3`, or a dedicated SOLIDWORKS task-pane creation recipe.

Closest documented SOLIDWORKS-native panel APIs in this folder:

- `IPropertyManagerPage2`
- `IPropertyManagerPageHandler`
- `IPropertyManagerPageGroup`
- `IPropertyManagerPageTextbox`
- `IPropertyManagerPageNumberbox`
- `IPropertyManagerPageCheckbox`
- `IPropertyManagerPageListbox`
- `IPropertyManagerPageButton`
- `ICommandManager`

### CommandManager Buttons

```csharp
private ICommandManager _cmdMgr;

private void AddCommandButton()
{
    _cmdMgr = _swApp.GetCommandManager(_addinId);

    // Create toolbar
    ICommandGroup cmdGroup = _cmdMgr.CreateCommandGroup(
        1,  // ID
        "My Add-in Commands",  // Label
        "Tools for my automation",  // Tooltip
        (int)swCommandGroupButtonTextDisplay_e.swCommandGroupButtonTextBelow,
        0);

    // Add button 1: Validate Document
    cmdGroup.AddCommand(
        1,  // ID
        "Validate",  // Label
        "Validate current document",  // Tooltip
        0,  // Icon index
        "OnValidateClick",  // Callback method name
        "");

    // Add button 2: Export
    cmdGroup.AddCommand(
        2,
        "Export",
        "Export to STEP",
        1,
        "OnExportClick",
        "");

    cmdGroup.UpdateGroupCtrl(0);
}
```

CommandGroup2 variant:

```csharp
private void AddCommands()
{
    // Wire a command group button to OnOpenPartStamp.
    // See basic-addin-skeleton.md for full CommandGroup setup.
    // Simplified: add a menu item named "Part Stamp" under Tools menu.
    int cmdGroupId = 1;
    ICommandGroup cmdGroup = _cmdMgr.CreateCommandGroup2(
        UserID:      cmdGroupId,
        Title:       "Part Stamp",
        ToolTip:     "Stamp custom properties onto the active part",
        Hint:        "Opens the Part Stamp property panel",
        Position:    -1,
        IgnorePreviousVersion: true,
        Errors:      out int _);

    // Add a single command; the callback delegate name is the method name.
    cmdGroup.AddCommandItem2(
        Name:           "Open Part Stamp",
        Position:       -1,
        HintString:     "Open the Part Stamp panel",
        ToolTip:        "Part Stamp",
        ImageListIndex: 0,
        CallbackFunction: "OnOpenPartStamp",
        EnableMethod:   "IsPartStampEnabled",
        UserID:         100,
        MenuTBOption:   (int)swCommandItemType_e.swMenuItem |
                        (int)swCommandItemType_e.swToolbarItem);

    cmdGroup.Activate();
}
```

### PropertyManager Page — Creation

Version flag: SOLIDWORKS 2020 or later in `property-manager-page.md`.

```csharp
public class MyPropertyManagerPage
{
    private IPropertyManagerPage _pmpPage;
    private ISldWorks _swApp;
    private IPropertyManagerPageTextbox _txtBox;

    public void Show(ISldWorks swApp)
    {
        _swApp = swApp;

        var pmpPageOptions = (int)swPropertyManagerPageOptions_e.swPropertyManagerOptions_OkayButton |
                             (int)swPropertyManagerPageOptions_e.swPropertyManagerOptions_CancelButton;

        var pageHandlers = new object[1];
        pageHandlers[0] = this;

        _pmpPage = swApp.CreatePropertyManagerPage(
            "My Tool Options",  // Title
            1,  // ID
            pmpPageOptions,
            pageHandlers);

        // Add controls
        int groupId = 1;
        _pmpPage.AddGroupBox(groupId, "Options", 0);

        // Text input
        _txtBox = (IPropertyManagerPageTextbox)_pmpPage.AddControl(
            groupId,
            (int)swControlType_e.swControlType_Textbox,
            "Enter value:",
            0);
        _txtBox.SetStandardHeight();

        // Show the page
        short result = _pmpPage.Show();

        if (result == (short)swDialogResult_e.swDialogResult_OK)
        {
            string value = _txtBox.GetValue();
            OnPageOkay(value);
        }
    }
```

Preferred source variant using `ICommandManager.CreatePropertyManagerPage`:

```csharp
private void BuildPage()
{
    // swPropertyManagerPageOptions_e flags:
    //   swPropertyManagerOptions_OkayButton    = 1
    //   swPropertyManagerOptions_CancelButton  = 2
    //   swPropertyManagerOptions_LockedPage    = 0 (not locked)
    int pageOptions =
        (int)swPropertyManagerPageOptions_e.swPropertyManagerOptions_OkayButton |
        (int)swPropertyManagerPageOptions_e.swPropertyManagerOptions_CancelButton;

    int errors = 0;

    // IPropertyManagerPage2 is created via ICommandManager, not ISldWorks.
    // The handler must already exist before this call.
    ICommandManager cmdMgr = _swApp.GetCommandManager(0);

    _page = (IPropertyManagerPage2)cmdMgr.CreatePropertyManagerPage(
        title:   "Part Stamp",
        options: pageOptions,
        handler: _handler,
        Errors:  ref errors);

    if (_page == null || errors != 0)
        throw new InvalidOperationException(
            $"Failed to create PropertyManager Page. Error code: {errors}");

    Marshal.ReleaseComObject(cmdMgr);

    AddControls();
}
```

### PropertyManager Page — Controls

```csharp
private void AddControls()
{
    // ── Group box ─────────────────────────────────────────────────────
    // Groups visually cluster related controls under a collapsible header.
    IPropertyManagerPageGroup grpMain = _page.AddGroupBox(
        Id:      PartStampControlIds.GROUP_MAIN,
        Caption: "Stamp Details",
        Options: (int)swAddGroupBoxOptions_e.swGroupBoxOptions_Visible |
                 (int)swAddGroupBoxOptions_e.swGroupBoxOptions_Expanded);

    // ── Part Number textbox ───────────────────────────────────────────
    // AddControl2 is the universal factory for all control types.
    // It returns object; cast to the concrete control interface.
    _ctrlPartNumber = (IPropertyManagerPageTextbox)grpMain.AddControl2(
        Id:          PartStampControlIds.CTRL_PART_NUMBER,
        ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Textbox,
        Caption:     "Part Number",
        LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
        Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                     (int)swAddControlOptions_e.swControlOptions_Enabled,
        Tip:         "Enter the part number (e.g. PN-12345)");

    _ctrlPartNumber.Text = string.Empty;   // default value

    // ── Material dropdown (listbox) ───────────────────────────────────
    _ctrlMaterial = (IPropertyManagerPageListbox)grpMain.AddControl2(
        Id:          PartStampControlIds.CTRL_MATERIAL,
        ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Listbox,
        Caption:     "Material",
        LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
        Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                     (int)swAddControlOptions_e.swControlOptions_Enabled,
        Tip:         "Select the primary material");

    // Populate list items; CurrentSelection is 0-based index.
    _ctrlMaterial.AddItems(new string[] { "Steel", "Aluminum", "Plastic" });
    _ctrlMaterial.CurrentSelection = 0;   // default: Steel

    // ── Revision B checkbox ───────────────────────────────────────────
    _ctrlRevisionB = (IPropertyManagerPageCheckbox)grpMain.AddControl2(
        Id:          PartStampControlIds.CTRL_REVISION_B,
        ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Checkbox,
        Caption:     "Mark as Revision B",
        LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
        Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                     (int)swAddControlOptions_e.swControlOptions_Enabled,
        Tip:         "Check to flag this part as Revision B");

    _ctrlRevisionB.Checked = false;        // default: unchecked
}
```

Number box:

```csharp
IPropertyManagerPageNumberbox ctrlThickness =
    (IPropertyManagerPageNumberbox)grpMain.AddControl2(
        Id:          6,
        ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Numberbox,
        Caption:     "Wall Thickness",
        LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
        Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                     (int)swAddControlOptions_e.swControlOptions_Enabled,
        Tip:         "Enter wall thickness in mm");

ctrlThickness.SetRange2(
    Units:    (int)swNumberboxUnitType_e.swNumberBox_Length,
    Minimum:  0.001,      // 1 µm
    Maximum:  1000.0,     // 1 m
    Inclusive: true,
    Increment: 0.5,
    FastIncrement: 5.0,
    SlowIncrement: 0.1);

ctrlThickness.Value = 3.0;   // default 3 mm (value is always in metres internally)
```

Selection box:

```csharp
IPropertyManagerPageSelectionbox ctrlFace =
    (IPropertyManagerPageSelectionbox)grpMain.AddControl2(
        Id:          7,
        ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Selectionbox,
        Caption:     "Target Face",
        LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
        Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                     (int)swAddControlOptions_e.swControlOptions_Enabled,
        Tip:         "Select a planar face");

// Restrict to planar faces only
int[] filterFace = { (int)swSelectType_e.swSelFACES };
ctrlFace.SetSelectionFilters(filterFace);
ctrlFace.SingleEntityOnly = true;
```

### PropertyManager Page — Handler

```csharp
/// <summary>
/// COM-visible handler that receives all PropertyManager Page events.
/// Must be a SEPARATE class from the add-in; SOLIDWORKS will not fire
/// callbacks if the handler is the add-in object itself.
/// </summary>
[ComVisible(true)]
public class PartStampPageHandler : IPropertyManagerPageHandler
{
    private readonly PartStampPage _page;

    public PartStampPageHandler(PartStampPage page)
    {
        _page = page;
    }

    // ── IPropertyManagerPageHandler members ──────────────────────────────

    public void AfterActivation() { }

    public void AfterClose()
    {
        // Page object is still valid here but controls are gone.
        // Do NOT call _page.Close() from here — you are already inside Close.
    }

    public int OnActiveXControlCreated(int Id, bool Status) => 0;

    public void OnButtonPress(int Id)
    {
        _page.OnButtonPressed(Id);
    }

    public void OnCheckboxCheck(int Id, bool Checked)
    {
        _page.OnCheckboxChanged(Id, Checked);
    }

    public void OnClose(int Reason)
    {
        // swPropertyManagerPageCloseReasons_e:
        //   swPropertyManagerPageClose_Okay   = 1
        //   swPropertyManagerPageClose_Cancel = 0
        bool isOk = (Reason == (int)swPropertyManagerPageCloseReasons_e.swPropertyManagerPageClose_Okay);

        if (isOk)
            _page.OnOK();
        else
            _page.OnCancel();
    }

    public void OnComboboxEditChanged(int Id, string Text) { }

    public void OnComboboxSelectionChanged(int Id, int NewSelection) { }

    public void OnGainedFocus(int Id) { }

    public void OnGroupCheck(int Id, bool Checked) { }

    public void OnGroupExpand(int Id, bool Expanded) { }

    public bool OnHelp() => false;

    public bool OnKeystroke(int Wparam, int Message, int Lparam, int Id) => false;

    public void OnListboxSelectionChanged(int Id, int NewSelection)
    {
        _page.OnListboxSelectionChanged(Id, NewSelection);
    }

    public bool OnNextPage() => false;

    public void OnNumberboxChanged(int Id, double Value) { }

    public void OnNumberboxTrackingCompleted(int Id, double Value) { }

    public bool OnOK() => true;   // return true to allow the page to close

    public bool OnPreviousPage() => false;

    public void OnRedo() { }

    public void OnSelectionboxCalloutCreated(int Id) { }

    public void OnSelectionboxCalloutDestroyed(int Id) { }

    public void OnSelectionboxFocusChanged(int Id) { }

    public void OnSelectionboxListChanged(int Id, int Count) { }

    public void OnSliderPositionChanged(int Id, double Value) { }

    public void OnSliderTrackingCompleted(int Id, double Value) { }

    public bool OnTabClicked(int Id) => false;

    public void OnTextboxChanged(int Id, string Text)
    {
        _page.OnTextboxChanged(Id, Text);
    }

    public void OnUndo() { }

    public void OnWhatsNew() { }

    public void OnLostFocus(int Id) { }

    public void OnListboxRMBUp(int Id, int PosX, int PosY) { }
}
```

### PropertyManager Page — Lifecycle

```csharp
/// <summary>Opens the page in the SOLIDWORKS PropertyManager pane.</summary>
public void Show()
{
    // Show2(int options) — pass 0 for default behaviour.
    // The page stays open until the user clicks OK or Cancel,
    // or until code calls page.Close().
    _page.Show2(0);
}

/// <summary>Programmatically close the page (e.g., from a toolbar button).</summary>
/// <param name="ok">True = treat as OK, False = treat as Cancel.</param>
public void Close(bool ok)
{
    _page.Close(ok);
}
```

## Gotchas & Version Notes — anything version-specific, COM quirks, known unreliable methods

### Version Flags Found

| Source | Version flag |
|---|---|
| `cookbook/connection-setup/connect-csharp-standalone.md` | SOLIDWORKS 2020 or later |
| `cookbook/connection-setup/connect-vba-macro.md` | SOLIDWORKS 2020 or later |
| `cookbook/add-ins/basic-addin-skeleton.md` | SOLIDWORKS 2020 or later |
| `cookbook/add-ins/property-manager-page.md` | SOLIDWORKS 2020 or later |
| `cookbook/features/configuration-management.md` | SOLIDWORKS 2020 or later |
| `cookbook/features/mass-properties.md` | SOLIDWORKS 2018 or later |
| `cookbook/drawings/insert-note-annotation.md` | SOLIDWORKS 2020 or later |
| `cookbook/add-ins/property-manager-page.md` | `ICustomPropertyManager.Set2 is available in SW2014+` |
| `workflows/intermediate/event-driven-automation.md` | event handling version differences between SW 2018-2022 |

### Method Variants and Conflicts

`GetComponents(bool)` conflict:

- `api-reference/assemblies/IComponent2.md`: `true = top-level only | false = all components at every nesting level (flat)`.
- `api-reference/document-management/IAssemblyDoc.md`: says `GetComponents(false)` for top-level and `GetComponents(true)` recursively.
- More complete version kept in this file: `IComponent2.md` variant, because it includes examples, `GetChildren()`, and common pitfall notes.

`ICustomPropertyManager.Get4` variants:

- Common recipe form: `propMgr.Get4(propName, false, out value, out resolvedValue)`.
- BOM source note mentions: `ICustomPropertyManager.Get4(name, useCached, out valOut, out resolvedValOut, out wasResolved)`.
- Use the overload that matches the installed interop assembly; prefer resolved value where available.

`CustomPropertyManager` access variants:

- `swDoc.Extension.CustomPropertyManager[""]`
- `swDoc.Extension.CustomPropertyManager["ConfigName"]`
- `swDoc.GetCustomPropertyManager("")`
- `ext.get_CustomPropertyManager("")`
- VBA: `swDoc.Extension.CustomPropertyManager("")`

`PropertyManager Page` creation variants:

- `swApp.CreatePropertyManagerPage(...)` appears in `addin-development-workflow.md`.
- `cmdMgr.CreatePropertyManagerPage(...)` appears in `property-manager-page.md`.
- More complete version kept in this file: `ICommandManager.CreatePropertyManagerPage`, because the source explicitly says `IPropertyManagerPage2 is created via ICommandManager, not ISldWorks`.

Mass-property variants:

- Preferred: `swDoc.Extension.CreateMassProperty()`.
- Known-unreliable/older: `IModelDoc2.GetMassProperties()` and `part.GetMassProperties(0)`.

### COM Interop Critical

- Set `"Embed Interop Types" = False` on all `SolidWorks.Interop.*` references.
- Cast COM return values explicitly: `(SldWorks)Marshal.GetActiveObject("SldWorks.Application")`, `(ISldWorks)ThisSW`, `(IAssemblyDoc)swDoc`, `(IComponent2)compObj`.
- Release COM objects in reverse order of acquisition for standalone applications.
- Add-ins are in-process and require a unique GUID plus registry entries.

### Null Checks Required

- `swApp.ActiveDoc` can be null.
- `IComponent2.GetModelDoc2()` can return null for suppressed components, lightweight components, and missing files.
- `IComponent2.GetTransform2()` can return null.
- `swDoc.Extension.CustomPropertyManager[""]` can return null if the document is not fully loaded.
- `swDoc.Extension.CreateMassProperty()` can return null if no material is assigned.
- `IDrawingDoc.GetCurrentSheet()` can return null.
- `IModelDoc2.InsertNote()` can return null.

### Units

- All spatial values are meters internally.
- `IMassProperty.Mass` returns kilograms.
- `IMassProperty.Volume` returns cubic meters.
- `IMassProperty.SurfaceArea` returns square meters.
- `IMassProperty.CenterOfMass` returns `[x, y, z]` in meters.
- `IAnnotation.SetPosition` has conflicting examples: `insert-note-annotation.md` says inches from lower-left; `IDrawingDoc.md` shows meters from sheet origin. Validate against target SOLIDWORKS API behavior before production use.

### `GetModelDoc2()` Returns Null

Source fix:

```text
Component may be suppressed (`IsSuppressed()` = true) or lightweight (not fully resolved). Call `comp.SetSuppressed2(swComponentFullyResolved, ...)` to resolve lightweight components, or check `IsSuppressed()` and skip.
```

### `ShowConfiguration2()` Triggers Full Rebuild

Source note:

```text
`ShowConfiguration2()` causes SOLIDWORKS to rebuild the model geometry for the target configuration.
```

Use:

```csharp
// Fast: no rebuild triggered
var partNumbers = configMgr.ReadPropertyAcrossAllConfigs(swDoc, "PartNumber");

// Slow: triggers one rebuild per configuration
configMgr.ForEachConfiguration(swDoc, (doc, name) =>
{
    // only use this when you genuinely need geometry/features for each config
});
```

### Configuration Names Case Sensitivity

Source note:

```text
`ShowConfiguration2()` is **case-sensitive** on some SOLIDWORKS versions. Always retrieve names from `GetConfigurationNames()` rather than hard-coding them, and use the returned strings exactly.
```

### Default Configuration Cannot Be Deleted

Source note:

```text
Every SOLIDWORKS part ships with a "Default" configuration that cannot be removed through the API. Calling `DeleteConfiguration("Default")` will return an error.
```

### `IModelDoc2.GetMassProperties()` Unreliable

Source note:

```text
Use `Extension.CreateMassProperty()` instead. The older `GetMassProperties` method has known issues with units and assemblies in newer SW versions.
```

### PropertyManager Page Gotchas

- Control IDs must be unique within the page.
- Handler must be a separate COM-visible class.
- Do not dispose the page while it is open.
- `OnOK` fires before the page closes.
- Do not reuse a closed page.
- `CreatePropertyManagerPage` lives on `ICommandManager`, not `ISldWorks`.
- `swDoc.SetSaveFlag()` marks the document dirty after writing custom properties.
- `CurrentSelection` returns `-1` when no listbox item has been selected.

### Drawing API Gotchas

- `GetViews()` is on `ISheet`, not `IDrawingDoc`.
- `CreateDrawViewFromModelView3` returns null if the model path does not exactly match SOLIDWORKS's known path.
- For `InsertProjectedView3`, the parent view must be selected via `IAnnotation.Select4`.
- Call `swDoc.GraphicsRedraw2()` after inserting views.
- Call `swDoc.EditRebuild3()` before export if views are stale.

### Document Manager Gotchas

- Use `ISwDMDocument.CloseDoc()` for cleanup.
- Document Manager metadata access requires a license key in the source recipe.
- Document Manager custom-property managers can be document-level or configuration-specific: `GetCustomPropertyManager("")` or `GetCustomPropertyManager(configName)`.

### Performance and Reliability

- Rebuilds are computationally expensive; minimize `EditRebuild3()`, `Rebuild()`, `ShowConfiguration2()`, and repeated save calls.
- Geometry operations involving `GetFaces`, `GetEdges`, `GetNormal`, `GetArea`, and `GetMassProperties` marshal large arrays across COM.
- Out-of-process geometry operations are documented as roughly `10–100x` slower than in-process add-ins.
- SOLIDWORKS API is not thread-safe in the available knowledge-base notes; keep API calls on one automation thread unless validated otherwise.

### Known Gaps From Source Corpus

- `ISelectionMgr`
- Sheet metal feature data APIs
- Full PDM Professional API reference
- Surface body manipulation
- Dedicated task pane API recipe (`ITaskpaneView`, `CreateTaskpaneView2`, `CreateTaskpaneView3`)
- Dedicated bounding-box API recipe
- Dedicated tolerance API recipe
