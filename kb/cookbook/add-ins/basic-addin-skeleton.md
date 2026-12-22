---
title: "Basic SOLIDWORKS Add-in Skeleton"
type: recipe
layer: B
tasks: [basic-addin-skeleton, addin-skeleton, add-ins, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Basic SOLIDWORKS Add-in Skeleton

**Difficulty:** Intermediate
**Category:** add-ins
**APIs Used:** ISwAddin, ISldWorks, ICommandManager
**Language:** C#

## Use Case
You need to create a basic SOLIDWORKS add-in (DLL) that loads with SOLIDWORKS and responds to application events. Add-ins are essential for company-wide tools, custom buttons in the menu, and persistent automation features.

## Prerequisites
- Visual Studio 2019 or later
- .NET Framework 4.5.2+ or .NET 5.0+ (Windows)
- SOLIDWORKS 2020 or later installed
- Administrator access to register the add-in
- Knowledge of COM interop and SOLIDWORKS API

## Code Example

### C#

**Class Library Project (.csproj)**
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

**MyAddIn.cs - Main Add-in Class**
```csharp
using System;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace MyCompany.SolidWorksAddIn
{
    /// <summary>
    /// Basic SOLIDWORKS Add-in that loads with SOLIDWORKS
    /// </summary>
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

        #endregion

        #region Menu and UI

        private void AddMenuItems()
        {
            // Example: Add a custom menu item
            try
            {
                // The command manager allows you to add buttons, menu items, etc.
                // This is a simplified example
                Console.WriteLine("MyAddIn: Menu items added (simplified implementation)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding menu items: {ex.Message}");
            }
        }

        /// <summary>
        /// Example menu command handler
        /// </summary>
        public void OnMyCommandClick()
        {
            try
            {
                IModelDoc2 swDoc = _swApp.ActiveDoc;

                if (swDoc == null)
                {
                    MessageBox.Show("Please open a document first");
                    return;
                }

                MessageBox.Show($"My Add-in executed on: {swDoc.GetTitle()}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        #endregion

        #region Events

        private void SubscribeToEvents()
        {
            try
            {
                // Subscribe to active document events
                IModelDoc2 swDoc = _swApp.ActiveDoc;
                if (swDoc != null)
                {
                    SubscribeToDocumentEvents(swDoc);
                }

                Console.WriteLine("MyAddIn: Events subscribed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error subscribing to events: {ex.Message}");
            }
        }

        private void UnsubscribeFromEvents()
        {
            // Clean up event subscriptions
            // (Implementation depends on specific events)
        }

        private void SubscribeToDocumentEvents(IModelDoc2 swDoc)
        {
            try
            {
                // You can subscribe to document-specific events here
                // Examples: OnSave, OnModify, etc.
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error subscribing to document events: {ex.Message}");
            }
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Gets the active document with error checking.
        /// </summary>
        public IModelDoc2 GetActiveDocument()
        {
            try
            {
                return _swApp.ActiveDoc;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Shows a message dialog.
        /// </summary>
        private void MessageBox(string message)
        {
            System.Windows.Forms.MessageBox.Show(message, "MyAddIn");
        }

        #endregion
    }
}
```

## How It Works

1. **ISwAddin Interface** — Required interface that SOLIDWORKS calls to load/unload the add-in
2. **ConnectToSW()** — Entry point called when SOLIDWORKS loads your DLL
3. **DisconnectFromSW()** — Exit point for cleanup when SOLIDWORKS unloads
4. **Command Manager** — Allows you to add menu items and toolbar buttons
5. **Event Subscription** — Hook into document and application events
6. **COM Registration** — The [Guid] attribute registers your add-in in the Windows registry

## Common Pitfalls

- **Problem:** Add-in doesn't load
  - **Fix:** Ensure it's registered in the Windows registry. Run the installer as administrator or manually register with RegAsm.exe.

- **Problem:** "Could not load COM object" error
  - **Fix:** The target framework and SOLIDWORKS version must match. Use .NET Framework 4.5.2 for maximum compatibility.

- **Problem:** "Object reference not set to null"
  - **Fix:** Check that `_swApp` is properly initialized in ConnectToSW before using it.

- **Problem:** Add-in leaks memory
  - **Fix:** Ensure all COM objects are released in DisconnectFromSW using `Marshal.ReleaseComObject()`.

## Variations

### Variation 1: Add-in with Custom Toolbar Button
```csharp
private void AddToolbarButton()
{
    // This requires complex CommandManager setup
    // See SwEx Framework for simplified approach
}
```

### Variation 2: Add-in with PropertyManager Page
```csharp
// See property-manager-page.md for detailed implementation
```

## Registration

**Manual Registration (command line, as administrator):**
```batch
cd "C:\Program Files\Microsoft.NET\Framework\v4.0.30319"
RegAsm.exe "C:\Path\To\MyAddIn.dll" /codebase
```

**Unregistration:**
```batch
RegAsm.exe "C:\Path\To\MyAddIn.dll" /u
```

## Installation

For distribution, create an installer using WiX, NSIS, or Visual Studio Installer Projects that:
1. Copies the DLL to a program directory
2. Runs RegAsm.exe to register
3. Adds registry entries for SOLIDWORKS to recognize the add-in

## Related Recipes
- [property-manager-page.md](../add-ins/property-manager-page.md) — Add custom UI panels
- [connect-csharp-standalone.md](../connection-setup/connect-csharp-standalone.md) — Standalone alternative without add-ins
