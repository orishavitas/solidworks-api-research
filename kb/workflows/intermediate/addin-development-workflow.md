---
title: "Add-in Development Workflow"
type: workflow
layer: B
tasks: [addin-development-workflow, development-workflow, intermediate, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Add-in Development Workflow

**Complexity:** Moderate
**Typical Implementation Time:** 10-15 hours
**Use When:** Building custom UI tools within SOLIDWORKS (command buttons, task panels, property pages)

## Overview

An add-in is a .NET DLL that runs in-process with SOLIDWORKS, giving you access to UI integration, performance-critical geometry operations, and real-time event handling. Unlike standalone apps, add-ins appear as buttons/panels inside SOLIDWORKS and have full access to the active document at all times.

Key advantages: performance, UI integration, access to PropertyManager pages. Key complexity: requires COM registration, deployment, and careful interop configuration.

## Architecture

```
Visual Studio Project (Class Library)
    ├── ISwAddin Implementation
    ├── User Interface (PropertyManager Page)
    ├── Event Handlers
    ├── Business Logic
    └── COM Registration Script

Install:
    ├── regasm /codebase MyAddin.dll
    ├── Registry entries (HKLM\SOFTWARE\SolidWorks\AddIns)
    └── Restart SOLIDWORKS
```

## Step-by-Step Implementation

### Step 1: Create Project & Configure References

**Goal:** Set up a Class Library project with correct SOLIDWORKS references.

**Key:** COM visibility, PIAs, "Embed Interop Types" = False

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

**Critical Step:** After creating project, set each SOLIDWORKS reference:
1. Right-click reference → Properties
2. Set **"Embed Interop Types" = False**

### Step 2: Implement ISwAddin Interface

**Goal:** Create the main add-in class that SOLIDWORKS instantiates.

**Key APIs:** `ISwAddin.ConnectToSW()`, `ISwAddin.DisconnectFromSW()`

```csharp
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using System;
using System.Runtime.InteropServices;

[ComVisible(true)]
[Guid("A1B2C3D4-E5F6-7890-ABCD-EF1234567890")]  // Generate: Tools → Create GUID
[ClassInterface(ClassInterfaceType.None)]
public class SwAddin : ISwAddin
{
    // Keep SOLIDWORKS reference in scope
    private ISldWorks _swApp;
    private int _addinId;

    /// <summary>
    /// Called when add-in loads (SOLIDWORKS startup or manual load).
    /// </summary>
    public bool ConnectToSW(object ThisSW, int cookie)
    {
        try
        {
            _swApp = (ISldWorks)ThisSW;
            _addinId = cookie;

            // Create UI (buttons, menus)
            AddCommandButton();

            // Register for events
            SetupEventHandlers();

            System.Diagnostics.Debug.WriteLine("Add-in connected");
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ConnectToSW failed: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Called when add-in unloads.
    /// </summary>
    public void DisconnectFromSW()
    {
        try
        {
            // Cleanup
            CleanupEventHandlers();

            System.Diagnostics.Debug.WriteLine("Add-in disconnected");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DisconnectFromSW error: {ex.Message}");
        }
    }

    private void AddCommandButton()
    {
        // Add toolbar button (simplified; real implementation uses CommandManager)
        _swApp.SetUserPreferenceToggle(
            (int)swUserPreferenceToggle_e.swMacroRunWhenOpening, false);
    }

    private void SetupEventHandlers()
    {
        // Register for document open/close
        // Implementation depends on callback mechanism
    }

    private void CleanupEventHandlers()
    {
        // Detach all event handlers
    }
}
```

### Step 3: Add UI (CommandManager & Buttons)

**Goal:** Add toolbar buttons that trigger your add-in's actions.

**Key APIs:** `ICommandManager`, `CreateCommand()`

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

// Callback for Validate button
public void OnValidateClick()
{
    try
    {
        IModelDoc2 swDoc = _swApp.ActiveDoc;
        if (swDoc == null)
        {
            MessageBox.Show("Please open a document first.");
            return;
        }

        if (ValidateDocument(swDoc))
        {
            MessageBox.Show("Validation passed!", "Success");
        }
        else
        {
            MessageBox.Show("Validation failed!", "Error");
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error: {ex.Message}");
    }
}

// Callback for Export button
public void OnExportClick()
{
    // Implementation
}

private bool ValidateDocument(IModelDoc2 swDoc)
{
    // Your validation logic
    return true;
}
```

### Step 4: PropertyManager Page (Task Panel)

**Goal:** Create a custom PropertyManager page for user input.

**Key APIs:** `IPropertyManagerPage`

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

    private void OnPageOkay(string userInput)
    {
        // Process user input
        MessageBox.Show($"You entered: {userInput}");
    }
}
```

### Step 5: Event Handler Integration

**Goal:** Wire up document events from within the add-in.

**Key APIs:** Same as event-driven automation workflow

```csharp
private Dictionary<string, DocumentEventManager> _documentEvents = new();

private void SetupEventHandlers()
{
    // Monitor for document open/close
    // This is typically done via callback in ConnectToSW
}

public void OnDocumentOpen(IModelDoc2 swDoc)
{
    if (swDoc != null)
    {
        var eventMgr = new DocumentEventManager(_swApp);
        eventMgr.AttachToDocument(swDoc);
        _documentEvents[swDoc.GetPathName()] = eventMgr;
    }
}

public void OnDocumentClose(string docPath)
{
    if (_documentEvents.TryGetValue(docPath, out var events))
    {
        events.Disconnect();
        _documentEvents.Remove(docPath);
    }
}
```

### Step 6: Registration & Installation

**Goal:** Register the add-in with Windows COM and SOLIDWORKS.

Create `install.bat`:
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

Registry entries (create manually or use PowerShell):
```batch
REM Add this to Windows Registry:
REM HKEY_LOCAL_MACHINE\SOFTWARE\SolidWorks\AddIns\{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}

REM Values:
REM Name: (Default)  Type: REG_SZ  Value: My Add-in
REM Name: Description  Type: REG_SZ  Value: My SOLIDWORKS Add-in
REM Name: LoadAtStartup  Type: REG_DWORD  Value: 1
```

Or use PowerShell:
```powershell
$guid = "{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}"
$regPath = "HKLM:\SOFTWARE\SolidWorks\AddIns\$guid"

New-Item -Path $regPath -Force | Out-Null
New-ItemProperty -Path $regPath -Name "(Default)" -Value "My Add-in" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "Description" -Value "My SOLIDWORKS Add-in" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "LoadAtStartup" -Value 1 -PropertyType DWord -Force | Out-Null
```

### Step 7: Build & Deploy

**Goal:** Compile and install the add-in.

```bash
# Build the project
dotnet build MySwAddin.csproj -c Release

# Navigate to output directory
cd bin/Release/net4.7.2

# Run installation script
.\install.bat

# Restart SOLIDWORKS
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| ActiveDoc is null | IModelDoc2 is null | Check and notify user |
| COM registration fails | regasm returns error | Check registry permissions, run as admin |
| Add-in fails to load | SOLIDWORKS doesn't show button | Check debug output, COM type conflicts |
| Property page canceled | swDialogResult_Cancel returned | Close without processing |

## Testing Checklist

- [ ] Build succeeds with no COM interop warnings
- [ ] `regasm /register` completes without errors
- [ ] SOLIDWORKS starts with add-in button visible
- [ ] Button click triggers callback (check debug output)
- [ ] PropertyManager page opens and closes without crash
- [ ] Document events fire (open, save, close)
- [ ] Unregister with `regasm /unregister` removes button
- [ ] No orphaned COM instances after close

## Debugging Tips

**Debug in Visual Studio:**
1. Set project output to `bin/Release` (where DLL will be registered)
2. In Debug options, set Start External Program: `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\SLDWORKS.exe`
3. Set command-line arguments if needed
4. F5 to start SOLIDWORKS with debugger attached

**Check Add-in Load:**
- Tools → Options → Add-ins
- Add-in should appear in the list (loaded or unloaded)
- Check Startup folder for add-in DLL

**Common Issues:**
- Embed Interop Types = True → type casting errors
- Missing COM registration → button won't appear
- DLL in temp folder → COM can't find it
- Wrong GUID → registry entry doesn't work

## Deployment Checklist

- [ ] All dependencies included (NuGet packages)
- [ ] "Embed Interop Types" = False on all SOLIDWORKS refs
- [ ] GUID is unique (not copied from another add-in)
- [ ] install.bat script works on target machine
- [ ] Registry entry created successfully
- [ ] Add-in loads without requiring admin
- [ ] Tested on clean machine (no dev environment)
- [ ] DLL signed (optional but recommended for security)
